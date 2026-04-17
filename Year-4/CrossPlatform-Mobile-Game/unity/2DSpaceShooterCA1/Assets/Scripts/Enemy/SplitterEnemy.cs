using UnityEngine;

// SplitterEnemy does not shoot
// When destroyed, it spawns additional enemies at its position
public class SplitterEnemy : Enemy
{
    [Header("Split Settings")]
    public GameObject splitPrefab; // Enemy prefab that gets spawned on death
    public int splitCount = 2;     // How many enemies to spawn
    public float splitYOffset = 1f; // Random vertical offset range

    protected override void Start()
    {
        // Run base setup 
        base.Start();

        // Disable base shooting since this enemy does not fire
        CancelInvoke(nameof(Shoot));

        // Subscribe to Health.onDeath so splitting happens only when HP reaches 0
        if (health != null)
            health.onDeath += SplitOnDeath;
    }

    private void SplitOnDeath()
    {
        // Spawn multiple enemies
        for (int i = 0; i < splitCount; i++)
        {
            // Add small random Y offset
            float y = Random.Range(-splitYOffset, splitYOffset);

            Vector3 pos = transform.position + new Vector3(0f, y, 0f);

            Instantiate(splitPrefab, pos, Quaternion.identity);
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from event 
        if (health != null)
            health.onDeath -= SplitOnDeath;
    }
}
