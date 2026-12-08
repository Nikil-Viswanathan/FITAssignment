using UnityEngine;
using UnityEngine.UI;

public class DifficultyManager : MonoBehaviour
{
    public enum Difficulty { Easy, Medium, Hard }

    [Header("Difficulty Buttons")]
    [SerializeField] private Button easyButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button hardButton;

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

    private void SetDifficulty(Difficulty difficulty)
    {
        PlayerPrefs.SetInt("Difficulty", (int)difficulty);
        PlayerPrefs.Save();
        UpdateButtonVisuals();
    }

    private void UpdateButtonVisuals()
    {
        SetButtonColor(easyButton, SelectedDifficulty == Difficulty.Easy);
        SetButtonColor(mediumButton, SelectedDifficulty == Difficulty.Medium);
        SetButtonColor(hardButton, SelectedDifficulty == Difficulty.Hard);
    }

    private void SetButtonColor(Button button, bool selected)
    {
        if (button != null)
            button.GetComponent<Image>().color =
                selected ? selectedColor : normalColor;
    }
}