using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 元素类型枚举
/// 定义游戏中所有可用的元素属性类型
/// 用于元素伤害计算、元素交互效果和状态异常系统
/// 支持元素克制关系和特殊效果触发机制
/// </summary>
public enum ElementType
{
    /// <summary>
    /// 火焰元素
    /// 特性：
    /// - 可以对敌人造成持续的燃烧伤害
    /// - 可以融化冰冻状态
    /// </summary>
    Fire,
    
    /// <summary>
    /// 冰霜元素  
    /// 特性：
    /// - 可以减缓敌人的移动和攻击速度
    /// - 对火焰元素有克制效果
    /// </summary>
    Ice,
    
    /// <summary>
    /// 无元素
    /// 表示纯物理攻击，不包含任何元素属性
    /// 不会触发元素相关的特殊效果
    /// 是最基础的攻击类型，不受元素抗性影响
    /// </summary>
    None
    
    // TODO: 未来可扩展的元素类型
    // Lightning,    // 闪电元素 - 可能造成麻痹效果或链式伤害
}
