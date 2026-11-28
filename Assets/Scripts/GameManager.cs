using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private float gameLengthSeconds = 60f;

    public float TimeRemaining { get; private set; }
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public bool IsGameOver { get; private set; }

    private const string HighScoreKey = "AlienGameHighScore";
    private EnemySpawner enemySpawner;
    private GunShoot gunShoot;

    private void Awake()
    {
        Instance = this;
        TimeRemaining = gameLengthSeconds;
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        enemySpawner = FindAnyObjectByType<EnemySpawner>();
        gunShoot = FindAnyObjectByType<GunShoot>();
    }

    private void Update()
    {
        if (IsGameOver) return;

        TimeRemaining -= Time.deltaTime;

        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            EndGame();
        }
    }

    private void EndGame()
    {
        IsGameOver = true;

        if (enemySpawner != null)
            enemySpawner.gameObject.SetActive(false);

        if (gunShoot != null)
            gunShoot.enabled = false;
    }

    public void AddKill()
    {
        if (IsGameOver) return;

        Score++;

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }
    }
}