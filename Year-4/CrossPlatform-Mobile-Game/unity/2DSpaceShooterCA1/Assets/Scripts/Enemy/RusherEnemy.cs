using UnityEngine;

// RusherEnemy moves directly towards the player instead of moving left
// It does not shoot and overrides the base Enemy movement
public class RusherEnemy : Enemy
{
    [Header("Rusher")]
    public float chaseSpeed = 1.5f; // Movement speed towards player

    private Transform playerTarget;

    protected override void Start()
    {
        // Run base setup (Health, score, etc.)
        base.Start();

        // Disable base shooting since this enemy does not fire
        CancelInvoke(nameof(Shoot));

        // Find player so this enemy can chase them
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            playerTarget = p.transform;
    }

    protected override void Update()
    {
        if (playerTarget != null)
        {
            // Calculate direction from enemy to player
            // Subtracting positions gives a vector pointing at the player
            Vector2 dir = (playerTarget.position - transform.position).normalized;

            // Move towards the player using world space
            // Space.World makes movement ignore local rotation
            transform.Translate(dir * chaseSpeed * Time.deltaTime, Space.World);
        }

        // Offscreen cleanup 
        if (transform.position.x < destroyX)
        {
            // Register kill 
            GameManager.Instance.RegisterEnemyKill();
            Destroy(gameObject);
        }
    }
}
