using UnityEngine;

/// <summary>
/// 玩家基础攻击状态
/// 继承自PlayerEntityState，处理玩家的地面连击攻击系统
/// 实现多段连击、攻击队列、攻击位移等复杂攻击机制
/// 支持连击窗口管理和攻击动画的精确控制
/// </summary>
public class Player_BasicAttackState : PlayerEntityState
{
    private PlayerSound playerSound; // 用于播放攻击音效
    #region 攻击系统变量
    /// <summary>
    /// 攻击持续时间
    /// 单次攻击动作中位移效果的持续时间
    /// </summary>
    private float attackDuration_ = 0.1f;

    /// <summary>
    /// 连击索引
    /// 当前连击的段数索引（0, 1, 2...）
    /// 用于确定使用哪个攻击速度和动画
    /// </summary>
    private int comboIndex_ = 0;

    /// <summary>
    /// 最大连击数
    /// 从Player类获取的连击上限，确保连击不会超出范围
    /// </summary>
    private readonly int maxCombo;

    /// <summary>
    /// 上次攻击时间
    /// 记录最后一次攻击的时间，用于连击窗口计算
    /// </summary>
    private float lastAttackTime_;

    /// <summary>
    /// 连击攻击队列标志
    /// 标记是否有攻击输入在队列中等待执行
    /// 用于实现流畅的连击输入缓冲
    /// </summary>
    private bool comboAttackQueued_ = false;
    #endregion

    /// <summary>
    /// 基础攻击状态构造函数
    /// 初始化攻击状态并获取最大连击数配置
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isBasicAttack"</param>
    public Player_BasicAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        maxCombo = Player.MaxCombo;
        // 从 Player 对象上获取 PlayerSound 组件
        playerSound = player.GetComponent<PlayerSound>();
    }

    /// <summary>
    /// 进入攻击状态
    /// 重置攻击队列，处理连击逻辑，设置动画参数并生成攻击位移
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        if (playerSound != null)
        {
            playerSound.PlayAttackSound(); // 播放攻击音效
        }
        // 重置攻击队列标志
        comboAttackQueued_ = false;

        // 处理连击计数和重置逻辑
        HandleCombo();

        SyncAttackSpeed();

        // 设置当前连击段数的动画参数
        animator_.SetInteger("basicAttackIndex", comboIndex_);

        // 生成对应连击段数的攻击位移
        GenerateAttackVelocity();

        //startTimer_ = time  // 注释的计时器设置
    }

    /// <summary>
    /// 攻击状态更新
    /// 处理攻击位移衰减、输入检测和状态转换
    /// 继承玩家状态的通用逻辑（冲刺输入等）
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 处理攻击位移的时间衰减
        HandleAttackVelocity();

        // 检测连击输入并加入队列
        if (player_.inputActions.Player.BasicAttack.WasPressedThisFrame())
        {
            ComboQueue();
        }

        // 检查动画触发事件（通常在攻击动画结束时触发）
        if (triggerCalled_)
        {
            if (comboAttackQueued_)
            {
                // 有队列攻击：关闭当前动画，延迟进入下一段攻击
                animator_.SetBool(animBoolName_, false);
                player_.EnterAttackStateWithDelay();
            }
            else
            {
                // 无队列攻击：返回闲置状态
                stateMachine_.ChangeState(player_.idleState);
            }
            // 注释的地面检测逻辑
            //if (player_.isGrounded)
            //else
            //    stateMachine_.ChangeState(player_.fallState);
        }
    }

    /// <summary>
    /// 连击输入队列处理
    /// 检查是否可以进行下一段连击，如果可以则标记队列攻击
    /// </summary>
    private void ComboQueue()
    {
        // 只有在未达到最大连击数时才能队列下一段攻击
        if (comboIndex_ < maxCombo - 1)
            comboAttackQueued_ = true;
    }

    /// <summary>
    /// 退出攻击状态
    /// 记录攻击时间并增加连击索引，为下次攻击做准备
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 记录这次攻击的时间，用于连击窗口计算
        lastAttackTime_ = Time.time;

        // 增加连击索引，准备下一段连击
        comboIndex_++;
    }

    /// <summary>
    /// 生成攻击位移速度
    /// 根据当前连击段数设置对应的攻击位移效果
    /// </summary>
    private void GenerateAttackVelocity()
    {
        // 设置攻击位移持续时间
        attackDuration_ = player_.attackDuration;

        // 根据连击索引和面向方向设置攻击位移速度
        player_.SetVelocity(player_.attackVelocities[comboIndex_].x * (player_.faceRight_ ? 1 : -1),
                           player_.attackVelocities[comboIndex_].y);
    }

    /// <summary>
    /// 处理攻击位移速度衰减
    /// 在攻击持续时间结束后停止位移，避免过度滑行
    /// </summary>
    private void HandleAttackVelocity()
    {
        attackDuration_ -= Time.deltaTime;

        // 攻击位移时间结束后停止水平移动
        if (attackDuration_ < 0)
            player_.SetVelocity(xVel: 0);
    }

    /// <summary>
    /// 处理连击系统逻辑
    /// 检查连击窗口时间，超时则重置连击；连击数超限也重置
    /// </summary>
    private void HandleCombo()
    {
        // 连击窗口超时检测：如果距离上次攻击时间过长，重置连击
        if (Time.time > lastAttackTime_ + player_.attackComboWindow)
            comboIndex_ = 0; // 重置连击计数

        // 连击数超限检测：如果连击数达到上限，重置连击
        if (comboIndex_ >= maxCombo)
            comboIndex_ = 0; // 重置连击计数
    }
}
