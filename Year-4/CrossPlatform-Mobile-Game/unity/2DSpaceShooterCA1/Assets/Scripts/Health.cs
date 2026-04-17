using UnityEngine;
using System.Collections;

// This script handles health for player and enemies
public class Health : MonoBehaviour
{
    public int maxHp = 10;
    public int currentHp;

    // Event triggered when health reaches 0
    // Other scripts subscribe to this 
    public System.Action onDeath;

    [Header("Shield")]
    public bool shieldActive = false; // When true, damage is ignored

    private Coroutine routine; // Used to track active shield timer

    private void Awake()
    {
        // Start with full hp
        currentHp = maxHp;
    }

    public void TakeDamage(int damage)
    {
        // Ignore damage while shield is active
        if (shieldActive) return;

        currentHp -= damage;

        if (currentHp <= 0)
        {
            currentHp = 0;

            // Notify all subscribed scripts that this object died
            onDeath?.Invoke();

            // If this object is the player, trigger GameOver
            if (CompareTag("Player"))
            {
                GameManager.Instance?.GameOver();
            }

            Destroy(gameObject);
        }
    }

    public void Heal(int amount)
    {
        currentHp += amount;

        // Keep health from exceeding max
        if (currentHp > maxHp)
            currentHp = maxHp;
    }

    public void ActivateShield(float duration)
    {
        // If shield already running, restart timer
        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(ShieldTimer(duration));
    }

    private IEnumerator ShieldTimer(float duration)
    {
        // Enable shield 
        shieldActive = true;

        // Wait for shield duration
        yield return new WaitForSeconds(duration);

        // Disable shield after time expires
        shieldActive = false;
        routine = null;
    }
}
