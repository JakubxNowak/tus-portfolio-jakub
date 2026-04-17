using UnityEngine;

// This script controls player ability unlocks
// Bosses call OnBossDefeated() and unlock abilities based on bossId
public class PlayerAbilityController : MonoBehaviour
{
    // Player Abilities
    public TripleShot tripleShot;   // Boss 1 unlocks this

    private void Awake()
    {

    }

    // Called by BossEnemy when a boss dies
    public void OnBossDefeated(int bossId)
    {
        // Boss 1 unlocks Triple Shot
        if (bossId == 1)
        {
            tripleShot.Unlock();
        }
    }
}
