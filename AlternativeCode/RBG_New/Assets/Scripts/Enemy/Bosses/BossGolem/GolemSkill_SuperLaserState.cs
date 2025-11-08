using System.Collections;
using UnityEngine;

/// <summary>
/// 石魔Boss技能4状态 - 超级激光
/// 继承自EnemySkillState，自己管理冷却时间和触发条件
/// Boss瞬移到攻击区域1/3位置，蓄力后向后2/3位置发射激光
/// 造成持续伤害和击退，玩家需要躲到Boss身后才能避免
///
/// 技能流程：
/// 1. 瞬移阶段：Boss瞬移到1/3位置
/// 2. 蓄力阶段：Boss蓄力给玩家反应时间
/// 3. 激光阶段：发射激光造成持续伤害和击退
/// 4. 恢复阶段：技能结束恢复
/// </summary>
public class GolemSkill_SuperLaserState : EnemySkillState
{
    #region 技能阶段枚举
    /// <summary>
    /// 超级激光的不同阶段
    /// </summary>
    private enum SuperLaserPhase
    {
        Teleport, // 瞬移阶段
        Charge, // 蓄力阶段
        Firing, // 激光阶段
        Recover, // 恢复阶段
    }
    #endregion

    #region 技能状态变量
    /// <summary>
    /// 当前技能阶段
    /// </summary>
    private SuperLaserPhase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 激光特效实例
    /// </summary>
    private GameObject laserEffect_;

    /// <summary>
    /// 激光碰撞器
    /// </summary>
    private BoxCollider2D laserCollider_;

    /// <summary>
    /// GolemBoss引用
    /// </summary>
    private GolemBoss golemBoss_;

    /// <summary>
    /// 激光发射方向
    /// </summary>
    private Vector3 laserDirection_;

    /// <summary>
    /// 最后造成伤害的时间
    /// </summary>
    private float lastDamageTime_;
    #endregion

    #region 技能参数
    /// <summary>
    /// 瞬移阶段持续时间
    /// </summary>
    private const float TELEPORT_DURATION = 0.2f;

    /// <summary>
    /// 恢复阶段持续时间
    /// </summary>
    private const float RECOVER_DURATION = 1.5f;

    /// <summary>
    /// 激光伤害间隔
    /// </summary>
    private const float DAMAGE_INTERVAL = 0.5f;
    #endregion

    /// <summary>
    /// 石魔Boss技能4状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public GolemSkill_SuperLaserState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
        golemBoss_ = enemy as GolemBoss;

        // 设置冷却时间
        coolDown_ = golemBoss_?.laserCooldown ?? 25f;

