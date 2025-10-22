using UnityEngine;

public class Player_JumpState : Player_AirState
{
    private PlayerSound playerSound;  // 用于播放跳跃音效
    private bool jumping;   //设置是否处于跳跃状态，主要用于实现长按跳跃键能跳的更高的功能 
    private float extraJumpForce = 15f;      // 按住跳跃时，每帧追加的速度
    private float maxJumpVelocity = 20f;     // 最大允许的跳跃速度（防止无限上升）
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        // 从 Player 对象上获取 PlayerSound 组件
        playerSound = player.GetComponent<PlayerSound>();
    }
    public override void Enter()
    {
        base.Enter();
        if (playerSound != null)
        {
            playerSound.PlayJumpSound(); // 播放跳跃音效
        }
        jumping = true;    //进入跳跃状态设置为true

        player_.SetVelocity(yVel: player_.jumpForce);
    }
    public override void Update()
    {
        base.Update();
        // ======================
        // ✅ 按住跳跃键跳得更高逻辑
        // ======================

        // 只有在跳跃上升阶段（y 速度 > 0），并且玩家按住跳跃键时，才追加速度
        if (jumping && player_.rb.velocity.y > 0 &&
            player_.inputActions.Player.Jump.IsPressed()) // ✅ 使用新 Input System 检测是否按住
        {
            // 追加一个额外的向上速度（每帧叠加，直到松开或达到最大值）
            float newVelocityY = player_.rb.velocity.y + extraJumpForce * Time.deltaTime;

            // 限制最大跳跃速度
            newVelocityY = Mathf.Min(newVelocityY, maxJumpVelocity);

            // 直接设置 Y 速度（推荐，避免累加误差）
            player_.rb.velocity = new Vector2(player_.rb.velocity.x, newVelocityY);

            // Debug.Log("🔼 按住跳跃中，当前 Y 速度 = " + newVelocityY);
        }

        // =========================
        // 松开跳跃键时，停止“按住跳更高”
        // =========================
        if (player_.inputActions.Player.Jump.WasReleasedThisFrame())
        {
            jumping = false;
            // 注意：我们不直接修改速度，只是标记为不再追加
        }
        // prevent enter falling state if we are in jump attack state
        if (player_.rb.velocity.y < -0.1f && stateMachine_.currentState != player_.jumpAttackState)
        {
            stateMachine_.ChangeState(player_.fallState);
        }
    }
}
