using JetBrains.Annotations;
using System.Collections;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UIElements;

/// <summary>
/// 冰霜Boss - 继承自Boss基类
/// 管理冰霜Boss的特殊技能系统和防御机制
/// 
/// 技能系统：
/// 1. 三段斩击：短暂蓄力后连续三段攻击，递增伤害
/// 2. 闪烁冲刺：拉开距离后冲刺攻击，留下寒冰波纹
/// 3. 背刺防护：血量低于1/3时只能从背后受到伤害
/// 
/// Unity Inspector配置说明：
/// 1. 继承Boss的所有基础配置
/// 2. Ice Triple Slash: 三段斩击技能参数
/// 3. Blink Dash: 闪烁冲刺技能参数  
/// 4. Frost Wave: 寒冰波纹效果参数
/// 5. Backstab Protection: 背刺防护机制参数
/// </summary>
public class IceBoss : Boss
{

    #region 技能1 - 三段斩击
    [Header("技能1 - 三段斩击")]
    /// <summary>
    /// 三段斩击基础伤害
    /// 第一段使用此伤害，后续段数递增
    /// </summary>
    public float tripleSlashBaseDamage = 2;

    /// <summary>
    /// 伤害递增倍率
    /// 第二段: baseDamage * damageMultiplier
    /// 第三段: baseDamage * damageMultiplier^2
    /// </summary>
    public float tripleSlashDamageMultiplier = 1.5f;

    /// <summary>
    /// 每段攻击间隔
    /// </summary>
    public float tripleSlashInterval = 0.3f;

    /// <summary>
    /// 蓄力时间
    /// </summary>
    public float tripleSlashChargeTime = 1.0f;

    /// <summary>
    /// 三段斩击冷却时间
    /// </summary>
    public float tripleSlashCooldown = 6f;

    /// <summary>
    /// 攻击范围
    /// </summary>
    public float tripleSlashRange = 2f;
    #endregion

    #region 技能2 - 闪烁冲刺
    [Header("技能2 - 闪烁冲刺")]
    /// <summary>
    /// 闪烁距离
    /// </summary>
    public float blinkDistance = 5f;

    /// <summary>
    /// 冲刺超出玩家距离
    /// </summary>
    public float dashDistanceOverPlayer = 3f;

    /// <summary>
    /// 冲刺速度
    /// </summary>
    public float dashSpeed = 12f;

    /// <summary>
    /// 冲刺伤害
    /// </summary>
    public float dashDamage = 30f;

    /// <summary>
    /// 闪烁冲刺冷却时间
    /// </summary>
    public float blinkDashCooldown = 8f;

    /// <summary>
    /// 寒冰波纹预制体
    /// 冲刺后在地面留下的寒冰效果
    /// </summary>
    public GameObject frostWavePrefab;

    /// <summary>
    /// 寒冰波纹持续时间
    /// </summary>
    public float frostWaveDuration = 8f;

    /// <summary>
    /// 寒冰波纹范围
    /// </summary>
    public float frostWaveRange = 3f;
    #endregion

    #region 背刺防护系统
    [Header("背刺防护系统")]
    /// <summary>
    /// 触发背刺防护的血量阈值（百分比）
    /// </summary>
    [Range(0f, 1f)]
    public float backstabProtectionThreshold = 0.33f;

    /// <summary>
    /// 背刺防护是否激活
    /// </summary>
    private bool backstabProtectionActive_ = false;

    /// <summary>
    /// 弹反眩晕持续时间
    /// 弹反成功后Boss失去防护的时间
    /// </summary>
    public float counterStunDuration = 1f;

    ///// <summary>
    ///// 防护状态特效预制体
    ///// </summary>
    //public GameObject protectionEffectPrefab;

    /// <summary>
    /// 当前防护特效实例
    /// </summary>
    [SerializeField]
    private GameObject protectionEffect_;

    //[SerializeField]
    //private Transform effectPosition_;
    #endregion

    #region 事件系统
    /// <summary>
    /// 背刺防护激活事件
    /// </summary>
    public System.Action<IceBoss> OnBackstabProtectionActivated;

    /// <summary>
    /// 背刺防护失效事件
    /// </summary>
    public System.Action<IceBoss> OnBackstabProtectionDeactivated;

