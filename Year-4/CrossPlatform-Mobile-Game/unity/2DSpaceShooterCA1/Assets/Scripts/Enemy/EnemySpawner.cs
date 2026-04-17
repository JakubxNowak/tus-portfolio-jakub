using UnityEngine;

// This script handles spawning enemies based on the current wave
// Each wave can have different enemy types and spawn rates
public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnWave
    {
        public float spawnRate = 1.5f; // Spawn rate for this wave
        public GameObject[] enemyPrefabs; // Enemy prefabs allowed in this wave
    }

    [Header("Wave Spawn Setup")]
    public SpawnWave[] spawnWaves; // Wave 1, Wave 2, Wave 3 setup here

    [Header("Spawn Area")]
    public float spawnY = 4.5f;
    public float spawnX = 10f;

    // Flag to stop/start spawning
    private bool spawning;

    // Current wave index used for choosing which enemies can spawn
    private int currentWaveIndex = 0;

    private void Start()
    {
        // GameManager controls starting/stopping spawning
        // Leaving this empty prevents double spawning
    }

    public void SetWave(int waveIndex)
    {
        // Update current wave
        currentWaveIndex = waveIndex;

        // If the wave changes while spawning, restart spawning with new rate
        if (spawning)
        {
            CancelInvoke(nameof(SpawnEnemy));
            InvokeRepeating(nameof(SpawnEnemy), 1f, GetSpawnRate());
        }
    }

    public void StartSpawning()
    {
        // Dont start twice
        if (spawning) return;

        spawning = true;

        // Spawn based on current wave spawn rate
        InvokeRepeating(nameof(SpawnEnemy), 1f, GetSpawnRate());
    }

    public void StopSpawning()
    {
        // Stop spawning enemies
        spawning = false;
        CancelInvoke(nameof(SpawnEnemy));
    }

    void SpawnEnemy()
    {
        if (!spawning) return;

        GameObject prefab = GetEnemyPrefab();
        if (prefab == null) return; // prevents Instantiate(null)

        // Pick a random Y position and spawn on right side
        float randomY = Random.Range(-spawnY, spawnY);
        Vector3 spawnPos = new Vector3(spawnX, randomY, 0f);

        Instantiate(prefab, spawnPos, Quaternion.identity);
    }

    private float GetSpawnRate()
    {
        if (spawnWaves == null || spawnWaves.Length == 0)
            return 1.5f;

        int idx = Mathf.Clamp(currentWaveIndex, 0, spawnWaves.Length - 1);
        float rate = Mathf.Max(0.01f, spawnWaves[idx].spawnRate);

        // Convert "enemies per second" into time interval for easier usability
        return 1f / rate;
    }

    private GameObject GetEnemyPrefab()
    {
        // Make sure wave index stays within valid range
        int idx = Mathf.Clamp(currentWaveIndex, 0, spawnWaves.Length - 1);

        // Pick random enemy from current wave
        return spawnWaves[idx].enemyPrefabs[
            Random.Range(0, spawnWaves[idx].enemyPrefabs.Length)
        ];
    }
}
