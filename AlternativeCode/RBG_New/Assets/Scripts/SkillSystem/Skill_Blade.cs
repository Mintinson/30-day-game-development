using System.Collections;
using UnityEngine;

public class Skill_Blade : Skill_Base
{
    #region 附魔配置
    [Header("附魔配置")]
    /// <summary>
    /// 火焰附魔持续时间
    /// </summary>
    [SerializeField]
    private float fireEnchantDuration_ = 10f;

    /// <summary>
    /// 火焰附魔冷却时间
    /// </summary>
    [SerializeField]
    private float fireEnchantCooldown_ = 15f;

    /// <summary>
    /// 冰霜附魔持续时间
    /// </summary>
    [SerializeField]
    private float iceEnchantDuration_ = 10f;

    /// <summary>
    /// 冰霜附魔冷却时间
    /// </summary>
    [SerializeField]
    private float iceEnchantCooldown_ = 15f;
    #endregion

    #region Buff数值配置
    [Header("Buff数值配置")]
    /// <summary>
    /// 锋利度提供的攻击力加成
    /// </summary>
    [SerializeField]
    private float sharpnessAttackBonus_ = 10f;

    /// <summary>
    /// 火焰附魔提供的火焰伤害加成
    /// </summary>
    [SerializeField]
    private float fireEnchantDamageBonus_ = 15f;

    /// <summary>
    /// 冰霜附魔提供的冰霜伤害加成
    /// </summary>
    [SerializeField]
    private float iceEnchantDamageBonus_ = 15f;
    #endregion

    #region 附魔状态
    /// <summary>
    /// 当前附魔类型
    /// </summary>
    private ElementType currentEnchant_ = ElementType.None;

    /// <summary>
    /// 火焰附魔最后使用时间
    /// </summary>
    private float lastFireEnchantTime_ = -999f;

    /// <summary>
    /// 冰霜附魔最后使用时间
    /// </summary>
    private float lastIceEnchantTime_ = -999f;

    /// <summary>
    /// 当前附魔协程
    /// </summary>
    private Coroutine currentEnchantCo_;

    /// <summary>
    /// 玩家Stats组件引用
    /// </summary>
    private Entity_Stats playerStats_;
    #endregion

    #region Buff名称常量
    private const string SHARPNESS_BUFF = "BladeSharpness";
    private const string FIRE_ENCHANT_BUFF = "BladeFireEnchant";
    private const string ICE_ENCHANT_BUFF = "BladeIceEnchant";
    #endregion

    /// <summary>
    /// 初始化
    /// </summary>
    protected override void Awake()
    {
        base.Awake();

        isUnlocked = false;

        // 获取玩家Stats组件
        playerStats_ = GetComponentInParent<Entity_Stats>();
        if (playerStats_ == null)
        {
            Debug.LogError("[Skill_Blade] 未找到Entity_Stats组件！");
        }

        // 初始化冷却时间
        lastFireEnchantTime_ = -fireEnchantCooldown_;
        lastIceEnchantTime_ = -iceEnchantCooldown_;
    }

    /// <summary>
    /// 更新逻辑
    /// 监听附魔激活按键
    /// </summary>
    private void Update()
    {
        if (!isUnlocked)
            return;

        // 按J键激活火焰附魔
        if (
            Player.instance.inputActions.Player.SkillKey_1.WasPerformedThisFrame()
            && Unlocked(SkillUpgradeType.Blade_Fire)
        )
        {
            TryActivateFireEnchant();
        }

        // 按K键激活冰霜附魔
        if (
            Player.instance.inputActions.Player.SkillKey_2.WasPerformedThisFrame()
            && Unlocked(SkillUpgradeType.Blade_Ice)
        )
        {
            TryActivateIceEnchant();
        }
    }

    /// <summary>
    /// 技能效果启动
    /// 当技能解锁时调用，应用永久性增益
    /// </summary>
    public void OnStartEffect()
    {
        if (playerStats_ == null)
        {
            Debug.LogError("[Skill_Blade] playerStats_为空，无法应用技能效果");
            return;
        }

        // Blade_Sharpness：永久提升攻击力
        if (Unlocked(SkillUpgradeType.Blade_Sharpness))
        {
            ApplySharpnessBuff();
        }

        // Blade_Fire：解锁火焰附魔能力
        if (Unlocked(SkillUpgradeType.Blade_Fire))
        {
            Debug.Log("[Skill_Blade] 火焰附魔已解锁！按J键激活");
        }

        // Blade_Ice：解锁冰霜附魔能力
        if (Unlocked(SkillUpgradeType.Blade_Ice))
        {
            Debug.Log("[Skill_Blade] 冰霜附魔已解锁！按K键激活");
        }
    }

