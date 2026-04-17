using UnityEngine;

// TurretEnemy stays in place and shoots directly at the player
// It overrides movement from the base Enemy class
public class TurretEnemy : Enemy
{
    [Header("Turret Settings")]
    public float projectileSpeed = 8f; // Speed of projectile towards player

    private Transform playerTarget;

    protected override void Start()
    {
        // Run base setup 
        base.Start();

        // Find player 
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            playerTarget = p.transform;
    }

    // Override Update so it does not move
    protected override void Update()
    {
        // Left empty, this prevents base.Update() from running, so the enemy stays still
    }

    protected override void Shoot()
    {
        // Spawn projectile from firePoint
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // Calculate direction from turret to player
        Vector2 direction = (playerTarget.position - firePoint.position).normalized;

        // Apply velocity towards player
        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * projectileSpeed;
    }
}
