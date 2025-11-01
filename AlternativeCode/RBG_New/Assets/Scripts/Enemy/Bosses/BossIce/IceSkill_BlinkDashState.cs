using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 冰霜Boss技能2状态 - 闪烁冲刺
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss在玩家贴近时闪烁拉开距离，然后向玩家冲刺攻击，并在地面留下寒冰波纹
///
/// 技能流程：
/// 1. 准备阶段：检测玩家接近，准备闪烁
/// 2. 闪烁阶段：瞬移到远离玩家的位置
/// 3. 冲刺阶段：向玩家位置高速冲刺
/// 4. 冲击阶段：到达玩家位置，造成伤害和留下波纹
/// 5. 恢复阶段：技能结束恢复
/// </summary>
public class IceSkill_BlinkDashState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 闪烁冲刺技能的不同阶段
    /// </summary>
    private enum BlinkDashPhase
    {
        Prepare, // 准备阶段
        Blink, // 闪烁阶段
        Charge, // 冲刺准备阶段
        Dash, // 冲刺阶段
        Impact, // 冲击阶段
        Recover, // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private BlinkDashPhase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 闪烁目标位置
    /// </summary>
    private Vector3 blinkTarget_;

    /// <summary>
    /// 冲刺目标位置
    /// </summary>
    private Vector3 dashTarget_;

    /// <summary>
    /// 冲刺方向
    /// </summary>
    private Vector2 dashDirection_;

    /// <summary>
    /// 是否已经造成伤害
    /// </summary>
    private bool hasDamaged_;

    /// <summary>
    /// 原始位置（用于计算闪烁位置）
    /// </summary>
    private Vector3 originalPosition_;

    /// <summary>
    /// IceBoss引用
    /// </summary>
    private IceBoss iceBoss_;

    /// <summary>
    /// 冲刺路径波纹生成相关
    /// </summary>
    private List<Vector3> frostWavePositions_ = new List<Vector3>();
    private float lastWaveCreateTime_ = 0f;
    private Vector3 lastBossPosition_;
    #endregion

    #region 技能参数
    /// <summary>
    /// 极近距离触发阈值
    /// </summary>
    private const float VERY_CLOSE_DISTANCE_THRESHOLD = 2f;

    /// <summary>
    /// 准备阶段持续时间
    /// </summary>
    private const float PREPARE_DURATION = 0.3f;

    /// <summary>
    /// 闪烁阶段持续时间
    /// </summary>
    private const float BLINK_DURATION = 0.2f;

    /// <summary>
    /// 冲刺准备阶段持续时间
    /// </summary>
    private const float CHARGE_DURATION = 0.8f;

    /// <summary>
    /// 冲击阶段持续时间
    /// </summary>
    private const float IMPACT_DURATION = 0.4f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 0.6f;

    /// <summary>
    /// 波纹生成间隔距离
    /// Boss移动多少距离后生成一个新的波纹
    /// </summary>
    private const float WAVE_CREATE_DISTANCE = 1.0f;

    /// <summary>
    /// 波纹生成时间间隔
    /// 防止波纹生成过于频繁
    /// </summary>
    private const float WAVE_CREATE_INTERVAL = 0.1f;
    #endregion

    /// <summary>
    /// 冰霜Boss技能2状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public IceSkill_BlinkDashState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        iceBoss_ = enemy as IceBoss;

        // 设置冷却时间
        coolDown_ = iceBoss_?.blinkDashCooldown ?? 8f;

        Debug.Log($"[IceSkill_BlinkDashState] 闪烁冲刺技能创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 玩家非常接近Boss时可以使用
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public override bool SatisfyConditions()
    {
        if (iceBoss_ == null || iceBoss_.playerTransform == null)
            return false;

        // 获取到玩家的距离
        float distanceToPlayer = Vector3.Distance(
            iceBoss_.transform.position,
            iceBoss_.playerTransform.position
        );

        // 极近距离条件
        bool isVeryClose = distanceToPlayer <= VERY_CLOSE_DISTANCE_THRESHOLD;

        // 确保Boss在地面上
        bool isGrounded = iceBoss_.isGrounded;

        // 确保有足够空间进行闪烁
        bool hasBlinkSpace = CheckBlinkSpace();

        bool canUse = isVeryClose && isGrounded && hasBlinkSpace;

        if (canUse)
        {
            Debug.Log(
                $"[IceSkill_BlinkDashState] 闪烁冲刺触发条件满足: 距离={distanceToPlayer:F1}, 在地面={isGrounded}, 有闪烁空间={hasBlinkSpace}"
            );
        }

        return canUse;
    }

    /// <summary>
    /// 检查是否有足够的闪烁空间
    /// </summary>
    /// <returns>是否有足够空间</returns>
    private bool CheckBlinkSpace()
    {
        if (iceBoss_ == null)
            return false;

        // 计算远离玩家的方向
        //Vector3 awayDirection = GetBlinkDirection();
        //Vector3 blinkPos = iceBoss_.transform.position + awayDirection * iceBoss_.blinkDistance;
        Vector3 blinkPos = GetBlinkPosition();
        float distance = Vector3.Distance(iceBoss_.transform.position, blinkPos);
        Vector3 awayDirection = blinkPos - iceBoss_.transform.position;

        // 检查闪烁位置是否有障碍物
        RaycastHit2D hit = Physics2D.Raycast(
            iceBoss_.transform.position,
            awayDirection,
            distance,
            LayerMask.GetMask("Ground", "Wall")
        );

        return hit.collider == null;
    }

    /// <summary>
    /// 获取闪烁方向在玩家身后
    /// </summary>
    /// <returns>闪烁方向向量</returns>
    //private Vector3 GetBlinkDirection()
    //{
    //    if (iceBoss_?.playerTransform == null)
    //        return Vector3.left;

    //    Vector3 awayFromPlayer = (
    //        iceBoss_.transform.position - iceBoss_.playerTransform.position * (iceBoss_.IsPlayerFacingRight() ? 1 : -1)
    //    ).normalized;

    //    //iceBoss_.GetPlayerReference()

    //    return new Vector3(awayFromPlayer.x, 0, 0); // 只考虑水平方向
    //}

    private Vector3 GetBlinkPosition()
    {
        if (iceBoss_?.playerTransform == null)
        {
            iceBoss_.GetPlayerReference();
        }
        Vector3 targetPosition =
            iceBoss_.playerTransform.position
            + (iceBoss_.IsPlayerFacingRight() ? Vector3.left : Vector3.right)
                * iceBoss_.blinkDistance;
        return targetPosition;
    }

    /// <summary>
    /// 进入技能2状态
    /// 开始准备阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        currentPhase_ = BlinkDashPhase.Prepare;
        phaseTimer_ = 0f;
        hasDamaged_ = false;
        originalPosition_ = iceBoss_.transform.position;

        // 重置波纹生成相关变量
        frostWavePositions_.Clear();
        lastWaveCreateTime_ = 0f;
        lastBossPosition_ = iceBoss_.transform.position;

        // 停止移动
        iceBoss_.SetVelocity(0, 0);

        // 面向玩家
        FacePlayer();

        Debug.Log($"[IceSkill_BlinkDashState] {iceBoss_.GetBossName()} 开始使用闪烁冲刺技能");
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
            case BlinkDashPhase.Prepare:
                HandlePreparePhase();
                break;
            case BlinkDashPhase.Blink:
                HandleBlinkPhase();
                break;
            case BlinkDashPhase.Charge:
                HandleChargePhase();
                break;
            case BlinkDashPhase.Dash:
                HandleDashPhase();
                break;
            case BlinkDashPhase.Impact:
                HandleImpactPhase();
                break;
            case BlinkDashPhase.Recover:
                HandleRecoverPhase();
                break;
        }
    }

    /// <summary>
    /// 处理准备阶段
    /// Boss准备闪烁
    /// </summary>
    private void HandlePreparePhase()
    {
        // 保持静止并面向玩家
        iceBoss_.SetVelocity(0, 0);
        FacePlayer();

        if (phaseTimer_ >= PREPARE_DURATION)
        {
            ExecuteBlink();
        }
    }

    /// <summary>
    /// 执行闪烁
    /// </summary>
    private void ExecuteBlink()
    {
        // 计算闪烁目标位置
        //Vector3 blinkDirection = GetBlinkDirection();
        //blinkTarget_ =
        //    iceBoss_.GetPlayerTransformInCircle().position
        //    + blinkDirection * iceBoss_.blinkDistance;
        blinkTarget_ = GetBlinkPosition();

        // 确保闪烁位置在合理范围内
        var positionLimit = iceBoss_.GetBossPositionLimitX();
        blinkTarget_.x = Mathf.Clamp(blinkTarget_.x, positionLimit[0], positionLimit[1]);

        // 瞬移到目标位置
        iceBoss_.transform.position = blinkTarget_;

        // 更新最后位置记录
        lastBossPosition_ = iceBoss_.transform.position;

        // 播放闪烁特效
        PlayBlinkEffect();

        currentPhase_ = BlinkDashPhase.Blink;
        phaseTimer_ = 0f;

        Debug.Log($"[IceSkill_BlinkDashState] {iceBoss_.GetBossName()} 闪烁到位置: {blinkTarget_}");
    }

    /// <summary>
    /// 处理闪烁阶段
    /// 短暂的闪烁效果时间
    /// </summary>
    private void HandleBlinkPhase()
    {
        // 保持静止
        iceBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= BLINK_DURATION)
        {
            currentPhase_ = BlinkDashPhase.Charge;
            phaseTimer_ = 0f;

            // 重新面向玩家，准备冲刺
            FacePlayer();

            Debug.Log($"[IceSkill_BlinkDashState] {iceBoss_.GetBossName()} 闪烁完成，准备冲刺");
        }
    }

    /// <summary>
    /// 处理冲刺准备阶段
    /// Boss瞄准玩家，准备冲刺
    /// </summary>
    private void HandleChargePhase()
    {
        // 保持静止并面向玩家
        iceBoss_.SetVelocity(0, 0);
        FacePlayer();

        if (phaseTimer_ >= CHARGE_DURATION)
        {
            // 计算冲刺目标位置（玩家当前位置）
            dashDirection_ = (
                iceBoss_.playerTransform.position - iceBoss_.transform.position
            ).normalized;
            dashTarget_ =
                iceBoss_.playerTransform.position
                + iceBoss_.dashDistanceOverPlayer * (Vector3)dashDirection_;
            var positionLimit = iceBoss_.GetBossPositionLimitX();
            dashTarget_.x = Mathf.Clamp(dashTarget_.x, positionLimit[0], positionLimit[1]);

            currentPhase_ = BlinkDashPhase.Dash;
            phaseTimer_ = 0f;

            Debug.Log(
                $"[IceSkill_BlinkDashState] {iceBoss_.GetBossName()} 开始冲刺向: {dashTarget_}"
            );
        }
    }

    /// <summary>
    /// 处理冲刺阶段
    /// Boss高速向玩家冲刺，并沿路径生成寒冰波纹
    /// </summary>
    private void HandleDashPhase()
    {
        // 高速冲刺移动
        iceBoss_.SetVelocity(
            dashDirection_.x * iceBoss_.dashSpeed,
            dashDirection_.y * iceBoss_.dashSpeed
        );

        // 在冲刺路径上生成寒冰波纹
        //CreateFrostWaveAlongPath();

        // 检测与玩家的碰撞
        CheckPlayerCollision();

        // 检查是否到达目标位置或撞墙
        //float distanceToTarget = Vector3.Distance(iceBoss_.transform.position, dashTarget_);
        bool isOverTarget =
            dashDirection_.x > 0
                ? iceBoss_.transform.position.x >= dashTarget_.x
                : iceBoss_.transform.position.x <= dashTarget_.x;
        if (isOverTarget || HasHitWall() || iceBoss_.isGrounded == false)
        {
            //Debug.Log($"距离冲刺目标位置 ： {distanceToTarget}");
            ExecuteImpact();
        }
    }

    /// <summary>
    /// 在冲刺路径上创建寒冰波纹
    /// 根据Boss移动距离和时间间隔来控制波纹生成频率
    /// </summary>
    private void CreateFrostWaveAlongPath()
    {
        // 检查时间间隔
        if (Time.time - lastWaveCreateTime_ < WAVE_CREATE_INTERVAL)
            return;

        // 检查距离间隔
        float distanceMoved = Vector3.Distance(iceBoss_.transform.position, lastBossPosition_);
        if (distanceMoved < WAVE_CREATE_DISTANCE)
            return;

        // 检查是否与已有波纹位置重叠
        Vector3 currentPos = iceBoss_.transform.position;
        bool tooCloseToExisting = false;

        foreach (Vector3 existingPos in frostWavePositions_)
        {
            if (Vector3.Distance(currentPos, existingPos) < iceBoss_.frostWaveRange * 0.8f)
            {
                tooCloseToExisting = true;
                break;
            }
        }

        if (!tooCloseToExisting)
        {
            // 创建寒冰波纹
            iceBoss_.CreateFrostWave(currentPos);

            // 记录波纹位置
            frostWavePositions_.Add(currentPos);

            // 更新时间和位置记录
            lastWaveCreateTime_ = Time.time;
            lastBossPosition_ = currentPos;

            Debug.Log($"[IceSkill_BlinkDashState] 在冲刺路径上创建寒冰波纹: {currentPos}");
        }
    }

    /// <summary>
    /// 执行冲击效果
    /// </summary>
    private void ExecuteImpact()
    {
        currentPhase_ = BlinkDashPhase.Impact;
        phaseTimer_ = 0f;

        // 停止移动
        iceBoss_.SetVelocity(0, 0);

        // 在终点创建最后一个寒冰波纹（如果没有重叠）
        //Vector3 impactPos = iceBoss_.transform.position;
        //bool shouldCreateFinalWave = true;

        //foreach (Vector3 existingPos in frostWavePositions_)
        //{
        //    if (Vector3.Distance(impactPos, existingPos) < iceBoss_.frostWaveRange * 0.8f)
        //    {
        //        shouldCreateFinalWave = false;
        //        break;
        //    }
        //}

        //if (shouldCreateFinalWave)
        //{
        //    iceBoss_.CreateFrostWave(impactPos);
        //    frostWavePositions_.Add(impactPos);
        //}

        Debug.Log(
            $"[IceSkill_BlinkDashState] {iceBoss_.GetBossName()} 冲刺冲击！创建了 {frostWavePositions_.Count} 个寒冰波纹"
        );
    }

    /// <summary>
    /// 处理冲击阶段
    /// Boss冲击效果持续
    /// </summary>
    private void HandleImpactPhase()
    {
        // 保持静止
        iceBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= IMPACT_DURATION)
        {
            currentPhase_ = BlinkDashPhase.Recover;
            phaseTimer_ = 0f;
        }
    }

    /// <summary>
    /// 处理恢复阶段
    /// Boss从冲刺中恢复
    /// </summary>
    private void HandleRecoverPhase()
    {
        // 保持静止
        iceBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= RECOVER_DURATION)
        {
            // 技能结束，返回追击状态
            stateMachine_.ChangeState(iceBoss_.chaseState);
        }
    }

    /// <summary>
    /// 检测与玩家的碰撞
    /// </summary>
    private void CheckPlayerCollision()
    {
        if (hasDamaged_ || iceBoss_?.playerTransform == null)
            return;

        float distanceToPlayer = Vector3.Distance(
            iceBoss_.transform.position,
            iceBoss_.playerTransform.position
        );
        Debug.Log($"距离玩家 ： {distanceToPlayer}");
        // 如果距离玩家很近，造成伤害
        if (distanceToPlayer <= 1.5f)
        {
            var playerHealth = iceBoss_.playerTransform.GetComponent<IDamagable>();
            if (playerHealth != null)
            {
                bool hit = playerHealth.TakeDamage(iceBoss_.dashDamage, iceBoss_.transform);
                if (hit)
                {
                    hasDamaged_ = true;

                    Debug.Log(
                        $"[IceSkill_BlinkDashState] 闪烁冲刺命中玩家，造成 {iceBoss_.dashDamage} 伤害"
                    );
                }
            }
        }
    }

    /// <summary>
    /// 检查是否撞到墙体
    /// </summary>
    /// <returns>是否撞墙</returns>
    private bool HasHitWall()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            iceBoss_.transform.position,
            dashDirection_,
            1.5f,
            LayerMask.GetMask("Ground", "Wall")
        );

        return hit.collider != null;
    }

    /// <summary>
    /// 播放闪烁特效
    /// </summary>
    private void PlayBlinkEffect()
    {
        Debug.Log($"[IceSkill_BlinkDashState] 播放闪烁特效");
        // 这里可以添加闪烁粒子特效、音效等
    }

    /// <summary>
    /// 面向玩家
    /// </summary>
    private void FacePlayer()
    {
        if (iceBoss_?.playerTransform == null)
            return;

        Vector3 directionToPlayer = iceBoss_.playerTransform.position - iceBoss_.transform.position;
        iceBoss_.HandleFlip(directionToPlayer.x);
    }

    /// <summary>
    /// 退出技能2状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 确保停止移动
        iceBoss_?.SetVelocity(0, 0);

        // 清理波纹位置记录
        frostWavePositions_.Clear();

        Debug.Log($"[IceSkill_BlinkDashState] {iceBoss_?.GetBossName()} 退出闪烁冲刺状态");
    }

    /// <summary>
    /// 技能2的动画事件回调
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 可以用于同步动画事件
        if (currentPhase_ == BlinkDashPhase.Prepare)
        {
            // 动画触发可以提前执行闪烁
            ExecuteBlink();
            Debug.Log($"[IceSkill_BlinkDashState] 动画事件触发闪烁");
        }
        else if (currentPhase_ == BlinkDashPhase.Charge)
        {
            // 动画触发可以提前开始冲刺
            dashTarget_ = iceBoss_.playerTransform.position;
            dashDirection_ = (dashTarget_ - iceBoss_.transform.position).normalized;
            currentPhase_ = BlinkDashPhase.Dash;
            phaseTimer_ = 0f;
            Debug.Log($"[IceSkill_BlinkDashState] 动画事件触发冲刺");
        }
    }
}
