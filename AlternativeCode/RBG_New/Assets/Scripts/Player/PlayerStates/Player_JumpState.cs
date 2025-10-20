using UnityEngine;

public class Player_JumpState : Player_AirState
{
    private PlayerSound playerSound;  // 用于播放跳跃音效
    private bool jumping;   //设置是否处于跳跃状态，主要用于实现长按跳跃键能跳的更高的功能 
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
        //实现长按跳跃更高功能（这里使用了旧输入系统）
        if (Input.GetButton("Jump") && jumping && player_.rb.velocity.y > 0)
        {
            player_.rb.velocity += Vector2.up * (player_.jumpForce * 2f) * Time.deltaTime;
            player_.rb.velocity = new Vector2(player_.rb.velocity.x, Mathf.Min(player_.rb.velocity.y, player_.jumpForce * 2.5f));
        }
        //松开跳跃键将跳跃状态设置为false（但不退出跳跃状态动画）
        if (Input.GetButtonUp("Jump"))
        {
            jumping = false;
        }
        // prevent enter falling state if we are in jump attack state
        if (player_.rb.velocity.y < -0.1f && stateMachine_.currentState != player_.jumpAttackState)
        {
            stateMachine_.ChangeState(player_.fallState);
        }
    }
}
