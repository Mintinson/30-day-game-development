using UnityEngine;

/// <summary>
/// 石魔Boss技能2状态 - 飞石攻击
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss向前方发射飞石进行远程攻击，造成伤害和流血效果
///
/// 技能流程：
/// 1. 准备阶段：Boss准备发射飞石
/// 2. 发射阶段：发射飞石
/// 3. 恢复阶段：技能结束恢复
/// </summary>
public class GolemSkill_RockThrowState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 飞石攻击的不同阶段
    /// </summary>
    private enum RockThrowPhase
    {
        Prepare, // 准备阶段
        Throw,   // 发射阶段
        Recover  // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private RockThrowPhase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// GolemBoss引用
    /// </summary>
    private GolemBoss golemBoss_;
    #endregion

    #region 技能参数
    /// <summary>
    /// 准备阶段持续时间
    /// </summary>
    private const float PREPARE_DURATION = 0.8f;

    /// <summary>
    /// 发射阶段持续时间
    /// </summary>
    private const float THROW_DURATION = 0.3f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 0.6f;

    /// <summary>
    /// 远距离触发阈值
    /// </summary>
    private const float FAR_DISTANCE_THRESHOLD = 15f;

    /// <summary>
    /// 近距离触发阈值（太近了不用飞石）
    /// </summary>
    private const float MIN_DISTANCE_THRESHOLD = 4f;
    #endregion

    /// <summary>
    /// 石魔Boss技能2状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public GolemSkill_RockThrowState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        golemBoss_ = enemy as GolemBoss;

        // 设置冷却时间
        coolDown_ = golemBoss_?.rockThrowCooldown ?? 6f;

        Debug.Log($"[GolemSkill_RockThrowState] 飞石攻击技能创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 玩家在中等距离时可以使用
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public override bool SatisfyConditions()
    {
        if (golemBoss_ == null || golemBoss_.playerTransform == null)
            return false;

        // 获取到玩家的距离
        float distanceToPlayer = Vector3.Distance(
            golemBoss_.transform.position,
            golemBoss_.playerTransform.position
        );

        // 中等距离条件：不能太近也不能太远
        bool isMediumDistance = distanceToPlayer >= MIN_DISTANCE_THRESHOLD &&
                                distanceToPlayer <= FAR_DISTANCE_THRESHOLD;

        // 确保玩家在Boss前方
        bool isPlayerInFront = IsPlayerInFront();

        bool canUse = isMediumDistance && isPlayerInFront;

        if (canUse)
        {
            Debug.Log(
                $"[GolemSkill_RockThrowState] 飞石攻击触发条件满足: 距离={distanceToPlayer:F1}, 在前方={isPlayerInFront}"
            );
        }

        return canUse;
    }

    /// <summary>
    /// 检查玩家是否在Boss前方
    /// </summary>
    /// <returns>是否在前方</returns>
    private bool IsPlayerInFront()
    {
        if (golemBoss_?.playerTransform == null)
            return false;

        Vector3 toPlayer = golemBoss_.playerTransform.position - golemBoss_.transform.position;
        bool playerOnRight = toPlayer.x > 0;

        // 如果玩家在右边且Boss朝右，或玩家在左边且Boss朝左
        return (playerOnRight && golemBoss_.faceRight_) || (!playerOnRight && !golemBoss_.faceRight_);
    }

    /// <summary>
    /// 进入技能2状态
    /// 开始准备阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        //currentPhase_ = RockThrowPhase.Prepare;
        //phaseTimer_ = 0f;

        // 停止移动
        golemBoss_.SetVelocity(0, 0);

        // 面向玩家
        FacePlayer();

        Debug.Log($"[GolemSkill_RockThrowState] {golemBoss_.GetBossName()} 开始使用飞石攻击");
    }

    /// <summary>
    /// 技能2状态更新
    /// 根据当前阶段执行不同逻辑
    /// </summary>
    public override void Update()
    {
        base.Update();

        //phaseTimer_ += Time.deltaTime;

        //switch (currentPhase_)
        //{
        //    case RockThrowPhase.Prepare:
        //        HandlePreparePhase();
        //        break;
        //    case RockThrowPhase.Throw:
        //        HandleThrowPhase();
        //        break;
        //    case RockThrowPhase.Recover:
        //        HandleRecoverPhase();
        //        break;
        //}

        if (triggerCalled_)
        {
            Debug.Log($"[GolemSkill_RockThrowState] {golemBoss_?.GetBossName()} 退出飞石攻击状态");
            // 攻击完成，返回战斗状态继续追击或评估下一步行动
            //if (enemy_.battleState != null)
            stateMachine_.ChangeState(golemBoss_.onFightState);
            //else

        }
    }

    /// <summary>
    /// 处理准备阶段
    /// Boss准备发射飞石
    /// </summary>
    private void HandlePreparePhase()
    {
        // 保持静止并面向玩家
        golemBoss_.SetVelocity(0, 0);
        FacePlayer();

        if (phaseTimer_ >= PREPARE_DURATION)
        {
            // 发射飞石
            golemBoss_.ThrowRock();

            currentPhase_ = RockThrowPhase.Throw;
            phaseTimer_ = 0f;

            Debug.Log($"[GolemSkill_RockThrowState] {golemBoss_.GetBossName()} 发射飞石！");
        }
    }

    /// <summary>
    /// 处理发射阶段
    /// 飞石发射后的短暂动作
    /// </summary>
    private void HandleThrowPhase()
    {
        // 保持静止
        golemBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= THROW_DURATION)
        {
            currentPhase_ = RockThrowPhase.Recover;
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
            // 技能结束，返回守卫状态
            stateMachine_.ChangeState(golemBoss_.guardState);
        }
    }

    /// <summary>
    /// 面向玩家
    /// </summary>
    private void FacePlayer()
    {
        if (golemBoss_?.playerTransform == null)
            return;

        Vector3 directionToPlayer = golemBoss_.playerTransform.position - golemBoss_.transform.position;
        golemBoss_.HandleFlip(directionToPlayer.x);
    }

    /// <summary>
    /// 退出技能2状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 确保停止移动
        golemBoss_?.SetVelocity(0, 0);

        Debug.Log($"[GolemSkill_RockThrowState] {golemBoss_?.GetBossName()} 退出飞石攻击状态");
    }

    /// <summary>
    /// 技能2的动画事件回调
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 可以用于同步动画事件
        if (currentPhase_ == RockThrowPhase.Prepare)
        {
            // 动画触发可以提前发射飞石
            golemBoss_.ThrowRock();
            currentPhase_ = RockThrowPhase.Throw;
            phaseTimer_ = 0f;
            Debug.Log($"[GolemSkill_RockThrowState] 动画事件触发发射飞石");
        }
    }
}
