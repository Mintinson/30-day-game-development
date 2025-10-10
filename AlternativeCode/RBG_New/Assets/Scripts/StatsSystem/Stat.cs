using System;
using UnityEngine;

/// <summary>
/// 属性基类
/// 表示游戏中的单个数值属性，如攻击力、生命值、护甲等
/// 提供属性值的封装和访问接口，支持序列化和Inspector显示
/// 是整个属性系统的基础组件，所有具体属性都基于此类实现
/// </summary>
[Serializable]
public class Stat
{
    /// <summary>
    /// 基础属性值
    /// 属性的原始数值，不包含任何修饰符或增益效果
    /// 通过SerializeField特性支持在Inspector中编辑
    /// 是所有属性计算的起始基础值
    /// </summary>
    [SerializeField] private float baseValue;

    /// <summary>
    /// 获取属性的当前有效值
    /// 目前返回基础值，未来可扩展支持装备、技能、Buff等修饰符
    /// 
    /// 扩展建议：
    /// - 可添加modifiers列表支持临时属性修改
    /// - 可添加百分比加成计算
    /// - 可添加最小值/最大值限制
    /// </summary>
    /// <returns>属性当前的有效数值</returns>
    public float GetValue()
    {
        // 当前实现：直接返回基础值
        // 未来可扩展为：baseValue + flatModifiers + (baseValue * percentageModifiers)
        return baseValue;
    }
    
    // TODO: 未来可扩展的功能
    // public void AddModifier(StatModifier modifier)     // 添加属性修饰符
    // public void RemoveModifier(StatModifier modifier)  // 移除属性修饰符
    // public void SetBaseValue(float value)              // 设置基础值
}
