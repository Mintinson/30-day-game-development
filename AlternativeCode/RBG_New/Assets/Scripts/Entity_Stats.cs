using UnityEngine;

/// <summary>
/// 实体属性统计系统
/// 管理实体的所有数值属性，包括资源、主属性、防御属性和攻击属性
/// 提供各种属性计算方法，支持复杂的伤害、防御、暴击等计算
/// 是游戏数值系统的核心组件，与战斗系统、技能系统等紧密配合
/// </summary>
public class Entity_Stats : MonoBehaviour
{
    public Stat_SetupSO defaultStatSetup_;

    #region 属性组引用
    /// <summary>
    /// 资源属性组
    /// 包含生命值、魔法值、体力值等基础资源属性
    /// </summary>
    public Stat_ResourcesGroup resources;

    /// <summary>
    /// 主属性组
    /// 包含力量、智力、敏捷、体质等基础属性
    /// 这些属性会影响其他派生属性的计算
    /// </summary>
    public Stats_MainGroup mainStats;

    /// <summary>
    /// 防御属性组
    /// 包含护甲、闪避、抗性等防御相关属性
    /// </summary>
    public Stat_DefendGroup defendStats;

    /// <summary>
    /// 攻击属性组
    /// 包含攻击力、暴击率、元素伤害等攻击相关属性
    /// </summary>
    public Stat_AttackGroup attackStats;

    #endregion

    private void Awake()
    {
        ApplyDefaultSetup();
    }

    #region 伤害计算方法
    /// <summary>
    /// 计算物理伤害
    /// 基于基础伤害和暴击系统计算最终物理伤害输出
    /// 会随机判定是否触发暴击，暴击时应用暴击倍率
    /// </summary>
    /// <param name="scaleFactor">伤害缩放系数，默认为1.0</param>
    /// <returns>计算后的物理伤害值</returns>
    public float GetPhysicalDamage(float scaleFactor = 1.0f)
    {
        float baseDamage = GetBaseDamage();

        // 暴击判定：随机数小于暴击率时触发暴击
        if (UnityEngine.Random.Range(0f, 100f) < GetCritcalChance())
        {
            // 暴击伤害 = 基础伤害 × (1 + 暴击倍率)
            return baseDamage * (1 + (GetCritcalRatio()));
        }

        // 普通伤害
        return baseDamage * scaleFactor;
    }

    /// <summary>
    /// 计算火焰伤害
    /// 获取实体的火焰元素伤害数值
    /// </summary>
    /// <param name="scaleFactor">伤害缩放系数，默认为1.0</param>
    /// <returns>火焰伤害值</returns>
    public float GetFireDamage(float scaleFactor = 1.0f)
    {
        return attackStats.fireDamage.GetValue() * scaleFactor;
    }
    #endregion

    #region 防御计算方法
    /// <summary>
    /// 计算护甲减伤比例
    /// 基于护甲值和穿透率计算最终的物理伤害减免比例
    /// 使用标准的护甲减伤公式：减伤 = 护甲 / (护甲 + 100)
    /// </summary>
    /// <param name="penetration">敌方的护甲穿透率 (0-1范围)</param>
    /// <param name="scaleFactor">计算缩放系数，默认为1.0</param>
    /// <returns>护甲减伤比例 (0-1范围)</returns>
    public float GetArmorMitigation(float penetration, float scaleFactor = 1.0f)
    {
        float totalArmor = defendStats.armor.GetValue();

        // 应用护甲穿透：穿透率越高，有效护甲越低
        totalArmor = totalArmor * Mathf.Clamp01(1 - penetration);

        // 标准护甲减伤公式
        float mitigation = totalArmor / (totalArmor + 100);

        // 如果需要限制最大减伤比例，可以启用以下代码：
        //mitigation = Mathf.Clamp(mitigation, 0, 0.9f); // 限制减伤比例在0到90%之间

        return mitigation * scaleFactor;
    }

    /// <summary>
    /// 计算冰冻减速抗性
    /// 获取对冰冻效果减速的抗性值
    /// TODO: 实现冰冻抗性系统 (用于减速比例计算)
    /// </summary>
    /// <param name="scaleFactor">计算缩放系数，默认为1.0</param>
    /// <returns>冰冻减速抗性值，当前返回0</returns>
    public float GetChillSlowDownMitigation(float scaleFactor = 1.0f)
    {
        // TODO: implement chill resist (for slow down ratio)
        //return defendStats.iceResist.GetValue() * scaleFactor;
        return 0.0f;
    }

    /// <summary>
    /// 计算燃烧伤害抗性
    /// 获取对燃烧效果伤害的抗性值
    /// TODO: 实现燃烧抗性系统 (用于伤害比例计算)
    /// </summary>
    /// <param name="scaleFactor">计算缩放系数，默认为1.0</param>
    /// <returns>燃烧伤害抗性值，当前返回0</returns>
    public float GetBurnDamageMitigation(float scaleFactor = 1.0f)
    {
        // TODO: implement burn resist (for damage ratio)
        return 0.0f;
    }

    /// <summary>
    /// 计算魔法效果持续时间减免
    /// 基于魔法抗性计算对魔法效果持续时间的减免比例
    /// 抗性越高，魔法效果持续时间越短
    /// </summary>
    /// <param name="scaleFactor">计算缩放系数，默认为1.0</param>
    /// <returns>魔法效果持续时间减免比例 (0-1范围)</returns>
    public float GetMagicEffectDurationMitigation(float scaleFactor = 1.0f)
    {
        float res = defendStats.magicResist.GetValue() * scaleFactor;
        res = Mathf.Clamp01(res); // 确保结果在0-1范围内
        return res;
    }
    #endregion

