using System;
using System.Collections.Generic;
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
    [SerializeField]
    private float baseValue;

    [SerializeField]
    private List<StatModifier> modifiers = new();

    private bool isDirty_ = true;
    private float finalValue_;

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
        //return baseValue;
        if (isDirty_)
        {
            finalValue_ = GetFinalValue();
            isDirty_ = false;
        }
        return finalValue_;
    }

    public float SetBaseValue(float value) // 设置基础值
    {
        baseValue = value;
        isDirty_ = true;
        return baseValue;
    }

    // TODO: 未来可扩展的功能
    public void AddModifier(float value, string source) // 添加属性修饰符
    {
        StatModifier modifier = new(value, source);
        modifiers.Add(modifier);
        isDirty_ = true;
    }

    public void RemoveModifier(string source) // 移除属性修饰符
    {
        modifiers.RemoveAll(m => m.source == source);
        isDirty_ = true;
    }

    // public void SetBaseValue(float value)              // 设置基础值

    private float GetFinalValue()
    {
        float finalValue = baseValue;

        foreach (var mod in modifiers)
        {
            finalValue += mod.value;
        }

        return finalValue;
    }
}

[Serializable]
public class StatModifier
{
    public float value;
    public string source;

    public StatModifier(float value, string source)
    {
        this.value = value;
        this.source = source;
    }
}
