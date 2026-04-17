using UnityEngine;
using System.Collections;

// This enemy is a RapidFire type
// It aims at the player and fires a spray of shots, then waits (reload) and repeats
public class RapidFireEnemy : Enemy
{
    [Header("Rapid Fire")]
    public int shotsPerSpray = 6;          // How many shots before reload
    public float timeBetweenShots = 0.12f; // Delay between shots in the spray
    public float reloadTime = 1.5f;        // Delay after the spray (reload)
    public float projectileSpeed = 8f;     // Projectile speed towards player

    private Transform playerTarget;
    private Coroutine SprayRoutine;

    protected override void Start()
    {
        // Run Enemy.Start() so we still get normal setup 
        base.Start();

        // Enemy.Start() starts InvokeRepeating(Shoot), but this enemy uses a coroutine instead
        // Cancel the base shooting and replace it with SprayLoop()
        CancelInvoke(nameof(Shoot));

        // Find the player so we can aim at them
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            playerTarget = p.transform;

        // Start spray shooting loop
        SprayRoutine = StartCoroutine(SprayLoop());
    }

    protected override void Update()
    {
        // Keep base update
        base.Update();
    }

    private IEnumerator SprayLoop()
    {
        while (true)
        {
            // Spray 
            for (int i = 0; i < shotsPerSpray; i++)
            {
                // Use overridden Shoot() which aims at the player
                Shoot();

                // Wait between each shot so its not instant
                yield return new WaitForSeconds(timeBetweenShots);
            }

            // Reload time after finishing a spray
            yield return new WaitForSeconds(reloadTime);
        }
    }

    protected override void Shoot()
    {
        // Use firePoint if assigned, otherwise just shoot from the enemy position
        Transform spawn = firePoint != null ? firePoint : transform;

        // Spawn projectile
        GameObject proj = Instantiate(projectilePrefab, spawn.position, Quaternion.identity);

        // Aim at the players current position
        Vector2 direction = (playerTarget.position - spawn.position).normalized;

        // Rotate projectile to face the direction its travelling
        EnemyProjectile ep = proj.GetComponent<EnemyProjectile>();
        proj.transform.right = direction;

        // Push projectile forward using Rigidbody2D
        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = direction * projectileSpeed;
    }

    private void OnDestroy()
    {
        // Stop coroutine when enemy is destroyed so it doesnt keep running
        if (SprayRoutine != null)
            StopCoroutine(SprayRoutine);
    }
}
