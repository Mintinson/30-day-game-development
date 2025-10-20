/// <summary>
/// 玩家冲刺状态
/// 继承自PlayerEntityState，处理玩家的快速位移技能
/// 提供短距离高速移动，暂时禁用重力影响
/// 冲刺结束后根据地面状态切换到相应状态
/// </summary>
public class Player_DashState : PlayerEntityState
{
    private PlayerSound playerSound; // 用于播放冲刺音效
    /// <summary>
    /// 原始重力缩放值
    /// 保存进入冲刺前的重力设置，用于退出时恢复
    /// </summary>
    private float oldGravityScale_;

    /// <summary>
    /// 冲刺状态构造函数
    /// 初始化冲刺状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isDash"</param>
    public Player_DashState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        // 从 Player 对象上获取 PlayerSound 组件
        playerSound = player.GetComponent<PlayerSound>();
    }

    /// <summary>
    /// 进入冲刺状态
    /// 设置冲刺持续时间，保存并禁用重力影响
    /// 开始播放冲刺动画
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        if (playerSound != null)
        {
            playerSound.PlayDashSound(); // 播放冲刺音效
        }
        // 设置冲刺持续时间计时器
        startTimer_ = player_.dashDuration;

        // 保存原始重力值并暂时禁用重力
        // 这样可以实现水平直线冲刺，不受重力下拉影响
        oldGravityScale_ = player_.rb.gravityScale;
        player_.rb.gravityScale = 0.0f;
    }

    /// <summary>
    /// 冲刺状态更新
    /// 处理冲刺移动和状态结束检测
    /// 冲刺期间以固定速度水平移动
    /// </summary>
    public override void Update()
    {
        base.Update();

        skillManager_.dash.OnStartEffect();

        //player_.playerVFX_.DoImageEchoEffect(player_.dashDuration);


        // 设置冲刺速度：根据面向方向以冲刺速度移动，垂直速度为0
        // 确保冲刺是纯水平移动，不受其他力影响
        player_.SetVelocity(player_.dashSpeed * (player_.faceRight_ ? 1 : -1), 0);

        // 检查冲刺时间是否结束
        if (startTimer_ < 0)
        {
            // 根据地面状态决定下一个状态
            if (player_.isGrounded)
                stateMachine_.ChangeState(player_.idleState);  // 在地面则进入闲置状态
            else
                stateMachine_.ChangeState(player_.fallState);  // 在空中则进入下落状态
        }
    }

    /// <summary>
    /// 退出冲刺状态
    /// 停止移动，恢复重力设置
    /// 确保状态切换后物理表现正常
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 停止所有移动
        player_.SetVelocity(0, 0);

        // 恢复原始重力设置
        // 让玩家重新受到重力影响
        player_.rb.gravityScale = oldGravityScale_;
    }
}
