using UnityEngine;
using UnityEngine.InputSystem;

public class player_movement : MonoBehaviour
{
    public float moveSpeed  = 12f;
    public float jumpHeight = 12f;
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.25f, 0.25f);
    public LayerMask groundLayer;

    private Rigidbody2D rb2D;
    private Animator animator;
    private bool isGrounded;

    float horizontalMovement;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2D     = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public void FixedUpdate()
    {
        rb2D.linearVelocity = new Vector2(horizontalMovement * moveSpeed, rb2D.linearVelocity.y);
        rb2D.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateGroundedState();
        CheckFlip();

        animator.SetBool("Grounded", isGrounded);
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (isGrounded) {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpHeight);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
    }

    void UpdateGroundedState()
    {
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0, groundLayer);
    }

    void CheckFlip()
    {
        if (horizontalMovement == 0f) {
            return;
        }

        bool movingRight = horizontalMovement     < 0f;
        bool facingRight = transform.localScale.x > 0f;

        if (movingRight != facingRight) {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed) {
            animator.SetTrigger("Attack");
        }
    }
}
