using UnityEngine;
using GameAnalyticsSDK;

// This script tracks gameplay stats during a single run
// Stats are collected while the player is alive and sent to GameAnalytics when the run ends
public static class AnalyticsStats
{
    // Run stats
    public static int shotsFired = 0;
    public static int shotsHit = 0;
    public static int enemiesKilled = 0;
    public static int bossKilled = 0; 
    public static int pickupsCollected = 0;
    public static int finalScore = 0;
    public static int waveReached = 1;
    public static int playerDeaths = 0;

    // Total runs started during the session
    public static int runsPlayed = 0;

    // Reset all run-specific stats
    public static void ResetRun()
    {
        shotsFired = 0;
        shotsHit = 0;
        enemiesKilled = 0;
        bossKilled = 0; 
        pickupsCollected = 0;
        finalScore = 0;
        waveReached = 1;
        playerDeaths = 0;
    }

    // Called when a new run starts
    public static void RunStarted()
    {
        runsPlayed++;
        ResetRun();
    }

    // Called when the player fires
    public static void ShotFired(int amount = 1)
    {
        shotsFired += amount;
    }

    // Called when a player shot lands on an enemy
    public static void ShotHit(int amount = 1)
    {
        shotsHit += amount;
    }

    // Called when an enemy dies
    public static void EnemyKilled(int amount = 1)
    {
        enemiesKilled += amount;
    }

    // Called when a boss dies
    public static void BossKilled(int amount = 1)
    {
        bossKilled += amount;
    }

    // Called when a pickup is collected
    public static void PickupCollected(int amount = 1)
    {
        pickupsCollected += amount;

        #if UNITY_ANDROID
        if (pickupsCollected >= 10 )
            GooglePlayManager.Instance.UnlockAchievement(GPGSIds.achievement_collect_10_pickups);
        #endif

    }

    // Update final score before sending
    public static void SetFinalScore(int score)
    {
        finalScore = score;
    }

    // Called when player dies
    public static void PlayerDeath()
    {
        playerDeaths++;
    }

    // Update highest wave reached in the run
    public static void SetWaveReached(int wave)
    {
        if (wave > waveReached)
            waveReached = wave;
    }

    // Send all tracked stats for the finished run
    public static void SendRunStats()
    {
        GameAnalytics.NewDesignEvent("run:shots_fired", shotsFired);
        GameAnalytics.NewDesignEvent("run:shots_hit", shotsHit);
        GameAnalytics.NewDesignEvent("run:enemies_killed", enemiesKilled);
        GameAnalytics.NewDesignEvent("run:boss_killed", bossKilled); 
        GameAnalytics.NewDesignEvent("run:pickups_collected", pickupsCollected);
        GameAnalytics.NewDesignEvent("run:final_score", finalScore);
        GameAnalytics.NewDesignEvent("run:wave_reached", waveReached);
        GameAnalytics.NewDesignEvent("run:player_deaths", playerDeaths);
        GameAnalytics.NewDesignEvent("run:runs_played", runsPlayed);

        Debug.Log("AnalyticsStats: Stats sent");
    }
}