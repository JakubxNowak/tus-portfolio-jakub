using UnityEngine;

// This script controls enemy projectiles
// Projectiles move forward, destroy on player hit, and clean themselves up
public class EnemyProjectile : MonoBehaviour
{
    public float speed = 7f;
    public float destroyX = -12f;
    public bool rotateToDirection = true;

    void Start()
    {
        // Point bullet left at start
        if (rotateToDirection)
            transform.right = Vector2.left;

        // Destroy bullets after 5 seconds so they do not linger
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        // Move in the direction the projectile is facing
        transform.Translate(Vector2.right * speed * Time.deltaTime, Space.Self);

        // Delete once off screen
        if (transform.position.x < destroyX)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Destroy projectile on player hit
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
