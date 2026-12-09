
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private const string AccuracyTrackerKey = "AccuracyTrackerEnabled";
    private const string TotalPlayTimeKey = "AlienGameTotalPlayTime";
    private const string TapShotsKey = "AlienGameTapShots";
    private const string TapHitsKey = "AlienGameTapHits";
    private const string HoldShotsKey = "AlienGameHoldShots";
    private const string HoldHitsKey = "AlienGameHoldHits";

    public static bool AccuracyTrackerEnabled =>
        PlayerPrefs.GetInt(AccuracyTrackerKey, 1) == 1;
    public static float TotalPlayTimeSeconds =>
        PlayerPrefs.GetFloat(TotalPlayTimeKey, 0f);

    public static int GetRecordedShots(GunShoot.FireMode mode)
    {
        return PlayerPrefs.GetInt(
            mode == GunShoot.FireMode.Automatic ? HoldShotsKey : TapShotsKey,
            0);
    }

    public static float GetAverageAccuracy(GunShoot.FireMode mode)
    {
        int shots = GetRecordedShots(mode);
        if (shots == 0)
            return 0f;

        string hitsKey =
            mode == GunShoot.FireMode.Automatic ? HoldHitsKey : TapHitsKey;
        int hits = PlayerPrefs.GetInt(hitsKey, 0);
        return hits * 100f / shots;
    }

    public static void SetAccuracyTrackerEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(AccuracyTrackerKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void ResetSavedStatistics()
    {
        PlayerPrefs.SetFloat(TotalPlayTimeKey, 0f);
        PlayerPrefs.SetInt(TapShotsKey, 0);
        PlayerPrefs.SetInt(TapHitsKey, 0);
        PlayerPrefs.SetInt(HoldShotsKey, 0);
        PlayerPrefs.SetInt(HoldHitsKey, 0);
        PlayerPrefs.Save();
    }

    [SerializeField, Min(1f)]
    private float gameLengthSeconds = 20f;

    public float TimeRemaining { get; private set; }
    public int Score { get; private set; }
    public int HighScore { get; private set; }

    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsWon { get; private set; }
    public bool IsEndless =>
        DifficultyManager.SelectedGameMode == DifficultyManager.GameMode.Endless;
    public bool IsNoMiss =>
        DifficultyManager.SelectedGameMode == DifficultyManager.GameMode.NoMiss;
    public int ShotsFiredThisGame =>
        tapShotsThisGame + holdShotsThisGame;
    public float AccuracyThisGame =>
        ShotsFiredThisGame == 0
            ? 0f
            : (tapHitsThisGame + holdHitsThisGame) * 100f /
              ShotsFiredThisGame;

    public int TargetScore => DifficultyManager.TargetScore;

    private const string HighScoreKey = "AlienGameHighScore";
    private const int PointsPerKill = 100;
    private const float NoMissStartingTime = 20f;

    private EnemySpawner enemySpawner;
    private GunShoot gunShoot;
    private int tapShotsThisGame;
    private int tapHitsThisGame;
    private int holdShotsThisGame;
    private int holdHitsThisGame;
    private float playTimeThisGame;
    private float playTimeSaved;
    private bool statisticsCommitted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;
        TimeRemaining = GetStartingTime();
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        enemySpawner = FindAnyObjectByType<EnemySpawner>();
        gunShoot = FindAnyObjectByType<GunShoot>();
    }

    private void Update()
    {
        if (IsGameOver || IsPaused)
            return;

        playTimeThisGame += Time.deltaTime;
        if (playTimeThisGame - playTimeSaved >= 1f)
            SavePlayTime();

        if (IsEndless)
            return;

        TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);

        if (TimeRemaining <= 0f)
            EndGame(Score >= TargetScore);
    }

    public void AddKill()
    {
        if (IsGameOver)
            return;

        Score += PointsPerKill;

        if (IsNoMiss)
            TimeRemaining += 2f;

        if (!IsEndless && Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }

        Debug.Log("Score: " + Score + " / " + TargetScore);
    }

    public void RecordShot(GunShoot.FireMode fireMode, bool hitAlien)
    {
        if (IsGameOver)
            return;

        if (fireMode == GunShoot.FireMode.Automatic)
        {
            holdShotsThisGame++;
            if (hitAlien)
                holdHitsThisGame++;
        }
        else
        {
            tapShotsThisGame++;
            if (hitAlien)
                tapHitsThisGame++;
        }
    }

    public void RecordMiss()
    {
        if (IsGameOver || !IsNoMiss)
            return;

        TimeRemaining = Mathf.Max(0f, TimeRemaining - 5f);
        if (TimeRemaining <= 0f)
            EndGame(Score >= TargetScore);
    }

    public void PauseGame()
    {
        if (IsGameOver || IsPaused)
            return;

        IsPaused = true;
        Time.timeScale = 0f;

        if (enemySpawner != null)
            enemySpawner.SetSpawningEnabled(false);
    }

    public void ResumeGame()
    {
        if (IsGameOver || !IsPaused)
            return;

        IsPaused = false;
        Time.timeScale = 1f;

        if (enemySpawner != null)
            enemySpawner.SetSpawningEnabled(true);
    }

    public void RestartGame()
    {
        CommitStatistics();

        Time.timeScale = 1f;

        IsPaused = false;
        IsGameOver = false;
        IsWon = false;

        Score = 0;
        TimeRemaining = GetStartingTime();
        ResetGameStatistics();

        if (enemySpawner != null)
            enemySpawner.ResetForNewGame();

        if (gunShoot != null)
            gunShoot.SetShootingMode(true);
    }

    public void ReturnToMainMenu()
    {
        CommitStatistics();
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

        CommitStatistics();

        if (won)
            Debug.Log("YOU WIN!");
        else
            Debug.Log("TIME'S UP! YOU LOSE!");

    }

    private float GetStartingTime()
    {
        if (IsEndless)
            return 0f;
        return IsNoMiss ? NoMissStartingTime : gameLengthSeconds;
    }

    private void SavePlayTime()
    {
        float unsavedTime = playTimeThisGame - playTimeSaved;
        if (unsavedTime <= 0f)
            return;

        PlayerPrefs.SetFloat(
            TotalPlayTimeKey,
            PlayerPrefs.GetFloat(TotalPlayTimeKey, 0f) + unsavedTime);
        PlayerPrefs.Save();
        playTimeSaved = playTimeThisGame;
    }

    private void CommitStatistics()
    {
        if (statisticsCommitted)
            return;

        statisticsCommitted = true;
        SavePlayTime();

        PlayerPrefs.SetInt(
            TapShotsKey,
            PlayerPrefs.GetInt(TapShotsKey, 0) + tapShotsThisGame);
        PlayerPrefs.SetInt(
            TapHitsKey,
            PlayerPrefs.GetInt(TapHitsKey, 0) + tapHitsThisGame);
        PlayerPrefs.SetInt(
            HoldShotsKey,
            PlayerPrefs.GetInt(HoldShotsKey, 0) + holdShotsThisGame);
        PlayerPrefs.SetInt(
            HoldHitsKey,
            PlayerPrefs.GetInt(HoldHitsKey, 0) + holdHitsThisGame);
        PlayerPrefs.Save();
    }

    private void ResetGameStatistics()
    {
        tapShotsThisGame = 0;
        tapHitsThisGame = 0;
        holdShotsThisGame = 0;
        holdHitsThisGame = 0;
        playTimeThisGame = 0f;
        playTimeSaved = 0f;
        statisticsCommitted = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            CommitStatistics();
            Instance = null;
            Time.timeScale = 1f;
        }
    }
}
