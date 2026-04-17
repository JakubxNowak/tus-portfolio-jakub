using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using GameAnalyticsSDK;

// This script manages waves, bosses, and score
// Waves are timed: after 60 seconds a boss spawns, then next wave starts after boss dies
public class GameManager : MonoBehaviour
{
    // Singleton so other scripts can call GameManager.Instance
    public static GameManager Instance { get; private set; }

    [System.Serializable] // Allows Wave to show in Inspector
    public class Wave
    {
        public GameObject bossPrefab;       // Boss prefab for this wave
        public Transform bossSpawnPoint;    // Where the boss spawns 
    }

    // Waves setup in Inspector
    public Wave[] waves;

    // Wave number shown on UI 
    public int CurrentWave { get; private set; } = 1;

    // Score
    public int Score { get; private set; } = 0;
    public event Action<int> ScoreChanged; // UI can subscribe to update score text
    public int FinalScore { get; private set; } // Used for GameOver screen

    // Spawner 
    // Allows stopping normal enemies from spawning during boss fight
    public EnemySpawner enemySpawner;
    public bool stopSpawningDuringBoss = true;

    [Header("Wave Timing")]
    public float waveDuration = 60f; // Seconds per wave before boss spawns

    private int waveIndex = 0;   // Current wave array index (0 = Wave1)
    private int killCount = 0;   // Tracks kills during wave 
    private bool bossAlive = false;

    private float waveTimer = 0f;

    // Used for tracking unlock state 
    public bool TripleShotUnlocked { get; private set; } = false;

    // Sends which boss index died 
    public event Action<int> BossDefeated;

    [Header("Scene Names")]
    public string gameSceneName = "Game";

    private void Awake()
    {
        // Singleton setup 
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep GameManager between scenes 
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        // Rebind scene references and restart the run
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Start new run when in game scene
        if (scene.name == gameSceneName)
            StartNewRun();
    }

    private void StartNewRun()
    {
        Time.timeScale = 1f;

        // Find EnemySpawner from the new Game scene
        enemySpawner = FindFirstObjectByType<EnemySpawner>();

        // Reset run 
        CurrentWave = 1;
        waveIndex = 0;
        killCount = 0;
        bossAlive = false;
        waveTimer = waveDuration;
        TripleShotUnlocked = false;

        ResetScore();

        // Count a new play session in the save file
        SaveSystem.Instance.AddSession();

        // Store the starting wave for this run
        SaveSystem.Instance.RegisterWave(CurrentWave);

        AnalyticsStats.RunStarted();

        // Start at wave index 0 (Wave 1)
        StartWave(0);
    }

    private void Update()
    {
        // While boss is alive, do not run wave timer
        if (bossAlive) return;

        // Countdown timer
        waveTimer -= Time.deltaTime;

        // Once timer hits 0, spawn boss
        if (waveTimer <= 0f)
            SpawnBoss();
    }

    private void StartWave(int index)
    {
        if (waves == null || waves.Length == 0) return;
        if (index < 0 || index >= waves.Length) return;

        // Reset wave state
        waveIndex = index;
        killCount = 0;
        bossAlive = false;

        // Reset timer for this wave
        waveTimer = waveDuration;

        // Update current displayed wave number
        CurrentWave = waveIndex + 1;

        // Save highest wave reached
        SaveSystem.Instance.RegisterWave(CurrentWave);

        AnalyticsStats.SetWaveReached(CurrentWave);

        #if UNITY_ANDROID
        // Unlock achievement when the player reaches wave 3
        if (CurrentWave >= 3)
            GooglePlayManager.Instance.UnlockAchievement(GPGSIds.achievement_reach_wave_3);
        #endif

        // Start spawning enemies for this wave
        if (enemySpawner != null)
        {
            // Tell spawner which wave rules to use
            enemySpawner.SetWave(waveIndex);

            // Begin enemy spawning loop
            enemySpawner.StartSpawning();
        }
    }

    public void RegisterEnemyKill()
    {
        // Do not count kills while boss is alive
        if (bossAlive) return;

        if (waves == null || waves.Length == 0) return;

        killCount++;
    }

    private void SpawnBoss()
    {
        // Prevent spawning boss twice
        if (bossAlive) return;

        if (waves == null || waves.Length == 0) return;
        if (waveIndex < 0 || waveIndex >= waves.Length) return;

        bossAlive = true;

        // Stop enemies spawning while the boss is alive
        if (stopSpawningDuringBoss && enemySpawner != null)
            enemySpawner.StopSpawning();

        // Get current wave data
        var wave = waves[waveIndex];

        if (wave.bossPrefab == null || wave.bossSpawnPoint == null) return;

        // Spawn boss at spawn point
        Instantiate(wave.bossPrefab, wave.bossSpawnPoint.position, Quaternion.identity);
    }

    public void RegisterBossKill()
    {
        // Only allow this if a boss is currently active
        if (!bossAlive) return;
        bossAlive = false;

        // Boss index is the same as wave index
        int defeatedBossIndex = waveIndex;

        // Unlock player triple shot 
        if (defeatedBossIndex == 0)
            TripleShotUnlocked = true;

#if UNITY_ANDROID
        // Unlock achievement for defeating the first boss
        if (defeatedBossIndex == 0)
            GooglePlayManager.Instance.UnlockAchievement(GPGSIds.achievement_first_boss);
#endif

        // Notify anything listening 
        BossDefeated?.Invoke(defeatedBossIndex);

        // If there are no more waves stop spawning 
        int next = waveIndex + 1;

        if (next >= waves.Length)
        {
            if (enemySpawner != null)
                enemySpawner.StopSpawning();

            return;
        }

        // Start next wave
        StartWave(next);
    }

    public void AddScore(int amount)
    {
        Score += amount;

#if UNITY_ANDROID
        // Unlock achievement when the player reaches 5000 points
        if (Score >= 5000)
            GooglePlayManager.Instance.UnlockAchievement(GPGSIds.achievement_score_5000_points);
#endif

        // Event for UI updates
        ScoreChanged?.Invoke(Score);
    }

    public void ResetScore()
    {
        Score = 0;
        ScoreChanged?.Invoke(Score);
    }

    public void GameOver()
    {
        // Store final score for GameOver screen
        FinalScore = Score;

#if UNITY_ANDROID
        // Submit score to the Google Play leaderboard
        GooglePlayManager.Instance.SubmitHighScore(FinalScore);
#endif

        // Save score to the JSON file
        SaveSystem.Instance.RegisterScore(Score);

        AnalyticsStats.SetFinalScore(Score);
        AnalyticsStats.SendRunStats();

        SceneManager.LoadScene("GameOver");
    }
}