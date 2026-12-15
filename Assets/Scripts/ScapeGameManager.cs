using System;
using UnityEngine;

/// <summary>
/// Gestor central de la escena: guarda el estado (colocando / jugando) y la puntuación.
/// Añadir este componente a un GameObject vacío de la escena. Los componentes
/// <see cref="GameUI"/> y <see cref="ModelTapDetector"/> se añaden solos.
/// </summary>
[RequireComponent(typeof(GameUI))]
[RequireComponent(typeof(ModelTapDetector))]
public class ScapeGameManager : MonoBehaviour
{
    /// <summary>Instancia única accesible desde cualquier script.</summary>
    public static ScapeGameManager Instance { get; private set; }

    /// <summary>Se lanza cuando cambia el estado del juego.</summary>
    public event Action<GameState> OnStateChanged;

    /// <summary>Se lanza cuando cambia la puntuación.</summary>
    public event Action<int> OnScoreChanged;

    /// <summary>Estado actual.</summary>
    public GameState State { get; private set; } = GameState.Placing;

    /// <summary>Puntuación actual (nunca baja de 0).</summary>
    public int Score { get; private set; }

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

    /// <summary>Cambia el estado del juego y avisa a los suscriptores.</summary>
    public void SetState(GameState newState)
    {
        if (State == newState) return;
        State = newState;
        OnStateChanged?.Invoke(State);
    }

    /// <summary>Pasa de colocar modelos a jugar (lo llama el botón "Jugar").</summary>
    public void StartPlaying()
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
        SetState(GameState.Playing);
    }

    /// <summary>Suma (o resta si es negativo) puntos, sin permitir valores negativos.</summary>
    public void AddPoints(int amount)
    {
        Score = Mathf.Max(0, Score + amount);
        OnScoreChanged?.Invoke(Score);
    }
}
