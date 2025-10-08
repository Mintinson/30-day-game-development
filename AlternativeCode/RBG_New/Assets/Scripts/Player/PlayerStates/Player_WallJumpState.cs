using System.Text.RegularExpressions;
using UnityEngine;

public class Player_WallJumpState : PlayerEntityState
{
    /// <summary>
    /// 墙跳状态构造函数
    /// 初始化墙跳状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isJumpFall"</param>
    public Player_WallJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }
    private float turnCooldownTimer = 0.2f;
    private bool canTurn = false;
    /// <summary>
    /// 进入墙跳状态
    /// 施加墙跳力：水平方向远离墙体，垂直方向向上跳跃
    /// 根据玩家面向方向决定推离方向
    /// </summary>
    public override void Enter()
    {
        base.Enter();

        Debug.Log("Wall Jump Enter with " + player_.faceRight_);

        canTurn = false;
        turnCooldownTimer = 0.2f;
        // 施加墙跳力：
        // 水平方向：如果面向右侧（贴右墙），则向左推离（负方向）
        // 如果面向左侧（贴左墙），则向右推离（正方向）
        // 垂直方向：始终向上跳跃
        player_.SetVelocity(xVel: player_.faceRight_ ? -player_.wallJumpForce.x : player_.wallJumpForce.x,
                           yVel: player_.wallJumpForce.y);

        Debug.Log("Wall Jump Enter with " + player_.faceRight_);
    }

    /// <summary>
    /// 墙跳状态更新
    /// 处理墙跳过程中的状态转换和输入检测
    /// 继承玩家状态的通用逻辑（冲刺输入等）
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 空中攻击输入检测：检测到攻击输入时切换到跳跃攻击状态
        if (player_.inputActions.Player.BasicAttack.WasPerformedThisFrame())
        {
            stateMachine_.ChangeState(player_.jumpAttackState);
        }

        // 下落转换检测：当垂直速度开始向下且不在跳跃攻击状态时，切换到下落状态
        // 类似于普通跳跃状态的转换逻辑
        if (player_.rb.velocity.y < 0 && stateMachine_.currentState != player_.jumpAttackState)
        {
            stateMachine_.ChangeState(player_.fallState);
        }
        
        turnCooldownTimer -= Time.deltaTime;
        if (turnCooldownTimer <= 0)
            canTurn = true;
        if (player_.rb.velocity.y > 0 && stateMachine_.currentState != player_.jumpAttackState && canTurn)
        {
            stateMachine_.ChangeState(player_.fallState);
        }
        // 重新接触墙体检测：如果再次接触墙体，切换回墙滑状态
        // 支持连续墙跳或墙跳后重新贴墙
        if (player_.isTouchingWall)
        {
            stateMachine_.ChangeState(player_.wallSlideState);
        }
    }
}
