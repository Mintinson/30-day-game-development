using System;

/// <summary>
/// 主属性组
/// 序列化类，包含实体的四大基础属性统计
/// 这些是所有衍生属性计算的基础，影响实体的综合能力
/// 主属性的提升会为多个衍生属性提供加成效果
/// </summary>
[Serializable]
public class Stats_MainGroup
{
    /// <summary>
    /// 力量属性
    /// 影响物理攻击力的核心属性
    /// 每点力量通常提供固定的基础伤害加成
    /// 是物理输出型角色的主要属性
    /// </summary>
    public Stat strength;
    
    /// <summary>
    /// 敏捷属性
    /// 影响闪避能力和攻击速度的核心属性
    /// 每点敏捷提供一定的闪避值加成
    /// 是敏捷型和射手型角色的主要属性
    /// </summary>
    public Stat agility;  // 注意：原代码中agility拼写有误，保持一致性
    
    /// <summary>
    /// 智力属性
    /// 影响暴击率和魔法能力的核心属性
    /// 每点智力提供暴击率加成
    /// 是法师型和技能型角色的主要属性
    /// </summary>
    public Stat intelligence;
    
    /// <summary>
    /// 体质属性
    /// 影响生命值上限的核心属性
    /// 每点体质提供固定的生命值加成
    /// 是坦克型和生存型角色的主要属性
    /// </summary>
    public Stat vitality;
}
