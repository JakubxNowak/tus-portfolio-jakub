using UnityEngine;
using GameAnalyticsSDK;

// This is the base enemy script
// Enemies move left, shoot, and use Health.cs for HP
public class Enemy : MonoBehaviour
{
    // Movement + basic settings
    public float moveSpeed = 2f;
    public GameObject projectilePrefab;
    public float fireRate = 1.5f;
    public float destroyX = -12f;

    [Header("Shooting")]
    public Transform firePoint; // where enemy bullets spawn

    [Header("Score")]
    public int scoreValue = 10;

    // Enemies use Health.cs for HP 
    protected Health health;

    private void Awake()
    {
        // Cache Health 
        health = GetComponent<Health>();

        // When this enemy reaches 0 HP, register the kill.
        health.onDeath += OnEnemyDeath;
    }

    protected virtual void Start()
    {
        // Repeated shooting
        InvokeRepeating(nameof(Shoot), 1f, fireRate);
    }

    protected virtual void Update()
    {
        // Move left
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        // If off screen destroy enemy
        if (transform.position.x < destroyX)
        {
            // Register enemy kill for wave length
            GameManager.Instance.RegisterEnemyKill();
            Destroy(gameObject);
        }
    }

    // Called from PlayerProjectile when hit
    public void TakeHit(int damage = 1)
    {
        if (health != null)
            health.TakeDamage(damage);
    }

    private void OnEnemyDeath()
    {
        // Stop shooting once dead 
        CancelInvoke(nameof(Shoot));

        // Store total kills in the save file
        SaveSystem.Instance.AddKill();

        AnalyticsStats.EnemyKilled();

        // Add score and tell GameManager this enemy died
        GameManager.Instance?.AddScore(scoreValue);
        GameManager.Instance?.RegisterEnemyKill();

    }

    private void OnDestroy()
    {
        // Unsubscribe so we dont keep old references
        if (health != null)
            health.onDeath -= OnEnemyDeath;
    }

    protected virtual void Shoot()
    {
        // Spawn enemy projectile
        if (projectilePrefab == null) return;
        if (firePoint == null) return;

        Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
    }
}
