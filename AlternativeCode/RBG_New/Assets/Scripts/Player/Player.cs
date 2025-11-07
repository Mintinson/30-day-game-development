using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.RuleTile.TilingRuleOutput;

/// <summary>
/// 玩家控制器类 - 继承自Entity基类
/// 管理玩家的所有状态、输入处理、移动、攻击和死亡逻辑
/// 这是玩家系统的核心控制器，协调各个玩家状态的切换和执行
/// 与输入系统、状态机系统、动画系统紧密配合工作
/// </summary>
public class Player : Entity
{
    private UI ui_;
    public Entity_Health health;

    public Player_SkillManager skillManager { get; private set; }

    public Player_VFX playerVFX_ { get; private set; }

    public bool hasJumpAttacked { get; private set; } = false; // 标记是否已经执行过跳跃攻击

    #region 静态事件
    public static Player instance;
    /// <summary>
    /// 玩家死亡事件
    /// 当玩家死亡时触发，供其他系统（如UI、游戏管理器等）订阅和响应
    /// </summary>
    public static event Action OnPlayerDeath;
    #endregion

    #region 玩家状态集合
    /// <summary>
    /// 玩家闲置状态 - 站立不动时的状态
    /// 处理从闲置到其他状态的转换逻辑
    /// </summary>
    public Player_IdleState idleState { get; private set; }

    /// <summary>
    /// 玩家移动状态 - 在地面行走/奔跑时的状态
    /// 处理水平移动和移动动画
    /// </summary>
    public Player_MoveState moveState { get; private set; }

    /// <summary>
    /// 玩家冲刺状态 - 快速位移技能状态
    /// 提供短距离快速移动能力，通常有冷却时间
    /// </summary>
    public Player_DashState dashState { get; private set; }

    /// <summary>
    /// 玩家跳跃状态 - 向上跳跃时的状态
    /// 处理跳跃初始力的施加和跳跃动画
    /// </summary>
    public Player_JumpState jumpState { get; private set; }

    /// <summary>
    /// 玩家下落状态 - 在空中下落时的状态
    /// 处理重力下落和着陆检测
    /// </summary>
    public Player_FallState fallState { get; private set; }

    /// <summary>
    /// 玩家墙体滑行状态 - 贴着墙体缓慢下滑的状态
    /// 提供墙跳的准备状态，减缓下落速度
    /// </summary>
    public Player_WallSlideState wallSlideState { get; private set; }

    /// <summary>
    /// 玩家墙跳状态 - 从墙体推离跳跃的状态
    /// 允许玩家利用墙体进行二段跳或攀爬
    /// </summary>
    public Player_WallJumpState wallJumpState { get; private set; }

    /// <summary>
    /// 玩家基础攻击状态 - 普通攻击连击状态
    /// 处理多段连击攻击逻辑和攻击动画
    /// </summary>
    public Player_BasicAttackState basicAttackState { get; private set; }

    /// <summary>
    /// 玩家跳跃攻击状态 - 空中攻击状态
    /// 在空中时执行的特殊攻击，通常有下压效果
    /// </summary>
    public Player_JumpAttackState jumpAttackState { get; private set; }

    /// <summary>
    /// 玩家死亡状态 - 生命值为0时的状态
    /// 处理死亡动画、输入禁用和重生逻辑
    /// </summary>
    public Player_DeathState deathState { get; private set; }

    /// <summary>
    /// 玩家试图反击状态 - 敌人攻击时的反击准备状态
    /// </summary>
    public Player_CounterState counterState { get; private set; }

    /// <summary>
    /// 玩家反击成功进入的状态
    /// </summary>
    public Player_CounterPerformState counterPerformState { get; private set; }

    /// <summary>
    /// 玩家进入爬绳状态
    /// </summary>
    public ClimbingRopeState climbingRopeState { get; private set; }


    #endregion

    #region 输入系统
    /// <summary>
    /// 玩家输入动作集合
    /// 基于Unity Input System的输入处理器
    /// 管理所有玩家输入（移动、跳跃、攻击、冲刺等）
    /// </summary>
    public PlayerInputSet inputActions { get; private set; }

    /// <summary>
    /// 移动输入向量
    /// 从输入系统获取的标准化移动方向
    /// X分量：水平移动（-1到1），Y分量：垂直输入（用于爬梯等）
    /// </summary>
    public Vector2 movementInput { get; private set; }
    #endregion

