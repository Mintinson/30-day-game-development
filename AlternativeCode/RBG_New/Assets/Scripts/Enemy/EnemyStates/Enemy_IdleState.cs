/// <summary>
/// 敌人闲置状态
/// 继承自Enemy_GroundedState，表示敌人静止待机的状态
/// 在指定时间后自动切换到移动状态，实现敌人的基础巡逻AI
/// 是敌人AI循环的重要组成部分，提供了巡逻间隔的休息时间
/// </summary>
public class Enemy_IdleState : Enemy_GroundedState
{
    /// <summary>
    /// 敌人闲置状态构造函数
    /// 初始化闲置状态的基本参数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isIdle"</param>
    public Enemy_IdleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 进入闲置状态
    /// 设置闲置计时器并停止敌人的移动
    /// 开始播放闲置动画
    /// </summary>
    public override void Enter()
    {
        base.Enter();

        // 设置闲置持续时间计时器
        // 使用敌人配置的闲置持续时间
        startTimer_ = enemy_.idleDuration;

        // 停止敌人的水平移动
        // 保持当前的垂直速度（如重力影响）
        enemy_.SetVelocity(xVel: 0f);
    }

    /// <summary>
    /// 闲置状态更新
    /// 监控闲置计时器，时间到达后切换到移动状态
    /// 继承地面状态的通用逻辑（玩家检测等）
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 检查闲置时间是否结束
        // 时间到达后切换到移动状态，开始巡逻
        if (startTimer_ <= 0f)
        {
            stateMachine_.ChangeState(enemy_.moveState);
        }
    }
}
