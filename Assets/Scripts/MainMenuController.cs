using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    private static readonly Color SettingsButtonColor =
        new Color(0.2f, 0.55f, 0.9f, 1f);
    private static readonly Color SelectedModeColor =
        new Color(0.15f, 0.75f, 0.3f, 1f);

    private Canvas menuCanvas;
    private TMP_FontAsset menuFont;
    private GameObject settingsOverlay;
    private GameObject statsOverlay;
    private GameObject gameModesOverlay;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button gameModesButton;
    private DifficultyManager difficultyManager;
    private Button tapFireButton;
    private Button holdFireButton;
    private Button accuracyTrackerButton;
    private TMP_Text accuracyTrackerLabel;
    private TMP_Text statsText;
    private Button easyModeButton;
    private Button mediumModeButton;
    private Button hardModeButton;
    private Button endlessModeButton;
    private Button noMissModeButton;

    private void Start()
    {
        menuCanvas = FindAnyObjectByType<Canvas>();
        TMP_Text templateText = FindAnyObjectByType<TMP_Text>();
        difficultyManager = FindAnyObjectByType<DifficultyManager>();

        if (menuCanvas == null || templateText == null ||
            settingsButton == null || gameModesButton == null ||
            difficultyManager == null)
        {
            Debug.LogError(
                "MainMenuController requires its menu Canvas, TextMeshPro text, Settings button, Game Modes button, and DifficultyManager.",
                this);
            return;
        }

        menuFont = templateText.font;
        CreateSettingsPanel();
        CreateStatsPanel();
        CreateGameModesPanel();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void CreateSettingsPanel()
    {
        Transform panel = CreateOverlayPanel(
            "SettingsOverlay",
            "SettingsPanel",
            "FIRE SETTINGS",
            new Vector2(850f, 900f),
            340f,
            out settingsOverlay);

        tapFireButton = CreateButton(
            "TapFireButton",
            "TAP TO FIRE",
            panel,
            new Vector2(0f, 190f),
            new Vector2(700f, 110f),
            Color.white,
            38f,
            () => SetFireMode(GunShoot.FireMode.TapToShoot));

        holdFireButton = CreateButton(
            "HoldFireButton",
            "HOLD TO SPRAY",
            panel,
            new Vector2(0f, 50f),
            new Vector2(700f, 110f),
            Color.white,
            38f,
            () => SetFireMode(GunShoot.FireMode.Automatic));

        accuracyTrackerButton = CreateButton(
            "AccuracyTrackerButton",
            "ACCURACY TRACKER: ON",
            panel,
            new Vector2(0f, -90f),
            new Vector2(700f, 110f),
            Color.white,
            30f,
            ToggleAccuracyTracker);
        accuracyTrackerLabel =
            accuracyTrackerButton.GetComponentInChildren<TMP_Text>();

        CreateButton(
            "StatsButton",
            "STATS",
            panel,
            new Vector2(0f, -230f),
            new Vector2(700f, 110f),
            Color.white,
            36f,
            OpenStats);

        CreateButton(
            "CloseSettingsButton",
            "BACK",
            panel,
            new Vector2(0f, -370f),
            new Vector2(500f, 100f),
            SettingsButtonColor,
            36f,
            CloseSettings);

        settingsOverlay.SetActive(false);
        UpdateFireModeButtons();
        UpdateAccuracyTrackerButton();
    }

    private void CreateStatsPanel()
    {
        Transform panel = CreateOverlayPanel(
            "StatsOverlay",
            "StatsPanel",
            "STATS",
            new Vector2(850f, 800f),
            285f,
            out statsOverlay);

        statsText = CreateText(
            "StatsText",
            string.Empty,
            panel,
            new Vector2(0f, 20f),
            new Vector2(750f, 300f),
            38f,
            Color.white);

        CreateButton(
            "ResetStatsButton",
            "RESET STATS",
            panel,
            new Vector2(0f, -195f),
            new Vector2(600f, 100f),
            new Color(0.9f, 0.4f, 0.35f, 1f),
            32f,
            ResetStats);

        CreateButton(
            "CloseStatsButton",
            "BACK TO SETTINGS",
            panel,
            new Vector2(0f, -325f),
            new Vector2(600f, 100f),
            SettingsButtonColor,
            32f,
            CloseStats);

        statsOverlay.SetActive(false);
        UpdateStatsDisplay();
    }

    private void CreateGameModesPanel()
    {
        Transform panel = CreateOverlayPanel(
            "GameModesOverlay",
            "GameModesPanel",
            "GAME MODES",
            new Vector2(850f, 1000f),
            435f,
            out gameModesOverlay);

        easyModeButton = CreateButton(
            "EasyModeButton",
            "EASY",
            panel,
            new Vector2(0f, 300f),
            new Vector2(700f, 100f),
            Color.white,
            34f,
            () => SelectGameMode(difficultyManager.SelectEasy));
        mediumModeButton = CreateButton(
            "MediumModeButton",
            "MEDIUM",
            panel,
            new Vector2(0f, 175f),
            new Vector2(700f, 100f),
            Color.white,
            34f,
            () => SelectGameMode(difficultyManager.SelectMedium));
        hardModeButton = CreateButton(
            "HardModeButton",
            "HARD",
            panel,
            new Vector2(0f, 50f),
            new Vector2(700f, 100f),
            Color.white,
            34f,
            () => SelectGameMode(difficultyManager.SelectHard));
        endlessModeButton = CreateButton(
            "EndlessModeButton",
            "ENDLESS",
            panel,
            new Vector2(0f, -75f),
            new Vector2(700f, 100f),
            Color.white,
            34f,
            () => SelectGameMode(difficultyManager.SelectEndless));
        noMissModeButton = CreateButton(
            "NoMissModeButton",
            "NO MISS",
            panel,
            new Vector2(0f, -200f),
            new Vector2(700f, 100f),
            Color.white,
            34f,
            () => SelectGameMode(difficultyManager.SelectNoMiss));

        CreateButton(
            "CloseGameModesButton",
            "BACK",
            panel,
            new Vector2(0f, -400f),
            new Vector2(500f, 100f),
            SettingsButtonColor,
            34f,
            CloseGameModes);

        gameModesOverlay.SetActive(false);
        UpdateGameModeButtons();
    }

    private Transform CreateOverlayPanel(
        string overlayName,
        string panelName,
        string title,
        Vector2 panelSize,
        float titleY,
        out GameObject overlay)
    {
        overlay = new GameObject(
            overlayName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        overlay.transform.SetParent(menuCanvas.transform, false);

        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImage = overlay.GetComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.75f);
        overlayImage.raycastTarget = true;

        GameObject panel = new GameObject(
            panelName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        panel.transform.SetParent(overlay.transform, false);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = panelSize;

        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0.1f, 0.14f, 0.22f, 1f);

        CreateText(
            panelName + "Title",
            title,
            panel.transform,
            new Vector2(0f, titleY),
            new Vector2(750f, 90f),
            56f,
            Color.white);

        return panel.transform;
    }

    private Button CreateButton(
        string objectName,
        string label,
        Transform parent,
        Vector2 position,
        Vector2 size,
        Color backgroundColor,
        float fontSize,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = position;
        buttonRect.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        image.color = backgroundColor;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        CreateText(
            objectName + "Label",
            label,
            buttonObject.transform,
            Vector2.zero,
            size,
            fontSize,
            Color.black);

        return button;
    }

    private TMP_Text CreateText(
        string objectName,
        string value,
        Transform parent,
        Vector2 position,
        Vector2 size,
        float fontSize,
        Color color)
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = position;
        textRect.sizeDelta = size;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = menuFont;
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }

    public void OpenSettings()
    {
        if (settingsOverlay != null)
            settingsOverlay.SetActive(true);
    }

    public void OpenGameModes()
    {
        if (gameModesOverlay != null)
            gameModesOverlay.SetActive(true);
    }

    private void CloseSettings()
    {
        if (settingsOverlay != null)
            settingsOverlay.SetActive(false);
    }

    private void OpenStats()
    {
        UpdateStatsDisplay();
        if (settingsOverlay != null)
            settingsOverlay.SetActive(false);
        if (statsOverlay != null)
            statsOverlay.SetActive(true);
    }

    private void CloseStats()
    {
        if (statsOverlay != null)
            statsOverlay.SetActive(false);
        if (settingsOverlay != null)
            settingsOverlay.SetActive(true);
    }

    private void ResetStats()
    {
        GameManager.ResetSavedStatistics();
        UpdateStatsDisplay();
    }

    private void ToggleAccuracyTracker()
    {
        GameManager.SetAccuracyTrackerEnabled(
            !GameManager.AccuracyTrackerEnabled);
        UpdateAccuracyTrackerButton();
    }

    private void UpdateAccuracyTrackerButton()
    {
        if (accuracyTrackerButton == null || accuracyTrackerLabel == null)
            return;

        bool enabled = GameManager.AccuracyTrackerEnabled;
        accuracyTrackerLabel.text = enabled
            ? "ACCURACY TRACKER: ON"
            : "ACCURACY TRACKER: OFF";
        accuracyTrackerButton.GetComponent<Image>().color =
            enabled ? SelectedModeColor : Color.white;
    }

    private void UpdateStatsDisplay()
    {
        if (statsText == null)
            return;

        int tapShots = GameManager.GetRecordedShots(
            GunShoot.FireMode.TapToShoot);
        int holdShots = GameManager.GetRecordedShots(
            GunShoot.FireMode.Automatic);
        string tapAccuracy = tapShots == 0
            ? "N/A"
            : GameManager.GetAverageAccuracy(
                GunShoot.FireMode.TapToShoot).ToString("F1") + "%";
        string holdAccuracy = holdShots == 0
            ? "N/A"
            : GameManager.GetAverageAccuracy(
                GunShoot.FireMode.Automatic).ToString("F1") + "%";

        statsText.text = string.Format(
            "PLAY TIME: {0}\n\nTAP ACCURACY: {1}\n\nHOLD ACCURACY: {2}",
            FormatPlayTime(GameManager.TotalPlayTimeSeconds),
            tapAccuracy,
            holdAccuracy);
    }

    private string FormatPlayTime(float seconds)
    {
        int totalSeconds = Mathf.FloorToInt(Mathf.Max(0f, seconds));
        int hours = totalSeconds / 3600;
        int minutes = totalSeconds % 3600 / 60;
        int remainingSeconds = totalSeconds % 60;
        return string.Format(
            "{0:00}:{1:00}:{2:00}",
            hours,
            minutes,
            remainingSeconds);
    }

    private void CloseGameModes()
    {
        if (gameModesOverlay != null)
            gameModesOverlay.SetActive(false);
    }

    private void SelectGameMode(UnityEngine.Events.UnityAction selectMode)
    {
        selectMode();
        UpdateGameModeButtons();
    }

    private void UpdateGameModeButtons()
    {
        DifficultyManager.GameMode selectedMode =
            DifficultyManager.SelectedGameMode;
        DifficultyManager.Difficulty selectedDifficulty =
            DifficultyManager.SelectedDifficulty;

        SetModeButtonColor(
            easyModeButton,
            selectedMode == DifficultyManager.GameMode.Timed &&
            selectedDifficulty == DifficultyManager.Difficulty.Easy);
        SetModeButtonColor(
            mediumModeButton,
            selectedMode == DifficultyManager.GameMode.Timed &&
            selectedDifficulty == DifficultyManager.Difficulty.Medium);
        SetModeButtonColor(
            hardModeButton,
            selectedMode == DifficultyManager.GameMode.Timed &&
            selectedDifficulty == DifficultyManager.Difficulty.Hard);
        SetModeButtonColor(
            endlessModeButton,
            selectedMode == DifficultyManager.GameMode.Endless);
        SetModeButtonColor(
            noMissModeButton,
            selectedMode == DifficultyManager.GameMode.NoMiss);
    }

    private void SetModeButtonColor(Button button, bool selected)
    {
        if (button != null)
        {
            button.GetComponent<Image>().color =
                selected ? SelectedModeColor : Color.white;
        }
    }

    private void SetFireMode(GunShoot.FireMode fireMode)
    {
        PlayerPrefs.SetInt(GunShoot.FireModePreferenceKey, (int)fireMode);
        PlayerPrefs.Save();
        UpdateFireModeButtons();
    }

    private void UpdateFireModeButtons()
    {
        if (tapFireButton == null || holdFireButton == null)
            return;

        GunShoot.FireMode selectedMode = GunShoot.SelectedFireMode;

        tapFireButton.GetComponent<Image>().color =
            selectedMode == GunShoot.FireMode.TapToShoot
                ? SelectedModeColor
                : Color.white;
        holdFireButton.GetComponent<Image>().color =
            selectedMode == GunShoot.FireMode.Automatic
                ? SelectedModeColor
                : Color.white;
    }
}
