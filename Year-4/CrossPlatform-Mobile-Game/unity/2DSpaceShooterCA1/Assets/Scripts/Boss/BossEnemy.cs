using UnityEngine;
using GameAnalyticsSDK;

// This script handles boss logic
// When the boss dies it unlocks player abilities and updates score/wave progression
public class BossEnemy : MonoBehaviour
{
    // Boss Settings
    public int bossId = 1; // Boss1 = 1, Boss2 = 2, Boss3 = 3

    [Header("Score")]
    public int scoreValue = 500;

    private Health health;

    private void Awake()
    {
        // Cache Health on the boss
        health = GetComponent<Health>();

        if (health != null)
        {
            // When the boss dies, trigger OnBossDeath
            health.onDeath += OnBossDeath;
        }
    }

    private void UnlockPlayerAbilities()
    {
        // Find player in the scene
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        // Get ability controller from player
        PlayerAbilityController abilities = player.GetComponent<PlayerAbilityController>();
        if (abilities == null) return;

        // Tell player which boss was defeated
        abilities.OnBossDefeated(bossId);
    }

    public void TakeHit(int dmg = 1)
    {
        // Take damage from player shots
        if (health != null)
        {
            health.TakeDamage(dmg);
        }
    }

    private void OnBossDeath()
    {
        // Unlock player abilities based on which boss died
        UnlockPlayerAbilities();

        AnalyticsStats.BossKilled();

        // Add score and notify GameManager
        GameManager.Instance?.AddScore(scoreValue);
        GameManager.Instance?.RegisterBossKill();
    }
}
