using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Camera arCamera;
    [SerializeField] private ARAnchorManager anchorManager;

    [Header("Spawn Settings")]
    [SerializeField] private float minDistance = 3f;
    [SerializeField] private float maxDistance = 6f;
    [SerializeField] private float spawnRadius = 3f;

    [Header("Spawn Timing")]
    [SerializeField] private float initialDelay = 3f;
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxEnemies = 5;

    private int currentEnemies = 0;
    private bool isSpawning = false;
    private bool spawningEnabled = true;
    private int spawnGeneration;
    private Coroutine spawnRoutine;
    private readonly List<ARAnchor> spawnedAnchors = new List<ARAnchor>();

    private void OnEnable()
    {
        EnsureSpawnRoutine();
    }

    private void OnDisable()
    {
        spawnGeneration++;
        isSpawning = false;
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private void OnDestroy()
    {
        DestroySpawnedAnchors();
    }

    private void EnsureSpawnRoutine()
    {
        if (spawnRoutine == null && isActiveAndEnabled)
            spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            GameManager manager = GameManager.Instance;
            bool gameAllowsSpawning = manager == null || (!manager.IsPaused && !manager.IsGameOver);

            if (spawningEnabled && gameAllowsSpawning &&
                currentEnemies < maxEnemies && !isSpawning)
            {
                SpawnEnemy();
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private async void SpawnEnemy()
    {
        if (arCamera == null || anchorManager == null ||
            enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("Missing camera, anchor manager or prefabs!");
            return;
        }

        isSpawning = true;
        int requestGeneration = spawnGeneration;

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

            Pose spawnPose = new Pose(
                spawnPosition,
                Quaternion.identity
            );

            var result = await anchorManager.TryAddAnchorAsync(spawnPose);

            if (this == null)
            {
                if (result.value != null)
                    Destroy(result.value.gameObject);
                return;
            }

            if (requestGeneration != spawnGeneration || !isActiveAndEnabled ||
                !spawningEnabled || !result.status.IsSuccess() || result.value == null)
            {
                if (result.value != null)
                    Destroy(result.value.gameObject);

                if (!result.status.IsSuccess())
                    Debug.LogWarning("Failed to create AR Anchor: " + result.status);
                return;
            }

            ARAnchor anchor = result.value;

            GameObject enemy = Instantiate(prefab, anchor.transform);

            enemy.transform.localPosition = Vector3.zero;
            enemy.transform.localRotation = Quaternion.identity;

            spawnedAnchors.Add(anchor);
            currentEnemies++;

            Debug.Log("Enemy spawned at " + enemy.transform.position);
            StartCoroutine(LogEnemyPositionLater(enemy, 5f));
        }
        catch (System.Exception e)
        {
            Debug.LogError("Enemy spawning error: " + e.Message);
        }
        finally
        {
            if (this != null && requestGeneration == spawnGeneration)
                isSpawning = false;
        }
    }

    IEnumerator LogEnemyPositionLater(GameObject enemy, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (enemy != null)
            Debug.Log("Enemy position after " + delay + "s: " + enemy.transform.position);
    }

    public void EnemyDestroyed()
    {
        currentEnemies = Mathf.Max(0, currentEnemies - 1);
    }

    public void SetSpawningEnabled(bool enabled)
    {
        spawningEnabled = enabled;
        if (enabled)
            EnsureSpawnRoutine();
    }

    public void ResetForNewGame()
    {
        spawnGeneration++;
        isSpawning = false;
        currentEnemies = 0;
        spawningEnabled = true;
        DestroySpawnedAnchors();
        EnsureSpawnRoutine();
    }

    private void DestroySpawnedAnchors()
    {
        for (int i = spawnedAnchors.Count - 1; i >= 0; i--)
        {
            if (spawnedAnchors[i] != null)
                Destroy(spawnedAnchors[i].gameObject);
        }

        spawnedAnchors.Clear();
    }
}