    #region 攻击系统配置
    [Header("攻击系统配置")]
    /// <summary>
    /// 最大连击数
    /// 定义基础攻击的最大连击段数，目前支持3段连击
    /// </summary>
    public const int MaxCombo = 3;

    /// <summary>
    /// 攻击速度数组
    /// 每段连击对应的移动速度，用于攻击时的位移效果
    /// 数组长度应与MaxCombo保持一致
    /// </summary>
    public Vector2[] attackVelocities = new Vector2[MaxCombo];

    /// <summary>
    /// 攻击持续时间
    /// 单次攻击动作的基础持续时间（秒）
    /// </summary>
    public float attackDuration = 0.1f;

    /// <summary>
    /// 连击窗口时间
    /// 在此时间内可以继续下一段连击，超时则重置连击
    /// </summary>
    public float attackComboWindow = 1.0f;

    /// <summary>
    /// 跳跃攻击速度
    /// 执行跳跃攻击时施加的速度向量
    /// 通常包含向下的分量以实现下压攻击效果
    /// </summary>
    public Vector2 jumpAttackVelocity;
    public Vector2 jumpAttackVelocityDelta;

    /// <summary>
    /// 攻击队列协程引用
    /// 用于延迟处理攻击输入，避免输入丢失
    /// </summary>
    private Coroutine queueAttackCo;
    #endregion

    #region 移动系统配置
    [Header("移动系统配置")]
    /// <summary>
    /// 移动速度
    /// 玩家在地面的基础移动速度（单位/秒）
    /// </summary>
    public float moveSpeed = 5.0f;

    /// <summary>
    /// 跳跃力度
    /// 玩家跳跃时施加的向上力度
    /// 影响跳跃高度和跳跃感觉
    /// </summary>
    public float jumpForce = 8.0f;

    /// <summary>
    /// 空中阻力系数
    /// 在空中时的移动控制衰减系数
    /// 范围0-1，值越小空中控制越弱，模拟真实的空中阻力
    /// </summary>
    [Range(0f, 1.0f)]
    public float airDragCoeff = 0.8f;

    /// <summary>
    /// 冲刺速度
    /// 执行冲刺时的移动速度
    /// 通常远大于普通移动速度
    /// </summary>
    public float dashSpeed = 10.0f;

    /// <summary>
    /// 冲刺持续时间
    /// 单次冲刺的持续时间（秒）
    /// 影响冲刺距离和冲刺感觉
    /// </summary>
    public float dashDuration = 0.2f;

    public float dashCooldownTime = 0.3f;
    #endregion

    //#region 反击系统配置
    //[Header("反击系统配置")]
    //public float counterDuration = 0.5f;
    //#endregion

    /// <summary>
    /// 玩家初始化
    /// 创建输入系统实例和所有玩家状态实例
    /// 每个状态都需要传入玩家引用、状态机引用和对应的动画参数名
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        ui_ = FindAnyObjectByType<UI>();
        health = GetComponent<Entity_Health>();
        skillManager = GetComponent<Player_SkillManager>();
        playerVFX_ = GetComponent<Player_VFX>();

        // 初始化输入系统
        inputActions = new PlayerInputSet();

