using UnityEngine;

/*
 * Basic RTS camera controller
 * Allows the player to:
 * - Move with WASD
 * - Zoom using the mouse wheel
 */

public class RTSCameraController : MonoBehaviour
{
    public float panSpeed = 20f;
    public float scrollSpeed = 800f;
    public float minY = 8f;
    public float maxY = 40f;

    private void Update()
    {
        // Store camera movement direction
        Vector3 move = Vector3.zero;

        // WASD movement input
        if (Input.GetKey(KeyCode.W)) move += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) move += Vector3.back;
        if (Input.GetKey(KeyCode.A)) move += Vector3.left;
        if (Input.GetKey(KeyCode.D)) move += Vector3.right;

        // Move camera across the map
        transform.position += move * panSpeed * Time.deltaTime;

        // Mouse wheel zoom
        float scroll = Input.mouseScrollDelta.y;

        if (Mathf.Abs(scroll) > 0.01f)
        {
            Vector3 pos = transform.position;

            // Zoom by changing camera height
            pos.y -= scroll * Time.deltaTime * scrollSpeed;

            // Clamp zoom so the camera stays in a usable range
            pos.y = Mathf.Clamp(pos.y, minY, maxY);

            transform.position = pos;
        }
    }
}