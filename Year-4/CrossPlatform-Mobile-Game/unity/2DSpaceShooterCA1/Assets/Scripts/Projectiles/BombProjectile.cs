using UnityEngine;

// BombProjectile waits for a random fuse time
// Then explodes into multiple bullets in all directions
public class BombProjectile : MonoBehaviour
{
    [Header("Explosion")]
    public GameObject bulletPrefab;
    public int bulletCount = 12;     // How many bullets spawn in a circle
    public float bulletSpeed = 5f;   // Speed of spawned bullets

    [Header("Fuse")]
    public float minFuse = 0.7f;
    public float maxFuse = 1.4f;

    private bool exploded; // Prevents multiple explosions

    private void Start()
    {
        // Random fuse time so explosion timing is unpredictable
        float fuse = Random.Range(minFuse, maxFuse);

        // Invoke calls Explode() after the delay
        Invoke(nameof(Explode), fuse);
    }

    private void Explode()
    {
        // Make sure it cannot explode twice
        if (exploded) return;
        exploded = true;

        if (bulletPrefab != null)
        {
            // Divide full circle  by bullet count
            // This makes the bullets evenly spaced
            float step = 360f / bulletCount;

            for (int i = 0; i < bulletCount; i++)
            {
                // Each bullet is rotated by step amount
                float angle = i * step;
                Quaternion rot = Quaternion.Euler(0, 0, angle);

                // Spawn bullet 
                GameObject b = Instantiate(bulletPrefab, transform.position, rot);

                Rigidbody2D rb = b.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.gravityScale = 0f;

                    // rot * Vector2.right rotates the direction vector
                    // This makes each bullet travel in its angle
                    Vector2 dir = rot * Vector2.right;

                    rb.linearVelocity = dir * bulletSpeed;
                }
            }
        }

        // Destroy bomb after explosion
        Destroy(gameObject);
    }
}
