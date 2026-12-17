using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Crea por código la interfaz de la escena: botón Jugar, botón Volver al menú
/// y marcador de puntos. Así no hace falta montar el Canvas a mano.
/// </summary>
public class GameUI : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Nombre de la escena del menú principal (debe estar en Build Settings).")]
    private string mainMenuScene = "MainMenu";

    private ScapeGameManager manager;
    private Text scoreText;
    private Text hintText;
    private GameObject playButton;

    private void Start()
    {
        manager = ScapeGameManager.Instance;
        EnsureEventSystem();
        BuildUI();

        manager.OnStateChanged += RefreshState;
        manager.OnScoreChanged += RefreshScore;
        RefreshState(manager.State);
        RefreshScore(manager.Score);
    }

    private void OnDestroy()
    {
        if (manager == null) return;
        manager.OnStateChanged -= RefreshState;
        manager.OnScoreChanged -= RefreshScore;
    }

    // ---------- Actualización de la UI ----------

    private void RefreshState(GameState state)
    {
        bool placing = state == GameState.Placing;
        playButton.SetActive(placing);
        scoreText.gameObject.SetActive(!placing);
        hintText.text = placing
            ? "Toca los planos para colocar modelos"
            : "¡Toca los modelos! Fallar resta un punto";
    }

    private void RefreshScore(int score) => scoreText.text = $"Puntos: {score}";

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

        scoreText = CreateText(canvasGo.transform, "ScoreText", font, 72,
            new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(800f, 120f));
        hintText = CreateText(canvasGo.transform, "HintText", font, 44,
            new Vector2(0.5f, 0f), new Vector2(0f, 330f), new Vector2(1000f, 90f));

        playButton = CreateButton(canvasGo.transform, "PlayButton", font, "JUGAR",
            new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(520f, 140f), manager.StartPlaying);

        CreateButton(canvasGo.transform, "MenuButton", font, "MENÚ",
            new Vector2(0f, 1f), new Vector2(170f, -100f), new Vector2(280f, 100f), GoToMainMenu);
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
