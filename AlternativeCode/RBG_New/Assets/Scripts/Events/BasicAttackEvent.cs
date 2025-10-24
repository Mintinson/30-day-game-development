using UnityEngine;

/// <summary>
/// 基础攻击事件处理器
/// 用于处理动画事件系统中的攻击相关回调
/// 通过动画事件在特定时刻触发攻击判定和状态切换
/// 作为动画系统与游戏逻辑之间的桥梁，实现精确的攻击时机控制
/// </summary>
public class BasicAttackEvent : MonoBehaviour
{
    /// <summary>
    /// 实体基类引用
    /// 用于访问实体的状态机和触发动画事件
    /// </summary>
    protected Entity entity_;

    /// <summary>
    /// 实体战斗组件引用
    /// 用于执行实际的攻击判定和伤害计算
    /// </summary>
    private Entity_Coombat entityCombat_;

    /// <summary>
    /// 游戏开始时的初始化
    /// 目前为空实现，保留用于未来扩展
    /// </summary>
    void Start()
    {
        // 预留用于初始化逻辑
    }

    /// <summary>
    /// 组件初始化
    /// 从父对象获取必要的组件引用
    /// 这种设计允许攻击事件处理器作为子对象存在
    /// </summary>
    protected virtual void Awake()
    {
        entity_ = GetComponentInParent<Entity>();
        entityCombat_ = GetComponentInParent<Entity_Coombat>();
    }

    /// <summary>
    /// 每帧更新
    /// 目前为空实现，保留用于未来扩展
    /// </summary>
    void Update()
    {
        // 预留用于更新逻辑
    }

    /// <summary>
    /// 攻击结束事件回调
    /// 由动画事件在攻击动画结束时调用
    /// 触发当前状态的动画事件处理，通常用于状态切换
    /// TODO: 将此函数重命名为更有意义的名称
    /// </summary>
    protected void AttackEnds()
    {
        Debug.Log("This is attack ends");

        // 通知当前状态攻击动画已结束
        // 这通常会触发状态机的状态切换逻辑
        entity_.CurrentStateAnimationTrigger();
    }

    /// <summary>
    /// 攻击命中事件回调
    /// 由动画事件在攻击动画的命中帧调用
    /// 执行实际的攻击判定和伤害计算
    /// 这是攻击系统中最关键的时刻，决定攻击是否命中目标
    /// </summary>
    private void HandleAttackHit()
    {
        // 执行攻击判定和伤害计算
        // 由战斗组件处理具体的攻击逻辑
        entityCombat_.PerformAttack();
    }
}
