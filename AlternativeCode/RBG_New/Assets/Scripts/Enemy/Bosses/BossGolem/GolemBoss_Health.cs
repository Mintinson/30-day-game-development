using UnityEngine;

/// <summary>
/// 石魔Boss生命值管理器
/// 继承自Boss_Health，专门处理石魔Boss的特殊伤害机制
/// 支持回血护盾的元素克制系统
/// </summary>
public class GolemBoss_Health : Boss_Health
{
    /// <summary>
    /// GolemBoss组件引用
    /// </summary>
    private GolemBoss golemBoss_ => GetComponent<GolemBoss>();

    /// <summary>
    /// 回血护盾技能状态引用
    /// </summary>
    private GolemSkill_HealingShieldState healingShieldState_;

    /// <summary>
    /// 初始化
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
    }

    /// <summary>
    /// 启动
    /// </summary>
    protected override void Start()
    {
        base.Start();

        // 获取回血护盾技能状态的引用
        // 延迟获取，确保技能已经初始化
        StartCoroutine(InitializeHealingShieldReferenceCo());
    }

    /// <summary>
    /// 延迟初始化护盾引用协程
    /// </summary>
    /// <returns></returns>
    private System.Collections.IEnumerator InitializeHealingShieldReferenceCo()
    {
        // 等待一帧，确保Boss技能已初始化
        yield return null;

        if (golemBoss_ != null)
        {
            // 使用GolemBoss提供的公共方法获取护盾状态
            healingShieldState_ = golemBoss_.GetHealingShieldState();

            if (healingShieldState_ != null)
            {
                Debug.Log("[GolemBoss_Health] 护盾状态引用获取成功");
            }
            else
            {
                Debug.LogWarning("[GolemBoss_Health] 未找到护盾状态");
            }
        }
    }

    /// <summary>
    /// 石魔Boss受到伤害处理
    /// 重写伤害处理方法，添加护盾元素克制检查
    /// </summary>
    /// <param name="damage">受到的伤害数值</param>
    /// <param name="damageDealer">造成伤害的对象Transform</param>
    /// <returns>是否成功击中目标</returns>
    public override bool TakeDamage(float damage, Transform damageDealer)
    {
        // 如果在护盾状态，检查元素克制
        if (healingShieldState_ != null && healingShieldState_.IsShielding())
        {
            // 获取攻击的元素类型
            ElementType attackElement = GetAttackElementType(damageDealer);

            // 检查护盾是否接受此伤害
            bool acceptDamage = healingShieldState_.HandleDamage(damage, attackElement);

            if (!acceptDamage)
            {
                // 免疫伤害
                Debug.Log($"[GolemBoss_Health] 护盾免疫了来自 {damageDealer.name} 的攻击");
                return false;
            }

            // 克制元素攻击，伤害有所减免
            damage *= 0.5f;
            Debug.Log($"[GolemBoss_Health] 护盾受到克制元素攻击，伤害减免至 {damage}");
        }

        // 执行基类的伤害处理逻辑
        return base.TakeDamage(damage, damageDealer);
    }

    /// <summary>
    /// 获取攻击的元素类型
    /// </summary>
    /// <param name="damageDealer">造成伤害的对象</param>
    /// <returns>攻击的元素类型</returns>
    private ElementType GetAttackElementType(Transform damageDealer)
    {
        // 尝试从攻击者获取元素类型
        // 优先级：技能 > 武器 > 玩家基础属性

        // 检查是否为玩家的技能攻击
        var skillEffect = damageDealer.GetComponent<IElementalAttack>();
        if (skillEffect != null)
        {
            return skillEffect.GetElementType();
        }

        // 检查玩家的武器元素
        var player = damageDealer.GetComponent<Player>();
        if (player != null)
        {
            var stats = player.GetComponent<Entity_Stats>();
            if (stats != null)
            {
                return stats.GetElementType();
            }
        }

        // 默认无元素
        return ElementType.None;
    }
}

/// <summary>
/// 元素攻击接口
/// 用于标识具有元素属性的攻击
/// </summary>
public interface IElementalAttack
{
    /// <summary>
    /// 获取元素类型
    /// </summary>
    /// <returns>元素类型</returns>
    ElementType GetElementType();
}
