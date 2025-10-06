using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private BoxCollider2D coll;
    private SpriteRenderer sprite;
    private Animator anim;
    private float nextFootstepTime;
    private bool jumping;
    private float jumpTimer = 0.5f;

    [SerializeField] private LayerMask jumpableGround;

    private float dirX = 0f;
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 7f;

    private enum MovementState { idle, walking, jumping, falling }
    MovementState state = MovementState.idle;

    [SerializeField] private AudioSource walkSoundEffect;
    [SerializeField] private AudioSource jumpSoundEffect;
    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        walk();
        Jump();
        UpdateAnimationState();
    }

    private void UpdateAnimationState()
    {       
        if (dirX > 0f)
        {
            if (IsGrounded())
            {
                state = MovementState.walking;
            }
            sprite.flipX = false;
        }
        else if (dirX < 0f)
        {
            if (IsGrounded())
            {
                state = MovementState.walking;
            }
            sprite.flipX = true;
        }
        else if(dirX == 0f && IsGrounded())
        {
            state = MovementState.idle;
        }
        
        if (rb.velocity.y > 0.2f)
        {
            state = MovementState.jumping;
        }
        else if (rb.velocity.y < -0.2f)
        {
            state = MovementState.falling;
        }

        anim.SetInteger("state", (int)state);
    }

    private void walk()
    {
        dirX = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(dirX * moveSpeed, rb.velocity.y);
        if (Mathf.Abs(dirX) > 0.1f && Time.time >= nextFootstepTime && IsGrounded())
        {
            walkSoundEffect.Play();
            nextFootstepTime = Time.time + 0.3f;
        }
        if (rb.velocity.y != 0 && IsGrounded() && dirX == 0 && jumping == false)
        {
            rb.velocity = new Vector2(0, 0);
        }
    }

    private void Jump()
    {
        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            jumping = true;
            jumpSoundEffect.Play();
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
        if (Input.GetButton("Jump") && jumping && rb.velocity.y > 0)
        {
            rb.velocity += Vector2.up * (jumpForce * 0.5f) * Time.deltaTime;
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Min(rb.velocity.y, jumpForce * 1.5f));
        }
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.down * Physics2D.gravity.magnitude * 0.5f * Time.deltaTime;
        }
        if (Input.GetButtonUp("Jump"))
        {
            jumping = false;
        }
    }

    private void JumpClock()
    {
        if (jumping)
        {
            jumpTimer -= Time.deltaTime;
            if (jumpTimer <= 0)
            {
                jumping = false;
            }
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }
    void OnDrawGizmos()
    {
        coll = GetComponent<BoxCollider2D>();
        Gizmos.color = Color.red;
        Gizmos.DrawRay(coll.bounds.center, Vector2.down * (coll.bounds.extents.y + 0.1f));
    }
}