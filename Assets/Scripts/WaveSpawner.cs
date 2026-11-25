using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string waveName = "Horda 1";
        public GameObject[] enemyPrefabs;
        public int enemyCount = 5;
        public float spawnInterval = 1.5f;
    }

    [Header("Configuração das Hordas")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float timeBetweenWaves = 4f;
    [SerializeField] private bool startOnPlay = true;
    [SerializeField] private Transform enemiesParent;

    [Header("Eventos")]
    public UnityEvent<string> onWaveStarted;
    public UnityEvent<string> onWaveCleared;
    public UnityEvent onAllWavesCleared;

    private int currentWaveIndex;
    private readonly List<GameObject> activeEnemies = new List<GameObject>();
    private bool isSpawning;
    private bool allWavesCleared;
    private bool waitingForWaveClear;
    private Coroutine spawnRoutine;
    private int lastSpawnPointIndex = -1;

    public int CurrentWaveNumber => Mathf.Clamp(currentWaveIndex + 1, 1, Mathf.Max(1, waves.Length));
    public int ActiveEnemyCount => activeEnemies.Count;
    public bool IsSpawning => isSpawning;
    public bool AllWavesCleared => allWavesCleared;

    private void Start()
    {
        if (!HasValidSetup())
        {
            Debug.LogWarning($"{name}: WaveSpawner sem waves ou spawn points válidos.");
            return;
        }

        if (startOnPlay)
            StartWaves();
    }

    private void Update()
    {
        CleanupDestroyedEnemies();

        if (allWavesCleared || isSpawning || spawnRoutine != null)
            return;

        if (activeEnemies.Count == 0 && currentWaveIndex < waves.Length)
            spawnRoutine = StartCoroutine(SpawnNextWave());
    }

    public void StartWaves()
    {
        if (spawnRoutine != null || allWavesCleared)
            return;

        currentWaveIndex = 0;
        spawnRoutine = StartCoroutine(SpawnNextWave());
    }

    private IEnumerator SpawnNextWave()
    {
        isSpawning = true;

        yield return new WaitForSeconds(timeBetweenWaves);

        if (currentWaveIndex >= waves.Length)
        {
            FinishAllWaves();
            yield break;
        }

        Wave currentWave = waves[currentWaveIndex];
        Debug.Log($"Iniciando: {currentWave.waveName}");
        onWaveStarted?.Invoke(currentWave.waveName);

        for (int i = 0; i < currentWave.enemyCount; i++)
        {
            SpawnRandomEnemy(currentWave);
            yield return new WaitForSeconds(currentWave.spawnInterval);
        }

        currentWaveIndex++;
        isSpawning = false;
        spawnRoutine = null;
        waitingForWaveClear = true;

        if (activeEnemies.Count == 0)
            NotifyWaveCleared();
    }

    private void SpawnRandomEnemy(Wave wave)
    {
        GameObject enemyPrefab = GetRandomValidPrefab(wave.enemyPrefabs);
        Transform spawnPoint = GetRandomSpawnPoint();

        if (enemyPrefab == null || spawnPoint == null)
        {
            Debug.LogWarning($"{name}: não foi possível spawnar inimigo (prefab ou spawn point inválido).");
            return;
        }

        GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity, enemiesParent);
        activeEnemies.Add(spawnedEnemy);
    }

    private GameObject GetRandomValidPrefab(GameObject[] prefabs)
    {
        if (prefabs == null || prefabs.Length == 0)
            return null;

        List<GameObject> validPrefabs = new List<GameObject>();
        for (int i = 0; i < prefabs.Length; i++)
        {
            if (prefabs[i] != null)
                validPrefabs.Add(prefabs[i]);
        }

        if (validPrefabs.Count == 0)
            return null;

        return validPrefabs[Random.Range(0, validPrefabs.Count)];
    }

    private Transform GetRandomSpawnPoint()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
            return null;

        List<int> validIndexes = new List<int>();
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] != null)
                validIndexes.Add(i);
        }

        if (validIndexes.Count == 0)
            return null;

        // Evita repetir o mesmo ponto quando há mais de um disponível
        if (validIndexes.Count > 1 && lastSpawnPointIndex >= 0)
            validIndexes.Remove(lastSpawnPointIndex);

        int chosenIndex = validIndexes[Random.Range(0, validIndexes.Count)];
        lastSpawnPointIndex = chosenIndex;
        return spawnPoints[chosenIndex];
    }

    private void CleanupDestroyedEnemies()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);

        if (waitingForWaveClear && !isSpawning && activeEnemies.Count == 0)
            NotifyWaveCleared();
    }

    private void NotifyWaveCleared()
    {
        if (!waitingForWaveClear)
            return;

        waitingForWaveClear = false;

        int clearedIndex = currentWaveIndex - 1;
        if (clearedIndex >= 0 && clearedIndex < waves.Length)
            onWaveCleared?.Invoke(waves[clearedIndex].waveName);

        if (currentWaveIndex >= waves.Length)
            FinishAllWaves();
    }

    private void FinishAllWaves()
    {
        if (allWavesCleared)
            return;

        allWavesCleared = true;
        isSpawning = false;
        spawnRoutine = null;
        waitingForWaveClear = false;
        Debug.Log("Todas as hordas desta área foram derrotadas!");
        onAllWavesCleared?.Invoke();
    }

    private bool HasValidSetup()
    {
        if (waves == null || waves.Length == 0)
            return false;

        if (spawnPoints == null || spawnPoints.Length == 0)
            return false;

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] != null)
                return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (spawnPoints == null)
            return;

        Gizmos.color = Color.magenta;
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null)
                continue;

            Gizmos.DrawWireSphere(spawnPoints[i].position, 0.35f);
        }
    }
}
