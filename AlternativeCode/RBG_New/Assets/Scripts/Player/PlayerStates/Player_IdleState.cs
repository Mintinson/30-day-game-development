/// <summary>
/// 玩家闲置状态
/// 继承自Player_GroundedState，表示玩家站立不动的状态
/// 处理从闲置到移动状态的转换，是玩家的默认地面状态
/// 在此状态下玩家速度为零，可以接收移动输入并切换到移动状态
/// </summary>
public class Player_IdleState : Player_GroundedState
{
    /// <summary>
    /// 闲置状态构造函数
    /// 初始化闲置状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="stateName_">动画状态名称，通常为"isIdle"</param>
    public Player_IdleState(Player player, StateMachine stateMachine, string stateName_)
        : base(player, stateMachine, stateName_)
    {
    }

    /// <summary>
    /// 进入闲置状态
    /// 停止玩家的水平移动，设置速度为零
    /// 触发闲置动画的播放
    /// </summary>
    public override void Enter()
    {
        base.Enter();

        // 进入闲置状态时停止水平移动
        // 保持当前的垂直速度（如重力影响）
        player_.SetVelocity(xVel: 0.0f);
    }

    /// <summary>
    /// 闲置状态更新
    /// 检测移动输入，如果有水平输入则切换到移动状态
    /// 继承地面状态的通用逻辑（跳跃、攻击等输入处理）
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 检测水平移动输入
        // 如果有任何水平输入（左或右），立即切换到移动状态
        if (player_.movementInput.x != 0)
        {
            stateMachine_.ChangeState(player_.moveState);
        }
    }
}
