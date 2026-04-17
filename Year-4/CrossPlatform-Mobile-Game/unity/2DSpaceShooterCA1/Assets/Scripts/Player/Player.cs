using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using GameAnalyticsSDK;

// This script handles player shooting, damage values, and taking damage on collisions
// It also supports temporary damage buffs and TripleShot unlock
public class Player : MonoBehaviour
{
    // Shooting
    private TripleShot tripleShot;
    public GameObject playerProjectilePrefab;
    public Transform firePoint;
    public float fireCooldown = 0.2f;
    private float nextFireTime;

    private Health health;

    // Player death
    public string enemyTag = "Enemy";
    public string enemyProjectileTag = "EnemyProjectile";

    private bool isDead;

    [Header("Damage")]
    public int baseDamage = 1;      // default damage
    public int currentDamage = 1;   // current damage 

    private Coroutine damageBuffRoutine;

    [Header("Audio")]
    public AudioClip shootSound;

    private AudioSource audioSource;

    private void Awake()
    {
        // Cache AudioSource 
        audioSource = GetComponent<AudioSource>();

        // Cache TripleShot
        tripleShot = GetComponent<TripleShot>();

        // Cache Health so this script can apply damage and listen for death
        health = GetComponent<Health>();
        if (health != null)
        {
            // Health.cs calls onDeath when HP reaches 0
            health.onDeath += Die;
        }

        // Start damage at base value
        currentDamage = baseDamage;
    }

    public void OnShoot(InputValue value)
    {
        // Input System event: fire when button is pressed down
        if (!value.isPressed) return;

        // Prevent firing after death
        if (isDead) return;

        // Fire rate limiter using Time.time
        // nextFireTime stores the next time shooting is allowed
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireCooldown;

        // If TripleShot is unlocked, use that script instead of single shot
        if (tripleShot != null && tripleShot.unlocked)
        {
            tripleShot.PlayerFire();

            // Count all bullets fired by TripleShot
            SaveSystem.Instance.AddShotsFired(3);

            AnalyticsStats.ShotFired(3);

            // Play shooting sound for triple shot too
            if (audioSource != null && shootSound != null)
                audioSource.PlayOneShot(shootSound);

            return;
        }

        GameObject bulletObj = Instantiate(
           playerProjectilePrefab,
           firePoint.position,
           Quaternion.identity
       );

        // Count single shot fired
        SaveSystem.Instance.AddShotsFired();

        AnalyticsStats.ShotFired();

        // Play shooting sound
        audioSource.PlayOneShot(shootSound);

        // Set bullet damage
        PlayerProjectile bullet = bulletObj.GetComponent<PlayerProjectile>();
        bullet.damage = currentDamage;
    }

    // Trigger hits 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;
        if (health == null) return;

        // Boss contact damage 
        if (other.GetComponent<BossEnemy>() != null)
        {
            health.TakeDamage(5);
            return;
        }

        // Rusher contact damage
        // Rusher is destroyed on impact so it cannot hit again
        RusherEnemy rusher = other.GetComponent<RusherEnemy>();
        if (rusher != null)
        {
            health.TakeDamage(5);

            // Destroy the rusher after impact
            Destroy(rusher.gameObject);

            return;
        }

        // Normal enemy contact damage
        if (other.GetComponent<Enemy>() != null || other.CompareTag(enemyTag))
        {
            health.TakeDamage(2);
            return;
        }

        // Enemy projectile damage
        // Destroy projectile so it cannot hit multiple times
        if (other.GetComponent<EnemyProjectile>() != null || other.CompareTag(enemyProjectileTag))
        {
            health.TakeDamage(1);
            Destroy(other.gameObject);
            return;
        }
    }

    private void Die()
    {
        // Called when Health.onDeath triggers
        isDead = true;
        AnalyticsStats.PlayerDeath();
        Destroy(gameObject);
    }

    public int GetDamage()
    {
        return currentDamage;
    }

    public void AddTempDamage(int amount, float duration)
    {
        // If a buff is already running, stop it and restart timer
        if (damageBuffRoutine != null)
            StopCoroutine(damageBuffRoutine);

        // Apply buff 
        currentDamage = baseDamage + amount;

        // Start timer to reset damage back to normal
        damageBuffRoutine = StartCoroutine(DamageBuffTimer(duration));
    }

    private IEnumerator DamageBuffTimer(float duration)
    {
        // Wait for buff duration, then reset damage
        yield return new WaitForSeconds(duration);

        currentDamage = baseDamage;
        damageBuffRoutine = null;
    }
}