using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private bool isFacingRight;
    private PlayerMovement playerMovement;
    private Rigidbody2D rb;
    private Animator animator;

    private void Awake()
    {
        isFacingRight = true;
        playerMovement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        animator.SetFloat("Speed", Mathf.Abs(playerMovement.moveInput));
        animator.SetBool("IsGrounded", playerMovement.IsGrounded());
        animator.SetFloat("YVelocity", rb.linearVelocity.y);
        animator.SetInteger("JumpCount", playerMovement.JumpCount);

        if (playerMovement.moveInput > 0 && !isFacingRight) Flip();
        else if (playerMovement.moveInput < 0 && isFacingRight) Flip();
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
