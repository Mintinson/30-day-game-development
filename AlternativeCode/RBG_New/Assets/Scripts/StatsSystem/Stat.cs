using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 属性基类
/// 表示游戏中的单个数值属性，如攻击力、生命值、护甲等
/// 提供属性值的封装和访问接口，支持序列化和Inspector显示
/// 支持属性修饰符系统，可以动态添加临时加成效果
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

    /// <summary>
    /// 属性修饰符列表
    /// 存储所有临时应用于此属性的修饰符
    /// 支持来自装备、技能、Buff等系统的属性加成
    /// </summary>
    [SerializeField]
    private List<StatModifier> modifiers = new();

    /// <summary>
    /// 脏标记
    /// 当基础值或修饰符发生变化时设置为true
    /// 用于优化性能，只有在需要时才重新计算最终值
    /// </summary>
    private bool isDirty_ = true;
    
    /// <summary>
    /// 缓存的最终属性值
    /// 存储计算后的最终属性值，避免重复计算
    /// </summary>
    private float finalValue_;

    /// <summary>
    /// 获取属性的当前有效值
    /// 计算基础值和所有修饰符的总和
    /// 使用脏标记优化性能，只有在数值改变时才重新计算
    /// </summary>
    /// <returns>属性当前的有效数值（基础值 + 所有修饰符）</returns>
    public float GetValue()
    {
        // 只有在数值发生变化时才重新计算
        if (isDirty_)
        {
            finalValue_ = GetFinalValue();
            isDirty_ = false;
        }
        return finalValue_;
    }

    /// <summary>
    /// 设置基础属性值
    /// 修改属性的基础数值并触发重新计算
    /// </summary>
    /// <param name="value">新的基础属性值</param>
    /// <returns>设置后的基础属性值</returns>
    public float SetBaseValue(float value)
    {
        baseValue = value;
        isDirty_ = true; // 标记需要重新计算
        return baseValue;
    }

    /// <summary>
    /// 添加属性修饰符
    /// 为属性添加临时的数值修改，可以来自装备、技能、Buff等
    /// 支持多个相同来源的修饰符，但通常建议先移除再添加以避免叠加
    /// </summary>
    /// <param name="value">修饰符的数值（正数为加成，负数为减少）</param>
    /// <param name="source">修饰符的来源标识（如"装备_剑", "技能_祝福"等）</param>
    public void AddModifier(float value, string source)
    {
        StatModifier modifier = new(value, source);
        modifiers.Add(modifier);
        isDirty_ = true; // 标记需要重新计算
    }

    /// <summary>
    /// 移除指定来源的所有属性修饰符
    /// 根据来源标识移除对应的修饰符，通常在装备卸下或效果结束时调用
    /// 如果存在多个相同来源的修饰符，会全部移除
    /// </summary>
    /// <param name="source">要移除的修饰符来源标识</param>
    public void RemoveModifier(string source)
    {
        modifiers.RemoveAll(m => m.source == source);
        isDirty_ = true; // 标记需要重新计算
    }

    /// <summary>
    /// 计算最终属性值
    /// 将基础值与所有修饰符相加得到最终结果
    /// 私有方法，由GetValue()调用
    /// </summary>
    /// <returns>计算后的最终属性值</returns>
    private float GetFinalValue()
    {
        float finalValue = baseValue;

        // 遍历所有修饰符并累加到基础值上
        foreach (var mod in modifiers)
        {
            finalValue += mod.value;
        }

        return finalValue;
    }

    /// <summary>
    /// 获取当前修饰符数量
    /// 供调试和UI显示使用
    /// </summary>
    /// <returns>当前应用的修饰符数量</returns>
    public int GetModifierCount()
    {
        return modifiers.Count;
    }

    /// <summary>
    /// 获取基础属性值（不包含修饰符）
    /// 供外部系统查询原始属性值
    /// </summary>
    /// <returns>基础属性值</returns>
    public float GetBaseValue()
    {
        return baseValue;
    }

    /// <summary>
    /// 清除所有修饰符
    /// 移除所有临时效果，恢复到只有基础值的状态
    /// </summary>
    public void ClearAllModifiers()
    {
        modifiers.Clear();
        isDirty_ = true;
    }
}

/// <summary>
/// 属性修饰符类
/// 表示对属性的临时修改，包含数值和来源信息
/// 支持序列化，可以在Inspector中查看和调试
/// </summary>
[Serializable]
public class StatModifier
{
    /// <summary>
    /// 修饰符数值
    /// 正数表示增加属性，负数表示减少属性
    /// </summary>
    public float value;
    
    /// <summary>
    /// 修饰符来源
    /// 标识修饰符的来源，如装备名称、技能名称等
    /// 用于管理和移除特定来源的修饰符
    /// </summary>
    public string source;

    /// <summary>
    /// 属性修饰符构造函数
    /// 创建一个新的属性修饰符实例
    /// </summary>
    /// <param name="value">修饰符数值</param>
    /// <param name="source">修饰符来源标识</param>
    public StatModifier(float value, string source)
    {
        this.value = value;
        this.source = source;
    }

    /// <summary>
    /// 重写ToString方法，便于调试显示
    /// </summary>
    /// <returns>修饰符的字符串表示</returns>
    public override string ToString()
    {
        return $"{source}: {(value >= 0 ? "+" : "")}{value}";
    }
}
