using System;

/// <summary>
/// 攻击属性组
/// 序列化类，包含所有与攻击相关的属性统计
/// 用于组织和管理实体的攻击能力数值
/// 支持物理攻击和元素攻击的完整属性体系
/// </summary>
[Serializable]
public class Stat_AttackGroup
{
    #region 基础攻击属性
    /// <summary>
    /// 攻击力属性
    /// 决定实体的基础物理伤害输出
    /// 是伤害计算的核心数值
    /// </summary>
    public Stat attackPower;
    
    /// <summary>
    /// 攻击速度倍率属性
    /// 影响实体的攻击频率和动画播放速度
    /// 数值越高，攻击越快
    /// </summary>
    public Stat attackSpeedMultiplier;
    #endregion
    
    #region 暴击系统属性
    /// <summary>
    /// 暴击率属性
    /// 决定攻击触发暴击的概率
    /// 通常以百分比形式表示 (0-100)
    /// </summary>
    public Stat criticalChance;
    
    /// <summary>
    /// 暴击伤害属性
    /// 决定暴击时的伤害倍率
    /// 通常以百分比形式表示，如150表示1.5倍伤害
    /// </summary>
    public Stat criticalDamage;
    #endregion
    
    #region 护甲穿透属性
    /// <summary>
    /// 护甲穿透属性
    /// 决定攻击忽视目标护甲的能力
    /// 以百分比形式表示，可以降低目标的有效护甲值
    /// </summary>
    public Stat armorPenetration;
    #endregion
    
    #region 元素攻击系统
    /// <summary>
    /// 元素类型枚举
    /// 决定实体当前的攻击元素类型
    /// 影响元素伤害计算和元素交互效果
    /// 默认为无元素类型
    /// </summary>
    public ElementType elementType = ElementType.None;

    /// <summary>
    /// 火焰伤害属性
    /// 决定火焰元素攻击的额外伤害
    /// 与物理伤害叠加，可能触发燃烧等状态效果
    /// </summary>
    public Stat fireDamage;
    
    // TODO: 未来可扩展的元素伤害类型
    // 冰霜伤害属性 - 可能触发冰冻、减速等效果
    //public Stat iceDamage;
    
    // 闪电伤害属性 - 可能触发麻痹、链式攻击等效果
    //public Stat lightningDamage;
    #endregion
}
