using UnityEngine;

// This script creates a scrolling background effect
// When the sprite moves fully off screen, it resets to its starting position
public class RepeatBackground : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 2f; // Speed of background movement

    private Vector3 startPos;   // Original starting position
    private float repeatWidth;  // Width of the sprite in world units

    private SpriteRenderer _sr;

    private void Start()
    {
        // Store starting position 
        startPos = transform.position;

        // Cache SpriteRenderer to access sprite size
        _sr = GetComponent<SpriteRenderer>();

        // Get width of the sprite using world space bounds
        repeatWidth = _sr.bounds.size.x;
    }

    private void Update()
    {
        // Move background left every frame
        transform.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        // When background has fully moved past its width,
        // reset it back to starting position to create looping effect
        if (transform.position.x < startPos.x - repeatWidth)
        {
            transform.position = startPos;
        }
    }
}