    #region 锋利度Buff
    /// <summary>
    /// 应用锋利度Buff
    /// 永久提升攻击力
    /// </summary>
    private void ApplySharpnessBuff()
    {
        var attackPowerStat = playerStats_.GetStatByStatType(StatType.Damage);
        if (attackPowerStat != null)
        {
            attackPowerStat.AddModifier(sharpnessAttackBonus_, SHARPNESS_BUFF);
            Debug.Log($"[Skill_Blade] 锋利度生效！攻击力 +{sharpnessAttackBonus_}");
        }
        else
        {
            Debug.LogError("[Skill_Blade] 未找到攻击力属性！");
        }
    }

    /// <summary>
    /// 移除锋利度Buff
    /// </summary>
    private void RemoveSharpnessBuff()
    {
        var attackPowerStat = playerStats_.GetStatByStatType(StatType.Damage);
        attackPowerStat?.RemoveModifier(SHARPNESS_BUFF);
    }
    #endregion

    #region 火焰附魔
    /// <summary>
    /// 尝试激活火焰附魔
    /// </summary>
    private void TryActivateFireEnchant()
    {
        // 检查冷却
        if (Time.time < lastFireEnchantTime_ + fireEnchantCooldown_)
        {
            float remainingCooldown = (lastFireEnchantTime_ + fireEnchantCooldown_) - Time.time;
            Debug.Log($"[Skill_Blade] 火焰附魔冷却中，剩余 {remainingCooldown:F1} 秒");
            return;
        }

        // 检查是否已有附魔
        if (currentEnchant_ != ElementType.None)
        {
            if (currentEnchant_ == ElementType.Fire)
            {
                Debug.Log("[Skill_Blade] 火焰附魔已激活");
            }
            else
            {
                Debug.Log("[Skill_Blade] 冰霜附魔激活中，无法使用火焰附魔");
            }
            return;
        }

        // 激活火焰附魔
        ActivateFireEnchant();
    }

    /// <summary>
    /// 激活火焰附魔
    /// </summary>
    private void ActivateFireEnchant()
    {
        lastFireEnchantTime_ = Time.time;
        currentEnchant_ = ElementType.Fire;

        // 应用火焰伤害Buff
        var fireDamageStat = playerStats_.GetStatByStatType(StatType.FireDamage);
        if (fireDamageStat != null)
        {
            fireDamageStat.AddModifier(fireEnchantDamageBonus_, FIRE_ENCHANT_BUFF);
        }

        // 改变玩家元素类型
        playerStats_.attackStats.elementType = ElementType.Fire;

        // 启动附魔持续时间协程
        if (currentEnchantCo_ != null)
        {
            StopCoroutine(currentEnchantCo_);
        }
        currentEnchantCo_ = StartCoroutine(FireEnchantDurationCo());

        Debug.Log(
            $"[Skill_Blade] 火焰附魔已激活！持续 {fireEnchantDuration_} 秒，火焰伤害 +{fireEnchantDamageBonus_}"
        );
    }

    /// <summary>
    /// 火焰附魔持续时间协程
    /// </summary>
    /// <returns></returns>
    private IEnumerator FireEnchantDurationCo()
    {
        yield return new WaitForSeconds(fireEnchantDuration_);

        DeactivateFireEnchant();
    }

    /// <summary>
    /// 失效火焰附魔
    /// </summary>
    private void DeactivateFireEnchant()
    {
        if (currentEnchant_ != ElementType.Fire)
            return;

        // 移除火焰伤害Buff
        var fireDamageStat = playerStats_.GetStatByStatType(StatType.FireDamage);
        fireDamageStat?.RemoveModifier(FIRE_ENCHANT_BUFF);

        // 恢复元素类型
        playerStats_.attackStats.elementType = ElementType.None;

        currentEnchant_ = ElementType.None;
        currentEnchantCo_ = null;

        Debug.Log("[Skill_Blade] 火焰附魔已失效");
    }
    #endregion

    #region 冰霜附魔
    /// <summary>
    /// 尝试激活冰霜附魔
    /// </summary>
    private void TryActivateIceEnchant()
    {
        // 检查冷却
        if (Time.time < lastIceEnchantTime_ + iceEnchantCooldown_)
        {
            float remainingCooldown = (lastIceEnchantTime_ + iceEnchantCooldown_) - Time.time;
            Debug.Log($"[Skill_Blade] 冰霜附魔冷却中，剩余 {remainingCooldown:F1} 秒");
            return;
        }

        // 检查是否已有附魔
        if (currentEnchant_ != ElementType.None)
        {
            if (currentEnchant_ == ElementType.Ice)
            {
                Debug.Log("[Skill_Blade] 冰霜附魔已激活");
            }
            else
            {
                Debug.Log("[Skill_Blade] 火焰附魔激活中，无法使用冰霜附魔");
            }
            return;
        }

        // 激活冰霜附魔
        ActivateIceEnchant();
    }

