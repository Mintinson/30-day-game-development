public class Enemy_MoveState : Enemy_GroundedState
{
    /// <summary>
    /// 敌人移动状态构造函数
    /// 初始化移动状态的基本参数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isMove"</param>
    public Enemy_MoveState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 进入移动状态
    /// 检查移动条件，如果遇到障碍则立即翻转方向
    /// 开始播放移动动画
    /// </summary>
    public override void Enter()
    {
        base.Enter();

        // 进入移动状态时检查是否需要翻转
        // 如果不在地面上或碰到墙体，说明前方有障碍，需要翻转
        if (!enemy_.isGrounded || enemy_.isTouchingWall)
        {
            enemy_.Flip();
        }
    }

    /// <summary>
    /// 移动状态更新
    /// 处理敌人的持续移动和障碍检测
    /// 继承地面状态的通用逻辑（玩家检测等）
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 根据面向方向设置移动速度
        // faceRight_为true时向右移动（正方向），false时向左移动（负方向）
        // 保持当前的垂直速度不变（传入null）
        enemy_.SetVelocity(enemy_.moveSpeed * (enemy_.faceRight_ ? 1 : -1), null);

        // 障碍检测：遇到边缘或墙体时停止移动
        // 切换回闲置状态，等待一段时间后会自动重新开始移动（此时会翻转方向）
        if (!enemy_.isGrounded || enemy_.isTouchingWall)
        {
            stateMachine_.ChangeState(enemy_.idleState);
        }
    }

}
