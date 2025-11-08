using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

/// <summary>
/// 石魔Boss技能3状态 - 原地回血
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss原地不动缓慢回血，免疫普通攻击
/// 防御具有随机元素类型，需要使用克制元素的技能打破防御
///
/// 技能流程：
/// 1. 准备阶段：Boss准备开启护盾
/// 2. 护盾阶段：Boss原地回血，免疫普通攻击
/// 3. 恢复阶段：技能结束恢复
/// </summary>
public class GolemSkill_HealingShieldState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 原地回血的不同阶段
    /// </summary>
    private enum HealingShieldPhase
    {
        Prepare,  // 准备阶段
        Shielding, // 护盾阶段
        Recover   // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private HealingShieldPhase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 护盾的元素类型
    /// </summary>
    private ElementType shieldElement_;

    /// <summary>
    /// 累计受到的克制元素伤害
    /// </summary>
    private float accumulatedCounterDamage_;

    /// <summary>
    /// 护盾特效实例
    /// </summary>
    private GameObject shieldEffect_;

    /// <summary>
    /// 是否护盾已被打破
    /// </summary>
    private bool shieldBroken_;

    /// <summary>
    /// GolemBoss引用
    /// </summary>
    private GolemBoss golemBoss_;

    /// <summary>
    /// Boss血量组件
    /// </summary>
    private Entity_Health bossHealth_;
    #endregion

    #region 技能参数
    /// <summary>
    /// 准备阶段持续时间
    /// </summary>
    private const float PREPARE_DURATION = 1.0f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 1.0f;


    /// <summary>
    /// 悬浮速度
    /// </summary>
    private float floatSpeed_ = 1.0f;

    /// <summary>
    /// 悬浮范围
    /// </summary>
    private float floatRange_ = 0.1f;

    private Vector3 startPosition_;
    #endregion

    /// <summary>
    /// 石魔Boss技能3状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public GolemSkill_HealingShieldState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        golemBoss_ = enemy as GolemBoss;
        bossHealth_ = enemy.GetComponent<Entity_Health>();

        // 设置冷却时间
        coolDown_ = golemBoss_?.healingCooldown ?? 20f;

        Debug.Log($"[GolemSkill_HealingShieldState] 原地回血技能创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 血量不足一半时可以使用
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public override bool SatisfyConditions()
    {
        if (golemBoss_ == null || bossHealth_ == null)
            return false;

        // 血量条件：不足一半
        float healthPercent = bossHealth_.GetCurrentHp() / bossHealth_.GetMaxHealth();
        bool isLowHealth = healthPercent <= golemBoss_.healingTriggerThreshold;



        //if (isLowHealth)
        //{
            Debug.Log(
                $"[GolemSkill_HealingShieldState] 原地回血触发条件满足: 血量={healthPercent * 100}%"
            );
        //}

        return isLowHealth;
    }

    /// <summary>
    /// 进入技能3状态
    /// 开始准备阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        currentPhase_ = HealingShieldPhase.Prepare;
        phaseTimer_ = 0f;
        accumulatedCounterDamage_ = 0f;
        shieldBroken_ = false;

        // 随机选择护盾元素类型
        shieldElement_ = golemBoss_.GetRandomDefenseElement();

        // 停止移动
        golemBoss_.SetVelocity(0, 0);

        Debug.Log($"[GolemSkill_HealingShieldState] {golemBoss_.GetBossName()} 开始使用原地回血，护盾元素: {shieldElement_}");
    }

    /// <summary>
    /// 技能3状态更新
    /// 根据当前阶段执行不同逻辑
    /// </summary>
    public override void Update()
    {
        base.Update();

        phaseTimer_ += Time.deltaTime;

        switch (currentPhase_)
        {
            case HealingShieldPhase.Prepare:
                HandlePreparePhase();
                break;
            case HealingShieldPhase.Shielding:
                HandleShieldingPhase();
                break;
            case HealingShieldPhase.Recover:
                HandleRecoverPhase();
                break;
        }
    }

    /// <summary>
    /// 处理准备阶段
    /// Boss准备开启护盾
    /// </summary>
    private void HandlePreparePhase()
    {
        // 保持静止
        golemBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= PREPARE_DURATION)
        {
            startPosition_ = golemBoss_.transform.position;
            ActivateShield();
        }
    }

    /// <summary>
    /// 激活护盾
    /// </summary>
    private void ActivateShield()
    {
        // 创建护盾特效
        if (golemBoss_.shieldEffectPrefab != null)
        {
            shieldEffect_ = Object.Instantiate(
                golemBoss_.shieldEffectPrefab,
                golemBoss_.transform.position,
                Quaternion.identity,
                golemBoss_.transform
            );

            // 根据元素类型改变护盾颜色
            SetShieldColor();
        }

        // 设置Boss为无敌状态（免疫普通攻击）
        // 这里需要在 Entity_Health中添加相应的逻辑来检查克制元素

        currentPhase_ = HealingShieldPhase.Shielding;
        phaseTimer_ = 0f;

        // 触发事件
        golemBoss_.OnHealingShieldActivated?.Invoke(shieldElement_);

        Debug.Log($"[GolemSkill_HealingShieldState] 护盾已激活，元素类型: {shieldElement_}");
    }

    /// <summary>
    /// 设置护盾颜色
    /// 根据元素类型改变护盾的视觉效果
    /// </summary>
    private void SetShieldColor()
    {
        if (shieldEffect_ == null)
            return;

        var spriteRenderer = shieldEffect_.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            switch (shieldElement_)
            {
                case ElementType.Fire:
                    spriteRenderer.color = new Color(1f, 0.5f, 0f, 0.8f); // 橙红色
                    break;
                case ElementType.Ice:
                    spriteRenderer.color = new Color(0.5f, 0.8f, 1f, 0.8f); // 冰蓝色
                    break;
            }
        }
    }

    /// <summary>
    /// 设置护盾颜色
    /// 根据元素类型改变护盾的透明效果，护盾血量越少，越透明
    /// </summary>
    private void SetShieldAlpha()
    {
        if (shieldEffect_ == null)
            return;

        var spriteRenderer = shieldEffect_.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            float alpha = 1- (accumulatedCounterDamage_ / golemBoss_.shieldBreakThreshold);
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha);
        }
    }

    /// <summary>
    /// 处理护盾阶段
    /// Boss原地回血
    /// </summary>
    private void HandleShieldingPhase()
    {
        // 上下浮动
        float yOffset = Mathf.Sin(Time.time * floatSpeed_) * floatRange_;
        golemBoss_.transform.position = startPosition_ + new Vector3(0, yOffset, 0);
        //golemBoss_.SetVelocity(0, 0);

        // 每秒回血
        float healAmount = golemBoss_.healingPerSecond * bossHealth_.GetMaxHealth() * Time.deltaTime;
        bossHealth_.Heal(healAmount);


        // 检查是否超过持续时间
        if (phaseTimer_ >= golemBoss_.healingDuration)
        {
            DeactivateShield(false);
        }

        // 检查护盾是否被打破
        if (shieldBroken_)
        {
            DeactivateShield(true);
        }
    }

    /// <summary>
    /// 失效护盾
    /// </summary>
    /// <param name="wasBroken">是否被打破</param>
    private void DeactivateShield(bool wasBroken)
    {
        // 销毁护盾特效
        if (shieldEffect_ != null)
        {
            Object.Destroy(shieldEffect_);
            shieldEffect_ = null;
        }

        currentPhase_ = HealingShieldPhase.Recover;
        phaseTimer_ = 0f;

        if (wasBroken)
        {
            golemBoss_.OnHealingShieldBroken?.Invoke();
            Debug.Log($"[GolemSkill_HealingShieldState] 护盾被打破！");
        }
        else
        {
            Debug.Log($"[GolemSkill_HealingShieldState] 护盾持续时间结束");
        }
    }

    /// <summary>
    /// 处理恢复阶段
    /// Boss从技能中恢复
    /// </summary>
    private void HandleRecoverPhase()
    {
        // 保持静止
        golemBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= RECOVER_DURATION)
        {
            // 技能结束，返回守卫状态
            stateMachine_.ChangeState(golemBoss_.guardState);
        }
    }

    /// <summary>
    /// 处理受到的伤害
    /// 检查是否为克制元素的攻击
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <param name="attackElement">攻击元素类型</param>
    /// <returns>是否接受伤害</returns>
    public bool HandleDamage(float damage, ElementType attackElement)
    {
        // 如果不在护盾阶段，正常受伤
        if (currentPhase_ != HealingShieldPhase.Shielding)
            return true;

        // 检查是否为克制元素
        if (golemBoss_.IsElementCountering(attackElement, shieldElement_))
        {
            // 累计克制元素伤害
            accumulatedCounterDamage_ += damage;
            SetShieldAlpha();


            Debug.Log($"[GolemSkill_HealingShieldState] 受到克制元素攻击，累计伤害: {accumulatedCounterDamage_}/{golemBoss_.shieldBreakThreshold}");

            // 检查是否达到打破护盾的阈值
            if (accumulatedCounterDamage_ >= golemBoss_.shieldBreakThreshold)
            {
                shieldBroken_ = true;
            }

            // 克制元素攻击可以造成伤害，但有减免
            return true;
        }

        // 非克制元素攻击，免疫伤害
        Debug.Log($"[GolemSkill_HealingShieldState] 免疫非克制元素攻击");
        return false;
    }

    /// <summary>
    /// 获取当前护盾元素类型
    /// </summary>
    /// <returns>护盾元素类型</returns>
    public ElementType GetShieldElement()
    {
        return shieldElement_;
    }

    /// <summary>
    /// 检查是否在护盾阶段
    /// </summary>
    /// <returns>是否在护盾中</returns>
    public bool IsShielding()
    {
        return currentPhase_ == HealingShieldPhase.Shielding;
    }

    /// <summary>
    /// 退出技能3状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 确保护盾特效被销毁
        if (shieldEffect_ != null)
        {
            Object.Destroy(shieldEffect_);
            shieldEffect_ = null;
        }

        // 确保停止移动
        golemBoss_?.SetVelocity(0, 0);

        Debug.Log($"[GolemSkill_HealingShieldState] {golemBoss_?.GetBossName()} 退出原地回血状态");
    }

    /// <summary>
    /// 技能3的动画事件回调
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 可以用于同步动画事件
        if (currentPhase_ == HealingShieldPhase.Prepare)
        {
            // 动画触发可以提前激活护盾
            ActivateShield();
            Debug.Log($"[GolemSkill_HealingShieldState] 动画事件触发护盾激活");
        }
    }
}
