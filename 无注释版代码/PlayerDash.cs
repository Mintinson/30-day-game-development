using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    [SerializeField] private float dashSpeed = 14f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    private float dirX = 0f;
    private bool isDashing = false;
    private float dashEndTime = 0f;
    private float nextDashTime = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        dirX = Input.GetAxisRaw("Horizontal");
        HandleDash();
    }

    private void HandleDash()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && Time.time > nextDashTime)
        {
            StartDash();
        }

        if (isDashing && Time.time > dashEndTime)
        {
            EndDash();
        }
    }

    private void StartDash()
    {
        isDashing = true;
        dashEndTime = Time.time + dashDuration;
        nextDashTime = Time.time + dashCooldown;
        float dashDirection = dirX != 0 ? Mathf.Sign(dirX) : (sprite.flipX ? -1 : 1);
        rb.velocity = new Vector2(dashDirection * dashSpeed, 0);
    }

    private void EndDash()
    {
        isDashing = false;
    }

    public bool IsDashing()
    {
        return isDashing;
    }

    public float GetDashCooldownRemaining()
    {
        return Mathf.Max(0f, nextDashTime - Time.time);
    }

    public void ForceStopDash()
    {
        if (isDashing)
        {
            EndDash();
        }
    }
}