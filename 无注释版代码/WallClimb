using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class WallClimb : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float climbSpeed = 4f;
    [SerializeField] private float slideSpeed = 2f;
    [SerializeField] private float wallStickTime = 0.25f;
    [SerializeField] private float wallCheckDistance = 0.6f;
    [SerializeField] private LayerMask wallLayer;

    [Header("Jump")]
    [SerializeField] private float wallJumpForce = 12f;
    [SerializeField] private float wallJumpPushForce = 8f;
    [SerializeField] private float wallJumpControlDelay = 0.2f;
    [SerializeField] private Vector2 wallJumpAngle = new Vector2(1f, 2f);

    [Header("Effects")]
    [SerializeField] private ParticleSystem wallSlideParticles;
    [SerializeField] private ParticleSystem wallJumpParticles;
    [SerializeField] private float particleEmissionRate = 10f;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private CapsuleCollider2D coll;
    private float inputVertical;
    private float inputHorizontal;
    private bool isWallSliding;
    private bool isWallClimbing;
    private int wallDirection;
    private float wallStickCounter;
    private float wallJumpControlTimer;
    private float particleEmissionCounter;

    private const string WallSlideParam = "WallSlide";
    private const string WallClimbParam = "WallClimb";
    private const string WallJumpParam = "WallJump";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<CapsuleCollider2D>();
    }

    private void Update()
    {
        GetInput();
        CheckWall();
        HandleWallSlide();
        HandleWallClimb();
        HandleWallJump();
        UpdateAnimations();
        HandleParticles();
    }

    private void FixedUpdate()
    {
        ApplyWallMovement();
    }

    private void GetInput()
    {
        inputVertical = Input.GetAxisRaw("Vertical");
        inputHorizontal = Input.GetAxisRaw("Horizontal");
    }

    private void CheckWall()
    {
        wallDirection = 0;

        if (Physics2D.Raycast(coll.bounds.center, Vector2.right, coll.bounds.extents.x + wallCheckDistance, wallLayer))
        {
            wallDirection = 1;
        }
        else if (Physics2D.Raycast(coll.bounds.center, Vector2.left, coll.bounds.extents.x + wallCheckDistance, wallLayer))
        {
            wallDirection = -1;
        }

        if (wallDirection != 0)
        {
            wallStickCounter = wallStickTime;
        }
        else
        {
            wallStickCounter -= Time.deltaTime;
        }
    }

    private void HandleWallSlide()
    {
        bool shouldSlide = wallDirection != 0 &&
                          rb.velocity.y < 0 &&
                          inputHorizontal == wallDirection;

        if (shouldSlide)
        {
            isWallSliding = true;
            isWallClimbing = false;
        }
        else
        {
            isWallSliding = false;
        }
    }

    private void HandleWallClimb()
    {
        if (wallDirection != 0 && Mathf.Abs(inputVertical) > 0.1f)
        {
            isWallClimbing = true;
            isWallSliding = false;
        }
        else
        {
            isWallClimbing = false;
        }
    }

    private void HandleWallJump()
    {
        if (Input.GetButtonDown("Jump") && (wallDirection != 0 || wallStickCounter > 0))
        {
            Vector2 jumpDir = new Vector2(-wallDirection * wallJumpAngle.x, wallJumpAngle.y).normalized;

            rb.velocity = Vector2.zero;
            rb.AddForce(jumpDir * wallJumpForce, ForceMode2D.Impulse);

            if (wallDirection != 0)
            {
                rb.AddForce(new Vector2(-wallDirection * wallJumpPushForce, 0), ForceMode2D.Impulse);
            }

            wallJumpControlTimer = wallJumpControlDelay;

            animator.SetTrigger(WallJumpParam);
            if (wallJumpParticles != null)
            {
                wallJumpParticles.Play();
            }

            isWallSliding = false;
            isWallClimbing = false;
            wallStickCounter = 0;
        }
    }

    private void ApplyWallMovement()
    {
        if (wallJumpControlTimer > 0)
        {
            wallJumpControlTimer -= Time.deltaTime;
            return;
        }

        if (isWallClimbing)
        {
            rb.gravityScale = 0;
            rb.velocity = new Vector2(rb.velocity.x, inputVertical * climbSpeed);
        }
        else if (isWallSliding)
        {
            rb.gravityScale = 0.2f;
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -slideSpeed));
        }
        else
        {
            rb.gravityScale = 1f;
        }
    }

    private void UpdateAnimations()
    {
        animator.SetBool(WallSlideParam, isWallSliding);
        animator.SetBool(WallClimbParam, isWallClimbing);

        if (wallDirection != 0)
        {
            spriteRenderer.flipX = wallDirection == -1;
        }
    }

    private void HandleParticles()
    {
        if (wallSlideParticles == null) return;

        if (isWallSliding)
        {
            particleEmissionCounter += Time.deltaTime;
            if (particleEmissionCounter >= 1f / particleEmissionRate)
            {
                wallSlideParticles.Emit(1);
                particleEmissionCounter = 0;
            }
        }
        else
        {
            particleEmissionCounter = 0;
        }
    }

    private void OnDrawGizmos()
    {
        if (coll == null) return;

        Gizmos.color = Color.cyan;
        Vector3 center = coll.bounds.center;
        float extent = coll.bounds.extents.x + wallCheckDistance;

        Gizmos.DrawLine(center, center + Vector3.right * extent);
        Gizmos.DrawLine(center, center + Vector3.left * extent);
    }
}