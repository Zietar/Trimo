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
    [SerializeField] private float airAcceleration;


    // Jump
    [Header("Jump")]
    [SerializeField] private float jumpingPower;


    // Apex Modifiers
    [Header("Apex Modifiers")]
    private float normalGravity;
    [SerializeField] private float apexThreshold;
    [SerializeField] private float apexGravityMultiplier;
    [SerializeField] private float apexControlMultiplier;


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
        if (context.performed && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
        }

        // Variable Jump Height (zmienna wysokość skoku)
        if (context.canceled && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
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
    }


    private void FixedUpdate()
    {
        ApexGravityModifier();

        HandleMovement();
    }
}
