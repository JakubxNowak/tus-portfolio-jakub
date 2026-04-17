using UnityEngine;
using System.Collections;

// This script controls Boss 3 laser ability
// The boss first shows a warning laser, then fires the real damaging laser
public class Boss3LaserAbility : MonoBehaviour
{
    [Header("References")]
    public Transform firePoint;
    public Transform playerTarget;

    [Header("Laser Prefabs")]
    public GameObject warningLaserPrefab; // thin warning line
    public GameObject realLaserPrefab;    // actual damaging laser

    [Header("Timing")]
    public float warningDuration = 1f;      // how long warning shows
    public float laserDuration = 0.3f;      // how long real laser lasts
    public Vector2 cooldownRange = new Vector2(3f, 6f); // delay between abilities

    private bool isFiring;

    private void Start()
    {
        // Find player automatically if not assigned
        if (playerTarget == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }

        // Default fire point to this object if not set
        if (firePoint == null)
            firePoint = transform;

        StartCoroutine(LaserLoop());
    }

    private IEnumerator LaserLoop()
    {
        while (true)
        {
            // Random cooldown before next laser
            float wait = Random.Range(cooldownRange.x, cooldownRange.y);
            yield return new WaitForSeconds(wait);

            if (!isFiring)
                yield return StartCoroutine(FireLaser());
        }
    }

    private IEnumerator FireLaser()
    {
        if (playerTarget == null) yield break;

        isFiring = true;

        Vector2 origin = firePoint.position;
        Vector2 dir = ((Vector2)playerTarget.position - origin).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Spawn warning laser first
        GameObject warning = Instantiate(warningLaserPrefab, origin, Quaternion.Euler(0, 0, angle));

        yield return new WaitForSeconds(warningDuration);

        Destroy(warning);

        // Spawn real damaging laser
        GameObject laser = Instantiate(realLaserPrefab, origin, Quaternion.Euler(0, 0, angle));

        yield return new WaitForSeconds(laserDuration);

        Destroy(laser);

        isFiring = false;
    }
}
