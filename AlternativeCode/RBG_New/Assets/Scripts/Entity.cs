using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    #region 事件系统
    /// <summary>
    /// 实体翻转事件
    /// 当实体改变面向方向时触发此事件
    /// 用于通知UI、特效、音效等系统实体方向发生了变化
    /// 确保相关组件能够同步更新以保持正确的显示效果
    /// </summary>
    public event Action OnFlipped;
    #endregion

    #region 核心组件属性
    /// <summary>
    /// 动画控制器组件
    /// 用于控制实体的动画播放和切换
    /// </summary>
    public Animator animator { get; private set; }

    public EntitySoundManager soundManager { get; private set; }
    /// <summary>
    /// 状态机系统
    /// 管理实体的所有行为状态（闲置、移动、攻击等）
    /// 这是实体行为逻辑的核心管理器
    /// </summary>
    public StateMachine stateMachine { get; private set; }

    /// <summary>
    /// 2D刚体组件
    /// 处理实体的物理运动、重力和碰撞
    /// </summary>
    public Rigidbody2D rb { get; private set; }

    /// <summary>
    /// 实体属性统计组件
    /// 管理实体的所有数值属性，如攻击力、生命值、防御力等
    /// 与战斗系统、升级系统等紧密配合
    /// </summary>
    public Entity_Stats stats { get; private set; }
    #endregion

    #region 方向和状态属性
    /// <summary>
    /// 实体面向方向标识
    /// true表示面向右侧，false表示面向左侧
    /// 影响移动方向、攻击方向和精灵翻转
    /// </summary>
    public bool faceRight_ { get; private set; } = true;

    /// <summary>
    /// 地面接触状态
    /// true表示实体正在接触地面，可以进行跳跃等操作
    /// </summary>
    public bool isGrounded { get; private set; }

    /// <summary>
    /// 墙体接触状态
    /// true表示实体正在接触墙体，可以进行墙跳、墙滑等操作
    /// </summary>
    public bool isTouchingWall;
    #endregion

    #region 碰撞检测配置
    [Header("碰撞检测配置")]
    /// <summary>
    /// 地面检测距离
    /// 用于判断实体是否接触地面的射线检测距离
    /// </summary>
    [SerializeField]
    private float groundDistance = 1.3f;

    /// <summary>
    /// 墙体检测距离
    /// 用于判断实体是否接触墙体的射线检测距离
    /// </summary>
    [SerializeField]
    private float wallDistance = 1.3f;

    /// <summary>
    /// 地面层遮罩
    /// 定义哪些层被认为是地面或墙体
    /// </summary>
    [SerializeField]
    protected LayerMask whatIsGround_;

    /// <summary>
    /// 地面检测点
    /// 用于发射地面检测射线的起始位置
    /// </summary>
    [SerializeField]
    private Transform groundCheck_;

    /// <summary>
    /// 主要墙体检测点
    /// 用于发射墙体检测射线的主要起始位置
    /// </summary>
    [SerializeField]
    private Transform primaryWallCheck_;

    /// <summary>
    /// 次要墙体检测点
    /// 用于发射墙体检测射线的次要起始位置，提供更精确的墙体检测
    /// </summary>
    [SerializeField]
    private Transform secondaryWallCheck_;
    #endregion

    #region 墙体交互参数
    /// <summary>
    /// 墙体阻尼系数
    /// 控制实体在墙体上滑落的速度衰减
    /// 范围：0-1，值越小滑落越慢
    /// </summary>
    [Range(0f, 1.0f)]
    public float wallDamping = 0.5f;

    /// <summary>
    /// 墙跳力度
    /// 定义实体从墙体推离时的水平和垂直力度
    /// X分量：水平推离力，Y分量：垂直跳跃力
    /// </summary>
    [SerializeField]
    public Vector2 wallJumpForce = new Vector2(5.0f, 10.0f);

    /// <summary>
    /// 当前速度
    /// 实时记录实体的移动速度，用于状态判断和动画控制
    /// </summary>
    public Vector2 speed;
    #endregion

    #region 击退系统
    /// <summary>
    /// 击退协程引用
    /// 用于管理击退效果的执行和停止
    /// </summary>
    private Coroutine knockbackCo_;

    /// <summary>
    /// 击退激活状态
    /// true表示实体正在被击退，此时禁用正常的移动控制
    /// </summary>
    private bool isKnockbackActive_ = false;
    #endregion

    #region 速度调节系统
    /// <summary>
    /// 速度调节协程引用
    /// 用于管理临时速度修改效果的执行和停止
    /// 支持技能、Buff等临时改变实体移动速度的功能
    /// </summary>
    private Coroutine speedCo_;
    #endregion

    public bool isDead { get; protected set; }

    /// <summary>
    /// 实体初始化
    /// 获取必要的组件引用并创建状态机
    /// 在继承类的Awake中调用base.Awake()以确保正确初始化
    /// </summary>
    protected virtual void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        stateMachine = new StateMachine();
        stats = GetComponent<Entity_Stats>();
        soundManager = GetComponent<EntitySoundManager>();

        isDead = false;
    }

    /// <summary>
    /// 实体启动初始化
    /// 在游戏开始时调用，可在继承类中重写进行特定初始化
    /// </summary>
    protected virtual void Start() { }

    /// <summary>
    /// 每帧更新逻辑
    /// 处理碰撞检测、速度更新和状态机更新
    /// 这是实体运行的核心循环
    /// </summary>
    protected virtual void Update()
    {
        HandleCollision(); // 更新碰撞状态
        speed = rb.velocity; // 记录当前速度
        stateMachine.UpdateCurrentState(); // 更新状态机
    }

    /// <summary>
    /// 设置实体速度
    /// 提供灵活的速度设置方式，可单独设置X或Y方向速度
    /// 在击退状态下会忽略速度设置以保持击退效果
    /// </summary>
    /// <param name="xVel">X方向速度，null表示保持当前值</param>
    /// <param name="yVel">Y方向速度，null表示保持当前值</param>
    public void SetVelocity(float? xVel = null, float? yVel = null)
    {
        // 击退期间禁用速度设置
        if (isKnockbackActive_)
            return;

        float newXVel = xVel ?? rb.velocity.x;
        float newYVel = yVel ?? rb.velocity.y;

        rb.velocity = new Vector2(newXVel, newYVel);
        HandleFlip(); // 根据移动方向处理翻转
    }

    public void AddVelocity(float? deltaX = null, float? deltaY = null)
    {
        // 击退期间禁用速度设置
        if (isKnockbackActive_)
            return;
        float newXVel = rb.velocity.x + (deltaX ?? 0);
        float newYVel = rb.velocity.y + (deltaY ?? 0);
        rb.velocity = new Vector2(newXVel, newYVel);
        HandleFlip(); // 根据移动方向处理翻转
    }

    /// <summary>
    /// 处理实体翻转（基于当前速度）
    /// 根据刚体的X方向速度自动判断并执行翻转
    /// </summary>
    private void HandleFlip()
    {
        if (faceRight_ && rb.velocity.x < 0)
        {
            Flip();
        }
        else if (!faceRight_ && rb.velocity.x > 0)
        {
            Flip();
        }
    }

    /// <summary>
    /// 处理实体翻转（基于指定速度）
    /// 根据给定的X方向速度判断并执行翻转
    /// </summary>
    /// <param name="xVelocity">X方向速度值</param>
    public void HandleFlip(float xVelocity)
    {
        if (faceRight_ && xVelocity < 0)
        {
            Flip();
        }
        else if (!faceRight_ && xVelocity > 0)
        {
            Flip();
        }
    }

    /// <summary>
    /// 执行实体翻转
    /// 切换面向方向并旋转Transform以实现视觉翻转效果
    /// 触发OnFlipped事件通知其他组件实体方向已改变
    /// </summary>
    public void Flip()
    {
        faceRight_ = !faceRight_;
        transform.Rotate(0f, 180f, 0f);

        // 触发翻转事件，通知订阅的组件
        // 例如UI、特效、音效等需要同步更新的系统
        OnFlipped?.Invoke();
    }

    /// <summary>
    /// 处理碰撞检测
    /// 使用射线检测更新地面和墙体接触状态
    /// 支持单点或双点墙体检测以提高精确度
    /// </summary>
    private void HandleCollision()
    {
        // 地面检测
        isGrounded = Physics2D.Raycast(
            groundCheck_.position,
            Vector2.down,
            groundDistance,
            whatIsGround_
        );

        // 墙体检测（支持双点检测）
        if (secondaryWallCheck_ != null)
        {
            isTouchingWall =
                Physics2D.Raycast(
                    primaryWallCheck_.position,
                    faceRight_ ? Vector2.right : Vector2.left,
                    wallDistance,
                    whatIsGround_
                )
                && Physics2D.Raycast(
                    secondaryWallCheck_.position,
                    faceRight_ ? Vector2.right : Vector2.left,
                    wallDistance,
                    whatIsGround_
                );
        }
        else
        {
            isTouchingWall = Physics2D.Raycast(
                primaryWallCheck_.position,
                faceRight_ ? Vector2.right : Vector2.left,
                wallDistance,
                whatIsGround_
            );
        }
    }

    /// <summary>
    /// 绘制碰撞检测辅助线
    /// 在Scene视图中显示地面和墙体检测射线，便于调试
    /// </summary>
    public virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(
            groundCheck_.position,
            groundCheck_.position + new Vector3(0, -groundDistance, 0)
        );
        Gizmos.DrawLine(
            primaryWallCheck_.position,
            primaryWallCheck_.position + new Vector3((faceRight_ ? 1 : -1) * wallDistance, 0, 0)
        );
        if (secondaryWallCheck_ != null)
        {
            Gizmos.DrawLine(
                secondaryWallCheck_.position,
                secondaryWallCheck_.position
                    + new Vector3((faceRight_ ? 1 : -1) * wallDistance, 0, 0)
            );
        }
    }

    /// <summary>
    /// 触发当前状态的动画事件
    /// 由动画事件调用，用于在动画的特定帧执行状态相关逻辑
    /// 这是动画系统与状态机系统的重要连接点
    /// </summary>
    public void CurrentStateAnimationTrigger()
    {
        stateMachine.currentState.AnimationTrigger();
    }

    /// <summary>
    /// 接受击退效果
    /// 对实体施加击退力并在指定时间内禁用正常移动控制
    /// 常用于受到攻击或碰撞时的反馈效果
    /// </summary>
    /// <param name="knockback">击退力向量</param>
    /// <param name="duration">击退持续时间</param>
    public void ReceiveKnockback(Vector2 knockback, float duration)
    {
        if (knockbackCo_ != null)
        {
            StopCoroutine(knockbackCo_);
        }
        knockbackCo_ = StartCoroutine(ExecuteKockbackCo(knockback, duration));
    }

    /// <summary>
    /// 执行击退效果的协程
    /// 在指定时间内施加击退力并禁用正常移动控制
    /// </summary>
    /// <param name="knockback">击退力向量</param>
    /// <param name="duration">击退持续时间</param>
    private IEnumerator ExecuteKockbackCo(Vector2 knockback, float duration)
    {
        isKnockbackActive_ = true;
        rb.velocity = knockback;
        yield return new WaitForSeconds(duration);
        rb.velocity = Vector2.zero;
        isKnockbackActive_ = false;
    }

    /// <summary>
    /// 实体死亡处理
    /// 基类提供空实现，由继承类重写实现具体的死亡逻辑
    /// 如玩家死亡重生、敌人死亡销毁等
    /// </summary>
    public virtual void Die() { isDead = true; }

    /// <summary>
    /// 设置临时速度调节效果
    /// 在指定时间内应用速度倍率修改，常用于技能、Buff等效果
    /// 如果已有速度调节在进行，会先停止之前的效果
    /// </summary>
    /// <param name="duration">效果持续时间</param>
    /// <param name="speedMultiplier">速度倍率，1.0为正常速度，大于1加速，小于1减速</param>
    public virtual void SetEntitySpeed(float duration, float speedMultiplier)
    {
        if (speedCo_ != null)
        {
            StopCoroutine(speedCo_);
        }
        speedCo_ = StartCoroutine(SetEntitySpeedCo(duration, speedMultiplier));
    }

    /// <summary>
    /// 执行速度调节效果的协程
    /// 基类提供空实现，由继承类重写实现具体的速度调节逻辑
    /// 不同类型的实体可能有不同的速度调节实现方式
    /// </summary>
    /// <param name="duration">效果持续时间</param>
    /// <param name="speedMultiplier">速度倍率</param>
    /// <returns>协程迭代器</returns>
    protected virtual IEnumerator SetEntitySpeedCo(float duration, float speedMultiplier)
    {
        // 基类空实现，由子类重写具体逻辑
        yield return null;
    }

    public virtual void DestroyEntity(float delay=0.0f)
    {
        Destroy(gameObject, delay);
    }
}

