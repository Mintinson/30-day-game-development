using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 资源属性组
/// 序列化类，包含实体的所有资源相关属性统计
/// 管理生命值、魔法值、体力值等消耗性资源的上限和恢复能力
/// 这些属性直接影响游戏中的生存能力和持续作战能力
/// </summary>
[Serializable]
public class Stat_ResourcesGroup 
{
    /// <summary>
    /// 最大生命值属性
    /// 决定实体的生命值上限
    /// 通常会受到体质属性的加成影响
    /// 是生存能力的最基础指标
    /// </summary>
    public Stat maxHealth;
    
    /// <summary>
    /// 生命值恢复属性
    /// 决定实体每秒自然恢复的生命值数量
    /// 用于实现生命值的被动恢复机制
    /// 提高持续作战和生存能力
    /// </summary>
    public Stat healthRegeneration;

    // TODO: 未来可扩展的资源类型
    // 最大魔法值属性 - 决定技能使用的资源上限
    // public Stat maxMana;
    
    // 魔法值恢复属性 - 决定魔法值的自然恢复速度  
    // public Stat manaRegeneration;
    
    // 最大体力值属性 - 决定冲刺、攻击等行动的资源上限
    // public Stat maxStamina;
    
    // 体力值恢复属性 - 决定体力的自然恢复速度
    // public Stat staminaRegeneration;
}
