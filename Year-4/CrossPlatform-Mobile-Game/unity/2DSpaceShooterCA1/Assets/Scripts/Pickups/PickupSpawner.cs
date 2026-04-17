using UnityEngine;

// This script spawns pickups when the object dies
// It uses a drop chance, then picks which pickup to spawn using weights
public class PickupSpawner : MonoBehaviour
{
    [Range(0f, 1f)] public float dropChance = 0.25f; // chance a pickup drops on death

    public GameObject damagePickupPrefab;
    public GameObject healPickupPrefab;
    public GameObject ShieldPickupPrefab;

    // Weights are how likely each pickup is compared to other pickups
    public float damageWeight = 1f;
    public float healWeight = 1f;
    public float sheildWeight = 1f;

    private Health health;

    private void Awake()
    {
        // Cache Health so the script can detect when the owner dies
        health = GetComponent<Health>();

        // Subscribe to onDeath so TryDrop runs only when HP reaches 0
        if (health != null)
            health.onDeath += OnOwnerDeath;
    }

    private void OnDestroy()
    {
        // Unsubscribe when destroyed 
        if (health != null)
            health.onDeath -= OnOwnerDeath;
    }

    private void OnOwnerDeath()
    {
        // Called by Health.cs when this object dies
        TryDrop();
    }

    private void TryDrop()
    {
        // If it rolls above dropChance, nothing drops
        if (Random.value > dropChance) return;

        // Total weight is used to build a weighted random roll
        // Mathf.Max stops negative weights breaking the system
        float total =
            Mathf.Max(0f, damageWeight) +
            Mathf.Max(0f, healWeight) +
            Mathf.Max(0f, sheildWeight);

        // If all weights are 0, nothing drops
        if (total <= 0f) return;

        // Roll between 0 and total
        float roll = Random.value * total;

        GameObject prefabToSpawn = null;

        // If roll is within damageWeight range, spawn damage pickup
        if (roll < damageWeight)
        {
            prefabToSpawn = damagePickupPrefab;
        }
        // If roll is within heal range, spawn heal pickup
        else if (roll < damageWeight + healWeight)
        {
            prefabToSpawn = healPickupPrefab;
        }
        // Else spawn shield pickup
        else
        {
            prefabToSpawn = ShieldPickupPrefab;
        }

        // Spawn pickup at the enemies position
        Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
    }
}
