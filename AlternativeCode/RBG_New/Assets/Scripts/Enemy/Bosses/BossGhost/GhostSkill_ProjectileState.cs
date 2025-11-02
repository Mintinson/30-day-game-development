using System.Collections;
using UnityEngine;

/// <summary>
/// Boss技能3状态 - 远程炮弹
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss悬浮到空中发射多发慢速炮弹攻击玩家
/// 
/// 技能流程：
/// 1. 准备阶段：Boss准备悬浮，播放预备动画
/// 2. 悬浮阶段：Boss浮到空中，瞄准玩家
/// 3. 发射阶段：Boss连续发射炮弹攻击玩家
/// 4. 下降阶段：Boss从空中降落
/// 5. 恢复阶段：Boss恢复后返回Chase状态
/// </summary>
public class GhostSkill_ProjectileState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 技能3的不同阶段
    /// </summary>
    private enum Skill3Phase
    {
        Prepare,  // 准备阶段
        Float,    // 悬浮阶段
        Fire,     // 发射阶段
        Descend,  // 下降阶段
        Recover // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private Skill3Phase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 已发射的炮弹数量
    /// </summary>
    private int projectilesFired_;

    /// <summary>
    /// 下次发射炮弹的时间
    /// </summary>
    private float nextFireTime_;

    /// <summary>
    /// 悬浮目标位置
    /// </summary>
    private Vector3 floatTargetPosition_;

    /// <summary>
    /// 原始位置
    /// </summary>
    private Vector3 originalPosition_;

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
    /// 悬浮阶段持续时间
    /// </summary>
    private const float FLOAT_DURATION = 1.5f;

    /// <summary>
    /// 下降阶段持续时间
    /// </summary>
    private const float DESCEND_DURATION = 0.8f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 0.5f;

    /// <summary>
    /// 远距离触发阈值
    /// </summary>
    private const float LONG_DISTANCE_THRESHOLD = 5f;

    /// <summary>
    /// 悬浮速度
    /// </summary>
    private const float FLOAT_SPEED = 3f;

    /// <summary>
    /// 下降速度
    /// </summary>
    private const float DESCEND_SPEED = -4f;
    #endregion

    /// <summary>
    /// Boss技能3状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public GhostSkill_ProjectileState(Enemy enemy, StateMachine stateMachine, string animBoolName)
            : base(enemy, stateMachine, animBoolName)
    {
        boss_ = enemy as GhostBoss;

        // 设置冷却时间
        coolDown_ = boss_?.projectileCooldown ?? 10f;

        Debug.Log($"[GhostSkill_ProjectileState] 远程炮弹技能创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 远距离时可以使用，且需要有炮弹预制体
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public override bool SatisfyConditions()
    {
        if (boss_ == null || boss_.playerTransform == null)
            return false;

        // 获取到玩家的距离
        float distanceToPlayer = Vector3.Distance(boss_.transform.position, boss_.playerTransform.position);

        // 远距离条件
        bool isLongDistance = distanceToPlayer >= LONG_DISTANCE_THRESHOLD;

        // 确保有炮弹预制体和发射点
        bool hasProjectileSetup = boss_.projectilePrefab != null && boss_.firePoint != null;

        bool canUse = isLongDistance && hasProjectileSetup;

        if (canUse)
        {
            Debug.Log($"[Boss_Skill3State] 远程炮弹触发条件满足: 距离={distanceToPlayer:F1}, 有炮弹设置={hasProjectileSetup}");
        }

        return canUse;
    }

    /// <summary>
    /// 进入技能3状态
    /// 开始准备阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        currentPhase_ = Skill3Phase.Prepare;
        phaseTimer_ = 0f;
        projectilesFired_ = 0;
        nextFireTime_ = 0f;

        // 保存原始重力系数
        originalGravityScale_ = boss_.rb.gravityScale;

        // 记录原始位置
        originalPosition_ = boss_.transform.position;

        // 计算悬浮目标位置
        floatTargetPosition_ = originalPosition_ + Vector3.up * boss_.floatHeight;

        // 停止移动
        boss_.SetVelocity(0, 0);

        // 面向玩家
        FacePlayer();

        Debug.Log($"[Boss_Skill3State] {boss_.GetBossName()} 开始使用远程炮弹技能");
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
            case Skill3Phase.Prepare:
                HandlePreparePhase();
                break;
            case Skill3Phase.Float:
                HandleFloatPhase();
                break;
            case Skill3Phase.Fire:
                HandleFirePhase();
                break;
            case Skill3Phase.Descend:
                HandleDescendPhase();
                break;
            case Skill3Phase.Recover:
                HandleRecoverPhase();
                break;
        }
    }

    /// <summary>
    /// 处理准备阶段
    /// Boss准备悬浮
    /// </summary>
    private void HandlePreparePhase()
    {
        // 保持静止并面向玩家
        boss_.SetVelocity(0, 0);
        FacePlayer();

        if (phaseTimer_ >= PREPARE_DURATION)
        {
            currentPhase_ = Skill3Phase.Float;
            phaseTimer_ = 0f;

            // 在开始悬浮时关闭重力
            boss_.rb.gravityScale = 0f;

            Debug.Log($"[Boss_Skill3State] {boss_.GetBossName()} 开始悬浮！重力已关闭");
        }
    }

    /// <summary>
    /// 处理悬浮阶段
    /// Boss向目标高度悬浮
    /// </summary>
    private void HandleFloatPhase()
    {
        // 向悬浮目标位置移动
        Vector3 direction = (floatTargetPosition_ - boss_.transform.position).normalized;
        boss_.SetVelocity(0, direction.y * FLOAT_SPEED);

        // 继续面向玩家
        FacePlayer();

        // 检查是否到达悬浮高度或时间到
        if (Mathf.Abs(boss_.transform.position.y - floatTargetPosition_.y) <= 0.2f || phaseTimer_ >= FLOAT_DURATION)
        {
            currentPhase_ = Skill3Phase.Fire;
            phaseTimer_ = 0f;
            nextFireTime_ = 0f;

            // 停止移动，保持悬浮
            boss_.SetVelocity(0, 0);

            Debug.Log($"[Boss_Skill3State] {boss_.GetBossName()} 到达悬浮位置，开始发射炮弹！");
        }
    }

    /// <summary>
    /// 处理发射阶段
    /// Boss连续发射炮弹
    /// </summary>
    private void HandleFirePhase()
    {
        // 保持悬浮位置，重力仍然关闭
        boss_.SetVelocity(0, 0);

        // 继续面向玩家
        FacePlayer();

        // 检查是否该发射炮弹
        if (Time.time >= nextFireTime_ && projectilesFired_ < boss_.projectileCount)
        {
            FireProjectile();
            projectilesFired_++;
            nextFireTime_ = Time.time + boss_.projectileInterval;
        }

        // 检查是否发射完所有炮弹
        if (projectilesFired_ >= boss_.projectileCount)
        {
            currentPhase_ = Skill3Phase.Descend;
            phaseTimer_ = 0f;

            // 恢复重力准备下降
            boss_.rb.gravityScale = originalGravityScale_;

            Debug.Log($"[Boss_Skill3State] {boss_.GetBossName()} 发射完毕，开始下降，重力已恢复");
        }
    }

    /// <summary>
    /// 处理下降阶段
    /// Boss从空中降落回地面
    /// </summary>
    private void HandleDescendPhase()
    {
        // 向下移动
        boss_.SetVelocity(0, DESCEND_SPEED);

        // 检查是否回到地面或时间到
        if (boss_.isGrounded || boss_.transform.position.y <= originalPosition_.y + 0.5f || phaseTimer_ >= DESCEND_DURATION)
        {
            currentPhase_ = Skill3Phase.Recover;
            phaseTimer_ = 0f;

            // 停止移动
            boss_.SetVelocity(0, 0);

            Debug.Log($"[Boss_Skill3State] {boss_.GetBossName()} 降落完成，开始恢复");
        }
    }

    /// <summary>
    /// 处理恢复阶段
    /// Boss恢复后准备下一步行动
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
    /// 发射炮弹
    /// 每次发射时获取玩家实时位置作为目标
    /// </summary>
    private void FireProjectile()
    {
        if (boss_.projectilePrefab == null || boss_.firePoint == null || boss_.playerTransform == null)
            return;

        // 创建炮弹
        GameObject projectile = Object.Instantiate(boss_.projectilePrefab, boss_.firePoint.position, Quaternion.identity);

        // 获取玩家当前位置作为目标（不再进行预测）
        Vector3 currentPlayerPosition = boss_.playerTransform.position;

        // 配置炮弹
        var projectileScript = projectile.GetComponent<Boss_Projectile>();
        if (projectileScript != null)
        {
            // 使用玩家当前位置作为目标
            projectileScript.Initialize(currentPlayerPosition, boss_.projectileDamage, boss_);
        }
        else
        {
            // 如果没有Boss_Projectile脚本，直接设置Rigidbody2D速度
            Vector3 direction = (currentPlayerPosition - boss_.firePoint.position).normalized;
            var projectileRb = projectile.GetComponent<Rigidbody2D>();
            if (projectileRb != null)
            {
                projectileRb.velocity = direction * 8f; // 默认速度
            }
        }

        Debug.Log($"[Boss_Skill3State] 发射炮弹 {projectilesFired_ + 1}/{boss_.projectileCount}，目标位置: {currentPlayerPosition}");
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
    /// 退出技能3状态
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

        Debug.Log($"[Boss_Skill3State] {boss_?.GetBossName()} 退出远程炮弹状态，重力已恢复");
    }

    /// <summary>
    /// 技能3的动画事件回调
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 动画事件可以用于同步各个阶段
        if (currentPhase_ == Skill3Phase.Prepare)
        {
            // 动画触发悬浮
            currentPhase_ = Skill3Phase.Float;
            phaseTimer_ = 0f;
            // 在开始悬浮时关闭重力
            boss_.rb.gravityScale = 0f;
            Debug.Log($"[Boss_Skill3State] 动画事件触发悬浮，重力已关闭");
        }
        else if (currentPhase_ == Skill3Phase.Fire)
        {
            // 动画触发发射
            if (projectilesFired_ < boss_.projectileCount)
            {
                FireProjectile();
                projectilesFired_++;
                nextFireTime_ = Time.time + boss_.projectileInterval;
                Debug.Log($"[Boss_Skill3State] 动画事件触发炮弹发射");
            }
        }
    }
}