    /// <summary>
    /// 激活冰霜附魔
    /// </summary>
    private void ActivateIceEnchant()
    {
        lastIceEnchantTime_ = Time.time;
        currentEnchant_ = ElementType.Ice;

        // 应用冰霜伤害Buff
        var iceDamageStat = playerStats_.GetStatByStatType(StatType.IceDamage);
        if (iceDamageStat != null)
        {
            iceDamageStat.AddModifier(iceEnchantDamageBonus_, ICE_ENCHANT_BUFF);
        }

        // 改变玩家元素类型
        playerStats_.attackStats.elementType = ElementType.Ice;

        // 启动附魔持续时间协程
        if (currentEnchantCo_ != null)
        {
            StopCoroutine(currentEnchantCo_);
        }
        currentEnchantCo_ = StartCoroutine(IceEnchantDurationCo());

        Debug.Log(
            $"[Skill_Blade] 冰霜附魔已激活！持续 {iceEnchantDuration_} 秒，冰霜伤害 +{iceEnchantDamageBonus_}"
        );
    }

    /// <summary>
    /// 冰霜附魔持续时间协程
    /// </summary>
    /// <returns></returns>
    private IEnumerator IceEnchantDurationCo()
    {
        yield return new WaitForSeconds(iceEnchantDuration_);

        DeactivateIceEnchant();
    }

    /// <summary>
    /// 失效冰霜附魔
    /// </summary>
    private void DeactivateIceEnchant()
    {
        if (currentEnchant_ != ElementType.Ice)
            return;

        // 移除冰霜伤害Buff
        var iceDamageStat = playerStats_.GetStatByStatType(StatType.IceDamage);
        iceDamageStat?.RemoveModifier(ICE_ENCHANT_BUFF);

        // 恢复元素类型
        playerStats_.attackStats.elementType = ElementType.None;

        currentEnchant_ = ElementType.None;
        currentEnchantCo_ = null;

        Debug.Log("[Skill_Blade] 冰霜附魔已失效");
    }
    #endregion

    #region 公共查询方法
    /// <summary>
    /// 获取当前附魔类型
    /// </summary>
    /// <returns>当前的元素类型</returns>
    public ElementType GetCurrentEnchant()
    {
        return currentEnchant_;
    }

    /// <summary>
    /// 检查火焰附魔是否在冷却中
    /// </summary>
    /// <returns>是否在冷却</returns>
    public bool IsFireEnchantOnCooldown()
    {
        return Time.time < lastFireEnchantTime_ + fireEnchantCooldown_;
    }

    /// <summary>
    /// 检查冰霜附魔是否在冷却中
    /// </summary>
    /// <returns>是否在冷却</returns>
    public bool IsIceEnchantOnCooldown()
    {
        return Time.time < lastIceEnchantTime_ + iceEnchantCooldown_;
    }

    /// <summary>
    /// 获取火焰附魔剩余冷却时间
    /// </summary>
    /// <returns>剩余冷却时间（秒）</returns>
    public float GetFireEnchantCooldownRemaining()
    {
        float remaining = (lastFireEnchantTime_ + fireEnchantCooldown_) - Time.time;
        return Mathf.Max(0, remaining);
    }

    /// <summary>
    /// 获取冰霜附魔剩余冷却时间
    /// </summary>
    /// <returns>剩余冷却时间（秒）</returns>
    public float GetIceEnchantCooldownRemaining()
    {
        float remaining = (lastIceEnchantTime_ + iceEnchantCooldown_) - Time.time;
        return Mathf.Max(0, remaining);
    }
    #endregion

    #region 清理
    /// <summary>
    /// 组件销毁时清理
    /// </summary>
    private void OnDestroy()
    {
        // 清理所有Buff
        if (playerStats_ != null)
        {
            RemoveSharpnessBuff();

            if (currentEnchant_ == ElementType.Fire)
            {
                DeactivateFireEnchant();
            }
            else if (currentEnchant_ == ElementType.Ice)
            {
                DeactivateIceEnchant();
            }
        }

        // 停止协程
        if (currentEnchantCo_ != null)
        {
            StopCoroutine(currentEnchantCo_);
        }
    }
    #endregion
}
