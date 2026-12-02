using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    // General
    private Rigidbody2D rb;

    // Move
    [SerializeField] private float moveSpeed;
    private float moveInput;

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
}
