using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float acceleration = 10f;

    [Header("Salto")]
    public float jumpForce = 12f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float inputX;
    private bool isGrounded;
    private bool wantsJump;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Ensure Rigidbody2D settings suitable for platformer
        rb.gravityScale = Mathf.Max(rb.gravityScale, 1f);
        rb.freezeRotation = true;
    }

    void Update()
    {
        inputX = Input.GetAxisRaw("Horizontal"); // -1,0,1
        if (Input.GetButtonDown("Jump"))
            wantsJump = true;
    }

    void FixedUpdate()
    {
        // Ground check
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
        else
        {
            // fallback: consider grounded if velocity Y is ~0 and there's a collider below (best-effort)
            isGrounded = Mathf.Abs(rb.velocity.y) < 0.01f;
        }

        // Horizontal movement (smooth)
        float targetVelX = inputX * moveSpeed;
        float velX = Mathf.MoveTowards(rb.velocity.x, targetVelX, acceleration * Time.fixedDeltaTime);
        rb.velocity = new Vector2(velX, rb.velocity.y);

        // Jump
        if (wantsJump && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f); // reset Y before jump for consistency
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            wantsJump = false;
        }
        else
        {
            // reset jump if not executed
            wantsJump = false;
        }
    }

    // Optional: simple gizmo for ground check
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
