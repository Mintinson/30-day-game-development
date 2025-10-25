using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

/// <summary>
/// 玩家地面状态基类
/// 继承自PlayerEntityState，表示玩家在地面上的所有状态的基类
/// 处理地面状态通用的输入逻辑：跳跃、攻击、下落检测
/// 所有地面相关状态（闲置、移动等）都应继承此类
/// </summary>
public class Player_GroundedState : PlayerEntityState
{
    /// <summary>
    /// 地面状态构造函数
    /// 初始化地面状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public Player_GroundedState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 地面状态更新
    /// 重写基类Update方法，添加地面状态特有的输入处理和状态转换逻辑
    /// 处理：下落检测、跳跃输入、攻击输入
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 下落检测：当垂直速度向下且不在地面时，切换到下落状态
        // 阈值-1.0防止微小的重力影响触发状态切换
        if (player_.rb.velocity.y < -1.0 && !player_.isGrounded)
        {
            stateMachine_.ChangeState(player_.fallState);
        }

        // 跳跃输入处理：检测到跳跃输入时切换到跳跃状态
        if (player_.inputActions.Player.Jump.WasPressedThisFrame())
        {
            stateMachine_.ChangeState(player_.jumpState);
        }

        // 攻击输入处理：检测到攻击输入时切换到基础攻击状态
        if (player_.inputActions.Player.BasicAttack.WasPressedThisFrame())
        {
            stateMachine_.ChangeState(player_.basicAttackState);
        }

        if (player_.inputActions.Player.Counter.WasPressedThisFrame())
        {
            stateMachine_.ChangeState(player_.counterState);
        }
    }
}
