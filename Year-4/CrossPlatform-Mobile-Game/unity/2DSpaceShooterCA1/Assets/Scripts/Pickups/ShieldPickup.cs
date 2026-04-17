using UnityEngine;
using GameAnalyticsSDK;

// ShieldPickup gives the player temporary invincibility
// It moves left and activates a shield when the player touches it
public class ShieldPickup : MonoBehaviour
{
    [Header("Shield")]
    public float duration = 5f; // How long the shield lasts (seconds)

    [Header("Movement")]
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
        // Shield is handled inside Health.cs using ActivateShield()
        Health health = other.GetComponent<Health>();

        if (health != null)
            health.ActivateShield(duration);

        // Track pickup collection
        SaveSystem.Instance.AddPickup();

        AnalyticsStats.PickupCollected();

        // Destroy pickup after being collected
        Destroy(gameObject);
    }
}
