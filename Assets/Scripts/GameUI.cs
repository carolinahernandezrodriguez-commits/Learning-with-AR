using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// UI PROVISIONAL creada por código. Se puede borrar cuando tengáis la vuestra:
/// la lógica no depende de este script. Vuestra UI solo tiene que escuchar los
/// eventos de ScapeGameManager y llamar a StartStudying, CloseExplanation y Restart.
/// </summary>
public class GameUI : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Nombre de la escena del menú principal (debe estar en Build Settings).")]
    private string mainMenuScene = "MainMenu";

    [SerializeField]
    [Tooltip("Imagen del caracol.")]
    private Sprite snailSprite;

    private ScapeGameManager manager;
    private Text scoreText, hintText, feedbackText, bubbleText;
    private GameObject learnButton, againButton, explanationPanel;

    private void Start()
    {
        manager = ScapeGameManager.Instance;
        EnsureEventSystem();
        BuildUI();

        manager.OnStateChanged += RefreshState;
        manager.OnScoreChanged += RefreshScore;
        manager.OnPlacedChanged += RefreshPlaced;
        manager.OnExplanationOpened += ShowExplanation;
        manager.OnExplanationClosed += HideExplanation;
        manager.OnQuestionChanged += ShowQuestion;
        manager.OnAnswered += ShowFeedback;

        RefreshState(manager.State);
        RefreshScore(manager.Score);
        RefreshPlaced(manager.PlacedCount, manager.TotalMonuments);
    }

    private void OnDestroy()
    {
        if (manager == null) return;
        manager.OnStateChanged -= RefreshState;
        manager.OnScoreChanged -= RefreshScore;
        manager.OnPlacedChanged -= RefreshPlaced;
        manager.OnExplanationOpened -= ShowExplanation;
        manager.OnExplanationClosed -= HideExplanation;
        manager.OnQuestionChanged -= ShowQuestion;
        manager.OnAnswered -= ShowFeedback;
    }

    // ---------- Actualización de la UI ----------

    private void RefreshState(GameState state)
    {
        learnButton.SetActive(false);
        againButton.SetActive(state == GameState.Finished);
        scoreText.gameObject.SetActive(state == GameState.Quiz || state == GameState.Finished);
        feedbackText.text = "";

        if (state == GameState.Studying) hintText.text = "Tap a building to learn about it!";
        if (state == GameState.Finished) hintText.text = "Well done! You finished the game!";
    }

    private void RefreshPlaced(int placed, int total)
    {
        if (manager.State != GameState.Placing) return;
        bool ready = total > 0 && placed >= total;
        learnButton.SetActive(ready);
        hintText.text = ready
            ? "Great! Now press LEARN"
            : $"Tap the floor to add a building ({placed}/{total})";
    }

    private void RefreshScore(int score) => scoreText.text = $"Points: {score}";

    private void ShowQuestion(string question) => hintText.text = question;

    private void ShowFeedback(bool correct) =>
        feedbackText.text = correct ? "Great job! +1" : "Oops! Try again. -1";

    private void ShowExplanation(MonumentData data)
    {
        bubbleText.text = $"<b>{data.monumentName}</b>\n\n{data.explanationEnglish}\n\n" +
                          $"<i><color=#555555>{data.explanationSpanish}</color></i>";
        hintText.gameObject.SetActive(false);
        explanationPanel.SetActive(true);
    }

    private void HideExplanation()
    {
        explanationPanel.SetActive(false);
        hintText.gameObject.SetActive(true);
    }

    // ---------- Construcción de la UI ----------

    private static void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;

        var go = new GameObject("EventSystem", typeof(EventSystem));
        var module = go.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();
    }

    private void BuildUI()
    {
        var canvasGo = new GameObject("GameCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);

        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        Font font = Font.CreateDynamicFontFromOSFont("Arial", 16);
        Transform root = canvasGo.transform;
        var bottom = new Vector2(0.5f, 0f);
        var top = new Vector2(0.5f, 1f);
        var center = new Vector2(0.5f, 0.5f);

        scoreText = CreateText(root, "ScoreText", font, 72, top, new Vector2(0f, -220f), new Vector2(800f, 100f));
        feedbackText = CreateText(root, "FeedbackText", font, 56, top, new Vector2(0f, -330f), new Vector2(1000f, 90f));
        hintText = CreateText(root, "HintText", font, 48, bottom, new Vector2(0f, 340f), new Vector2(1000f, 160f));

        learnButton = CreateButton(root, "LearnButton", font, "LEARN",
            bottom, new Vector2(0f, 150f), new Vector2(520f, 140f), manager.StartStudying);
        againButton = CreateButton(root, "AgainButton", font, "PLAY AGAIN",
            bottom, new Vector2(0f, 150f), new Vector2(520f, 140f), manager.Restart);
        CreateButton(root, "HomeButton", font, "HOME",
            new Vector2(0f, 1f), new Vector2(170f, -100f), new Vector2(280f, 100f), GoToMainMenu);

        // Panel del caracol: imagen abajo y bocadillo encima.
        explanationPanel = new GameObject("ExplanationPanel", typeof(RectTransform));
        explanationPanel.transform.SetParent(root, false);
        SetRect(explanationPanel.GetComponent<RectTransform>(), bottom, new Vector2(0f, 700f), new Vector2(1000f, 1300f));
        Transform panel = explanationPanel.transform;

        var bubble = CreateImage(panel, "Bubble", center, new Vector2(0f, 200f), new Vector2(960f, 800f));
        bubbleText = CreateText(bubble.transform, "BubbleText", font, 46, center, Vector2.zero, new Vector2(880f, 740f));
        bubbleText.color = Color.black;
        bubbleText.resizeTextForBestFit = true; // reduce la letra si el texto es largo
        bubbleText.resizeTextMinSize = 24;
        bubbleText.resizeTextMaxSize = 46;
        bubbleText.GetComponent<Outline>().enabled = false;

        if (snailSprite != null)
        {
            var snail = CreateImage(panel, "Snail", center, new Vector2(-280f, -420f), new Vector2(380f, 380f));
            snail.sprite = snailSprite;
            snail.preserveAspect = true;
        }

        CreateButton(panel, "OkButton", font, "OK!",
            center, new Vector2(230f, -420f), new Vector2(360f, 140f), manager.CloseExplanation);
        explanationPanel.SetActive(false);
    }

    private static Image CreateImage(Transform parent, string name,
        Vector2 anchor, Vector2 position, Vector2 dimensions)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        SetRect(go.GetComponent<RectTransform>(), anchor, position, dimensions);
        return go.GetComponent<Image>();
    }

    private void GoToMainMenu() => SceneManager.LoadScene(mainMenuScene);

    private static Text CreateText(Transform parent, string name, Font font, int size,
        Vector2 anchor, Vector2 position, Vector2 dimensions)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline));
        go.transform.SetParent(parent, false);
        SetRect(go.GetComponent<RectTransform>(), anchor, position, dimensions);

        var text = go.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false; // no debe bloquear los toques
        return text;
    }

    private static GameObject CreateButton(Transform parent, string name, Font font, string label,
        Vector2 anchor, Vector2 position, Vector2 dimensions, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        SetRect(go.GetComponent<RectTransform>(), anchor, position, dimensions);

        go.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.75f);
        go.GetComponent<Button>().onClick.AddListener(onClick);

        var text = CreateText(go.transform, "Label", font, 50, new Vector2(0.5f, 0.5f), Vector2.zero, dimensions);
        text.text = label;
        return go;
    }

    private static void SetRect(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 dimensions)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
    }
}