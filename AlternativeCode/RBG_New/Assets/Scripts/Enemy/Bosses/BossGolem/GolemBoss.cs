using System.Collections;
using UnityEngine;

/// <summary>
/// 石魔Boss - 继承自Boss基类
/// 管理石魔Boss的特殊技能系统和防御机制
/// 
/// 技能系统：
/// 1. 技能瞬移：短暂蓄力后瞬移到远离玩家的位置并产生爆炸
/// 2. 飞石攻击：发射飞石造成伤害和流血效果
/// 3. 原地回血：免疫普通攻击，需要使用克制元素打破防御
/// 4. 必杀技超级激光：瞬移到1/3位置发射激光，持续伤害和击退
/// 
/// 特性：
/// - 无法随意移动（只能通过技能移动）
/// - 血量低于30%时增强护甲值
/// 
/// Unity Inspector配置说明：
/// 1. 继承Boss的所有基础配置
/// 2. Teleport Blast: 技能瞬移参数
/// 3. Rock Throw: 飞石攻击参数  
/// 4. Healing Shield: 原地回血参数
/// 5. Super Laser: 超级激光参数
/// 6. Low Health Armor Boost: 低血量护甲加成
/// </summary>
public class GolemBoss : Boss
{
    #region 技能1 - 技能瞬移
    [Header("技能1 - 技能瞬移")]
    /// <summary>
    /// 瞬移距离
    /// </summary>
    public float teleportDistance = 8f;

    /// <summary>
    /// 爆炸范围
    /// </summary>
    public float explosionRange = 3f;

    /// <summary>
    /// 爆炸伤害
    /// </summary>
    public float explosionDamage = 30f;

    /// <summary>
    /// 蓄力时间
    /// </summary>
    public float teleportChargeTime = 1.2f;

    /// <summary>
    /// 技能冷却时间
    /// </summary>
    public float teleportCooldown = 8f;

    /// <summary>
    /// 近距离触发阈值
    /// </summary>
    public float teleportTriggerDistance = 3f;

    /// <summary>
    /// 爆炸特效预制体
    /// </summary>
    public GameObject explosionEffectPrefab;
    #endregion

    #region 技能2 - 飞石攻击
    [Header("技能2 - 飞石攻击")]
    /// <summary>
    /// 飞石预制体
    /// </summary>
    public GameObject rockProjectilePrefab;

    /// <summary>
    /// 飞石发射点
    /// </summary>
    public Transform rockFirePoint;

    /// <summary>
    /// 飞石伤害
    /// </summary>
    public float rockDamage = 25f;

    /// <summary>
    /// 流血持续时间
    /// </summary>
    public float bleedDuration = 2f;

    /// <summary>
    /// 流血伤害（每秒）
    /// </summary>
    public float bleedDamagePerSecond = 5f;

    /// <summary>
    /// 飞石速度
    /// </summary>
    public float rockSpeed = 10f;

    /// <summary>
    /// 飞石最大距离
    /// </summary>
    public float rockMaxDistance = 15f;

    /// <summary>
    /// 技能冷却时间
    /// </summary>
    public float rockThrowCooldown = 6f;
    #endregion

    #region 技能3 - 原地回血
    [Header("技能3 - 原地回血")]
    /// <summary>
    /// 回血触发血量阈值（百分比）
    /// </summary>
    [Range(0f, 1f)]
    public float healingTriggerThreshold = 0.5f;

    /// <summary>
    /// 回血持续时间
    /// </summary>
    public float healingDuration = 8f;

    /// <summary>
    /// 每秒回血量（百分比）
    /// </summary>
    public float healingPerSecond = 0.05f;

    /// <summary>
    /// 技能冷却时间
    /// </summary>
    public float healingCooldown = 20f;

    /// <summary>
    /// 打破防御所需元素伤害阈值
    /// </summary>
    public float shieldBreakThreshold = 100f;

    /// <summary>
    /// 防御护盾特效预制体
    /// </summary>
    public GameObject shieldEffectPrefab;
    #endregion

    #region 技能4 - 超级激光
    [Header("技能4 - 超级激光")]
    /// <summary>
    /// 激光蓄力时间
    /// </summary>
    public float laserChargeTime = 2f;

    /// <summary>
    /// 激光持续时间
    /// </summary>
    public float laserDuration = 3f;

    /// <summary>
    /// 激光每秒伤害
    /// </summary>
    public float laserDamagePerSecond = 50f;

    /// <summary>
    /// 激光击退力度
    /// </summary>
    public float laserKnockbackForce = 10f;

    /// <summary>
    /// 技能冷却时间
    /// </summary>
    public float laserCooldown = 25f;

    /// <summary>
    /// 激光特效预制体
    /// </summary>
    public GameObject laserEffectPrefab;

    /// <summary>
    /// 激光发射点
    /// </summary>
    public Transform laserFirePoint;
    #endregion

    #region 低血量强化
    [Header("低血量强化")]
    /// <summary>
    /// 低血量触发阈值（百分比）
    /// </summary>
    [Range(0f, 1f)]
    public float lowHealthThreshold = 0.3f;

