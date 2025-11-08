using System.Collections;
using UnityEngine;

/// <summary>
/// 冰霜Boss技能1状态 - 三段斩击
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss短暂蓄力后连续进行三段斩击，每段伤害递增
///
/// 技能流程：
/// 1. 准备阶段：Boss蓄力准备攻击
/// 2. 攻击阶段：连续三段斩击攻击
/// 3. 恢复阶段：攻击结束后的恢复时间
/// </summary>
public class IceBoss_TripleSlashState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 三段斩击技能的不同阶段
    /// </summary>
    private enum TripleSlashPhase
    {
        Prepare, // 准备蓄力阶段
        Attack, // 攻击阶段
        Recover, // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private TripleSlashPhase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 当前攻击段数（0-2）
    /// </summary>
    private int currentSlashIndex_;

    /// <summary>
    /// 下次攻击时间
    /// </summary>
    private float nextSlashTime_;

    /// <summary>
    /// 已经造成伤害的段数记录
    /// 防止同一段攻击造成多次伤害
    /// </summary>
    private bool[] slashDamageDealt_ = new bool[3];

    /// <summary>
    /// IceBoss引用
    /// </summary>
    private IceBoss iceBoss_;
    #endregion

    #region 技能参数
    /// <summary>
    /// 近距离触发阈值
    /// </summary>
    private const float CLOSE_DISTANCE_THRESHOLD = 3f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 0.5f;
    #endregion

    /// <summary>
    /// 冰霜Boss技能1状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public IceBoss_TripleSlashState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        iceBoss_ = enemy as IceBoss;

        // 设置冷却时间
        coolDown_ = iceBoss_?.tripleSlashCooldown ?? 6f;

        Debug.Log($"[IceBoss_TripleSlashState] 三段斩击技能创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 近距离且Boss面向玩家时可以使用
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

        // 近距离条件
        bool isCloseDistance = distanceToPlayer <= CLOSE_DISTANCE_THRESHOLD;

        // 确保Boss在地面上
        bool isGrounded = iceBoss_.isGrounded;

        // 确保Boss面向玩家
        bool facingPlayer = IsFacingPlayer();

        bool canUse = isCloseDistance && isGrounded && facingPlayer;

        if (canUse)
        {
            Debug.Log(
                $"[IceBoss_TripleSlashState] 三段斩击触发条件满足: 距离={distanceToPlayer:F1}, 在地面={isGrounded}, 面向玩家={facingPlayer}"
            );
        }

        return canUse;
    }

    /// <summary>
    /// 检查Boss是否面向玩家
    /// </summary>
    /// <returns>是否面向玩家</returns>
    private bool IsFacingPlayer()
    {
        if (iceBoss_?.playerTransform == null)
            return false;

        Vector3 toPlayer = iceBoss_.playerTransform.position - iceBoss_.transform.position;
        bool playerOnRight = toPlayer.x > 0;

        return iceBoss_.faceRight_ == playerOnRight;
    }

    /// <summary>
    /// 进入技能1状态
    /// 开始准备阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        currentPhase_ = TripleSlashPhase.Prepare;
        SetAnimationByPhase();
        phaseTimer_ = 0f;
        currentSlashIndex_ = 0;
        nextSlashTime_ = 0f;

        // 重置伤害记录
        for (int i = 0; i < slashDamageDealt_.Length; i++)
        {
            slashDamageDealt_[i] = false;
        }

        // 停止移动
        iceBoss_.SetVelocity(0, 0);

        // 面向玩家
        FacePlayer();

        Debug.Log($"[IceBoss_TripleSlashState] {iceBoss_.GetBossName()} 开始使用三段斩击技能");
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
            case TripleSlashPhase.Prepare:
                HandlePreparePhase();
                break;
            case TripleSlashPhase.Attack:
                HandleAttackPhase();
                break;
            case TripleSlashPhase.Recover:
                HandleRecoverPhase();
                break;
        }
    }

    private void SetAnimationByPhase()
    {
        //animator_.
        //animator_.SetBool(animBoolName_, true);  // 激活对应的动画
        switch (currentPhase_)
        {
            case TripleSlashPhase.Prepare:
                animator_.SetInteger("tripleSlashPhase", 0);
                break;
            case TripleSlashPhase.Attack:
                animator_.SetInteger("tripleSlashPhase", 1);
                break;
            case TripleSlashPhase.Recover:
                animator_.SetInteger("tripleSlashPhase", 2);
                break;
        }
        Debug.Log(
            $"[IceBoss_TripleSlashState] 设置动画参数 tripleSlashPhase = {(int)currentPhase_} ({currentPhase_})"
        );
        //animator_.SetInteger("tripleSlashPhase", (int)currentPhase_);
    }

    /// <summary>
    /// 处理准备阶段
    /// Boss蓄力准备攻击
    /// </summary>
    private void HandlePreparePhase()
    {
        // 保持静止并面向玩家
        iceBoss_.SetVelocity(0, 0);
        FacePlayer();

        if (phaseTimer_ >= iceBoss_.tripleSlashChargeTime)
        {
            currentPhase_ = TripleSlashPhase.Attack;
            SetAnimationByPhase();
            phaseTimer_ = 0f;
            nextSlashTime_ = 0f;

            Debug.Log(
                $"[IceBoss_TripleSlashState] {iceBoss_.GetBossName()} 蓄力完成，开始三段斩击！"
            );
        }
    }

    /// <summary>
    /// 处理攻击阶段
    /// 连续执行三段斩击
    /// </summary>
    private void HandleAttackPhase()
    {
        // 保持静止
        iceBoss_.SetVelocity(0, 0);

        // 检查是否该执行下一段攻击
        if (Time.time >= nextSlashTime_ && currentSlashIndex_ < 3)
        {
            ExecuteSlash(currentSlashIndex_);
            currentSlashIndex_++;

            if (currentSlashIndex_ < 3)
            {
                nextSlashTime_ = Time.time + iceBoss_.tripleSlashInterval;
            }
        }

        // 检查是否完成所有攻击
        if (currentSlashIndex_ >= 3)
        {
            currentPhase_ = TripleSlashPhase.Recover;
            SetAnimationByPhase();
            phaseTimer_ = 0f;

            Debug.Log($"[IceBoss_TripleSlashState] {iceBoss_.GetBossName()} 三段斩击完成");
        }
    }

    /// <summary>
    /// 处理恢复阶段
    /// Boss从攻击中恢复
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
    /// 执行单段斩击
    /// </summary>
    /// <param name="slashIndex">斩击段数（0-2）</param>
    private void ExecuteSlash(int slashIndex)
    {
        if (slashDamageDealt_[slashIndex])
            return; // 防止重复伤害

        float damage = iceBoss_.GetTripleSlashDamage(slashIndex);

        // 检测攻击范围内的目标
        Vector3 attackCenter = GetSlashAttackCenter();
        Collider2D[] targets = Physics2D.OverlapBoxAll(
            attackCenter,
            new Vector2(iceBoss_.tripleSlashRange, 2f),
            0f,
            LayerMask.GetMask("Player")
        );

        foreach (Collider2D target in targets)
        {
            var targetHealth = target.GetComponent<IDamagable>();
            if (targetHealth != null)
            {
                bool hit = targetHealth.TakeDamage(damage, iceBoss_.transform);

                if (hit)
                {
                    //var combat = iceBoss_.GetComponent<Entity_Coombat>();
                    //combat.ApplyAttackEffect(target);
                    bossCombat_.ApplyAttackEffect(target);
                    //}
                    slashDamageDealt_[slashIndex] = true;

                    // 触发命中事件
                    iceBoss_.OnTripleSlashHit?.Invoke(iceBoss_, slashIndex + 1);

                    Debug.Log(
                        $"[IceBoss_TripleSlashState] 第 {slashIndex + 1} 段斩击命中 {target.name}，造成 {damage} 伤害"
                    );

                    // 添加击退效果
                    AddKnockback(target, slashIndex);
                }
            }
        }

        // 播放斬击特效
        PlaySlashEffect(slashIndex);
    }

    /// <summary>
    /// 获取斩击攻击中心点
    /// </summary>
    /// <returns>攻击中心位置</returns>
    private Vector3 GetSlashAttackCenter()
    {
        Vector3 forward = iceBoss_.faceRight_ ? Vector3.right : Vector3.left;
        return iceBoss_.transform.position + forward * iceBoss_.tripleSlashRange * 0.5f;
    }

    /// <summary>
    /// 添加击退效果
    /// </summary>
    /// <param name="target">目标</param>
    /// <param name="slashIndex">斩击段数</param>
    private void AddKnockback(Collider2D target, int slashIndex)
    {
        var targetRb = target.GetComponent<Rigidbody2D>();
        if (targetRb != null)
        {
            Vector2 knockbackDirection = (
                target.transform.position - iceBoss_.transform.position
            ).normalized;
            float knockbackForce = 5f + slashIndex * 2f; // 后面的段数击退更强

            targetRb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        }
    }

    /// <summary>
    /// 播放斩击特效
    /// </summary>
    /// <param name="slashIndex">斩击段数</param>
    private void PlaySlashEffect(int slashIndex)
    {
        Debug.Log($"[IceBoss_TripleSlashState] 播放第 {slashIndex + 1} 段斩击特效");
        // 这里可以添加粒子特效、音效等
        // 不同段数可以有不同的特效表现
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
    /// 退出技能1状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 确保停止移动
        iceBoss_?.SetVelocity(0, 0);

        Debug.Log($"[IceBoss_TripleSlashState] {iceBoss_?.GetBossName()} 退出三段斩击状态");
    }

    /// <summary>
    /// 技能1的动画事件回调
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 可以用于同步动画事件，比如提前切换攻击阶段
        if (currentPhase_ == TripleSlashPhase.Prepare)
        {
            // 动画触发可以提前进入攻击阶段
            currentPhase_ = TripleSlashPhase.Attack;
            phaseTimer_ = 0f;
            nextSlashTime_ = 0f;
            Debug.Log($"[IceBoss_TripleSlashState] 动画事件触发，提前进入攻击阶段");
        }
    }

    /// <summary>
    /// 强制执行下一段攻击（动画事件调用）
    /// </summary>
    public void TriggerNextSlash()
    {
        if (currentPhase_ == TripleSlashPhase.Attack && currentSlashIndex_ < 3)
        {
            ExecuteSlash(currentSlashIndex_);
            currentSlashIndex_++;
        }
    }
}
