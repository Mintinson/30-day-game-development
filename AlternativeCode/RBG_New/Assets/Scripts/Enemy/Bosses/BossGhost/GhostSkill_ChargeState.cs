using UnityEngine;

/// <summary>
/// Boss技能1状态 - 波涛冲锋
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss变成一团波涛向另一侧高速冲锋，对路径上的玩家造成伤害
///
/// 技能流程：
/// 1. 准备阶段：Boss准备冲锋，有短暂延迟给玩家反应时间
/// 2. 冲锋阶段：Boss高速移动并检测碰撞伤害
/// 3. 恢复阶段：Boss从冲锋状态恢复，返回Chase状态
/// </summary>
public class GhostSkill_ChargeState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 技能1的不同阶段
    /// </summary>
    private enum Skill1Phase
    {
        Prepare, // 准备阶段
        Charge, // 冲锋阶段
        Recover, // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private Skill1Phase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 冲锋方向
    /// </summary>
    private Vector2 chargeDirection_;

    /// <summary>
    /// 冲锋目标位置
    /// </summary>
    private Vector3 chargeTarget_;

    /// <summary>
    /// 是否已经造成伤害
    /// 防止同一次冲锋对同一目标造成多次伤害
    /// </summary>
    private bool hasDamaged_;

    /// <summary>
    /// Boss引用
    /// </summary>
    private GhostBoss boss_;
    private GameObject dashAttackVFX_;
    #endregion

    #region 技能参数
    /// <summary>
    /// 准备阶段持续时间
    /// </summary>
    private const float PREPARE_DURATION = 1.0f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 0.8f;

    /// <summary>
    /// 最大冲锋距离
    /// </summary>
    private const float MAX_CHARGE_DISTANCE = 10f;

    /// <summary>
    /// 近距离触发阈值
    /// </summary>
    private const float CLOSE_DISTANCE_THRESHOLD = 4f;
    #endregion

    /// <summary>
    /// Boss技能1状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public GhostSkill_ChargeState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        boss_ = enemy as GhostBoss;
        dashAttackVFX_ = boss_.dashAttackHitVFX_;
        // 设置冷却时间
        coolDown_ = boss_?.waveChargeCooldown ?? 5f;

        Debug.Log($"[Boss_Skill1State] 波涛冲锋技能创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 近距离且有足够空间进行冲锋时可以使用
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public override bool SatisfyConditions()
    {
        if (boss_ == null || boss_.playerTransform == null)
            return false;

        // 获取到玩家的距离
        float distanceToPlayer = Vector3.Distance(boss_.transform.position, boss_.playerTransform.position);

        // 近距离条件
        bool isCloseDistance = distanceToPlayer <= CLOSE_DISTANCE_THRESHOLD;

        // 确保有足够空间进行冲锋（检查背后是否有足够距离）
        bool hasChargeSpace = CheckChargeSpace();

        bool canUse = isCloseDistance && hasChargeSpace;

        if (canUse)
        {
            Debug.Log(
                $"[Boss_Skill1State] 波涛冲锋触发条件满足: 距离={distanceToPlayer:F1}, 有冲锋空间={hasChargeSpace}"
            );
        }

        return canUse;
    }

    /// <summary>
    /// 检查是否有足够的冲锋空间
    /// </summary>
    /// <returns>是否有足够空间</returns>
    private bool CheckChargeSpace()
    {
        if (boss_ == null)
            return false;

        // 计算冲锋方向
        Vector3 directionAwayFromPlayer = GetChargeDirection();

        // 检查冲锋路径上是否有障碍物
        RaycastHit2D hit = Physics2D.Raycast(
            boss_.transform.position,
            directionAwayFromPlayer,
            MAX_CHARGE_DISTANCE * 0.5f, // 至少需要一半的冲锋距离
            LayerMask.GetMask("Ground", "Wall") // 直接使用LayerMask
        );

        return hit.collider == null; // 没有障碍物就有足够空间
    }

    /// <summary>
    /// 进入技能1状态
    /// 开始准备阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        currentPhase_ = Skill1Phase.Prepare;
        phaseTimer_ = 0f;
        hasDamaged_ = false;

        // 停止移动
        boss_.SetVelocity(0, 0);

        // 面向玩家
        FacePlayer();
        // 1. 蓄力音效应该在“进入准备阶段”时播放一次
        //boss_.soundManager.PlayChargeSound();
        boss_.soundManager.PlaySoundOnce("Charge");
        Debug.Log($"[Boss_Skill1State] {boss_.GetBossName()} 开始使用波涛冲锋技能");
    }

    /// <summary>
    /// 技能1状态更新
    /// 根据当前阶段执行不同逻辑
    /// </summary>
    public override void Update()
    {
        base.Update();

        phaseTimer_ += Time.deltaTime;

        switch (currentPhase_)
        {
            case Skill1Phase.Prepare:
                HandlePreparePhase();
                break;
            case Skill1Phase.Charge:
                HandleChargePhase();
                break;
            case Skill1Phase.Recover:
                HandleRecoverPhase();
                break;
        }
    }

    /// <summary>
    /// 处理准备阶段
    /// </summary>
    private void HandlePreparePhase()
    {
        // 保持静止并面向玩家
        boss_.SetVelocity(0, 0);
        FacePlayer();
        //boss_.soundManager.PlayChargeSound();

        if (phaseTimer_ >= PREPARE_DURATION)
        {
            currentPhase_ = Skill1Phase.Charge;
            phaseTimer_ = 0f;

            // 计算冲锋方向和目标
            CalculateChargeTarget();
            // 开始冲锋
            boss_.SetVelocity(chargeDirection_.x * boss_.waveChargeSpeed, 0);
            // 2. 冲锋音效应该在“开始冲锋”时播放一次
            boss_.soundManager.PlaySoundOnce("Dash");


            Debug.Log($"[Boss_Skill1State] {boss_.GetBossName()} 开始波涛冲锋！");
        }
    }

    /// <summary>
    /// 处理冲锋阶段
    /// </summary>
    private void HandleChargePhase()
    {


        // 持续冲锋移动
        boss_.SetVelocity(chargeDirection_.x * boss_.waveChargeSpeed, 0);

        // 检测与玩家的碰撞
        CheckPlayerCollision();

        // 检查是否到达目标位置或撞墙
        if (HasReachedTarget() || HasHitWall())
        {
            currentPhase_ = Skill1Phase.Recover;
            phaseTimer_ = 0f;

            // 停止移动
            boss_.SetVelocity(0, 0);

            Debug.Log($"[Boss_Skill1State] {boss_.GetBossName()} 波涛冲锋结束");
        }
    }

    /// <summary>
    /// 处理恢复阶段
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
    /// 计算冲锋目标和方向
    /// </summary>
    private void CalculateChargeTarget()
    {
        if (boss_?.playerTransform == null)
            return;

        chargeDirection_ = GetChargeDirection();
        chargeTarget_ = boss_.transform.position + (Vector3)(chargeDirection_ * MAX_CHARGE_DISTANCE);
        var positionLimit = boss_.GetBossPositionLimitX();
        chargeTarget_.x = Mathf.Clamp(
            chargeTarget_.x,
            positionLimit[0],
            positionLimit[1]
        ); // 限制在允许范围内

        Debug.Log($"[Boss_Skill1State] 冲锋方向: {chargeDirection_}, 目标位置: {chargeTarget_}");
    }

    /// <summary>
    /// 获取冲锋方向（靠近玩家）
    /// </summary>
    /// <returns>冲锋方向向量</returns>
    private Vector2 GetChargeDirection()
    {
        if (boss_?.playerTransform == null)
            return Vector2.right;


        //return new Vector2(directionFromPlayer.x, 0).normalized;
        return boss_.playerTransform.position.x < boss_.transform.position.x
            ? Vector2.left
            : Vector2.right;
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
    /// 检测与玩家的碰撞
    /// </summary>
    private void CheckPlayerCollision()
    {
        if (hasDamaged_ || boss_?.playerTransform == null)
            return;

        float distanceToPlayer = Vector3.Distance(boss_.transform.position, boss_.playerTransform.position);

        // 如果距离玩家很近，造成伤害
        if (distanceToPlayer <= 1.5f)
        {
            var playerHealth = boss_.playerTransform.GetComponent<IDamagable>();
            if (playerHealth != null)
            {
                bool hit = playerHealth.TakeDamage(boss_.waveChargeDamage, boss_.transform);
                if (hit)
                {
                    //boss_.
                    hasDamaged_ = true;
                    PlayHitEffects(boss_.GetComponent<Collider2D>());
                    Debug.Log(
                        $"[Boss_Skill1State] 波涛冲锋命中玩家，造成 {boss_.waveChargeDamage} 伤害"
                    );
                }
            }
        }
    }

    private void PlayHitEffects(Collider2D target)
    {
        if (dashAttackVFX_ != null)
        {
            if (boss_.faceRight_)
            {
                bossCombat_.ApplyAttackEffect(target, dashAttackVFX_, quaternion: Quaternion.AngleAxis(180f, Vector3.up));

            }
            else
            {
                bossCombat_.ApplyAttackEffect(target, dashAttackVFX_);

            }
        }
        else
        {
            bossCombat_.ApplyAttackEffect(target);

        }
    }

    /// <summary>
    /// 检查是否到达冲锋目标
    /// </summary>
    /// <returns>是否到达目标</returns>
    private bool HasReachedTarget()
    {
        float distanceToTarget = Vector3.Distance(boss_.transform.position, chargeTarget_);
        return distanceToTarget <= 1f;
    }

    /// <summary>
    /// 检查是否撞到墙体
    /// </summary>
    /// <returns>是否撞墙</returns>
    private bool HasHitWall()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            boss_.transform.position,
            chargeDirection_,
            1.5f,
            LayerMask.GetMask("Ground", "Wall") // 直接使用LayerMask
        );

        return hit.collider != null;
    }

    /// <summary>
    /// 退出技能1状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 确保停止移动
        boss_?.SetVelocity(0, 0);

        Debug.Log($"[Boss_Skill1State] {boss_?.GetBossName()} 退出波涛冲锋状态");
    }

    /// <summary>
    /// 技能1的动画事件回调
    /// 可以由动画事件调用，用于同步动画和技能阶段
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 可以用于同步动画事件，比如切换冲锋阶段
        if (currentPhase_ == Skill1Phase.Prepare)
        {
            // 动画触发可以提前进入冲锋阶段
            currentPhase_ = Skill1Phase.Charge;
            phaseTimer_ = 0f;
            boss_.SetVelocity(chargeDirection_.x * boss_.waveChargeSpeed, 0);
            Debug.Log($"[Boss_Skill1State] 动画事件触发，提前进入冲锋阶段");
        }
    }
}