    /// <summary>
    /// 护甲增强值
    /// </summary>
    public float armorBoostAmount = 50f;

    /// <summary>
    /// 是否已经触发低血量强化
    /// </summary>
    private bool lowHealthBoostActive_ = false;
    #endregion

    #region 事件系统
    /// <summary>
    /// 瞬移爆炸事件
    /// </summary>
    public System.Action<Vector3, float> OnTeleportExplosion;

    /// <summary>
    /// 飞石发射事件
    /// </summary>
    public System.Action<GameObject> OnRockThrown;

    /// <summary>
    /// 回血护盾激活事件
    /// </summary>
    public System.Action<ElementType> OnHealingShieldActivated;

    /// <summary>
    /// 回血护盾打破事件
    /// </summary>
    public System.Action OnHealingShieldBroken;

    /// <summary>
    /// 超级激光激活事件
    /// </summary>
    public System.Action OnSuperLaserActivated;

    /// <summary>
    /// 低血量强化激活事件
    /// </summary>
    public System.Action OnLowHealthBoostActivated;
    #endregion

    /// <summary>
    /// GolemBoss初始化
    /// </summary>
    protected override void Awake()
    {
        // 先执行基类初始化
        base.Awake();

        // Golem无法随意移动，设置移动速度为0
        battleMoveSpeed = 0f;
        chaseState = new Boss_ChaseState(this, stateMachine, "isChasing");
        onFightState = chaseState;

        Debug.Log($"[GolemBoss] {bossName} 石魔Boss初始化完成");
    }

    /// <summary>
    /// 重写技能初始化，添加GolemBoss特有技能
    /// </summary>
    protected override void InitializeBossSkills()
    {
        // 技能1：技能瞬移
        var teleportBlastState = new GolemSkill_TeleportBlastState(this, stateMachine, "isUsingTeleportBlast");
        bossSkills_.Add(teleportBlastState);

        // 技能2：飞石攻击
        var rockThrowState = new GolemSkill_RockThrowState(this, stateMachine, "isUsingRockThrow");
        bossSkills_.Add(rockThrowState);

        // 技能3：原地回血
        var healingShieldState = new GolemSkill_HealingShieldState(this, stateMachine, "isUsingHealingShield");
        bossSkills_.Add(healingShieldState);

        // 技能4：超级激光
        var superLaserState = new GolemSkill_SuperLaserState(this, stateMachine, "isUsingSuperLaser");
        bossSkills_.Add(superLaserState);

        Debug.Log($"[GolemBoss] 石魔技能初始化完成，共 {bossSkills_.Count} 个技能");
    }

    /// <summary>
    /// 更新逻辑
    /// </summary>
    protected override void Update()
    {
        base.Update();

        // 检查低血量强化
        CheckLowHealthBoost();
    }

    /// <summary>
    /// 检查是否需要触发低血量强化
    /// </summary>
    private void CheckLowHealthBoost()
    {


        var health = GetComponent<Entity_Health>();
        if (health == null)
            return;

        float healthPercent = health.GetCurrentHp() / health.GetMaxHealth();


        if (healthPercent <= lowHealthThreshold && !lowHealthBoostActive_)
        {
            ActivateLowHealthBoost();
        }
        else if (healthPercent > lowHealthThreshold && lowHealthBoostActive_)
        {
            DeactivateLowHealthBoost();

        }
    }

    /// <summary>
    /// 激活低血量强化
    /// </summary>
    private void ActivateLowHealthBoost()
    {
        lowHealthBoostActive_ = true;

        // 增强护甲值
        stats.defendStats.armor.AddModifier(armorBoostAmount, "GolemLowHealthBoost");

        animator.SetBool("isArmored", true);

        OnLowHealthBoostActivated?.Invoke();

        Debug.Log($"[GolemBoss] 低血量强化激活！护甲值提升 {armorBoostAmount}");
    }

    private void DeactivateLowHealthBoost()
    {
        lowHealthBoostActive_ = false;
        stats.defendStats.armor.RemoveModifier("GolemLowHealthBoost");
        animator.SetBool("isArmored", false);

        Debug.Log($"[GolemBoss] 移除低血量强化激活！护甲值恢复");
    }

    /// <summary>
    /// 创建爆炸效果
    /// </summary>
    /// <param name="position">爆炸位置</param>
    /// <param name="range">爆炸范围</param>
    public void CreateExplosion(Vector3 position, float range = -1f)
    {
        if (range < 0f)
            range = explosionRange;

        // 创建视觉特效
        if (explosionEffectPrefab != null)
        {
            GameObject effect = Instantiate(explosionEffectPrefab, position, Quaternion.identity);
            Destroy(effect, 2f);
        }

        // 对范围内的玩家造成伤害
        Collider2D[] hits = Physics2D.OverlapCircleAll(position, range, LayerMask.GetMask("Player"));
        foreach (var hit in hits)
        {
            var damageable = hit.GetComponent<IDamagable>();
            if (damageable != null)
            {
                damageable.TakeDamage(explosionDamage, transform);
                Debug.Log($"[GolemBoss] 爆炸命中 {hit.name}，造成 {explosionDamage} 伤害");
            }
        }

        OnTeleportExplosion?.Invoke(position, range);
    }

