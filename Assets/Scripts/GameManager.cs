
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField, Min(1f)]
    private float gameLengthSeconds = 20f;

    [SerializeField] private AudioSource backgroundMusic;
    public float TimeRemaining { get; private set; }
    public int Score { get; private set; }
    public int HighScore { get; private set; }

    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsWon { get; private set; }

    public int TargetScore => DifficultyManager.TargetScore;

    private const string HighScoreKey = "AlienGameHighScore";
    private const int PointsPerKill = 100;

    private EnemySpawner enemySpawner;
    private GunShoot gunShoot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;
        TimeRemaining = gameLengthSeconds;
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        enemySpawner = FindAnyObjectByType<EnemySpawner>();
        gunShoot = FindAnyObjectByType<GunShoot>();
    }

    private void Update()
    {
        if (IsGameOver || IsPaused)
            return;

        TimeRemaining = Mathf.Max(
            0f,
            TimeRemaining - Time.deltaTime
        );

        if (TimeRemaining <= 0f)
            EndGame(Score >= TargetScore);
    }

    public void AddKill()
    {
        if (IsGameOver)
            return;

        Score += PointsPerKill;

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }

        Debug.Log("Score: " + Score + " / " + TargetScore);
    }

    public void PauseGame()
    {
    if (IsGameOver || IsPaused)
        return;

    IsPaused = true;
    Time.timeScale = 0f;

    if (enemySpawner != null)
        enemySpawner.SetSpawningEnabled(false);

    if (backgroundMusic != null)
        backgroundMusic.Pause();
    }

    public void ResumeGame()
    {
    if (IsGameOver || !IsPaused)
        return;

    IsPaused = false;
    Time.timeScale = 1f;

    if (enemySpawner != null)
        enemySpawner.SetSpawningEnabled(true);

    if (backgroundMusic != null)
        backgroundMusic.UnPause();
    }

    
    public void RestartGame()
    {
        Time.timeScale = 1f;

        IsPaused = false;
        IsGameOver = false;
        IsWon = false;

        Score = 0;
        TimeRemaining = gameLengthSeconds;

        if (enemySpawner != null)
            enemySpawner.ResetForNewGame();

        if (gunShoot != null)
            gunShoot.SetShootingMode(true);

        // Resume background music
        if (backgroundMusic != null)
        {
            backgroundMusic.UnPause();

            if (!backgroundMusic.isPlaying)
                backgroundMusic.Play();
        }
    }


    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        IsPaused = false;

        SceneManager.LoadScene("MainMenu");
    }

    private void EndGame(bool won)
    {
        if (IsGameOver)
            return;

        IsGameOver = true;
        IsWon = won;
        IsPaused = false;

        Time.timeScale = 1f;

        if (enemySpawner != null)
            enemySpawner.SetSpawningEnabled(false);

        if (gunShoot != null)
            gunShoot.SetShootingMode(false);

        if (won)
            Debug.Log("YOU WIN!");
        else
            Debug.Log("TIME'S UP! YOU LOSE!");

    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }
}
