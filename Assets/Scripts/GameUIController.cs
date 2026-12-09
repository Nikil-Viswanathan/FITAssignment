using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text accuracyText;
    [SerializeField] private Button shootButton;
    [SerializeField] private Button pauseButton;

    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseRestartButton;
    [SerializeField] private Button pauseMainMenuButton;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverTitleText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text gameOverHighScoreText;
    [SerializeField] private Button gameOverRestartButton;
    [SerializeField] private Button gameOverMainMenuButton;

    private GameManager gameManager;
    private GunShoot gunShoot;

    private void Start()
    {
        gameManager = GameManager.Instance;
        gunShoot = FindAnyObjectByType<GunShoot>();
        if (gameManager == null)
            Debug.LogError("GameUIController requires a GameManager in the gameplay scene.", this);

        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (gunShoot != null)
            gunShoot.SetShootingMode(true);

        UpdateDisplay();
    }

    private void Update()
    {
        UpdateDisplay();

        if (gameManager == null)
            return;

        if (gameManager.IsGameOver)
        {
            if (pausePanel != null && pausePanel.activeSelf)
                pausePanel.SetActive(false);
            if (gameOverPanel != null && !gameOverPanel.activeSelf)
                gameOverPanel.SetActive(true);
        }
    }

    public void Pause()
    {
        if (gameManager == null)
            return;

        gameManager.PauseGame();
        if (pausePanel != null && gameManager.IsPaused)
            pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (gameManager == null)
            return;

        gameManager.ResumeGame();
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void Restart()
    {
        if (gameManager == null)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        gameManager.RestartGame();
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        UpdateDisplay();
    }

    public void ReturnToMainMenu()
    {
        if (gameManager != null)
            gameManager.ReturnToMainMenu();
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }


    private void UpdateDisplay()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance;
        if (gameManager == null)
            return;

        if (scoreText != null)
            scoreText.text = "SCORE\n" + gameManager.Score.ToString("000000");
        if (timerText != null)
        {
            if (gameManager.IsEndless)
            {
                timerText.text = "ENDLESS";
            }
            else
            {
                int seconds = Mathf.CeilToInt(gameManager.TimeRemaining);
                timerText.text = string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
            }
        }
        if (highScoreText != null)
            highScoreText.text = "BEST\n" + gameManager.HighScore.ToString("000000");
        if (accuracyText != null)
        {
            bool showAccuracy = GameManager.AccuracyTrackerEnabled;
            if (accuracyText.gameObject.activeSelf != showAccuracy)
                accuracyText.gameObject.SetActive(showAccuracy);

            if (showAccuracy)
            {
                string accuracy = gameManager.ShotsFiredThisGame == 0
                    ? "--%"
                    : gameManager.AccuracyThisGame.ToString("F1") + "%";
                accuracyText.text = "ACCURACY\n" + accuracy;
            }
        }
        if (gameOverTitleText != null)
            gameOverTitleText.text = gameManager.IsWon ? "YOU WON" : "YOU LOST";
        if (finalScoreText != null)
            finalScoreText.text = "FINAL SCORE\n" + gameManager.Score.ToString("000000");
        if (gameOverHighScoreText != null)
            gameOverHighScoreText.text = "HIGH SCORE\n" + gameManager.HighScore.ToString("000000");
    }
}