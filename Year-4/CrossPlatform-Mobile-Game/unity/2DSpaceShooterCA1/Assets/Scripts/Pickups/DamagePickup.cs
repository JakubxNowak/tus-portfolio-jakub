using UnityEngine;
using GameAnalyticsSDK;

// DamagePickup increases the player's damage temporarily
// It moves left across the screen and activates when the player touches it
public class DamagePickup : MonoBehaviour
{
    [Header("Damage Buff")]
    public int amount = 1;      // How much extra damage is added
    public float duration = 5f; // How long the damage boost lasts (seconds)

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

        // Get Player component from the object that collided
        Player player = other.GetComponent<Player>();

        // Track pickup collection
        SaveSystem.Instance.AddPickup();

        AnalyticsStats.PickupCollected();

        // Apply temporary damage boost
        player.AddTempDamage(amount, duration);

        // Destroy pickup after being collected
        Destroy(gameObject);
    }
}
