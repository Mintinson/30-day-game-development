using UnityEngine;

/// <summary>
/// 实体状态基类
/// 所有实体状态的抽象基类，定义了状态的基本生命周期和行为接口
/// 提供状态机集成、动画控制、计时器和触发器等基础功能
/// 所有具体的实体状态都必须继承此类并实现其抽象方法
/// </summary>
public abstract class EntityState
{
    #region 核心引用
    /// <summary>
    /// 状态机引用
    /// 用于请求状态切换和访问状态机功能
    /// </summary>
    protected StateMachine stateMachine_;

    /// <summary>
    /// 动画布尔参数名
    /// 对应Animator中的布尔参数，用于控制状态相关的动画播放
    /// </summary>
    protected string animBoolName_;

    protected Entity_Stats stats_;

    /// <summary>
    /// 动画控制器引用
    /// 用于控制动画播放和获取动画信息
    /// </summary>
    protected Animator animator_;
    #endregion

    #region 状态计时和触发
    /// <summary>
    /// 状态开始计时器
    /// 记录状态开始后经过的时间，可用于实现定时状态切换
    /// </summary>
    protected float startTimer_;

    /// <summary>
    /// 动画触发标志
    /// 标记是否已接收到动画事件触发
    /// 常用于动画驱动的状态切换逻辑
    /// </summary>
    protected bool triggerCalled_;
    #endregion

    /// <summary>
    /// 状态构造函数
    /// 初始化状态的基本信息和引用
    /// </summary>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">对应的动画布尔参数名</param>
    public EntityState(StateMachine stateMachine, string animBoolName)
    {
        stateMachine_ = stateMachine;
        animBoolName_ = animBoolName;
    }

    /// <summary>
    /// 进入状态
    /// 状态激活时调用，执行状态初始化逻辑
    /// 自动设置对应的动画参数并重置触发标志
    /// 子类可重写此方法添加特定的进入逻辑
    /// </summary>
    public virtual void Enter()
    {
        //Debug.Log("Entering state: " + animBoolName_);
        animator_.SetBool(animBoolName_, true);  // 激活对应的动画
        triggerCalled_ = false;  // 重置动画触发标志
    }

    /// <summary>
    /// 动画触发回调
    /// 由动画事件或Entity的CurrentStateAnimationTrigger方法调用
    /// 用于实现动画驱动的状态逻辑，如攻击命中判定、状态切换等
    /// </summary>
    public void AnimationTrigger()
    {
        triggerCalled_ = true;
    }

    /// <summary>
    /// 退出状态
    /// 状态失活时调用，执行状态清理逻辑
    /// 自动关闭对应的动画参数
    /// 子类可重写此方法添加特定的退出逻辑
    /// </summary>
    public virtual void Exit()
    {
        animator_.SetBool(animBoolName_, false);  // 关闭对应的动画
        //Debug.Log("Exiting state: " + animBoolName_);
    }

    /// <summary>
    /// 状态更新
    /// 每帧调用，执行状态的主要逻辑
    /// 处理计时器更新和动画参数更新
    /// 子类应重写此方法实现具体的状态行为
    /// </summary>
    public virtual void Update()
    {
        startTimer_ -= Time.deltaTime;  // 更新状态计时器
        UpdateAnimationParameters();    // 更新动画参数
    }

    /// <summary>
    /// 更新动画参数
    /// 根据当前状态更新Animator中的参数
    /// 子类可重写此方法实现状态特定的动画控制
    /// 基类提供空实现，无默认行为
    /// </summary>
    public virtual void UpdateAnimationParameters()
    {
        // 基类空实现，由子类根据需要重写
    }

    public void SyncAttackSpeed()
    {
        float attackSpeed = stats_.attackStats.attackSpeedMultiplier.GetValue();
        animator_.SetFloat("attackSpeedMultiplier", attackSpeed);
    }
}

