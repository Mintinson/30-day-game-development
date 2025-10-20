using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 实体生命值管理器
/// 管理实体的生命值系统，包括伤害处理、击退效果和死亡逻辑
/// 与Entity_VFX协作提供视觉反馈，与Entity基类协作处理物理反应
/// 支持普通击退和重伤击退两种不同强度的反馈效果
/// </summary>
public class Entity_Health : MonoBehaviour, IDamagable
{
    public event Action OnHealthUpdate;

    /// <summary>
    /// 当最大生命值更新时触发的事件
    /// </summary>
    public event Action OnMaxHealthUpdate;

    /// <summary>
    /// 当实体受到伤害时触发的事件。
    /// 参数1: 受伤前的生命值
    /// 参数2: 受伤后的生命值
    /// </summary>
    public event Action<float, float> OnTakeDamage;

    #region 组件引用
    /// <summary>
    /// 实体视觉效果管理器引用
    /// 用于播放受伤时的视觉特效，如闪烁、粒子效果等
    /// </summary>
    private Entity_VFX entityVFX_;

    /// <summary>
    /// 实体基类引用
    /// 用于访问实体的基础功能，如击退处理和死亡方法
    /// </summary>
    private Entity entity_;
    #endregion

    #region 生命值系统
    /// <summary>
    /// 最大生命值
    /// 实体的生命值上限，用于计算重伤阈值和生命值百分比
    /// </summary>
    //[SerializeField] protected int maxHp_ = 100;
    [SerializeField]
    protected Entity_Stats stats_;

    /// <summary>
    /// 当前生命值
    /// 实体的当前生命值，受到伤害时减少，为0时触发死亡
    /// </summary>
    [SerializeField]
    protected float currentHp_;

    private float maxHp_;

    /// <summary>
    /// 死亡状态标志
    /// 标记实体是否已死亡，死亡后将忽略所有伤害
    /// </summary>
    [SerializeField]
    protected bool isDead_ = false;
    #endregion

    #region 击退系统配置
    [Header("受伤击退配置")]
    /// <summary>
    /// 普通击退持续时间
    /// 普通伤害造成的击退效果持续时间（秒）
    /// 设置为0可禁用击退效果
    /// </summary>
    [SerializeField]
    private float knockbackDuration_ = 0.2f;

    /// <summary>
    /// 普通击退速度
    /// 普通伤害时施加的击退力向量
    /// X分量：水平击退力，Y分量：垂直击退力
    /// </summary>
    [SerializeField]
    private Vector2 onKnockbackVelocity_ = new Vector2(1.5f, 2.5f);

    /// <summary>
    /// 重伤击退阈值
    /// 伤害占最大生命值的百分比阈值，超过此值触发重伤击退
    /// 范围0-1，例如0.3表示伤害超过最大生命值30%时触发重伤击退
    /// </summary>
    [Range(0, 1)]
    [SerializeField]
    private float heavyKockbackThreshold_ = 0.3f;

    /// <summary>
    /// 重伤击退持续时间
    /// 重伤时的击退效果持续时间，通常比普通击退更长
    /// </summary>
    [SerializeField]
    private float headvyKnockbackDuration_ = 0.5f;

    /// <summary>
    /// 重伤击退速度
    /// 重伤时施加的击退力向量，通常比普通击退更强
    /// </summary>
    [SerializeField]
    private Vector2 onHeavyKnockbackVelocity_ = new Vector2(5f, 5f);
    #endregion

    private Slider healthBar_;

    // 暂时还没想好怎么用，先留着吧
#pragma warning disable CS0414 // unused field
    [SerializeField]
    private bool canRegenerate = false;

    [SerializeField]
    private float regenInterval = 1.0f;
#pragma warning restore CS0414

    /// <summary>
    /// 生命值系统初始化
    /// 获取必要的组件引用并设置初始生命值
    /// </summary>
    protected virtual void Awake()
    {
        entityVFX_ = GetComponent<Entity_VFX>();
        entity_ = GetComponent<Entity>();
        healthBar_ = GetComponentInChildren<Slider>();
        //healthBar_ = GetComponentInChildren<Slider>();
        stats_ = GetComponent<Entity_Stats>();
        //maxHp_ = stats_.GetMaxHealth();
        //currentHp_ = maxHp_; // 初始化为满血状态
        //Debug.Log($"[Entity_Health] {gameObject.name} initialized with Max HP: {maxHp_}, Current HP: {currentHp_}");
        //OnHealthUpdate += UpdateHealthBar;

        //OnHealthUpdate?.Invoke();
    }

    protected virtual void Start()
    {
        // 把初始化生命值放在Start里，以确保Stats组件已经正确初始化
        maxHp_ = stats_.GetMaxHealth();
        currentHp_ = maxHp_;
        Debug.Log(
            $"[Entity_Health] {gameObject.name} initialized with Max HP: {maxHp_}, Current HP: {currentHp_}"
        );

        // 订阅事件可以放在这里
        OnHealthUpdate += UpdateHealthBar;
        OnHealthUpdate?.Invoke(); // 首次更新UI
    }

    /// <summary>
    /// 安全地改变最大生命值，并触发相应事件
    /// </summary>
    /// <param name="deltaHealth">要改变的最大生命值数量</param>
    public void ChangeMaxHealth(float deltaHealth)
    {
        //if (deltaHealth <= 0)
        //    return;

        // 增加最大生命值
        maxHp_ += deltaHealth;

        // TODO: 是否要随着最大生命值增加当前生命值？
        //Heal(deltaHealth);

        // 触发最大生命值更新事件，通知所有订阅者（比如UI）
        OnMaxHealthUpdate?.Invoke();
    }

