using UnityEngine;

/// <summary>
/// 石魔Boss技能1状态 - 技能瞬移
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss在玩家靠近时短暂蓄力后瞬移到远离玩家的位置，并在原地产生爆炸
///
/// 技能流程：
/// 1. 准备阶段：Boss蓄力，给玩家反应时间
/// 2. 瞬移阶段：Boss瞬移到远处
/// 3. 爆炸阶段：原地产生爆炸，造成范围伤害
/// 4. 恢复阶段：技能结束恢复
/// </summary>
public class GolemSkill_TeleportBlastState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 技能瞬移的不同阶段
    /// </summary>
    private enum TeleportBlastPhase
    {
        Prepare, // 准备阶段
        Teleport, // 瞬移阶段
        Explode, // 爆炸阶段
        Recover, // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private TeleportBlastPhase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 瞬移前的位置（爆炸位置）
    /// </summary>
    private Vector3 originalPosition_;

    /// <summary>
    /// 瞬移目标位置
    /// </summary>
    private Vector3 teleportTarget_;

    /// <summary>
    /// GolemBoss引用
    /// </summary>
    private GolemBoss golemBoss_;
    #endregion

    #region 技能参数
    /// <summary>
    /// 瞬移阶段持续时间（瞬间）
    /// </summary>
    private const float TELEPORT_DURATION = 0.1f;

    /// <summary>
    /// 爆炸阶段持续时间
    /// </summary>
    private const float EXPLODE_DURATION = 0.5f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 0.8f;
    #endregion

    /// <summary>
    /// 石魔Boss技能1状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public GolemSkill_TeleportBlastState(
        Enemy enemy,
        StateMachine stateMachine,
        string animBoolName
    )
        : base(enemy, stateMachine, animBoolName)
    {
        golemBoss_ = enemy as GolemBoss;

        // 设置冷却时间
        coolDown_ = golemBoss_?.teleportCooldown ?? 8f;

        Debug.Log($"[GolemSkill_TeleportBlastState] 技能瞬移创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 玩家非常接近Boss时可以使用
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public override bool SatisfyConditions()
    {
        // TODO: remember to delete this
        //return false;

        if (golemBoss_ == null || golemBoss_.playerTransform == null)
            return false;

        // 获取到玩家的距离
        float distanceToPlayer = Vector3.Distance(
            golemBoss_.transform.position,
            golemBoss_.playerTransform.position
        );

        // 极近距离条件
        bool isVeryClose = distanceToPlayer <= golemBoss_.teleportTriggerDistance;

        // 确保有足够空间进行瞬移
        bool hasTeleportSpace = CheckTeleportSpace();

        bool canUse = isVeryClose && hasTeleportSpace;

        //if (canUse)
        //{
            Debug.Log(
                $"[GolemSkill_TeleportBlastState] 技能瞬移触发条件满足: 距离={distanceToPlayer:F1}, 有瞬移空间={hasTeleportSpace}"
            );
        //}

        return canUse;
    }

    /// <summary>
    /// 检查是否有足够的瞬移空间
    /// </summary>
    /// <returns>是否有足够空间</returns>
    private bool CheckTeleportSpace()
    {
        if (golemBoss_ == null)
            return false;

        // 计算远离玩家的方向
        Vector3 awayDirection = GetTeleportDirection();
        Vector3 teleportPos =
            golemBoss_.transform.position + awayDirection * golemBoss_.teleportDistance;

        // 检查瞬移位置是否在允许范围内
        var positionLimit = golemBoss_.GetBossPositionLimitX();
        if (teleportPos.x < positionLimit[0] || teleportPos.x > positionLimit[1])
            return false;

        // 检查瞬移位置是否有障碍物
        RaycastHit2D hit = Physics2D.Raycast(
            golemBoss_.transform.position,
            awayDirection,
            golemBoss_.teleportDistance,
            LayerMask.GetMask("Ground", "Wall")
        );

        return hit.collider == null;
    }

    /// <summary>
    /// 获取瞬移方向（远离玩家）
    /// </summary>
    /// <returns>瞬移方向向量</returns>
    private Vector3 GetTeleportDirection()
    {
        if (golemBoss_?.playerTransform == null)
            return Vector3.left;

        Vector3 awayFromPlayer = (
            golemBoss_.transform.position - golemBoss_.playerTransform.position
        ).normalized;

        return new Vector3(awayFromPlayer.x, 0, 0); // 只考虑水平方向
    }

    /// <summary>
    /// 进入技能1状态
    /// 开始准备阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        currentPhase_ = TeleportBlastPhase.Prepare;
        phaseTimer_ = 0f;
        originalPosition_ = golemBoss_.transform.position;

        // 停止移动
        golemBoss_.SetVelocity(0, 0);

        // 面向玩家
        FacePlayer();

        Debug.Log($"[GolemSkill_TeleportBlastState] {golemBoss_.GetBossName()} 开始使用技能瞬移");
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
            case TeleportBlastPhase.Prepare:
                HandlePreparePhase();
                break;
            case TeleportBlastPhase.Teleport:
                HandleTeleportPhase();
                break;
            case TeleportBlastPhase.Explode:
                HandleExplodePhase();
                break;
            case TeleportBlastPhase.Recover:
                HandleRecoverPhase();
                break;
        }
    }

    /// <summary>
    /// 处理准备阶段
    /// Boss蓄力准备瞬移
    /// </summary>
    private void HandlePreparePhase()
    {
        // 保持静止并面向玩家
        golemBoss_.SetVelocity(0, 0);
        FacePlayer();

        if (phaseTimer_ >= golemBoss_.teleportChargeTime)
        {
            ExecuteTeleport();
        }
    }

    /// <summary>
    /// 执行瞬移
    /// </summary>
    private void ExecuteTeleport()
    {
        // 计算瞬移目标位置
        Vector3 teleportDirection = GetTeleportDirection();
        teleportTarget_ = originalPosition_ + teleportDirection * golemBoss_.teleportDistance;

        // 确保瞬移位置在合理范围内
        var positionLimit = golemBoss_.GetBossPositionLimitX();
        teleportTarget_.x = Mathf.Clamp(teleportTarget_.x, positionLimit[0], positionLimit[1]);
        teleportTarget_.y = golemBoss_.transform.position.y; // 保持相同的高度

        // 瞬移到目标位置
        golemBoss_.transform.position = teleportTarget_;

        // 播放瞬移特效（在新位置）
        PlayTeleportEffect();

        currentPhase_ = TeleportBlastPhase.Teleport;
        phaseTimer_ = 0f;

        Debug.Log(
            $"[GolemSkill_TeleportBlastState] {golemBoss_.GetBossName()} 瞬移到位置: {teleportTarget_}"
        );
    }

    /// <summary>
    /// 处理瞬移阶段
    /// 短暂的瞬移效果时间
    /// </summary>
    private void HandleTeleportPhase()
    {
        // 保持静止
        golemBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= TELEPORT_DURATION)
        {
            // 在原位置产生爆炸
            golemBoss_.CreateExplosion(originalPosition_);

            currentPhase_ = TeleportBlastPhase.Explode;
            phaseTimer_ = 0f;

            Debug.Log(
                $"[GolemSkill_TeleportBlastState] {golemBoss_.GetBossName()} 在原位置产生爆炸"
            );
        }
    }

    /// <summary>
    /// 处理爆炸阶段
    /// 等待爆炸效果完成
    /// </summary>
    private void HandleExplodePhase()
    {
        // 保持静止
        golemBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= EXPLODE_DURATION)
        {
            currentPhase_ = TeleportBlastPhase.Recover;
            phaseTimer_ = 0f;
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
            // 技能结束，返回守卫状态（因为Golem不会主动追击）
            stateMachine_.ChangeState(golemBoss_.guardState);
        }
    }

    /// <summary>
    /// 播放瞬移特效
    /// </summary>
    private void PlayTeleportEffect()
    {
        Debug.Log($"[GolemSkill_TeleportBlastState] 播放瞬移特效");
        // 这里可以添加瞬移粒子特效、音效等
    }

    /// <summary>
    /// 面向玩家
    /// </summary>
    private void FacePlayer()
    {
        if (golemBoss_?.playerTransform == null)
            return;

        Vector3 directionToPlayer =
            golemBoss_.playerTransform.position - golemBoss_.transform.position;
        golemBoss_.HandleFlip(directionToPlayer.x);
    }

    /// <summary>
    /// 退出技能1状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 确保停止移动
        golemBoss_?.SetVelocity(0, 0);

        Debug.Log($"[GolemSkill_TeleportBlastState] {golemBoss_?.GetBossName()} 退出技能瞬移状态");
    }

    /// <summary>
    /// 技能1的动画事件回调
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 可以用于同步动画事件
        if (currentPhase_ == TeleportBlastPhase.Prepare)
        {
            // 动画触发可以提前执行瞬移
            ExecuteTeleport();
            Debug.Log($"[GolemSkill_TeleportBlastState] 动画事件触发瞬移");
        }
    }
}
