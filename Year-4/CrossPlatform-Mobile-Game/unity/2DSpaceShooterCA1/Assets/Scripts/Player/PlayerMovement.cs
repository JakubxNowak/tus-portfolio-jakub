using UnityEngine;
using UnityEngine.InputSystem;

// This script handles player movement using the new Unity Input System
// Movement is physics-based using Rigidbody2D
public class PlayerMovement : MonoBehaviour
{
    // Movement speed multiplier
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput; // Stores current input direction

    private InputSystemActions inputSystem;
    private InputAction move;

    private void Awake()
    {
        // Create instance of generated Input System class
        inputSystem = new InputSystemActions();

        // Cache Rigidbody2D 
        rb = GetComponent<Rigidbody2D>();

        // Get the Move action from the Player action map
        move = inputSystem.Player.Move;
    }

    private void OnEnable()
    {
        // Enable the Move action when object becomes active
        move.Enable();

        // Subscribe to input events
        // performed = when input is pressed
        // canceled = when input is released (resets to zero)
        move.performed += OnMoveAction;
        move.canceled += OnMoveAction;
    }

    private void OnDisable()
    {
        // Unsubscribe to prevent memory leaks or duplicate calls
        move.performed -= OnMoveAction;
        move.canceled -= OnMoveAction;

        move.Disable();
    }

    private void OnMoveAction(InputAction.CallbackContext context)
    {
        // Read Vector2 input from Input System
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        // linearVelocity directly sets Rigidbody velocity
        rb.linearVelocity = moveInput * speed;
    }
}