    /// <summary>
    /// 受到伤害处理
    /// 处理伤害计算、视觉效果、击退效果和生命值扣除
    /// 根据伤害大小决定使用普通击退还是重伤击退
    /// </summary>
    /// <param name="damage">受到的伤害数值</param>
    /// <param name="damageDealer">造成伤害的对象Transform，用于计算击退方向</param>
    /// <returns>是否成功击中目标</returns>
    public virtual bool TakeDamage(float damage, Transform damageDealer)
    {
        // 死亡后忽略所有伤害
        if (isDead_)
            return false;

        if (IsEvaded())
        {
            // TODO: 播放闪避特效
            //entityVFX_?.PlayOnEvadeVFX();
            Debug.Log($"{gameObject.name} evaded the attack!");
            return false; // 闪避成功，未受到伤害
        }

        Entity_Stats attackerStatus = damageDealer.GetComponent<Entity_Stats>();
        float armorPenetration =
            attackerStatus != null ? attackerStatus.GetArmorPenetration() : 0.0f;

        float mitigation = stats_.GetArmorMitigation(armorPenetration); // 获取护甲减伤比例
        float realDamage = damage * (1 - mitigation); // 计算实际伤害

        // 播放受伤视觉效果
        if (entityVFX_ != null)
            entityVFX_.PlayOnDamagedVFX();

        // 处理击退效果
        if (entity_ != null)
        {
            // 根据伤害大小选择击退类型
            if (IsHeavyDamage(realDamage))
            {
                // 重伤击退：更强的力度和更长的时间
                entity_.ReceiveKnockback(
                    CalculateKnockbackDirection(damageDealer) * onHeavyKnockbackVelocity_,
                    headvyKnockbackDuration_
                );
            }
            else
            {
                // 普通击退
                entity_.ReceiveKnockback(
                    CalculateKnockbackDirection(damageDealer) * onKnockbackVelocity_,
                    knockbackDuration_
                );
            }
        }
        // --- 新增代码：在扣血前记录旧的生命值 ---
        float oldHealth = currentHp_;
        // 扣除生命值并检查死亡
        ReduceHp(realDamage);
        OnTakeDamage?.Invoke(oldHealth, currentHp_);
        return true;
    }

    private bool IsEvaded()
    {
        // 计算闪避概率
        float dodgeChance = stats_.GetEvasion();
        float roll = UnityEngine.Random.Range(0f, 100f);
        return roll < dodgeChance;
    }

    public float GetCurrentHp()
    {
        return currentHp_;
    }

    public float GetHpPercentage()
    {
        return currentHp_ / GetMaxHealth();
    }

    public float GetMaxHealth()
    {
        float newMaxHealth = stats_.GetMaxHealth();
        if (!Mathf.Approximately(newMaxHealth, maxHp_))
        {
            ChangeMaxHealth(newMaxHealth - maxHp_);
        }
        return maxHp_;
    }

    /// <summary>
    /// 扣除生命值
    /// 减少当前生命值，如果生命值降到0或以下则触发死亡
    /// </summary>
    /// <param name="damage">要扣除的生命值</param>
    public void ReduceHp(float damage)
    {
        currentHp_ -= damage;
        OnHealthUpdate?.Invoke();
        //UpdateHealthBar();
        if (currentHp_ <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// 治疗实体
    /// 恢复指定数量的生命值，不会超过最大生命值
    /// 死亡状态下无法治疗
    /// </summary>
    /// <param name="amount">要恢复的生命值数量</param>
    public void Heal(float amount)
    {
        if (isDead_)
            return;
            
        currentHp_ = Mathf.Min(currentHp_ + amount, GetMaxHealth());
        OnHealthUpdate?.Invoke();
        
        Debug.Log($"{gameObject.name} healed for {amount}. Current HP: {currentHp_}/{GetMaxHealth()}");
    }

    /// <summary>
    /// 死亡处理
    /// 设置死亡状态，重置生命值为0，并调用实体的死亡方法
    /// 确保死亡状态的一致性和正确的死亡流程
    /// </summary>
    private void Die()
    {
        isDead_ = true;
        currentHp_ = 0;
        entity_.Die(); // 调用实体基类的死亡处理
    }

    /// <summary>
    /// 计算击退方向
    /// 根据伤害来源位置计算击退的方向向量
    /// 确保击退方向远离伤害来源，并包含向上的分量
    /// </summary>
    /// <param name="damageDealer">造成伤害的对象Transform</param>
    /// <returns>标准化的击退方向向量</returns>
    private Vector2 CalculateKnockbackDirection(Transform damageDealer)
    {
        // 计算从伤害来源指向受伤者的方向
        Vector2 direction = (transform.position - damageDealer.position).normalized;
        direction.y = 1.0f; // 确保有向上的击退分量，增加击退的视觉效果
        return direction;
    }

    /// <summary>
    /// 判断是否为重伤
    /// 根据伤害占最大生命值的百分比判断是否应该触发重伤击退
    /// </summary>
    /// <param name="damage">伤害数值</param>
    /// <returns>true表示重伤，false表示普通伤害</returns>
    private bool IsHeavyDamage(float damage) => damage / GetMaxHealth() >= heavyKockbackThreshold_;

    private void UpdateHealthBar()
    {
        if (healthBar_ == null)
            return;
        healthBar_.value = (float)currentHp_ / GetMaxHealth();
    }
}
