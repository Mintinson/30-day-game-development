using System;

/// <summary>
/// 防御属性组
/// 序列化类，包含所有与防御和抗性相关的属性统计
/// 用于组织和管理实体的防御能力数值
/// 支持物理防御和各种元素抗性的完整属性体系
/// </summary>
[Serializable]
public class Stat_DefendGroup
{
    #region 基础防御属性
    /// <summary>
    /// 护甲属性
    /// 决定实体对物理伤害的减免能力
    /// 通过护甲减伤公式计算最终的物理伤害减免比例
    /// 护甲值越高，受到的物理伤害越少
    /// </summary>
    public Stat armor;
    
    /// <summary>
    /// 闪避属性
    /// 决定实体完全避免攻击的概率
    /// 成功闪避的攻击不会造成任何伤害
    /// 通常与敏捷属性有关联加成
    /// </summary>
    public Stat evasion;
    #endregion
    
    #region 魔法抗性属性
    /// <summary>
    /// 魔法抗性属性
    /// 用于减少魔法效果的持续时间
    /// 抗性越高，负面魔法效果(如减速、眩晕等)持续时间越短
    /// 是对抗法师类敌人的重要属性
    /// </summary>
    public Stat magicResist;   // for magic effect duration reduction
    #endregion
    
    #region 元素抗性属性
    /// <summary>
    /// 火焰抗性属性
    /// 决定对火焰伤害和火焰状态效果的抗性
    /// 可以减少燃烧伤害和燃烧持续时间
    /// 对抗火系攻击的专门防御属性
    /// </summary>
    public Stat fireResist;
    
    /// <summary>
    /// 冰霜抗性属性
    /// 决定对冰霜伤害和冰霜状态效果的抗性
    /// 可以减少冰冻时间和减速效果强度
    /// 对抗冰系攻击的专门防御属性
    /// </summary>
    public Stat iceResist;
    
    // TODO: 未来可扩展的元素抗性类型
    // 闪电抗性属性 - 对抗雷电伤害和麻痹效果
    //public Stat lightningResist;
    #endregion
}
