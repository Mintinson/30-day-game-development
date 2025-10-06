/// <summary>
/// 玩家墙体滑行状态
/// 继承自PlayerEntityState，处理玩家贴墙缓慢下滑的行为
/// 提供墙跳的准备状态，支持控制下滑速度和方向翻转
/// 是实现墙跳机制的重要中间状态
/// </summary>
public class Player_WallSlideState : PlayerEntityState
{
    /// <summary>
    /// 墙滑状态构造函数
    /// 初始化墙滑状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isWallSlide"</param>
    public Player_WallSlideState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 墙滑状态更新
    /// 处理墙滑移动、状态转换和输入检测
    /// 继承玩家状态的通用逻辑（冲刺输入等）
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 处理墙滑移动逻辑
        HandleWallSlide();

        // 脱离墙体检测：如果不再接触墙体，切换到下落状态
        if (!player_.isTouchingWall)
        {
            stateMachine_.ChangeState(player_.fallState);
        }
        // 着陆检测：如果接触到地面，切换到闲置状态并调整面向方向
        else if (player_.isGrounded)
        {
            stateMachine_.ChangeState(player_.idleState);
            // 着陆后翻转面向方向，准备离开墙体
            //if (player_.faceRight_ ^ player_.movementInput.x > 0)
            player_.Flip();
        }

        // 墙跳输入检测：检测到跳跃输入时切换到墙跳状态
        if (player_.inputActions.Player.Jump.WasPerformedThisFrame())
        {
            stateMachine_.ChangeState(player_.wallJumpState);
        }
    }

    /// <summary>
    /// 处理墙体滑行移动
    /// 根据玩家输入控制墙滑的速度和行为
    /// 支持快速下滑和阻尼下滑两种模式
    /// </summary>
    private void HandleWallSlide()
    {
        // 检查玩家是否输入向下移动
        if (player_.movementInput.y < 0)
        {
            // 快速下滑：玩家主动向下时，以正常移动速度下滑
            // 只设置水平速度，让重力自然控制垂直下落
            player_.SetVelocity(player_.movementInput.x * player_.moveSpeed);
        }
        else
        {
            // 阻尼下滑：应用墙体阻尼效果，减缓下滑速度
            // 水平移动保持正常，垂直速度应用阻尼系数
            player_.SetVelocity(xVel: player_.movementInput.x * player_.moveSpeed,
                               yVel: player_.rb.velocity.y * player_.wallDamping);
        }
    }
}
