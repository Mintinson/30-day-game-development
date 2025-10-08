/// <summary>
/// 状态机管理器
/// 通用的有限状态机实现，用于管理实体的行为状态切换
/// 支持状态的初始化、切换、更新和禁用功能
/// 这是整个游戏状态系统的核心控制器，被所有实体使用
/// </summary>
public class StateMachine
{
    /// <summary>
    /// 当前活动状态
    /// 指向当前正在执行的状态对象
    /// 状态机在任何时刻都只有一个活动状态
    /// </summary>
    public EntityState currentState { get; private set; }

    /// <summary>
    /// 状态切换允许标志
    /// 控制是否允许进行状态切换
    /// false时将阻止所有状态切换请求，用于特殊情况下锁定状态
    /// </summary>
    public bool canChangeState { get; private set; } = true;

    /// <summary>
    /// 初始化状态机
    /// 设置起始状态并调用其Enter方法开始状态机运行
    /// 通常在实体的Start方法中调用
    /// </summary>
    /// <param name="startingState">初始状态，状态机启动后第一个激活的状态</param>
    public void Initialize(EntityState startingState)
    {
        currentState = startingState;
        currentState.Enter();
    }

    /// <summary>
    /// 切换到新状态
    /// 执行完整的状态切换流程：退出当前状态 -> 设置新状态 -> 进入新状态
    /// 如果状态切换被禁用，则忽略切换请求
    /// </summary>
    /// <param name="newState">要切换到的新状态</param>
    public void ChangeState(EntityState newState)
    {
        // 调试日志，用于跟踪状态切换
        //Debug.Log($"--- STATE CHANGE REQUESTED to {newState.GetType().Name} ---");

        // 检查是否允许状态切换
        if (!canChangeState)
            return;

        // 执行状态切换流程
        currentState.Exit();        // 退出当前状态
        currentState = newState;    // 设置新状态
        currentState.Enter();       // 进入新状态

        // 调试日志，确认状态切换完成
        //Debug.Log($"--- STATE CHANGE COMPLETED to {newState.GetType().Name} ---");
    }

    /// <summary>
    /// 更新当前状态
    /// 调用当前活动状态的Update方法执行状态逻辑
    /// 通常在实体的Update方法中每帧调用
    /// </summary>
    public void UpdateCurrentState()
    {
        currentState.Update();
    }

    /// <summary>
    /// 关闭状态机
    /// 禁用状态切换功能，锁定在当前状态
    /// 用于特殊情况，如实体死亡后禁止状态变化
    /// </summary>
    public void SwitchOffStateMachine() => canChangeState = false;
}
