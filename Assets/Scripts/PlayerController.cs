
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    public enum PlayerState
    {
        idle, walking, jumping, dead
    }

    public Action OnStateChanged;

    // Movement settings
    public float moveSpeed = 6f;
    public float acceleration = 30f;
    public float deceleration = 40f;

    // Vertical movement settings
    [Header("Vertical Movement")]
    public float apexHeight = 3f;
    public float apexTime = 0.4f;

    public float terminalSpeed = 15f;

    public float coyoteTime = 0.15f;

    private float coyoteCounter;
    private bool jumpConsumed;

    private bool jumpRequested;

    // Ground detection settings
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.7f, 0.15f);
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Vector2 movementInput;
    private FacingDirection facingDirection = FacingDirection.right;

    public PlayerState CurrentState { get; private set; } = PlayerState.idle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    void Update()
    {
        if (CurrentState == PlayerState.dead) return;

        Vector2 playerInput = new Vector2();

        // Read keyboard input using the new Input System
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                jumpRequested = true;
            }
            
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

            if (IsGrounded() && playerInput.x != 0 && CurrentState != PlayerState.walking)
                ChangeState(PlayerState.walking);
            else if (IsGrounded() && CurrentState != PlayerState.idle)
                ChangeState(PlayerState.idle);
            else
                ChangeState(PlayerState.jumping);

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

    public void MovementUpdate(Vector2 playerInput)
    {
        // Horizontal movement
        float targetSpeed = playerInput.x * moveSpeed;

        float currentAcceleration = acceleration;

        if (playerInput.x == 0f)
        {
            currentAcceleration = deceleration;
        }

        float newSpeed = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, currentAcceleration * Time.fixedDeltaTime);

        // Calculate custom gravity and jump speed
        float gravity = (2f * apexHeight) / (apexTime * apexTime);

        float jumpSpeed = (2f * apexHeight) / apexTime;

        float verticalSpeed = rb.linearVelocity.y;

        // Apply custom gravity
        verticalSpeed -= gravity * Time.fixedDeltaTime;

        // Limit maximum falling speed
        verticalSpeed = Mathf.Max(verticalSpeed, -terminalSpeed);

        // Update coyote time
        if (IsGrounded() && rb.linearVelocity.y <= 0f)
        {
            coyoteCounter = coyoteTime;
            jumpConsumed = false;
        }
        else
        {
            coyoteCounter -= Time.fixedDeltaTime;
        }

        // Allow jumping during the coyote time window
        if (jumpRequested && coyoteCounter > 0f && !jumpConsumed)
        {
            verticalSpeed = jumpSpeed;
            coyoteCounter = 0f;
            jumpConsumed = true;
        }

        jumpRequested = false;

        // Apply horizontal and vertical movement
        rb.linearVelocity = new Vector2(newSpeed, verticalSpeed);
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
        return CurrentState == PlayerState.walking;
    }

    public FacingDirection GetFacingDirection()
    {
        return facingDirection;
    }

    private void ChangeState(PlayerState newState)
    {
            CurrentState = newState;
            OnStateChanged?.Invoke();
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
