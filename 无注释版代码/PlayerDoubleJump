using UnityEngine;

public class SimpleDoubleJump : MonoBehaviour
{
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float doubleJumpForce = 6f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private BoxCollider2D coll;
    private bool hasDoubleJump = false;
    private bool isGrounded = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
    }

    private void Update()
    { 
        isGrounded = Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);

        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                Jump(jumpForce);
                hasDoubleJump = true; 
            }
            else if (hasDoubleJump)
            {
                Jump(doubleJumpForce);
                hasDoubleJump = false; 
            }
        }

        if (isGrounded && rb.velocity.y <= 0)
        {
            hasDoubleJump = false;
        }
    }

    private void Jump(float force)
    {
        rb.velocity = new Vector2(rb.velocity.x, force);
    }
}