/// <summary>
/// 骷髅敌人类
/// 继承自Enemy基类，实现具体的骷髅敌人AI行为
/// 初始化骷髅敌人的所有状态实例，并设置初始状态
/// 作为Enemy基类的具体实现，展示了如何创建特定类型的敌人
/// </summary>
public class Enemy_Skeleton : Enemy, ICounterable
{
    public bool CanBeCountered => canBeStunned;


    /// <summary>
    /// 骷髅敌人初始化
    /// 重写基类的Awake方法，创建骷髅敌人特有的状态实例
    /// 每个状态都传入this引用，让状态能够访问骷髅敌人的属性和方法
    /// </summary>
    protected override void Awake()
    {
        base.Awake();

        // 初始化骷髅敌人的所有状态
        // 每个状态都需要传入敌人引用、状态机引用和对应的动画参数名
        idleState = new Enemy_IdleState(this, stateMachine, "isIdle");
        moveState = new Enemy_MoveState(this, stateMachine, "isMove");
        attackState = new Enemy_AttackState(this, stateMachine, "isAttack");
        battleState = new Enemy_BattleState(this, stateMachine, "isBattle");
        deathState = new Enemy_DeathState(this, stateMachine, "isDead");
        stunnedState = new Enemy_StunnedState(this, stateMachine, "isStunned");

        OnFightState = battleState;
        normalState = idleState;
    }

    /// <summary>
    /// 骷髅敌人启动初始化
    /// 重写基类的Start方法，设置骷髅敌人的初始状态
    /// 将状态机初始化为闲置状态，开始骷髅敌人的AI行为循环
    /// </summary>
    protected override void Start()
    {
        base.Start();

        // 初始化状态机，设置闲置状态为起始状态
        // 骷髅敌人将从闲置状态开始其AI行为
        stateMachine.Initialize(idleState);
    }

    public void HandleCounter()
    {
        if (CanBeCountered)
        {
            stateMachine.ChangeState(stunnedState);

        }
    }
}
