using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Lógica del juego. No sabe nada de la interfaz: la UI escucha los eventos
/// y llama a StartStudying, CloseExplanation y Restart.
/// </summary>
[RequireComponent(typeof(ModelTapDetector))]
public class ScapeGameManager : MonoBehaviour
{
    public static ScapeGameManager Instance { get; private set; }

    public event Action<GameState> OnStateChanged;
    public event Action<int> OnScoreChanged;
    /// <summary>(colocados, total)</summary>
    public event Action<int, int> OnPlacedChanged;
    /// <summary>El caracol debe explicar este monumento.</summary>
    public event Action<MonumentData> OnExplanationOpened;
    public event Action OnExplanationClosed;
    public event Action<string> OnQuestionChanged;
    /// <summary>true = acierto, false = fallo.</summary>
    public event Action<bool> OnAnswered;

    public GameState State { get; private set; } = GameState.Placing;
    public int Score { get; private set; }
    public int PlacedCount { get; private set; }
    public int TotalMonuments { get; private set; }
    public bool IsExplaining { get; private set; }
    public string CurrentQuestion => questionIndex < questions.Count ? questions[questionIndex].text : "";

    private readonly List<MonumentData> placed = new List<MonumentData>();
    private readonly HashSet<MonumentData> studied = new HashSet<MonumentData>();
    private readonly List<(string text, MonumentData answer)> questions = new List<(string, MonumentData)>();
    private int questionIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------- Modo edición ----------

    /// <summary>Lo llama el script de colocación al empezar.</summary>
    public void SetTotalMonuments(int total)
    {
        TotalMonuments = total;
        OnPlacedChanged?.Invoke(PlacedCount, TotalMonuments);
    }

    public void RegisterPlaced(MonumentData data)
    {
        placed.Add(data);
        PlacedCount = placed.Count;
        OnPlacedChanged?.Invoke(PlacedCount, TotalMonuments);
    }

    // ---------- Modo estudio ----------

    /// <summary>Botón "Learn": solo funciona con todos los monumentos colocados.</summary>
    public void StartStudying()
    {
        if (State != GameState.Placing || TotalMonuments == 0 || PlacedCount < TotalMonuments) return;
        SetState(GameState.Studying);
    }

    /// <summary>Cierra el bocadillo. Si ya se han visto todos, empieza el juego.</summary>
    public void CloseExplanation()
    {
        if (!IsExplaining) return;
        IsExplaining = false;
        OnExplanationClosed?.Invoke();

        if (studied.Count >= placed.Count) StartQuiz();
    }

    // ---------- Toques sobre monumentos ----------

    public void TapMonument(ClickableModel model)
    {
        if (model == null || model.Data == null) return;

        if (State == GameState.Studying && !IsExplaining)
        {
            studied.Add(model.Data);
            IsExplaining = true;
            OnExplanationOpened?.Invoke(model.Data);
        }
        else if (State == GameState.Quiz)
        {
            Answer(model.Data);
        }
    }

    // ---------- Modo juego ----------

    private void StartQuiz()
    {
        questions.Clear();
        foreach (var monument in placed)
            foreach (var text in monument.questions)
                questions.Add((text, monument));

        // Mezclar las preguntas.
        for (int i = questions.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (questions[i], questions[j]) = (questions[j], questions[i]);
        }

        questionIndex = 0;
        Score = 0;
        OnScoreChanged?.Invoke(Score);
        SetState(GameState.Quiz);
        ShowQuestionOrFinish();
    }

    private void Answer(MonumentData tapped)
    {
        bool correct = tapped == questions[questionIndex].answer;
        AddPoints(correct ? 1 : -1);
        OnAnswered?.Invoke(correct);

        // Si falla, se queda en la misma pregunta para volver a intentarlo.
        if (!correct) return;
        questionIndex++;
        ShowQuestionOrFinish();
    }

    private void ShowQuestionOrFinish()
    {
        if (questionIndex < questions.Count) OnQuestionChanged?.Invoke(CurrentQuestion);
        else SetState(GameState.Finished);
    }

    /// <summary>Suma (o resta) puntos, sin bajar de 0.</summary>
    private void AddPoints(int amount)
    {
        Score = Mathf.Max(0, Score + amount);
        OnScoreChanged?.Invoke(Score);
    }

    public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    private void SetState(GameState newState)
    {
        State = newState;
        OnStateChanged?.Invoke(State);
    }
}