
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Camera arCamera;

    [Header("Spawn Settings")]
    [SerializeField] private float minDistance = 12f;
    [SerializeField] private float maxDistance = 15f;
    [SerializeField] private float spawnRadius = 5f;
    [SerializeField] private float initialDelay = 2f;
    private float spawnInterval;
    private int maxEnemies;

    private int currentEnemies = 0;
    private bool isSpawning = false;
    private bool spawningEnabled = true;

    private Coroutine spawnRoutine;

    private readonly List<GameObject> spawnedEnemies =
        new List<GameObject>();

    // Apply difficulty selected in Main Menu
    private void ApplySelectedDifficulty()
    {
        if (DifficultyManager.SelectedGameMode == DifficultyManager.GameMode.Endless)
        {
            spawnInterval = 0.5f;
            maxEnemies = 1;
            return;
        }

        switch (DifficultyManager.SelectedDifficulty)
        {
            case DifficultyManager.Difficulty.Easy:
                spawnInterval = 4f;
                maxEnemies = 5;
                break;

            case DifficultyManager.Difficulty.Medium:
                spawnInterval = 2.5f;
                maxEnemies = 6;
                break;

            case DifficultyManager.Difficulty.Hard:
                spawnInterval = 1.5f;
                maxEnemies = 8;
                break;
        }

        Debug.Log("Difficulty applied: " +
                  DifficultyManager.SelectedDifficulty);
    }

    private void OnEnable()
    {
        ApplySelectedDifficulty();
        EnsureSpawnRoutine();
    }

    private void OnDisable()
    {
        isSpawning = false;

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private void EnsureSpawnRoutine()
    {
        if (spawnRoutine == null && isActiveAndEnabled)
        {
            spawnRoutine = StartCoroutine(SpawnRoutine());
        }
    }

    private IEnumerator SpawnRoutine()
    {
        float delay = DifficultyManager.SelectedGameMode == DifficultyManager.GameMode.Endless
            ? 0f
            : initialDelay;
        yield return new WaitForSeconds(delay);

        while (true)
        {
            GameManager manager = GameManager.Instance;

            bool gameAllowsSpawning =
                manager == null ||
                (!manager.IsPaused && !manager.IsGameOver);

            if (spawningEnabled &&
                gameAllowsSpawning &&
                currentEnemies < maxEnemies &&
                !isSpawning)
            {
                SpawnEnemy();
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnEnemy()
    {
        if (arCamera == null ||
            enemyPrefabs == null ||
            enemyPrefabs.Length == 0)
        {
            Debug.LogError("Missing camera or enemy prefabs!");
            return;
        }

        isSpawning = true;

        try
        {
            GameObject prefab =
                enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

            float distance = Random.Range(minDistance, maxDistance);
            float horizontal = Random.Range(-spawnRadius, spawnRadius);
            float vertical = Random.Range(-1f, 1f);

            Vector3 spawnPosition =
                arCamera.transform.position +
                arCamera.transform.forward * distance +
                arCamera.transform.right * horizontal +
                arCamera.transform.up * vertical;

            GameObject enemy = Instantiate(
                prefab,
                spawnPosition,
                Quaternion.identity
            );

            spawnedEnemies.Add(enemy);
            currentEnemies++;

            //Debug.Log("Enemy spawned at " + spawnPosition);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Enemy spawning error: " + e.Message);
        }
        finally
        {
            isSpawning = false;
        }
    }

    public void EnemyDestroyed()
    {
        currentEnemies = Mathf.Max(0, currentEnemies - 1);

        GameManager manager = GameManager.Instance;
        if (DifficultyManager.SelectedGameMode == DifficultyManager.GameMode.Endless &&
            spawningEnabled &&
            !isSpawning &&
            (manager == null || (!manager.IsPaused && !manager.IsGameOver)))
        {
            SpawnEnemy();
        }
    }

    public void SetSpawningEnabled(bool enabled)
    {
        spawningEnabled = enabled;

        if (enabled)
            EnsureSpawnRoutine();
    }

    public void ResetForNewGame()
    {
        // Remove all previously spawned enemies
        foreach (GameObject enemy in spawnedEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }

        spawnedEnemies.Clear();

        currentEnemies = 0;
        isSpawning = false;
        spawningEnabled = true;

        EnsureSpawnRoutine();
    }
}
