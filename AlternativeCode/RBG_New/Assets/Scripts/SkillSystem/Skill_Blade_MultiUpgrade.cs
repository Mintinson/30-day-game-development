using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 改进的刀刃技能系统 - 支持多重升级
/// 与原版Skill_Blade相比，此版本支持同时拥有所有三种升级
/// 更符合实际游戏需求
/// 
/// 使用方法：
/// 1. 替换原Skill_Blade.cs文件（或重命名为Skill_Blade_MultiUpgrade.cs）
/// 2. 使用UnlockUpgrade()方法解锁各种升级
/// 3. 不再需要SetSkillUpgrade()方法
/// </summary>
public class Skill_Blade_MultiUpgrade : Skill_Base
{
    #region 升级解锁状态
    /// <summary>
    /// 已解锁的升级列表
    /// 支持同时拥有多个升级
    /// </summary>
    private HashSet<SkillUpgradeType> unlockedUpgrades_ = new HashSet<SkillUpgradeType>();
    #endregion

    #region 附魔配置
    [Header("附魔配置")]
    [SerializeField]
    private float fireEnchantDuration_ = 10f;

    [SerializeField]
    private float fireEnchantCooldown_ = 15f;

    [SerializeField]
    private float iceEnchantDuration_ = 10f;

    [SerializeField]
    private float iceEnchantCooldown_ = 15f;
    #endregion

    #region Buff数值配置
    [Header("Buff数值配置")]
    [SerializeField]
    private float sharpnessAttackBonus_ = 10f;

    [SerializeField]
    private float fireEnchantDamageBonus_ = 15f;

    [SerializeField]
    private float iceEnchantDamageBonus_ = 15f;
    #endregion

    #region 附魔状态
    private ElementType currentEnchant_ = ElementType.None;
    private float lastFireEnchantTime_ = -999f;
    private float lastIceEnchantTime_ = -999f;
    private Coroutine currentEnchantCo_;
    private Entity_Stats playerStats_;
    #endregion

    #region Buff名称常量
    private const string SHARPNESS_BUFF = "BladeSharpness";
    private const string FIRE_ENCHANT_BUFF = "BladeFireEnchant";
    private const string ICE_ENCHANT_BUFF = "BladeIceEnchant";
    #endregion

    protected override void Awake()
    {
        base.Awake();

        isUnlocked = false;

        playerStats_ = GetComponentInParent<Entity_Stats>();
        if (playerStats_ == null)
        {
            Debug.LogError("[Skill_Blade] 未找到Entity_Stats组件！");
        }

        lastFireEnchantTime_ = -fireEnchantCooldown_;
        lastIceEnchantTime_ = -iceEnchantCooldown_;
    }

    private void Update()
    {
        if (!isUnlocked)
            return;

        // 按J键激活火焰附魔
        if (Input.GetKeyDown(KeyCode.J) && HasUpgrade(SkillUpgradeType.Blade_Fire))
        {
            TryActivateFireEnchant();
        }

        // 按K键激活冰霜附魔
        if (Input.GetKeyDown(KeyCode.K) && HasUpgrade(SkillUpgradeType.Blade_Ice))
        {
            TryActivateIceEnchant();
        }
    }

    #region 升级管理
    /// <summary>
    /// 解锁一个升级
    /// 可以多次调用以解锁不同的升级
    /// </summary>
    /// <param name="upgrade">要解锁的升级类型</param>
    public void UnlockUpgrade(SkillUpgradeType upgrade)
    {
        if (unlockedUpgrades_.Contains(upgrade))
        {
            Debug.Log($"[Skill_Blade] {upgrade} 已经解锁");
            return;
        }

        unlockedUpgrades_.Add(upgrade);
        isUnlocked = true; // 解锁任何一个升级都激活技能

        ApplyUpgradeEffect(upgrade);

        Debug.Log($"[Skill_Blade] {upgrade} 已解锁！");
    }

    /// <summary>
    /// 检查是否拥有某个升级
    /// </summary>
    /// <param name="upgrade">要检查的升级类型</param>
    /// <returns>是否已解锁</returns>
    public bool HasUpgrade(SkillUpgradeType upgrade)
    {
        return unlockedUpgrades_.Contains(upgrade);
    }

    /// <summary>
    /// 应用升级效果
    /// </summary>
    /// <param name="upgrade">升级类型</param>
    private void ApplyUpgradeEffect(SkillUpgradeType upgrade)
    {
        switch (upgrade)
        {
            case SkillUpgradeType.Blade_Sharpness:
                ApplySharpnessBuff();
                break;

            case SkillUpgradeType.Blade_Fire:
                Debug.Log("[Skill_Blade] 火焰附魔已解锁！按J键激活");
                break;

            case SkillUpgradeType.Blade_Ice:
                Debug.Log("[Skill_Blade] 冰霜附魔已解锁！按K键激活");
                break;
        }
    }

    /// <summary>
    /// 获取所有已解锁的升级
    /// </summary>
    /// <returns>升级列表</returns>
    public List<SkillUpgradeType> GetUnlockedUpgrades()
    {
        return new List<SkillUpgradeType>(unlockedUpgrades_);
    }
    #endregion

    #region 锋利度Buff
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

    private void RemoveSharpnessBuff()
    {
        var attackPowerStat = playerStats_.GetStatByStatType(StatType.Damage);
        attackPowerStat?.RemoveModifier(SHARPNESS_BUFF);
    }
    #endregion

    #region 火焰附魔
    private void TryActivateFireEnchant()
    {
        if (Time.time < lastFireEnchantTime_ + fireEnchantCooldown_)
        {
            float remainingCooldown = (lastFireEnchantTime_ + fireEnchantCooldown_) - Time.time;
            Debug.Log($"[Skill_Blade] 火焰附魔冷却中，剩余 {remainingCooldown:F1} 秒");
            return;
        }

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

        ActivateFireEnchant();
    }