    /// <summary>
    /// 发射飞石
    /// </summary>
    public void ThrowRock()
    {
        if (rockProjectilePrefab == null || rockFirePoint == null)
        {
            Debug.LogWarning("[GolemBoss] 飞石预制体或发射点未设置");
            return;
        }

        // 计算发射方向
        Vector3 direction = faceRight_ ? Vector3.right : Vector3.left;

        // 创建飞石
        GameObject rock = Instantiate(rockProjectilePrefab, rockFirePoint.position, Quaternion.identity);
        var projectile = rock.GetComponent<Golem_RockProjectile>();
        if (projectile != null)
        {
            projectile.Initialize(
                direction,
                rockSpeed,
                rockMaxDistance,
                rockDamage,
                bleedDuration,
                bleedDamagePerSecond,
                this
            );
        }

        OnRockThrown?.Invoke(rock);

        Debug.Log($"[GolemBoss] 发射飞石，方向: {direction}");
    }

    /// <summary>
    /// 获取随机防御元素类型
    /// 目前只支持火和冰两种元素
    /// </summary>
    /// <returns>随机选择的元素类型（不包括None）</returns>
    public ElementType GetRandomDefenseElement()
    {
        int random = Random.Range(0, 2);
        return random == 0 ? ElementType.Fire : ElementType.Ice;
    }

    /// <summary>
    /// 检查攻击是否能打破护盾
    /// </summary>
    /// <param name="attackElement">攻击元素类型</param>
    /// <param name="shieldElement">护盾元素类型</param>
    /// <returns>是否克制</returns>
    public bool IsElementCountering(ElementType attackElement, ElementType shieldElement)
    {
        // 火克制冰，冰克制火（简化的克制关系）
        if (shieldElement == ElementType.Fire && attackElement == ElementType.Ice)
            return true;
        if (shieldElement == ElementType.Ice && attackElement == ElementType.Fire)
            return true;

        return false;
    }

    /// <summary>
    /// 重写Boss死亡处理
    /// </summary>
    public override void Die()
    {
        // 清理护甲强化效果
        if (lowHealthBoostActive_)
        {
            stats.defendStats.armor.RemoveModifier("GolemLowHealthBoost");
        }

        // 调用基类死亡逻辑
        base.Die();
    }

    /// <summary>
    /// 绘制GolemBoss调试信息
    /// </summary>
    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        // 绘制瞬移触发距离（红色）
        if (teleportTriggerDistance > 0)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, teleportTriggerDistance);
        }

        // 绘制爆炸范围（橙色）
        if (explosionRange > 0)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawWireSphere(transform.position, explosionRange);
        }

        // 绘制瞬移距离（青色）
        if (teleportDistance > 0)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, teleportDistance);
        }

        // 绘制飞石最大距离（黄色）
        if (rockMaxDistance > 0 && rockFirePoint != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 direction = faceRight_ ? Vector3.right : Vector3.left;
            Gizmos.DrawLine(rockFirePoint.position, rockFirePoint.position + direction * rockMaxDistance);
        }
    }

    /// <summary>
    /// 中血量反应
    /// </summary>
    public override void OnMidHealthReaction()
    {
        base.OnMidHealthReaction();

        // 可以在这里添加中血量时的特殊效果
        Debug.Log($"[GolemBoss] {bossName} 进入中血量阶段");
    }

    /// <summary>
    /// 低血量反应
    /// </summary>
    public override void OnLowHealthReaction()
    {
        base.OnLowHealthReaction();

        Debug.Log($"[GolemBoss] {bossName} 进入低血量阶段");
    }

    /// <summary>
    /// 获取回血护盾技能状态
    /// 供GolemBoss_Health使用
    /// </summary>
    /// <returns>护盾技能状态，如果未找到返回null</returns>
    public GolemSkill_HealingShieldState GetHealingShieldState()
    {
        foreach (var skill in bossSkills_)
        {
            if (skill is GolemSkill_HealingShieldState healingState)
            {
                return healingState;
            }
        }
        return null;
    }

    #region 调试功能
    /// <summary>
    /// 测试瞬移爆炸（调试用）
    /// </summary>
    [ContextMenu("测试瞬移爆炸")]
    public void TestTeleportExplosion()
    {
        CreateExplosion(transform.position);
    }

    /// <summary>
    /// 测试发射飞石（调试用）
    /// </summary>
    [ContextMenu("测试发射飞石")]
    public void TestThrowRock()
    {
        ThrowRock();
    }

    /// <summary>
    /// 强制激活低血量强化（调试用）
    /// </summary>
    [ContextMenu("激活低血量强化")]
    public void ForceActivateLowHealthBoost()
    {
        ActivateLowHealthBoost();
    }
    #endregion
}