    /// <summary>
    /// 三段斩击命中事件
    /// </summary>
    public System.Action<IceBoss, int> OnTripleSlashHit; // Boss, 段数

    /// <summary>
    /// 寒冰波纹创建事件
    /// </summary>
    public System.Action<Vector3, float> OnFrostWaveCreated; // 位置, 范围
    #endregion

    /// <summary>
    /// IceBoss初始化
    /// </summary>
    protected override void Awake()
    {
        // 先执行基类初始化
        base.Awake();
        stunnedState = new Enemy_StunnedState(this, stateMachine, "isStunned");
        //protectionEffect_ = Instantiate(protectionEffectPrefab, effectPosition_.position, Quaternion.identity);
        protectionEffect_?.SetActive(false);
        // 创建IceBoss特有技能状态
        //CreateIceBossSkills();

        Debug.Log($"[IceBoss] {bossName} 冰霜Boss初始化完成");
    }

    /// <summary>
    /// 重写技能初始化，添加IceBoss特有技能
    /// </summary>
    protected override void InitializeBossSkills()
    {
        var tripleSlashState = new IceBoss_TripleSlashState(this, stateMachine, "isUsingTripleSlash");
        bossSkills_.Add(tripleSlashState);

        // 创建闪烁冲刺状态  
        var blinkDashState = new IceSkill_BlinkDashState(this, stateMachine, "isUsingBlinkDash");
        bossSkills_.Add(blinkDashState);


    }

    /// <summary>
    /// 检查攻击是否来自背后
    /// </summary>
    /// <param name="attacker">攻击者</param>
    /// <returns>是否来自背后</returns>
    private bool IsAttackFromBehind(Transform attacker)
    {
        if (attacker == null)
            return false;

        Vector3 toAttacker = (attacker.position - transform.position).normalized;
        Vector3 bossForward = faceRight_ ? Vector3.right : Vector3.left;

        // 计算攻击方向与Boss朝向的点积
        float dot = Vector3.Dot(toAttacker, bossForward);

        // 如果点积小于0，说明攻击来自背后
        return dot < 0;
    }

    /// <summary>
    /// 检查是否需要激活背刺防护
    /// </summary>
    private void CheckBackstabProtection()
    {
        var health = GetComponent<Entity_Health>();
        if (health == null)
            return;

        float healthPercent = health.GetCurrentHp() / health.GetMaxHealth();

        if (healthPercent <= backstabProtectionThreshold && !backstabProtectionActive_)
        {
            ActivateBackstabProtection();
        }
    }

    /// <summary>
    /// 激活背刺防护
    /// </summary>
    public void ActivateBackstabProtection()
    {
        backstabProtectionActive_ = true;

        // 创建防护特效
        if (protectionEffect_ != null)
        { 
            //{
            protectionEffect_?.SetActive(true);
            //protectionEffect_ = Instantiate(protectionEffectPrefab, effectPosition_.position, Quaternion.identity);
            //position, Quaternion.identity
        }

        OnBackstabProtectionActivated?.Invoke(this);
        Debug.Log($"[IceBoss] 背刺防护已激活！");
    }

    /// <summary>
    /// 失效背刺防护
    /// </summary>
    /// <param name="duration">失效持续时间，0表示永久失效</param>
    public void DeactivateBackstabProtection(float duration = 0f)
    {
        backstabProtectionActive_ = false;

        // 销毁防护特效
        if (protectionEffect_ != null)
        {
            Destroy(protectionEffect_);
            //protectionEffect_.SetActive(false);
            //protectionEffect_ = null;
            GetComponentInChildren<Enemy_VFX>().SetAttackAlert(false);
        }
        OnBackstabProtectionDeactivated?.Invoke(this);

        if (duration > 0f)
        {
            // 在指定时间后重新激活防护
            StartCoroutine(ReactivateProtectionCo(duration));
        }

        Debug.Log($"[IceBoss] 背刺防护已失效" + (duration > 0f ? $"，{duration}秒后重新激活" : ""));
    }

    /// <summary>
    /// 重新激活防护协程
    /// </summary>
    /// <param name="delay">延迟时间</param>
    /// <returns></returns>
    private IEnumerator ReactivateProtectionCo(float delay)
    {
        yield return new WaitForSeconds(delay);

        // 检查是否仍需要防护
        CheckBackstabProtection();
    }

