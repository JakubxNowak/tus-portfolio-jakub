using UnityEngine;
using GameAnalyticsSDK;

// HealthPickup restores player health when collected
// It moves left across the screen and heals the player on contact
public class HealthPickup : MonoBehaviour
{
    public int amount = 5; // How much health is restored

    public float moveSpeed = 2.5f;
    public float destroyX = -12f;

    void Update()
    {
        // Move left every frame
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        // Destroy pickup once it moves off screen
        if (transform.position.x < destroyX)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only trigger if player touches the pickup
        if (!other.CompareTag("Player"))
            return;

        // Get Health component from player
        // Player uses Health.cs
        Health health = other.GetComponent<Health>();

        // Track pickup collection
        SaveSystem.Instance.AddPickup();

        AnalyticsStats.PickupCollected();

        // Restore health
        health.Heal(amount);

        // Destroy pickup after being collected
        Destroy(gameObject);
    }
}