        Debug.Log($"[GolemSkill_SuperLaserState] 超级激光技能创建，冷却时间: {coolDown_}秒");
    }

    /// <summary>
    /// 检查技能触发条件
    /// 可以在任何合理时机使用（作为大招）
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public override bool SatisfyConditions()
    {
        if (golemBoss_ == null || golemBoss_.playerTransform == null)
            return false;

        // 玩家在战斗区域内即可使用（大招不需要特殊条件）
        bool playerInBattleArea = golemBoss_.IsPlayerInBattleArea();

        if (playerInBattleArea)
        {
            Debug.Log($"[GolemSkill_SuperLaserState] 超级激光触发条件满足");
        }

        return playerInBattleArea;
    }

    /// <summary>
    /// 进入技能4状态
    /// 开始瞬移阶段
    /// </summary>
    public override void Enter()
    {
        base.Enter(); // 这会更新lastUseTime

        currentPhase_ = SuperLaserPhase.Teleport;
        phaseTimer_ = 0f;
        lastDamageTime_ = 0f;

        // 停止移动
        golemBoss_.SetVelocity(0, 0);

        // 立即执行瞬移
        ExecuteTeleport();

        Debug.Log($"[GolemSkill_SuperLaserState] {golemBoss_.GetBossName()} 开始使用超级激光");
    }

    /// <summary>
    /// 技能4状态更新
    /// 根据当前阶段执行不同逻辑
    /// </summary>
    public override void Update()
    {
        base.Update();

        phaseTimer_ += Time.deltaTime;

        switch (currentPhase_)
        {
            case SuperLaserPhase.Teleport:
                HandleTeleportPhase();
                break;
            case SuperLaserPhase.Charge:
                HandleChargePhase();
                break;
            case SuperLaserPhase.Firing:
                HandleFiringPhase();
                break;
            case SuperLaserPhase.Recover:
                HandleRecoverPhase();
                break;
        }
    }

    /// <summary>
    /// 执行瞬移到1/3位置
    /// 如果玩家在后 2/3，则移动到前1/3位置；
    /// 如果玩家在前 1/3，则移动到后 1/3位置。
    /// </summary>
    private void ExecuteTeleport()
    {
        // 获取战斗区域范围
        var positionLimit = golemBoss_.GetBossPositionLimitX();
        float battleAreaWidth = positionLimit[1] - positionLimit[0];


        // 计算1/3位置（从左边开始）
        float oneThirdX = positionLimit[0] + battleAreaWidth / 3f;
        float twoThirdX = positionLimit[0] + (battleAreaWidth * 2f) / 3f;

        // 如果玩家在后2/3位置，瞬移到 1/3位置
        if (golemBoss_.playerTransform.position.x >= oneThirdX)
        {
            // 瞬移到该位置
            Vector3 teleportTarget = new Vector3(
                oneThirdX,
                golemBoss_.transform.position.y,
                golemBoss_.transform.position.z
            );
            golemBoss_.transform.position = teleportTarget;

            // 面向右边（激光方向）
            golemBoss_.HandleFlip(1f); // 朝右
            laserDirection_ = Vector3.right;

            Debug.Log($"[GolemSkill_SuperLaserState] 瞬移到1/3位置: {teleportTarget}");

        }
        else // 否则瞬移到 2/3位置
        {
            // 瞬移到该位置
            Vector3 teleportTarget = new Vector3(
                twoThirdX,
                golemBoss_.transform.position.y,
                golemBoss_.transform.position.z
            );
            golemBoss_.transform.position = teleportTarget;
            // 面向左边（激光方向）
            golemBoss_.HandleFlip(-1f); // 朝左
            laserDirection_ = Vector3.left;
            Debug.Log($"[GolemSkill_SuperLaserState] 瞬移到2/3位置: {teleportTarget}");
        }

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
            currentPhase_ = SuperLaserPhase.Charge;
            phaseTimer_ = 0f;
            if (golemBoss_.laserEffectPrefab != null && golemBoss_.laserFirePoint != null)
            {
                laserEffect_ = Object.Instantiate(
                    golemBoss_.laserEffectPrefab,
                    golemBoss_.laserFirePoint.position,
                    Quaternion.identity,
                    golemBoss_.laserFirePoint
                );
                laserEffect_.GetComponent<Golem_Laser>().StartCharge();
            }
            Debug.Log($"[GolemSkill_SuperLaserState] 开始蓄力");
        }
    }

    /// <summary>
    /// 处理蓄力阶段
    /// Boss蓄力，给玩家反应时间
    /// </summary>
    private void HandleChargePhase()
    {
        // 保持静止
        golemBoss_.SetVelocity(0, 0);

        if (phaseTimer_ >= golemBoss_.laserChargeTime)
        {
            FireLaser();
        }
    }

    /// <summary>
    /// 发射激光
    /// </summary>
    private void FireLaser()
    {
        // 创建激光特效
        if (laserEffect_ != null)
        {
            //laserEffect_ = Object.Instantiate(
            //    golemBoss_.laserEffectPrefab,
            //    golemBoss_.laserFirePoint.position,
            //    Quaternion.identity,
            //    golemBoss_.laserFirePoint
            //);
            laserEffect_.GetComponent<Golem_Laser>().FireLaser();

            // 设置激光朝向
            if (!golemBoss_.faceRight_)
            {
                laserEffect_.transform.localScale = new Vector3(-1, 1, 1);
                laserDirection_ = Vector3.left;
            }

            // 获取或添加碰撞器
            laserCollider_ = laserEffect_.GetComponent<BoxCollider2D>();
            if (laserCollider_ == null)
            {
                laserCollider_ = laserEffect_.AddComponent<BoxCollider2D>();
            }
            laserCollider_.isTrigger = true;

            // 设置碰撞器大小（覆盖激光范围）
            var positionLimit = golemBoss_.GetBossPositionLimitX();
            float battleAreaWidth = positionLimit[1] - positionLimit[0];
            float laserLength = battleAreaWidth * 2f / 3f; // 2/3的范围
            laserCollider_.size = new Vector2(laserLength, 2f);
            laserCollider_.offset = new Vector2(laserLength / 2f, 0f);
        }

        currentPhase_ = SuperLaserPhase.Firing;
        phaseTimer_ = 0f;

        // 触发事件
        golemBoss_.OnSuperLaserActivated?.Invoke();

        Debug.Log($"[GolemSkill_SuperLaserState] 激光已激活！");
    }

    /// <summary>
    /// 处理激光发射阶段
    /// 激光持续造成伤害和击退
    /// </summary>
    private void HandleFiringPhase()
    {
        // 保持静止
        golemBoss_.SetVelocity(0, 0);

        // 定期造成伤害
        if (Time.time - lastDamageTime_ >= DAMAGE_INTERVAL)
        {
            DealLaserDamage();
            lastDamageTime_ = Time.time;
        }

        // 检查是否超过持续时间
        if (phaseTimer_ >= golemBoss_.laserDuration)
        {
            DeactivateLaser();
        }
    }

    /// <summary>
    /// 造成激光伤害
    /// </summary>
    private void DealLaserDamage()
    {
        if (laserCollider_ == null)
            return;

        // 获取激光范围内的所有玩家
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            laserCollider_.bounds.center,
            laserCollider_.bounds.size,
            0f,
            LayerMask.GetMask("Player")
        );

        foreach (var hit in hits)
        {
            var damageable = hit.GetComponent<IDamagable>();
            if (damageable != null)
            {
                // 造成伤害
                float damage = golemBoss_.laserDamagePerSecond * DAMAGE_INTERVAL;
                damageable.TakeDamage(damage, golemBoss_.transform);

                // 应用击退效果
                var playerRb = hit.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    Vector2 knockback = laserDirection_ * golemBoss_.laserKnockbackForce;
                    playerRb.AddForce(knockback, ForceMode2D.Impulse);
                }

                Debug.Log($"[GolemSkill_SuperLaserState] 激光命中 {hit.name}，造成 {damage} 伤害");
            }
        }
    }

    /// <summary>
    /// 失效激光
    /// </summary>
    private void DeactivateLaser()
    {
        // 销毁激光特效
        if (laserEffect_ != null)
        {
            Object.Destroy(laserEffect_);
            laserEffect_ = null;
            laserCollider_ = null;
        }

        currentPhase_ = SuperLaserPhase.Recover;
        phaseTimer_ = 0f;

        Debug.Log($"[GolemSkill_SuperLaserState] 激光结束");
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
    /// 退出技能4状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();

        // 确保激光特效被销毁
        if (laserEffect_ != null)
        {
            Object.Destroy(laserEffect_);
            laserEffect_ = null;
            laserCollider_ = null;
        }

        // 确保停止移动
        golemBoss_?.SetVelocity(0, 0);

        Debug.Log($"[GolemSkill_SuperLaserState] {golemBoss_?.GetBossName()} 退出超级激光状态");
    }

    /// <summary>
    /// 技能4的动画事件回调
    /// </summary>
    public void OnSkillAnimationEvent()
    {
        // 可以用于同步动画事件
        if (currentPhase_ == SuperLaserPhase.Charge)
        {
            // 动画触发可以提前激活激光
            FireLaser();
            Debug.Log($"[GolemSkill_SuperLaserState] 动画事件触发激光激活");
        }
    }
}