    #region 基础属性获取方法
    /// <summary>
    /// 获取护甲穿透率
    /// 将百分比形式的护甲穿透转换为0-1范围的比例值
    /// </summary>
    /// <returns>护甲穿透率 (0-1范围)</returns>
    public float GetArmorPenetration()
    {
        return attackStats.armorPenetration.GetValue() / 100;
    }

    /// <summary>
    /// 获取基础伤害
    /// 计算基础攻击伤害：攻击力 + 力量属性加成
    /// 力量属性每点提供1点基础伤害
    /// </summary>
    /// <returns>基础伤害值</returns>
    public float GetBaseDamage()
    {
        return attackStats.attackPower.GetValue() + mainStats.strength.GetValue() * 1;
    }

    /// <summary>
    /// 获取最大生命值
    /// 计算最大生命值：基础生命值 + 体质属性加成
    /// 体质属性每点提供1点生命值
    /// </summary>
    /// <returns>最大生命值</returns>
    public float GetMaxHealth()
    {
        return resources.maxHealth.GetValue() + mainStats.vitality.GetValue() * 1;
    }

    /// <summary>
    /// 获取闪避值
    /// 计算闪避能力：基础闪避 + 敏捷属性加成
    /// 敏捷属性每点提供0.2点闪避值
    /// </summary>
    /// <returns>闪避值</returns>
    public float GetEvasion()
    {
        return defendStats.evasion.GetValue() + mainStats.agility.GetValue() * 0.2f;
    }

    /// <summary>
    /// 获取暴击率
    /// 计算暴击概率：基础暴击率 + 智力属性加成
    /// 智力属性每点提供0.1%暴击率
    /// </summary>
    /// <returns>暴击率百分比</returns>
    public float GetCritcalChance()
    {
        return attackStats.criticalChance.GetValue() + mainStats.intelligence.GetValue() * 0.1f;
    }

    /// <summary>
    /// 获取暴击倍率
    /// 将百分比形式的暴击伤害转换为倍率值
    /// 返回值范围：[0, +∞)，例如150%暴击伤害返回1.5
    /// </summary>
    /// <returns>暴击伤害倍率</returns>
    public float GetCritcalRatio()
    {
        return attackStats.criticalDamage.GetValue() / 100;
    }

    /// <summary>
    /// 获取元素类型
    /// 返回实体当前的攻击元素类型
    /// 用于元素伤害计算和元素交互系统
    /// </summary>
    /// <returns>当前的元素类型枚举值</returns>
    public ElementType GetElementType()
    {
        return attackStats.elementType;
    }
    #endregion

    public Stat GetStatByStatType(StatType type)
    {
        Stat LogAndReturnNull()
        {
            Debug.LogWarning(
                $"[GetStatByStatType] - No stat found for type: {type}. Returning null."
            );
            return null;
        }
        return type switch
        {
            StatType.MaxHealth => resources.maxHealth,
            StatType.HealthRegeneration => resources.healthRegeneration,
            StatType.Strength => mainStats.strength,
            StatType.Agility => mainStats.agility,
            StatType.Intelligence => mainStats.intelligence,
            StatType.Vitality => mainStats.vitality,
            StatType.AttackSpeed => attackStats.attackSpeedMultiplier,
            StatType.Damage => attackStats.attackPower,
            StatType.CriticalChance => attackStats.criticalChance,
            StatType.CriticalPower => attackStats.criticalDamage,
            StatType.ArmorPenetration => attackStats.armorPenetration,
            StatType.FireDamage => attackStats.fireDamage,
            StatType.IceDamage => attackStats.iceDamage,
            StatType.Armor => defendStats.armor,
            StatType.Evasion => defendStats.evasion,
            StatType.IceResistance => defendStats.iceResist,
            StatType.FireResistance => defendStats.fireResist,
            _ => LogAndReturnNull(),
        };
    }

    private void ApplyDefaultSetup()
    {
        if (defaultStatSetup_ != null)
        {
            mainStats.agility.SetBaseValue(defaultStatSetup_.agility);
            mainStats.intelligence.SetBaseValue(defaultStatSetup_.intelligence);
            mainStats.strength.SetBaseValue(defaultStatSetup_.strength);
            mainStats.vitality.SetBaseValue(defaultStatSetup_.vitality);

            resources.maxHealth.SetBaseValue(defaultStatSetup_.maxHealth);
            resources.healthRegeneration.SetBaseValue(defaultStatSetup_.healthReg);

            attackStats.attackPower.SetBaseValue(defaultStatSetup_.attackPower);
            attackStats.attackSpeedMultiplier.SetBaseValue(defaultStatSetup_.attackSpeedMultiplier);
            attackStats.criticalChance.SetBaseValue(defaultStatSetup_.criticalChance);
            attackStats.criticalDamage.SetBaseValue(defaultStatSetup_.criticalDamage);
            attackStats.armorPenetration.SetBaseValue(defaultStatSetup_.armorPenetration);
            attackStats.elementType = defaultStatSetup_.elementType;
            attackStats.fireDamage.SetBaseValue(defaultStatSetup_.fireDamage);
            attackStats.iceDamage.SetBaseValue(defaultStatSetup_.iceDamage);

            defendStats.armor.SetBaseValue(defaultStatSetup_.armor);
            defendStats.magicResist.SetBaseValue(defaultStatSetup_.magicResist);
            defendStats.evasion.SetBaseValue(defaultStatSetup_.evasion);
            defendStats.fireResist.SetBaseValue(defaultStatSetup_.fireResist);
            defendStats.iceResist.SetBaseValue(defaultStatSetup_.iceResist);
        }
        else
        {
            Debug.LogWarning("[Entity_Stats] - No default Stat Setup assigned.");
        }
    }
}
