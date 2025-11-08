using UnityEngine;

public class Entity_Coombat : MonoBehaviour
{
    private Entity_Stats stats_;
    private Entity_VFX entityVFX_;

    /// <summary>
    /// 攻击伤害值
    /// 此实体攻击时造成的基础伤害数值
    /// </summary>
    //[SerializeField] private int damage_ = 10;

    #region 目标检测配置
    [Header("目标检测配置")]
    /// <summary>
    /// 目标检测中心点
    /// 攻击范围检测的中心位置，通常设置在武器或攻击部位
    /// </summary>
    [SerializeField]
    private Transform targetCheck_;

    /// <summary>
    /// 目标检测半径
    /// 圆形攻击范围的半径大小，决定攻击距离
    /// </summary>
    [SerializeField]
    private float targetCheckRadius_;

    /// <summary>
    /// 目标层遮罩
    /// 定义哪些层的对象可以被此实体攻击
    /// 例如玩家只能攻击敌人层，敌人只能攻击玩家层
    /// </summary>
    [SerializeField]
    private LayerMask whatIsTarget_;
    #endregion

    #region 状态效果配置
    [Header("状态效果配置")]
    [SerializeField]
    private float defaultChillDuration_ = 2f;

    [SerializeField]
    private float defaultChillSlowPercentage_ = 0.3f;

    [SerializeField]
    private float defaultBurnedDuration_ = 2f;
    #endregion

    private void Awake()
    {
        stats_ = GetComponent<Entity_Stats>();
        entityVFX_ = GetComponent<Entity_VFX>();
    }

    /// <summary>
    /// 执行攻击
    /// 检测攻击范围内的所有目标并对其造成伤害
    /// 通常由动画事件在攻击动画的命中帧调用
    /// </summary>
    public void PerformAttack()
    {
        // 遍历攻击范围内检测到的所有碰撞体
        foreach (Collider2D collider in GetDetectedColliders())
        {
            // 尝试获取目标的生命值组件
            IDamagable targetHealth = collider.GetComponent<IDamagable>();

            if (targetHealth == null)
                continue;

            // 如果目标有生命值组件，则对其造成伤害
            if (targetHealth.TakeDamage(stats_.GetPhysicalDamage(), this.transform))
            {
                ApplyAttackEffect(collider);
            }
        }
    }

    public void ApplyAttackEffect(Collider2D attackee)
    {
        // TODO: 可以在这里添加攻击反馈效果，如击中音效、粒子效果等 (根据 TakeDamage 的返回值决定)
        ElementType element = stats_.GetElementType();

        entityVFX_.UpdateOnHitColor(element);
        entityVFX_.CreateOnHitVFX(attackee.transform);

        if (element != ElementType.None)
        {
            ApplyStatusEffect(attackee.transform, element);
        }
    }

    public void ApplyAttackEffect(
        Collider2D attackee,
        GameObject newVFX,
        ElementType newElement = ElementType.None,
        Quaternion? quaternion = null
    )
    {
        // TODO: 可以在这里添加攻击反馈效果，如击中音效、粒子效果等 (根据 TakeDamage 的返回值决定)
        if (newElement == ElementType.None)
        {
            newElement = stats_.GetElementType();
        }
        entityVFX_.UpdateOnHitColor(newElement);
        entityVFX_.CreateOnHitVFX(newVFX, attackee.transform, quaternion);

        if (newElement != ElementType.None)
        {
            ApplyStatusEffect(attackee.transform, newElement);
        }
    }

    public void ApplyStatusEffect(Transform target, ElementType element)
    {
        Entity_StatusHandler statusHandler = target.GetComponent<Entity_StatusHandler>();

        if (statusHandler == null)
        {
            return;
        }
        if (element == ElementType.Ice && statusHandler.CanBeApplied(ElementType.Ice))
        {
            statusHandler.ApplyChilledEffect(defaultChillDuration_, defaultChillSlowPercentage_);
        }
        else if (element == ElementType.Fire && statusHandler.CanBeApplied(ElementType.Fire))
        {
            statusHandler.ApplyBurnedEffect(defaultBurnedDuration_, stats_.GetFireDamage());
        }
    }

    /// <summary>
    /// 获取检测到的碰撞体
    /// 使用圆形范围检测获取攻击范围内的所有目标
    /// </summary>
    /// <returns>攻击范围内的所有目标碰撞体数组</returns>
    protected Collider2D[] GetDetectedColliders()
    {
        return Physics2D.OverlapCircleAll(targetCheck_.position, targetCheckRadius_, whatIsTarget_);
    }

    /// <summary>
    /// 绘制调试辅助图形
    /// 在Scene视图中显示攻击范围的可视化表示
    /// 帮助开发者调整攻击范围和位置
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck_.position, targetCheckRadius_);
    }
}
