using UnityEngine;

/// <summary>
/// Boss技能2状态 - 跳跃重击
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss跳到空中然后向玩家位置重击，造成范围AOE伤害
///
/// 技能流程：
/// 1. 准备阶段：Boss准备跳跃，预测玩家位置
/// 2. 跳跃阶段：Boss跳到空中，锁定攻击位置
/// 3. 下落阶段：Boss向目标位置快速下落
/// 4. 冲击阶段：Boss落地造成范围伤害
/// 5. 恢复阶段：Boss恢复后返回Chase状态
/// </summary>
public class GhostSkill_JumpAttackState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 技能2的不同阶段
    /// </summary>
    private enum Skill2Phase
    {
        Prepare, // 准备阶段
        Jump, // 跳跃阶段
        Fall, // 下落阶段
        Impact, // 冲击阶段
        Recover, // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private Skill2Phase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 攻击目标位置
    /// </summary>
    private Vector3 targetPosition_;

    /// <summary>
    /// 是否已经造成伤害
    /// </summary>
    private bool hasDamaged_;

    /// <summary>
    /// 是否已锁定目标位置
    /// </summary>
    private bool hasLockedTarget_;

    /// <summary>
    /// Boss引用
    /// </summary>
    private GhostBoss boss_;

    /// <summary>
    /// 原始重力系数
    /// </summary>
    private float originalGravityScale_;
    #endregion

    #region 技能参数
    /// <summary>
    /// 准备阶段持续时间
    /// </summary>
    private const float PREPARE_DURATION = 0.8f;

    /// <summary>
    /// 跳跃阶段持续时间
    /// </summary>
    private const float JUMP_DURATION = 1.0f;

    /// <summary>
    /// 冲击阶段持续时间
    /// </summary>
    private const float IMPACT_DURATION = 0.3f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 0.5f;

    /// <summary>
    /// 中等距离触发阈值
    /// </summary>
    private const float MEDIUM_DISTANCE_MIN = 2f;
    private const float MEDIUM_DISTANCE_MAX = 6f;

    /// <summary>
    /// 下落速度
    /// </summary>
    private const float FALL_SPEED = -15f;

    private GameObject jumpAttackVFX_;
    #endregion

    /// <summary>
    /// Boss技能2状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public GhostSkill_JumpAttackState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        boss_ = enemy as GhostBoss;
        jumpAttackVFX_ = boss_.jumpAttackHitVFX;

        // 设置冷却时间
        coolDown_ = boss_?.jumpSlamCooldown ?? 8f;

        Debug.Log($"[Boss_Skill2State] 跳跃重击技能创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 中等距离时可以使用，避免过近或过远
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public override bool SatisfyConditions()
    {
        if (boss_ == null || boss_.playerTransform == null)
            return false;

        // 获取到玩家的距离
        float distanceToPlayer = Vector3.Distance(boss_.transform.position, boss_.playerTransform.position);

        // 中等距离条件
        bool isMediumDistance =
            distanceToPlayer >= MEDIUM_DISTANCE_MIN && distanceToPlayer <= MEDIUM_DISTANCE_MAX;

        // 确保Boss在地面上
        bool isGrounded = boss_.isGrounded;

        bool canUse = isMediumDistance && isGrounded;

        if (canUse)
        {
            Debug.Log(
                $"[Boss_Skill2State] 跳跃重击触发条件满足: 距离={distanceToPlayer:F1}, 在地面={isGrounded}"
            );
        }

        return canUse;
    }

    /// <summary>
    /// 进入技能2状态
    /// 开始准备阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        currentPhase_ = Skill2Phase.Prepare;
        phaseTimer_ = 0f;
        hasDamaged_ = false;
        hasLockedTarget_ = false;

        // 保存原始重力系数
        originalGravityScale_ = boss_.rb.gravityScale;

        // 停止移动
        boss_.SetVelocity(0, 0);

        // 面向玩家
        FacePlayer();

        Debug.Log($"[Boss_Skill2State] {boss_.GetBossName()} 开始使用跳跃重击技能");
    }

    /// <summary>
    /// 技能2状态更新
    /// 根据当前阶段执行不同逻辑
    /// </summary>
    public override void Update()
    {
        base.Update();

        phaseTimer_ += Time.deltaTime;

        switch (currentPhase_)
        {
            case Skill2Phase.Prepare:
                HandlePreparePhase();
                break;
            case Skill2Phase.Jump:
                HandleJumpPhase();
                break;
            case Skill2Phase.Fall:
                HandleFallPhase();
                break;
            case Skill2Phase.Impact:
                HandleImpactPhase();
                break;
            case Skill2Phase.Recover:
                HandleRecoverPhase();
                break;
        }
    }

    /// <summary>
    /// 处理准备阶段
    /// Boss准备跳跃，播放预备动画
    /// </summary>
    private void HandlePreparePhase()
    {
        // 保持静止并面向玩家
        boss_.SetVelocity(0, 0);
        FacePlayer();

        if (phaseTimer_ >= PREPARE_DURATION)
        {
            currentPhase_ = Skill2Phase.Jump;
            phaseTimer_ = 0f;

            //boss_.soundManager.PlayJumpSound();
            boss_.soundManager.PlaySoundOnce("Jump");

            // 开始跳跃
            boss_.SetVelocity(0, boss_.jumpHeight);

            Debug.Log($"[Boss_Skill2State] {boss_.GetBossName()} 开始跳跃！");
        }
    }

    /// <summary>
    /// 处理跳跃阶段
    /// Boss在空中，准备下落攻击
    /// </summary>
    private void HandleJumpPhase()
    {
        // 在空中时稍微调整水平位置向目标移动
        if (!hasLockedTarget_ && boss_?.playerTransform != null)
        {
            Vector3 directionToPlayer = (boss_.playerTransform.position - boss_.transform.position);
            float horizontalSpeed = directionToPlayer.x * 2f; // 轻微的水平调整
            boss_.SetVelocity(horizontalSpeed, null); // 保持垂直速度不变
        }

        // 当开始下落时，锁定玩家当前位置作为目标
        if (boss_.rb.velocity.y <= 0 && !hasLockedTarget_)
        {
            LockTargetPosition();
            currentPhase_ = Skill2Phase.Fall;
            phaseTimer_ = 0f;

            Debug.Log($"[Boss_Skill2State] {boss_.GetBossName()} 锁定目标并开始下落攻击！目标位置: {targetPosition_}");
        }
        // 时间限制保护
        else if (phaseTimer_ >= JUMP_DURATION && !hasLockedTarget_)
        {
            LockTargetPosition();
            currentPhase_ = Skill2Phase.Fall;
            phaseTimer_ = 0f;

            Debug.Log($"[Boss_Skill2State] {boss_.GetBossName()} 时间到，强制锁定目标并下落！");
        }
    }

    /// <summary>
    /// 锁定目标位置
    /// 在下落前获取玩家的实时位置作为攻击目标
    /// </summary>
    private void LockTargetPosition()
    {
        if (boss_?.playerTransform == null)
            return;

        // 获取玩家当前位置作为目标
        targetPosition_ = boss_.playerTransform.position;
        hasLockedTarget_ = true;

        // 面向目标位置
        Vector3 directionToTarget = targetPosition_ - boss_.transform.position;
        boss_.HandleFlip(directionToTarget.x);

        Debug.Log($"[Boss_Skill2State] 锁定目标位置: {targetPosition_}");
    }

    /// <summary>
    /// 处理下落阶段
    /// Boss快速下落向目标位置
    /// </summary>
    private void HandleFallPhase()
    {
        if (!hasLockedTarget_)
        {
            // 如果还没有锁定目标（异常情况），立即锁定
            LockTargetPosition();
        }

        // 计算向目标位置的移动
        Vector3 directionToTarget = (targetPosition_ - boss_.transform.position).normalized;

        // 设置下落速度，包含水平分量以向目标移动
        float horizontalSpeed = directionToTarget.x * 8f; // 水平向目标移动
        boss_.SetVelocity(horizontalSpeed, FALL_SPEED);

        // 检查是否接近地面或目标位置
        float distanceToTarget = Vector3.Distance(boss_.transform.position, targetPosition_);
        if (boss_.isGrounded || distanceToTarget <= 1.5f)
        {
            currentPhase_ = Skill2Phase.Impact;
            phaseTimer_ = 0f;

            //boss_.soundManager.PlayLandSound();
            boss_.soundManager.PlaySoundOnce("Land");


            // 立即造成范围伤害
            DealImpactDamage();

            Debug.Log($"[Boss_Skill2State] {boss_.GetBossName()} 落地冲击！");
        }
    }

    /// <summary>
    /// 处理冲击阶段
    /// Boss落地造成范围伤害
    /// </summary>
    private void HandleImpactPhase()
    {
        // 保持静止
        boss_.SetVelocity(0, 0);

        if (phaseTimer_ >= IMPACT_DURATION)
        {
            currentPhase_ = Skill2Phase.Recover;
            phaseTimer_ = 0f;

            Debug.Log($"[Boss_Skill2State] {boss_.GetBossName()} 冲击结束，开始恢复");
        }
    }

    /// <summary>
    /// 处理恢复阶段
    /// Boss从重击中恢复
    /// </summary>
    private void HandleRecoverPhase()
    {
        // 保持静止
        boss_.SetVelocity(0, 0);

        if (phaseTimer_ >= RECOVER_DURATION)
        {
            // 技能结束，返回追击状态
            stateMachine_.ChangeState(boss_.chaseState);
        }
    }

    /// <summary>
    /// 面向玩家
    /// </summary>
    private void FacePlayer()
    {
        if (boss_?.playerTransform == null)
            return;

        Vector3 directionToPlayer = boss_.playerTransform.position - boss_.transform.position;
        boss_.HandleFlip(directionToPlayer.x);
    }

    /// <summary>
    /// 造成冲击伤害
    /// 对范围内的玩家造成AOE伤害
    /// </summary>
    private void DealImpactDamage()
    {
        if (hasDamaged_)
            return;

        // 获取攻击范围内的所有目标
        Collider2D[] targetsInRange = Physics2D.OverlapCircleAll(
            boss_.transform.position,
            boss_.slamRange,
            LayerMask.GetMask("Player")
        );

        foreach (Collider2D target in targetsInRange)
        {
            var targetHealth = target.GetComponent<IDamagable>();
            if (targetHealth != null)
            {
                bool hit = targetHealth.TakeDamage(boss_.slamDamage, boss_.transform);

                if (hit)
                {
                    hasDamaged_ = true;

                    Debug.Log(
                        $"[Boss_Skill2State] 跳跃重击命中 {target.name}，造成 {boss_.slamDamage} 伤害"
                    );
                    PlayHitEffects(target);

                    //ApplyAttackEffect(collider);
                    // 可以添加击退效果
                    var targetRb = target.GetComponent<Rigidbody2D>();
                    if (targetRb != null)
                    {
                        Vector2 knockbackDirection = (
                            target.transform.position - boss_.transform.position
                        ).normalized;
                        targetRb.AddForce(knockbackDirection * 10f, ForceMode2D.Impulse);
                    }
                }
            }
        }

        // 播放冲击特效（如果有的话）
        PlayImpactEffects();
    }

    private void PlayHitEffects(Collider2D target)
    {
        if (jumpAttackVFX_ != null)
        {
            bossCombat_.ApplyAttackEffect(target, jumpAttackVFX_);
        }
        else
        {
            bossCombat_.ApplyAttackEffect(target);

        }
    }

    /// <summary>
    /// 播放冲击特效
    /// </summary>
    private void PlayImpactEffects()
    {
        // 这里可以添加粒子特效、音效等
        Debug.Log($"[Boss_Skill2State] 播放跳跃重击冲击特效");
    }

    /// <summary>
    /// 退出技能2状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 确保停止移动
        boss_?.SetVelocity(0, 0);

        // 恢复原始重力系数
        if (boss_?.rb != null)
        {
            boss_.rb.gravityScale = originalGravityScale_;
        }

        Debug.Log($"[Boss_Skill2State] {boss_?.GetBossName()} 退出跳跃重击状态");
    }

    /// <summary>
    /// 技能2的动画事件回调
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 动画事件可以用于同步各个阶段的切换
        if (currentPhase_ == Skill2Phase.Prepare)
        {
            // 动画触发跳跃
            currentPhase_ = Skill2Phase.Jump;
            phaseTimer_ = 0f;
            boss_.SetVelocity(0, boss_.jumpHeight);
            Debug.Log($"[Boss_Skill2State] 动画事件触发跳跃");
        }
        else if (currentPhase_ == Skill2Phase.Fall)
        {
            // 动画触发冲击
            DealImpactDamage();
            Debug.Log($"[Boss_Skill2State] 动画事件触发冲击伤害");
        }
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();

        animator_.SetFloat("yVelocity", boss_.rb.velocity.y);
    }
}
