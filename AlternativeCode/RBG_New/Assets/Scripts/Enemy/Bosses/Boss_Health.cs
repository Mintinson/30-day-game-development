using UnityEngine;

/// <summary>
/// Boss生命值管理器
/// 继承自Enemy_Health，专门处理Boss的生命值和特殊机制
/// 扩展了基础生命值功能，增加Boss特有的战斗脱离恢复机制
/// 与Boss的战斗系统紧密集成，支持脱战血量恢复
/// </summary>
public class Boss_Health : Enemy_Health
{
    /// <summary>
    /// Boss组件引用（属性方式）
    /// 使用lambda表达式提供便捷的Boss组件访问
    /// 自动从Enemy引用转换为Boss引用
    /// </summary>
    private Boss boss => GetComponent<Boss>();

    /// <summary>
    /// 初始最大生命值
    /// 用于脱战恢复时的参考值
    /// </summary>
    private float initialMaxHealth;

    /// <summary>
    /// Boss血量组件初始化
    /// 继承Enemy_Health的所有功能并扩展Boss特有功能
    /// </summary>
    protected override void Awake()
    {
        base.Awake();

        // 记录初始最大生命值，用于脱战恢复
        if (stats_ != null)
        {
            initialMaxHealth = stats_.GetMaxHealth();
        }
    }

    /// <summary>
    /// Boss组件启动
    /// 订阅Boss特有的事件
    /// </summary>
    protected override void Start()
    {
        base.Start();

        // 订阅Boss脱战事件
        if (boss != null)
        {
            boss.OnBossExitBattle += OnBossExitBattle;
        }
    }

    /// <summary>
    /// Boss受到伤害处理
    /// 重写敌人的伤害处理方法，添加Boss特有的伤害反应
    /// 当受到玩家攻击时，确保Boss进入战斗状态
    /// </summary>
    /// <param name="damage">受到的伤害数值</param>
    /// <param name="damageDealer">造成伤害的对象Transform</param>
    /// <returns>是否成功击中目标</returns>
    public override bool TakeDamage(float damage, Transform damageDealer)
    {
        // 先执行基类的伤害处理逻辑
        if (!base.TakeDamage(damage, damageDealer))
            return false;

        // Boss特有的伤害反应
        if (boss != null && damageDealer.GetComponent<Player>() != null)
        {
            // 确保Boss进入战斗状态
            if (!boss.IsInBattle())
            {
                boss.GetPlayerReference();
                boss.EnterBattle();
            }

            // 可以在这里添加Boss特有的受伤反应
            HandleBossDamageReaction(damage);
        }

        return true;
    }

    /// <summary>
    /// 处理Boss受伤反应
    /// 根据伤害大小和当前血量执行不同的反应
    /// </summary>
    /// <param name="damage">受到的伤害</param>
    private void HandleBossDamageReaction(float damage)
    {
        float healthPercentage = GetHpPercentage();

        // 根据血量百分比触发不同的反应
        if (healthPercentage <= 0.3f)
        {
            // 低血量时的特殊反应
            OnLowHealthReaction();
        }
        else if (healthPercentage <= 0.6f)
        {
            // 中血量时的反应
            OnMidHealthReaction();
        }

        // 如果是重伤，可以触发特殊效果
        if (IsHeavyDamage(damage))
        {
            OnHeavyDamageReaction();
        }
    }

    /// <summary>
    /// 低血量反应
    /// Boss血量低于30%时的特殊行为
    /// </summary>
    private void OnLowHealthReaction()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 进入低血量状态，可能会更加激进！");

        // 可以在这里添加低血量时的特殊效果：
        // - 增加攻击频率
        // - 使用更强力的技能
        // - 改变移动模式等

