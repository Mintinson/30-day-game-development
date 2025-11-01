public class Enemy_GroundedState : EnemyEntityState
{
    /// <summary>
    /// 敌人地面状态构造函数
    /// 初始化地面状态的基本参数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public Enemy_GroundedState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 地面状态更新
    /// 重写基类Update方法，添加地面状态特有的AI逻辑
    /// 主要处理玩家检测和战斗状态的自动切换
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 玩家检测逻辑
        // 如果检测到玩家，立即切换到战斗状态
        // 这是敌人AI的核心反应机制，从被动巡逻转为主动追击
        if (enemy_.GetPlayerTransformInCircle())
        {
            stateMachine_.ChangeState(enemy_.battleState);
        }
    }
}
