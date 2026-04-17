using UnityEngine;

// ScoutEnemy moves left like a normal enemy
// It also moves up and down using a sine wave pattern
public class ScoutEnemy : Enemy
{
    [Header("Movement")]
    public float amplitude = 2f;   // How far up and down the enemy moves
    public float frequency = 3f;   // How fast the wave oscillates

    private float startY; 

    protected override void Start()
    {
        // Run base setup 
        base.Start();

        // Store starting Y position so the sine movement is centered
        startY = transform.position.y;
    }

    protected override void Update()
    {
        // Move left 
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);

        // Create zig zaggy wave movement using Mathf.Sin
        float newY = startY + Mathf.Sin(Time.time * frequency) * amplitude;

        // Apply new Y position while x and z dont change
        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );

        // Offscreen cleanup
        if (transform.position.x < destroyX)
        {
            // Register kill 
            GameManager.Instance.RegisterEnemyKill();
            Destroy(gameObject);
        }
    }
}
