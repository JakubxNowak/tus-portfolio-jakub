using System.Collections;
using UnityEngine;
// This Script has 2 different modes
// Player Mode: Player shoots 3 bullets after killing the first boss
// Boss Mode: Boss fires triple shots at the player
public class TripleShot : MonoBehaviour
{
    public enum Mode { Player, Boss }
    public Mode mode = Mode.Player;

    // Shared Variables
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 10f;
    public float spreadAngle = 12f; // Angle between bullets

    // Player mode variables
    public bool unlocked = false;  // Unlocks triple shot after boss kill     
    public float playerFireCooldown = 0.2f;

    // Boss mode variables
    public Transform playerTarget;       
    public Vector2 randomDelayBeforeAbility = new Vector2(0.4f, 1.4f); // Delay between ability use
    public Vector2Int burstsPerAbility = new Vector2Int(2, 4); // How many bursts during ability
    public Vector2 timeBetweenBursts = new Vector2(0.15f, 0.35f); // Time between shots
    public float cooldownAfterAbility = 2.5f;

    float nextPlayerFireTime;

    private void Start()
    {
        // Bosses: find player + start shooting loop
        if (mode == Mode.Boss)
        {
            if (playerTarget == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null)
                    playerTarget = p.transform;
            }

            StartCoroutine(BossShootLoop());
        }
    }

    // Called by BossEnemy when the first boss is defeated
    public void Unlock()
    {
        unlocked = true;
    }


    // Called by PlayerMovement when player shoots
    public void PlayerFire()
    {
        if (mode != Mode.Player) return; // Only run in Player Mode
        if (!unlocked) return; // Locked until first boss is beat
        if (Time.time < nextPlayerFireTime) return;

        nextPlayerFireTime = Time.time + playerFireCooldown;

        Vector2 forward = Vector2.right; 
        FireTriple(forward);
    }

    private IEnumerator BossShootLoop()
    {
        while (true)
        {
            // Randomly wait between ability use to make it harder
            float preWait = Random.Range(randomDelayBeforeAbility.x, randomDelayBeforeAbility.y);
            yield return new WaitForSeconds(preWait);

            // Cycle between 2 - 4 shot burts
            int burstCount = Random.Range(burstsPerAbility.x, burstsPerAbility.y + 1);

            for (int i = 0; i < burstCount; i++)
            {
                if (playerTarget != null)
                {
                    // Aim directly at the player
                    Vector2 origin = firePoint.position;
                    Vector2 toPlayer = ((Vector2)playerTarget.position - origin).normalized;
                    FireTriple(toPlayer);
                }
                // Gap between bursts
                if (i < burstCount - 1)
                {
                    float gap = Random.Range(timeBetweenBursts.x, timeBetweenBursts.y);
                    yield return new WaitForSeconds(gap);
                }
            }

            // Cooldown after ability use
            yield return new WaitForSeconds(cooldownAfterAbility);
        }
    }

    private void FireTriple(Vector2 dirCenter)
    {
        // Fire 3 shots, centere left and right
        Vector2 origin = firePoint.position;

        Vector2 dirLeft = Rotate(dirCenter, -spreadAngle);
        Vector2 dirRight = Rotate(dirCenter, spreadAngle);

        SpawnProjectile(origin, dirCenter);
        SpawnProjectile(origin, dirLeft);
        SpawnProjectile(origin, dirRight);
    }

    private void SpawnProjectile(Vector2 pos, Vector2 dir)
    {
        // Spawn projectile
        GameObject proj = Instantiate(projectilePrefab, pos, Quaternion.identity);

        // Using ridgit body push the projectile
        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = dir.normalized * projectileSpeed;
    }

    // Rotate used for spread shots
    private static Vector2 Rotate(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float sin = Mathf.Sin(rad);
        float cos = Mathf.Cos(rad);
        return new Vector2(cos * v.x - sin * v.y, sin * v.x + cos * v.y);
    }
}
