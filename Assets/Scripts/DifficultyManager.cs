using UnityEngine;
using UnityEngine.UI;

public class DifficultyManager : MonoBehaviour
{
    public enum Difficulty { Easy, Medium, Hard }
    public enum GameMode { Timed, Endless, NoMiss }

    [Header("Difficulty Buttons")]
    [SerializeField] private Button easyButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button hardButton;
    [SerializeField] private Button endlessButton;

    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.green;

    public static Difficulty SelectedDifficulty
    {
        get
        {
            return (Difficulty)PlayerPrefs.GetInt(
                "Difficulty", (int)Difficulty.Medium);
        }
    }

    public static GameMode SelectedGameMode =>
        (GameMode)PlayerPrefs.GetInt("GameMode", (int)GameMode.Timed);

    public static int TargetScore
    {
    get
    {
        switch (SelectedDifficulty)
        {
            case Difficulty.Easy:
                return 500;

            case Difficulty.Medium:
                return 1000;

            case Difficulty.Hard:
                return 2000;

            default:
                return 1000;
        }
    }
    }
    private void Start()
    {
        UpdateButtonVisuals();
    }

    public void SelectEasy() => SetDifficulty(Difficulty.Easy);
    public void SelectMedium() => SetDifficulty(Difficulty.Medium);
    public void SelectHard() => SetDifficulty(Difficulty.Hard);
    public void SelectEndless()
    {
        PlayerPrefs.SetInt("GameMode", (int)GameMode.Endless);
        PlayerPrefs.Save();
        UpdateButtonVisuals();
    }
    public void SelectNoMiss()
    {
        PlayerPrefs.SetInt("GameMode", (int)GameMode.NoMiss);
        PlayerPrefs.Save();
        UpdateButtonVisuals();
    }

    private void SetDifficulty(Difficulty difficulty)
    {
        PlayerPrefs.SetInt("Difficulty", (int)difficulty);
        PlayerPrefs.SetInt("GameMode", (int)GameMode.Timed);
        PlayerPrefs.Save();
        UpdateButtonVisuals();
    }

    private void UpdateButtonVisuals()
    {
        bool isTimedMode = SelectedGameMode == GameMode.Timed;
        SetButtonColor(easyButton, isTimedMode && SelectedDifficulty == Difficulty.Easy);
        SetButtonColor(mediumButton, isTimedMode && SelectedDifficulty == Difficulty.Medium);
        SetButtonColor(hardButton, isTimedMode && SelectedDifficulty == Difficulty.Hard);
        SetButtonColor(endlessButton, SelectedGameMode == GameMode.Endless);
    }

    private void SetButtonColor(Button button, bool selected)
    {
        if (button != null)
            button.GetComponent<Image>().color =
                selected ? selectedColor : normalColor;
    }
}