        // 示例：降低技能冷却时间
        if (boss != null)
        {
            EnterBerserkState();
        }
    }
    /// <summary>
    /// 中血量反应
    /// Boss血量在30%-60%之间时的反应
    /// </summary>
    protected void OnMidHealthReaction()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 血量下降，开始认真起来！");

        // 中血量时的特殊效果
        // 例如：增加移动速度、改变攻击模式等
        boss.OnMidHealthReaction();
    }

    /// <summary>
    /// 重伤反应
    /// 单次伤害较大时的特殊反应
    /// </summary>
    protected virtual void OnHeavyDamageReaction()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 受到重伤，表现出愤怒！");

        // 重伤时的特殊效果
        // 例如：立即使用技能、进入狂暴状态等
    }

    /// <summary>
    /// Boss脱战事件处理
    /// 当Boss退出战斗时调用，恢复满血
    /// </summary>
    private void OnBossExitBattle()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 脱战，开始恢复血量");

        // 恢复满血
        RestoreFullHealth();

        // 重置Boss状态（如果需要）
        ResetBossState();
    }

    /// <summary>
    /// 恢复满血
    /// Boss脱战时的血量恢复机制
    /// </summary>
    private void RestoreFullHealth()
    {
        float maxHealth = GetMaxHealth();
        currentHp_ = maxHealth;

        // 手动更新血条UI
        UpdateHealthBar();

        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 血量已完全恢复到 {maxHealth}");
    }

    /// <summary>
    /// 更新血条UI
    /// 因为不能直接调用OnHealthUpdate事件，所以提供此方法
    /// </summary>
    private void UpdateHealthBar()
    {
        // 由于OnHealthUpdate是protected事件，我们需要找到其他方式更新UI
        // 可以通过调用GetHpPercentage()来触发UI更新
        var _ = GetHpPercentage(); // 这会触发UI相关的更新逻辑
    }

    /// <summary>
    /// 重置Boss状态
    /// 脱战时重置Boss的各种状态修改
    /// </summary>
    private void ResetBossState()
    {
        if (boss == null)
            return;

        // 重置技能冷却时间到初始值（如果之前被修改过）
        // 这里可以添加更多需要重置的状态

        Debug.Log($"{boss.GetBossName()} 状态已重置");
    }

    /// <summary>
    /// 判断是否为重伤
    /// 重写基类方法，针对Boss调整重伤判定
    /// </summary>
    /// <param name="damage">伤害数值</param>
    /// <returns>是否为重伤</returns>
    private bool IsHeavyDamage(float damage)
    {
        // Boss的重伤阈值可能与普通敌人不同
        float heavyThreshold = 0.25f; // Boss需要25%的最大生命值才算重伤
        return damage / GetMaxHealth() >= heavyThreshold;
    }

    /// <summary>
    /// Boss死亡处理
    /// 确保Boss死亡时正确触发所有相关事件
    /// </summary>
    private void OnDestroy()
    {
        // 通知 TriggerZone：Boss 已击败，可以开门 / 恢复音乐
        var triggerZone = FindObjectOfType<BossTriggerZone>();
        if (triggerZone != null)
        {
            triggerZone.OnBossDefeated(); // 调用开门 & 恢复音乐
        }
        // 取消事件订阅
        if (boss != null)
        {
            boss.OnBossExitBattle -= OnBossExitBattle;
        }
    }

    /// <summary>
    /// 获取Boss血量百分比（公共方法）
    /// 供外部系统查询Boss的血量状态
    /// </summary>
    /// <returns>血量百分比（0-1）</returns>
    public float GetBossHealthPercentage()
    {
        return GetHpPercentage();
    }

    /// <summary>
    /// 检查Boss是否处于低血量状态
    /// </summary>
    /// <returns>是否为低血量</returns>
    public bool IsLowHealth()
    {
        return GetHpPercentage() <= 0.3f;
    }

    /// <summary>
    /// 检查Boss是否处于危险血量状态
    /// </summary>
    /// <returns>是否为危险血量</returns>
    public bool IsCriticalHealth()
    {
        return GetHpPercentage() <= 0.1f;
    }

    /// <summary>
    /// 强制恢复指定百分比的血量
    /// 用于特殊情况下的血量恢复（如阶段转换）
    /// </summary>
    /// <param name="percentage">要恢复到的血量百分比</param>
    public void RestoreHealthToPercentage(float percentage)
    {
        percentage = Mathf.Clamp01(percentage);
        float targetHealth = GetMaxHealth() * percentage;
        float healAmount = targetHealth - currentHp_;

        if (healAmount > 0)
        {
            Heal(healAmount);
            Debug.Log($"{boss?.GetBossName() ?? "Boss"} 血量恢复到 {percentage * 100}%");
        }
    }

    /// <summary>
    /// Boss进入狂暴状态
    /// 血量低时触发，提升Boss的攻击频率和移动速度
    /// </summary>
    private void EnterBerserkState()
    {
        if (boss == null)
            return;

        // 提升Boss移动速度
        boss.battleMoveSpeed *= 1.3f;

        // 降低全局技能间隔
        boss.globalSkillInterval *= 0.7f;

        Debug.Log($"{boss.GetBossName()} 进入狂暴状态！攻击更加频繁！");
    }
}