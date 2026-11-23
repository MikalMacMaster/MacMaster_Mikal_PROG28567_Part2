
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    // Movement settings
    public float moveSpeed = 6f;
    public float acceleration = 30f;
    public float deceleration = 40f;

    // Ground detection settings
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.7f, 0.15f);
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private FacingDirection facingDirection = FacingDirection.right;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector2 playerInput = new Vector2();

        // Read keyboard input using the new Input System
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed ||
                keyboard.leftArrowKey.isPressed)
            {
                playerInput.x = -1f;
            }

            if (keyboard.dKey.isPressed ||
                keyboard.rightArrowKey.isPressed)
            {
                playerInput.x += 1f;
            }
        }

        // Store input for the physics update
        movementInput = playerInput;

        // Update the direction the player faces
        if (playerInput.x > 0f)
        {
            facingDirection = FacingDirection.right;
        }
        else if (playerInput.x < 0f)
        {
            facingDirection = FacingDirection.left;
        }
    }

    void FixedUpdate()
    {
        MovementUpdate(movementInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        // Calculate the desired horizontal speed
        float targetSpeed = playerInput.x * moveSpeed;

        // Choose acceleration or deceleration
        float currentAcceleration = acceleration;

        if (playerInput.x == 0f)
        {
            currentAcceleration = deceleration;
        }

        // Gradually change horizontal velocity
        float newSpeed = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetSpeed,
            currentAcceleration * Time.fixedDeltaTime
        );

        // Apply horizontal movement without changing gravity
        rb.linearVelocity = new Vector2(
            newSpeed,
            rb.linearVelocity.y
        );
    }

   

    public bool IsGrounded()
    {
        if (groundCheck == null)
        {
            return false;
        }

        return Physics2D.OverlapBox(
            groundCheck.position,
            groundCheckSize,
            0f,
            groundLayer
        ) != null;
    }

    public bool IsWalking()
    {
        return Mathf.Abs(rb.linearVelocity.x) > 0.1f;
    }

    public FacingDirection GetFacingDirection()
    {
        return facingDirection;
    }

    // Display the ground detection area in the Scene view
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
        {
            return;
        }

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            groundCheck.position,
            groundCheckSize
        );
    }
}
