
using UnityEngine;
public class Player_JumpAttackState : PlayerEntityState
{
    private PlayerSound playerSound; // 用于播放攻击音效
    /// <summary>
    /// 地面接触标志
    /// 标记是否已经接触地面，用于防止重复触发着陆逻辑
    /// </summary>
    //private bool isTouchingGround;

    /// <summary>
    /// 跳跃攻击状态构造函数
    /// 初始化跳跃攻击状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isJumpAttack"</param>
    public Player_JumpAttackState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName) {
        playerSound = player.GetComponent<PlayerSound>();
    }

    /// <summary>
    /// 进入跳跃攻击状态
    /// 重置地面接触状态，施加跳跃攻击速度
    /// 开始播放跳跃攻击动画
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        if (playerSound != null)
        {
            playerSound.PlayAttackSound(); // 播放攻击音效
        }
        else
        {
            Debug.Log("未检测到音效");
        }
            // 重置地面接触标志，准备检测新的着陆
            //isTouchingGround = false;

            // 施加跳跃攻击速度：
            // 水平分量：根据面向方向决定攻击方向
            // 垂直分量：通常为负值，实现向下冲击效果
            //player_.SetVelocity(
            //player_.jumpAttackVelocity.x * (player_.faceRight_ ? 1 : -1),
            //    player_.jumpAttackVelocity.y
            //);
            player_.AddVelocity(
                player_.jumpAttackVelocityDelta.x * (player_.faceRight_ ? 1 : -1),
                player_.jumpAttackVelocityDelta.y

            //player_.jumpAttackVelocity.y
            );
    }

    /// <summary>
    /// 跳跃攻击状态更新
    /// 处理着陆检测、着陆动画触发和状态转换
    /// 继承玩家状态的通用逻辑（冲刺输入等）
    /// </summary>
    public override void Update()
    {
        base.Update();

        //// 着陆检测：检测到地面接触且之前未接触时
        //if (player_.isGrounded && !isTouchingGround)
        //{
        //    // 标记已着陆，防止重复触发
        //    isTouchingGround = true;

        //    // 触发着陆攻击动画
        //    // 这通常会播放地面冲击效果和攻击判定
        //    animator_.SetTrigger("JumpAttackTrigger");

        //    // 停止水平移动，着陆后保持位置
        //    player_.SetVelocity(xVel: 0);
        //}

        //// 着陆动画完成检测：已着陆且收到动画触发事件时
        //if (isTouchingGround && triggerCalled_)
        //{
        //    // 跳跃攻击完成，返回闲置状态
        //    stateMachine_.ChangeState(player_.idleState);
        //}

        if (triggerCalled_)
        {
            stateMachine_.ChangeState(player_.fallState);
        }
    }
}