    private void ActivateFireEnchant()
    {
        lastFireEnchantTime_ = Time.time;
        currentEnchant_ = ElementType.Fire;

        var fireDamageStat = playerStats_.GetStatByStatType(StatType.FireDamage);
        if (fireDamageStat != null)
        {
            fireDamageStat.AddModifier(fireEnchantDamageBonus_, FIRE_ENCHANT_BUFF);
        }

        playerStats_.attackStats.elementType = ElementType.Fire;

        if (currentEnchantCo_ != null)
        {
            StopCoroutine(currentEnchantCo_);
        }
        currentEnchantCo_ = StartCoroutine(FireEnchantDurationCo());

        Debug.Log($"[Skill_Blade] 火焰附魔已激活！持续 {fireEnchantDuration_} 秒，火焰伤害 +{fireEnchantDamageBonus_}");
    }

    private System.Collections.IEnumerator FireEnchantDurationCo()
    {
        yield return new WaitForSeconds(fireEnchantDuration_);
        DeactivateFireEnchant();
    }

    private void DeactivateFireEnchant()
    {
        if (currentEnchant_ != ElementType.Fire)
            return;

        var fireDamageStat = playerStats_.GetStatByStatType(StatType.FireDamage);
        fireDamageStat?.RemoveModifier(FIRE_ENCHANT_BUFF);

        playerStats_.attackStats.elementType = ElementType.None;

        currentEnchant_ = ElementType.None;
        currentEnchantCo_ = null;

        Debug.Log("[Skill_Blade] 火焰附魔已失效");
    }
    #endregion

    #region 冰霜附魔
    private void TryActivateIceEnchant()
    {
        if (Time.time < lastIceEnchantTime_ + iceEnchantCooldown_)
        {
            float remainingCooldown = (lastIceEnchantTime_ + iceEnchantCooldown_) - Time.time;
            Debug.Log($"[Skill_Blade] 冰霜附魔冷却中，剩余 {remainingCooldown:F1} 秒");
            return;
        }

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

        ActivateIceEnchant();
    }

    private void ActivateIceEnchant()
    {
        lastIceEnchantTime_ = Time.time;
        currentEnchant_ = ElementType.Ice;

        var iceDamageStat = playerStats_.GetStatByStatType(StatType.IceDamage);
        if (iceDamageStat != null)
        {
            iceDamageStat.AddModifier(iceEnchantDamageBonus_, ICE_ENCHANT_BUFF);
        }

        playerStats_.attackStats.elementType = ElementType.Ice;

        if (currentEnchantCo_ != null)
        {
            StopCoroutine(currentEnchantCo_);
        }
        currentEnchantCo_ = StartCoroutine(IceEnchantDurationCo());

        Debug.Log($"[Skill_Blade] 冰霜附魔已激活！持续 {iceEnchantDuration_} 秒，冰霜伤害 +{iceEnchantDamageBonus_}");
    }

    private System.Collections.IEnumerator IceEnchantDurationCo()
    {
        yield return new WaitForSeconds(iceEnchantDuration_);
        DeactivateIceEnchant();
    }

    private void DeactivateIceEnchant()
    {
        if (currentEnchant_ != ElementType.Ice)
            return;

        var iceDamageStat = playerStats_.GetStatByStatType(StatType.IceDamage);
        iceDamageStat?.RemoveModifier(ICE_ENCHANT_BUFF);

        playerStats_.attackStats.elementType = ElementType.None;

        currentEnchant_ = ElementType.None;
        currentEnchantCo_ = null;

        Debug.Log("[Skill_Blade] 冰霜附魔已失效");
    }
    #endregion

    #region 公共查询方法
    public ElementType GetCurrentEnchant()
    {
        return currentEnchant_;
    }

    public bool IsFireEnchantOnCooldown()
    {
        return Time.time < lastFireEnchantTime_ + fireEnchantCooldown_;
    }

    public bool IsIceEnchantOnCooldown()
    {
        return Time.time < lastIceEnchantTime_ + iceEnchantCooldown_;
    }

    public float GetFireEnchantCooldownRemaining()
    {
        float remaining = (lastFireEnchantTime_ + fireEnchantCooldown_) - Time.time;
        return Mathf.Max(0, remaining);
    }

    public float GetIceEnchantCooldownRemaining()
    {
        float remaining = (lastIceEnchantTime_ + iceEnchantCooldown_) - Time.time;
        return Mathf.Max(0, remaining);
    }
    #endregion

    #region 清理
    private void OnDestroy()
    {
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

        if (currentEnchantCo_ != null)
        {
            StopCoroutine(currentEnchantCo_);
        }
    }
    #endregion

    #region 调试功能
    /// <summary>
    /// 调试：解锁所有升级
    /// </summary>
    [ContextMenu("解锁所有升级")]
    private void DebugUnlockAll()
    {
        UnlockUpgrade(SkillUpgradeType.Blade_Sharpness);
        UnlockUpgrade(SkillUpgradeType.Blade_Fire);
        UnlockUpgrade(SkillUpgradeType.Blade_Ice);
    }

    /// <summary>
    /// 调试：显示已解锁升级
    /// </summary>
    [ContextMenu("显示已解锁升级")]
    private void DebugShowUpgrades()
    {
        Debug.Log($"[Skill_Blade] 已解锁升级数量: {unlockedUpgrades_.Count}");
        foreach (var upgrade in unlockedUpgrades_)
        {
            Debug.Log($"  - {upgrade}");
        }
    }
    #endregion
}
