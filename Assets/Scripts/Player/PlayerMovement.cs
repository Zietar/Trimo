using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{


    // Components
    private Rigidbody2D rb;


    // Movement
    [Header("Movement")]
    [HideInInspector] public float moveInput;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float groundAcceleration;
    private float airAcceleration;


    // Jump
    [Header("Jump")]
    [SerializeField] private float jumpingPower;


    // Apex Modifiers
    [Header("Apex Modifiers")]
    private float normalGravity;
    [SerializeField] private float apexThreshold;
    [SerializeField] private float apexGravityMultiplier;
    [SerializeField] private float apexControlMultiplier;


    // Jump Buffering
    [Header("Jump Buffering")]
    private float jumpBufferTimer;
    [SerializeField] private float jumpBufferDuration;

    // Coyote Time
    [Header("Coyote Time")]
    private float coyoteTimer;
    [SerializeField] private float coyoteTimeDuration;

    // Double Jump
    private bool canDoubleJump;
    [HideInInspector] public int JumpCount;

    // Ground Check
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheckTransform;
    [SerializeField] private Vector2 groundCheckSize;
    [SerializeField] private LayerMask groundLayer;


    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }


    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            jumpBufferTimer = jumpBufferDuration;
        }

        // Variable Jump Height (zmienna wysokość skoku)
        if (context.canceled && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }


    private void HandleJumpBuffer()
    {
        if (jumpBufferTimer > 0)
        {
            if (IsGrounded() || coyoteTimer > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;
                canDoubleJump = true;
                JumpCount = 1;
            }
            else if (canDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);

                jumpBufferTimer = 0f;
                canDoubleJump = false;
                JumpCount = 2;
            }
            else
            {
                jumpBufferTimer -= Time.fixedDeltaTime;
            }
        }
    }


    private void HandleCoyoteTime()
    {
        if (IsGrounded())
        {
            coyoteTimer = coyoteTimeDuration;
            canDoubleJump = false;
            JumpCount = 0;
        }
        else
        {
            coyoteTimer -= Time.fixedDeltaTime;
        }
    }


    public bool IsGrounded()
    {
        return Physics2D.OverlapBox(groundCheckTransform.position, groundCheckSize, 0f, groundLayer);
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundCheckTransform.position, groundCheckSize);
    }


    private bool IsAtApex()
    {
        return !IsGrounded() && Mathf.Abs(rb.linearVelocity.y) < apexThreshold;
    }


    private void ApexGravityModifier()
    {
        if (IsAtApex())
        {
            rb.gravityScale = normalGravity * apexGravityMultiplier;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }


    private void HandleMovement()
    {
        float targetVelocity = moveInput * moveSpeed;

        float currentAcceleration;

        if (IsGrounded())
        {
            currentAcceleration = groundAcceleration;
        }
        else
        {
            currentAcceleration = airAcceleration;
        }

        if (IsAtApex())
        {
            currentAcceleration *= apexControlMultiplier;
        }

        float newXVelocity = Mathf.MoveTowards(rb.linearVelocity.x, targetVelocity, currentAcceleration * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector2(newXVelocity, rb.linearVelocity.y);
    }


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        normalGravity = rb.gravityScale;

        airAcceleration = groundAcceleration * 0.5f;
    }


    private void FixedUpdate()
    {
        HandleCoyoteTime();

        HandleJumpBuffer();

        ApexGravityModifier();

        HandleMovement();
    }
}