        // 初始化所有玩家状态
        idleState = new Player_IdleState(this, stateMachine, "isIdle");
        moveState = new Player_MoveState(this, stateMachine, "isMove");
        dashState = new Player_DashState(this, stateMachine, "isDash");
        jumpState = new Player_JumpState(this, stateMachine, "isJumpFall");
        fallState = new Player_FallState(this, stateMachine, "isJumpFall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "isWallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "isJumpFall");
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "isBasicAttack");
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "isJumpAttack");
        deathState = new Player_DeathState(this, stateMachine, "isDead");
        counterState = new Player_CounterState(this, stateMachine, "isCounter");
        counterPerformState = new Player_CounterPerformState(this, stateMachine, "isCounterPerform");
        climbingRopeState = new ClimbingRopeState(this, stateMachine, "isClimbing");

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 玩家启动初始化
    /// 设置初始状态为闲置状态，开始状态机的运行
    /// </summary>
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    /// <summary>
    /// 启用输入监听
    /// 当玩家对象激活时启用输入系统并注册输入事件
    /// 主要处理移动输入的监听和响应
    /// </summary>
    private void OnEnable()
    {
        inputActions.Enable();
        // 注册移动输入事件
        inputActions.Player.Movement.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Movement.canceled += ctx => movementInput = Vector2.zero;

        inputActions.Player.ToggleSkillTreeUI.performed += ctx => ui_.ToggleSkillTreeUI();
    }

    /// <summary>
    /// 禁用输入监听
    /// 当玩家对象失活时禁用输入系统，防止内存泄漏
    /// </summary>
    private void OnDisable()
    {
        inputActions.Disable();
    }

    /// <summary>
    /// 手动禁用玩家输入
    /// 在特定情况下（如死亡、暂停、对话等）禁用玩家控制
    /// 与OnDisable不同，这个方法可以在运行时主动调用
    /// </summary>
    public void DisableInput()
    {
        inputActions.Disable();
    }

    public void EnableInput()
    {
        inputActions.Enable();
    }
    /// <summary>
    /// 延迟进入攻击状态
    /// 使用协程在下一帧进入攻击状态，避免输入处理时序问题
    /// 这种延迟机制确保状态切换的时机正确
    /// </summary>
    public void EnterAttackStateWithDelay()
    {
        // 停止之前的攻击队列协程
        if (queueAttackCo != null)
            StopCoroutine(queueAttackCo);
        queueAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    /// <summary>
    /// 延迟进入攻击状态的协程实现
    /// 等待当前帧的所有渲染和逻辑处理完成后
    /// 在下一帧开始时切换到攻击状态
    /// </summary>
    /// <returns>协程迭代器</returns>
    private IEnumerator EnterAttackStateWithDelayCo()
    {
        // 暂停协程，等待当前帧的所有渲染和逻辑处理完成
        // 然后在下一帧开始时继续执行后续代码
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(basicAttackState);
    }

    /// <summary>
    /// 玩家死亡处理
    /// 重写基类的死亡方法，实现玩家特有的死亡逻辑
    /// 包括：触发死亡事件、禁用输入、禁用物理、切换到死亡状态
    /// </summary>
    public override void Die()
    {
        base.Die();

        // 触发玩家死亡事件，通知其他系统
        OnPlayerDeath?.Invoke();

        // TODO: 可能将以下逻辑移动到Player_DeathState.Enter()中
        DisableInput(); // 禁用玩家输入控制
        rb.simulated = false;  // 禁用物理模拟，停止物理交互

        // 切换到死亡状态
        stateMachine.ChangeState(deathState);

        // 从 SaveManager 获取存档数据中的重生点
        GameData gameData = SaveManager.instance.GetGameData();
        if (gameData != null && gameData.savedCheckpoint != Vector3.zero)
        {
            // 传送玩家到存档点
            Player.instance.TeleportPlayer(gameData.savedCheckpoint);

            // 可选：复活后重新启用控制与物理
            rb.simulated = true;
            EnableInput();
            stateMachine.ChangeState(idleState);
            // 可选：切换回 Idle 状态（根据你的状态机逻辑）
            // stateMachine.ChangeState(idleState);
        }
    }

    protected override IEnumerator SetEntitySpeedCo(float duration, float speedMultiplier)
    {
        float originalSpeed = moveSpeed;
        float originalJumpForce = jumpForce;
        float originalAnimatorSpeed = animator.speed;
        Vector2 originalWallJump = wallJumpForce;
        Vector2 originalJumpAttack = jumpAttackVelocity;
        Vector2[] originalAttackVelocies = attackVelocities;
        float originalAttackSpeedMultiplier = stats.attackStats.attackSpeedMultiplier.GetValue();
        //stats.attackStats.attackSpeedMultiplier

        moveSpeed *= speedMultiplier;
        jumpForce *= speedMultiplier;
        animator.speed = originalSpeed;
        wallJumpForce *= speedMultiplier;
        jumpAttackVelocity *= speedMultiplier;
        stats.attackStats.attackSpeedMultiplier.SetBaseValue(originalAttackSpeedMultiplier * speedMultiplier);

        for (int i = 0; i < attackVelocities.Length; i++)
        {
            attackVelocities[i] *= speedMultiplier;
        }
        yield return new WaitForSeconds(duration);

        moveSpeed = originalSpeed;
        jumpForce = originalJumpForce;
        animator.speed = originalAnimatorSpeed;
        wallJumpForce *= speedMultiplier;
        jumpAttackVelocity = originalJumpAttack;
        for (int i = 0; i < attackVelocities.Length; i++)
        {
            attackVelocities[i] = originalAttackVelocies[i];
        }
        stats.attackStats.attackSpeedMultiplier.SetBaseValue(originalAttackSpeedMultiplier);



    }
    public void SetHasJumpAttack(bool val)
    {
        hasJumpAttacked = val;
    }
    public void TeleportPlayer(Vector3 position) => transform.position = position;
}
