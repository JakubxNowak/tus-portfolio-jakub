using UnityEngine;
using System.Collections;

// This boss moves up and down between 2 points
// It also shoots rocket bombs that aim at random points in a target area
public class Boss2Movement : MonoBehaviour
{
    // Movement
    public float moveSpeed = 1.5f;
    public float minY = -3f;
    public float maxY = 3f;

    private int dir = 1; // direction for up/down movement

    [Header("Target Area")]
    public float areaMinX = -7f;
    public float areaMaxX = 7f;
    public float areaMinY = -4f;
    public float areaMaxY = 4f;

    // Bomb Ability
    public GameObject bombPrefab;     // rocket bomb prefab
    public Transform firePoint;       // where rockets come from
    public float bombSpeed = 7f;

    [Header("Timing")]
    public float minCooldown = 1.0f;  // minimum delay between bombs
    public float maxCooldown = 2.0f;  // max delay between bombs

    private Transform player;

    private void Start()
    {
        // Find player at start
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        StartCoroutine(ShootLoop());
    }

    private void Update()
    {
        // Simple up/down movement
        Vector3 pos = transform.position;
        pos.y += dir * moveSpeed * Time.deltaTime;

        // Clamp + flip direction at limits
        if (pos.y >= maxY)
        {
            pos.y = maxY;
            dir = -1;
        }
        else if (pos.y <= minY)
        {
            pos.y = minY;
            dir = 1;
        }

        transform.position = pos;
    }

    private IEnumerator ShootLoop()
    {
        while (true)
        {
            // Random cooldown between each shot
            float wait = Random.Range(minCooldown, maxCooldown);
            yield return new WaitForSeconds(wait);

            ShootBomb();
        }
    }

    private void ShootBomb()
    {
        if (bombPrefab == null || firePoint == null) return;

        // Pick a random point in the area to aim at
        Vector2 targetPos = new Vector2(
            Random.Range(areaMinX, areaMaxX),
            Random.Range(areaMinY, areaMaxY)
        );

        Vector2 spawnPos = firePoint.position;
        Vector2 dir = (targetPos - spawnPos).normalized;

        // Spawn bomb
        GameObject bomb = Instantiate(bombPrefab, spawnPos, Quaternion.identity);

        // Rotate rocket to face travel direction 
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        bomb.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Push it forward
        Rigidbody2D bombRb = bomb.GetComponent<Rigidbody2D>();
        if (bombRb != null)
        {
            bombRb.gravityScale = 0f;
            bombRb.linearVelocity = dir * bombSpeed;
        }
    }
}
