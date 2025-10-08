using UnityEngine;

/// <summary>
/// 敌人生命值管理器
/// 继承自Entity_Health，专门处理敌人的生命值和受伤逻辑
/// 扩展了基础伤害处理，添加了敌人特有的AI反应机制
/// 当受到玩家攻击时会自动进入战斗状态，增强游戏的交互性
/// </summary>
public class Enemy_Health : Entity_Health
{
    /// <summary>
    /// 敌人组件引用（属性方式）
    /// 使用lambda表达式提供便捷的敌人组件访问
    /// 避免了在字段中重复获取组件的开销
    /// </summary>
    private Enemy enemy_ => GetComponent<Enemy>();

    /// <summary>
    /// 敌人受到伤害处理
    /// 重写基类的伤害处理方法，添加敌人特有的AI反应
    /// 当受到玩家攻击时，敌人会立即进入战斗状态进行反击
    /// </summary>
    /// <param name="damage">受到的伤害数值</param>
    /// <param name="damageDealer">造成伤害的对象Transform</param>
    /// <returns>是否成功击中目标</returns>
    public override bool TakeDamage(float damage, Transform damageDealer)
    {
        // 先执行基类的伤害处理逻辑
        // 包括伤害计算、视觉效果、击退效果等
        // 如果敌人已死亡，不执行后续AI逻辑
        if (!base.TakeDamage(damage, damageDealer))
            return false;

        // 检查伤害来源是否为玩家
        // 如果是玩家造成的伤害，触发敌人的战斗反应
        if (damageDealer.GetComponent<Player>() != null)
            enemy_.TryEnterBattleState(damageDealer);
        return true;
    }
}