    /// <summary>
    /// 处理弹反攻击
    /// 重写以添加防护失效逻辑
    /// </summary>
    public override void HandleCounterAttack()
    {
        // 调用基类弹反处理
        base.HandleCounterAttack();

        // 如果有防护，暂时失效
        if (backstabProtectionActive_)
        {
            DeactivateBackstabProtection(counterStunDuration);
        }

        Debug.Log($"[IceBoss] 被弹反！防护暂时失效 {counterStunDuration} 秒");
    }

    /// <summary>
    /// 创建寒冰波纹
    /// </summary>
    /// <param name="position">波纹位置</param>
    /// <param name="range">波纹范围</param>
    public void CreateFrostWave(Vector3 position, float range = -1f)
    {
        if (frostWavePrefab == null)
            return;

        if (range < 0f)
            range = frostWaveRange;

        GameObject frostWave = Instantiate(frostWavePrefab, position, Quaternion.identity);

        // 配置寒冰波纹
        var waveScript = frostWave.GetComponent<IceBoss_FrostWave>();
        if (waveScript != null)
        {
            waveScript.Initialize(this, range, frostWaveDuration);
        }

        OnFrostWaveCreated?.Invoke(position, range);
        Debug.Log($"[IceBoss] 在 {position} 创建寒冰波纹，范围: {range}");
    }

    /// <summary>
    /// 获取三段斩击当前段数的伤害
    /// </summary>
    /// <param name="slashIndex">段数索引（0-2）</param>
    /// <returns>伤害值</returns>
    public float GetTripleSlashDamage(int slashIndex)
    {
        if (slashIndex < 0 || slashIndex > 2)
            return tripleSlashBaseDamage;

        return tripleSlashBaseDamage * Mathf.Pow(tripleSlashDamageMultiplier, slashIndex);
    }

    /// <summary>
    /// 检查是否有背刺防护
    /// </summary>
    /// <returns>是否有防护</returns>
    public bool HasBackstabProtection()
    {
        return backstabProtectionActive_;
    }

    /// <summary>
    /// 重写Boss死亡处理
    /// </summary>
    public override void Die()
    {
        // 清理防护效果
        DeactivateBackstabProtection();

        // 调用基类死亡逻辑
        base.Die();
    }

    /// <summary>
    /// 绘制IceBoss调试信息
    /// </summary>
    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        // 绘制三段斩击范围（红色）
        if (tripleSlashRange > 0)
        {
            Gizmos.color = Color.red;
            Vector3 attackPos = transform.position + (faceRight_ ? Vector3.right : Vector3.left) * tripleSlashRange * 0.5f;
            Gizmos.DrawWireCube(attackPos, new Vector3(tripleSlashRange, 2f, 1f));
        }

        // 绘制闪烁距离（青色）
        if (blinkDistance > 0)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, blinkDistance);
        }

        // 绘制寒冰波纹范围（蓝色）
        if (frostWaveRange > 0)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, frostWaveRange);
        }

        // 绘制背刺防护指示
        if (Application.isPlaying && backstabProtectionActive_)
        {
            Gizmos.color = Color.yellow;
            Vector3 backDirection = faceRight_ ? Vector3.left : Vector3.right;
            Gizmos.DrawRay(transform.position, backDirection * 2f);
        }
    }

    public override void OnMidHealthReaction()
    {
        base.OnMidHealthReaction();

        stats.attackStats.elementType = ElementType.Ice;

        Debug.Log($"[IceBoss] {bossName} 进入中血量阶段，攻击属性变为冰霜");
    }

    #region 调试功能
    /// <summary>
    /// 强制激活背刺防护（调试用）
    /// </summary>
    [ContextMenu("激活背刺防护")]
    public void ForceActivateProtection()
    {
        ActivateBackstabProtection();
    }

    /// <summary>
    /// 强制失效背刺防护（调试用）
    /// </summary>
    [ContextMenu("失效背刺防护")]
    public void ForceDeactivateProtection()
    {
        DeactivateBackstabProtection();
    }

    /// <summary>
    /// 测试创建寒冰波纹（调试用）
    /// </summary>
    [ContextMenu("创建寒冰波纹")]
    public void TestCreateFrostWave()
    {
        CreateFrostWave(transform.position);
    }
    #endregion


}