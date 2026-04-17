using UnityEngine;
using GameAnalyticsSDK;

// PlayerProjectile moves forward and damages enemies or bosses on contact
public class PlayerProjectile : MonoBehaviour
{
    [Header("Speed Settings")]
    public float speed = 10f;
    public float destroyX = 12f;

    [Header("Damage Settings")]
    public int damage = 1; // Damage value is set by Player script

    void Update()
    {
        // Move bullet to the right 
        transform.Translate(Vector2.right * speed * Time.deltaTime, Space.World);

        // Destroy projectile once it goes off screen
        if (transform.position.x > destroyX)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Boss takes damage
        BossEnemy boss = other.GetComponent<BossEnemy>();
        if (boss != null)
        {
            boss.TakeHit(damage);
            Destroy(gameObject);
            SaveSystem.Instance.AddShotsHit();
            return;
        }

        // Normal enemies take damage
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            Health h = other.GetComponent<Health>();
            if (h != null)
                h.TakeDamage(damage);

            SaveSystem.Instance.AddShotsHit();

            // Track successful hit
            AnalyticsStats.ShotHit();

            Destroy(gameObject);
            return;
        }
    }
}
