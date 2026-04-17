using UnityEngine;

// BossLaser instakills the player when it touches the laser
public class BossLaser : MonoBehaviour
{
    public int damage = 9999; // High amount to make sure player dies instantly

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only damage the player
        if (!other.CompareTag("Player")) return;

        // Get player's Health component
        Health hp = other.GetComponent<Health>();

        // Apply damage 
        hp.TakeDamage(damage);
    }
}
