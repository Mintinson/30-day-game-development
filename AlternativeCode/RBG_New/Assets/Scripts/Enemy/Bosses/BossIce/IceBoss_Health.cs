using UnityEngine;

/// <summary>
/// 冰霜Boss生命值管理器
/// 继承自Boss_Health，专门处理冰霜Boss的生命值和背刺防护机制
/// 扩展了基础生命值功能，增加了背刺防护系统和弹反处理
/// 
/// Unity Inspector配置说明：
/// 1. 将此脚本添加到IceBoss上，替代普通的Boss_Health
/// 2. 配置背刺防护相关参数
/// 3. 确保IceBoss有Entity_Health组件作为基础
/// </summary>
public class IceBoss_Health : Boss_Health
{
    /// <summary>
    /// IceBoss引用（属性方式）
    /// 使用lambda表达式提供便捷的IceBoss组件访问
    /// 自动从Enemy引用转换为IceBoss引用
    /// </summary>
    private IceBoss iceBoss => GetComponent<IceBoss>();

    /// <summary>
    /// 冰霜Boss血量组件初始化
    /// 继承Boss_Health的所有功能并扩展IceBoss特有功能
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
    }

    /// <summary>
    /// 冰霜Boss组件启动
    /// 订阅IceBoss特有的事件
    /// </summary>
    protected override void Start()
    {
        base.Start();

        // 订阅IceBoss特有事件
        if (iceBoss != null)
        {
            iceBoss.OnBackstabProtectionActivated += OnBackstabProtectionActivated;
            iceBoss.OnBackstabProtectionDeactivated += OnBackstabProtectionDeactivated;
        }
    }

    /// <summary>
    /// 冰霜Boss受到伤害处理
    /// 重写Boss的伤害处理方法，添加背刺防护逻辑
    /// 当受到玩家攻击时，检查背刺防护状态
    /// </summary>
    /// <param name="damage">受到的伤害数值</param>
    /// <param name="damageDealer">造成伤害的对象Transform</param>
    /// <returns>是否成功击中目标</returns>
    public override bool TakeDamage(float damage, Transform damageDealer)
    {
        // 检查背刺防护
        if (iceBoss != null && iceBoss.HasBackstabProtection() && !IsAttackFromBehind(damageDealer))
        {
            Debug.Log($"[IceBoss_Health] 背刺防护激活，前方攻击被抵挡");

            // 播放防护特效或音效
            PlayProtectionBlockEffect();

            return false; // 攻击被阻挡
        }

        // 执行正常伤害逻辑
        bool damaged = base.TakeDamage(damage, damageDealer);

        if (damaged && iceBoss != null)
        {
            // 检查是否需要激活背刺防护
            CheckAndActivateBackstabProtection();
        }

        return damaged;
    }

    /// <summary>
    /// 检查攻击是否来自背后
    /// </summary>
    /// <param name="attacker">攻击者</param>
    /// <returns>是否来自背后</returns>
    private bool IsAttackFromBehind(Transform attacker)
    {
        if (attacker == null || iceBoss == null)
            return false;

        //Vector3 toAttacker = (attacker.position - transform.position).normalized;
        //Vector3 bossForward = iceBoss.faceRight_ ? Vector3.right : Vector3.left;

        //// 计算攻击方向与Boss朝向的点积
        //float dot = Vector3.Dot(toAttacker, bossForward);

        float threshold = 0.3f;
        return iceBoss.faceRight_ ? attacker.position.x < transform.position.x - threshold
                                  : attacker.position.x > transform.position.x + threshold;

        // 如果点积小于0，说明攻击来自背后
        //return dot < 0;
    }

    /// <summary>
    /// 检查并激活背刺防护
    /// 当血量低于阈值时自动激活背刺防护
    /// </summary>
    private void CheckAndActivateBackstabProtection()
    {
        if (iceBoss == null)
            return;

        float healthPercent = GetHpPercentage();

        if (healthPercent <= iceBoss.backstabProtectionThreshold && !iceBoss.HasBackstabProtection())
        {
            iceBoss.ActivateBackstabProtection();
        }
    }

    /// <summary>
    /// 处理Boss特有的受伤反应
    /// 重写基类方法，添加IceBoss特殊反应
    /// </summary>
    /// <param name="damage">受到的伤害数值</param>
    private void HandleIceBossDamageReaction(float damage)
    {
        if (iceBoss == null)
            return;

        // 检查是否为重伤
        float healthPercent = GetCurrentHp() / GetMaxHealth();
        float damagePercent = damage / GetMaxHealth();

        if (damagePercent >= 0.2f) // 重伤阈值
        {
            OnHeavyDamageReaction();
        }
        else if (healthPercent <= 0.5f) // 中血量反应
        {
            OnMidHealthReaction();
        }
    }

    /// <summary>
    /// 重伤反应
    /// 单次伤害较大时的特殊反应
    /// </summary>
    protected override void OnHeavyDamageReaction()
    {
        base.OnHeavyDamageReaction();
        // 重伤时的特殊效果
        // 例如：强制激活技能、短暂无敌等
        if (iceBoss != null)
        {
            // 重伤时有概率立即激活背刺防护
            if (!iceBoss.HasBackstabProtection() && Random.value < 0.3f)
            {
                iceBoss.ActivateBackstabProtection();
                Debug.Log("[IceBoss_Health] 重伤触发紧急防护！");
            }
        }
    }

    /// <summary>
    /// 背刺防护激活事件处理
    /// </summary>
    /// <param name="iceBoss">激活防护的IceBoss</param>
    private void OnBackstabProtectionActivated(IceBoss iceBoss)
    {
        Debug.Log($"[IceBoss_Health] {iceBoss.GetBossName()} 的背刺防护已激活");

        // 可以添加防护激活时的生命值处理逻辑
        // 例如：短暂的生命值回复、伤害减免等
    }

    /// <summary>
    /// 背刺防护失效事件处理
    /// </summary>
    /// <param name="iceBoss">失效防护的IceBoss</param>
    private void OnBackstabProtectionDeactivated(IceBoss iceBoss)
    {
        Debug.Log($"[IceBoss_Health] {iceBoss.GetBossName()} 的背刺防护已失效");

        // 可以添加防护失效时的生命值处理逻辑
    }

    /// <summary>
    /// 播放防护阻挡特效
    /// 当攻击被背刺防护阻挡时播放的效果
    /// </summary>
    private void PlayProtectionBlockEffect()
    {
        Debug.Log("[IceBoss_Health] 播放背刺防护阻挡特效");

        // 这里可以添加特效播放逻辑：
        // - 播放阻挡音效
        // - 显示防护光盾效果
        // - 屏幕震动
        // - 粒子特效等

        // 示例特效调用：
        // if (iceBoss.protectionBlockEffectPrefab != null)
        // {
        //   Instantiate(iceBoss.protectionBlockEffectPrefab, transform.position, Quaternion.identity);
        // }

        // AudioManager.instance?.PlaySFX("protection_block");
        // CameraShake.instance?.ShakeCamera(0.1f, 0.05f);
    }

    /// <summary>
    /// IceBoss死亡处理
    /// 添加IceBoss特有的死亡逻辑
    /// </summary>
    public void OnIceBossDeath()
    {
        // 清理防护效果
        if (iceBoss != null && iceBoss.HasBackstabProtection())
        {
            iceBoss.DeactivateBackstabProtection();
        }

        Debug.Log($"[IceBoss_Health] {iceBoss?.GetBossName() ?? "IceBoss"} 冰霜之力消散...");
    }

    /// <summary>
    /// 组件销毁时的清理
    /// </summary>
    private void OnDestroy()
    {
        // 取消订阅IceBoss事件
        if (iceBoss != null)
        {
            iceBoss.OnBackstabProtectionActivated -= OnBackstabProtectionActivated;
            iceBoss.OnBackstabProtectionDeactivated -= OnBackstabProtectionDeactivated;
        }
    }

    /// <summary>
    /// 强制激活防护（调试用）
    /// </summary>
    [ContextMenu("强制激活背刺防护")]
    public void ForceActivateProtection()
    {
        if (iceBoss != null)
        {
            iceBoss.ActivateBackstabProtection();
        }
    }

    /// <summary>
    /// 测试背刺攻击（调试用）
    /// </summary>
    [ContextMenu("测试背刺攻击")]
    public void TestBackstabAttack()
    {
        // 模拟来自背后的攻击
        Vector3 behindPosition = transform.position + (iceBoss.faceRight_ ? Vector3.left : Vector3.right) * 2f;

        // 创建一个临时的攻击者位置
        GameObject tempAttacker = new GameObject("TempAttacker");
        tempAttacker.transform.position = behindPosition;

        // 测试伤害
        TakeDamage(10f, tempAttacker.transform);

        // 清理临时对象
        DestroyImmediate(tempAttacker);
    }

    /// <summary>
    /// 测试正面攻击（调试用）
    /// </summary>
    [ContextMenu("测试正面攻击")]
    public void TestFrontalAttack()
    {
        // 模拟来自前方的攻击
        Vector3 frontPosition = transform.position + (iceBoss.faceRight_ ? Vector3.right : Vector3.left) * 2f;

        // 创建一个临时的攻击者位置
        GameObject tempAttacker = new GameObject("TempAttacker");
        tempAttacker.transform.position = frontPosition;

        // 测试伤害
        TakeDamage(10f, tempAttacker.transform);

        // 清理临时对象
        DestroyImmediate(tempAttacker);
    }
}