using UnityEngine;

/// <summary>
/// Boss追击状态
/// 简化版本，专注于追击和普通攻击逻辑
/// 技能管理现在由Boss主类负责
/// </summary>
public class Boss_ChaseState : BossEntityState
{
    /// <summary>
    /// Boss追击状态构造函数
    /// </summary>
    /// <param name="boss">Boss对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public Boss_ChaseState(Boss boss, StateMachine stateMachine, string animBoolName)
        : base(boss, stateMachine, animBoolName) { }

    /// <summary>
    /// 进入追击状态
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        boss.EnterBattle();

        Debug.Log($"{boss.GetBossName()} 进入追击状态");
    }

    /// <summary>
    /// 追击状态更新
    /// 处理玩家追击、技能使用判定和攻击判定
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 检查玩家是否仍在检测范围内
        if (!IsPlayerValid())
        {
            stateMachine_.ChangeState(boss.guardState);
            return;
        }

        // 面向玩家
        FacePlayer();

        // 检查是否在攻击范围内
        float distanceToPlayer = GetDistanceToPlayer();

        if (distanceToPlayer <= boss.attackDistance)
        {
            // 在攻击范围内，优先尝试使用技能
            EnemySkillState availableSkill = boss.SelectAvailableSkill();

            if (availableSkill != null)
            {
                // 有可用技能，使用技能
                boss.UseSkill(availableSkill);
            }
            else
            {
                // 没有可用技能，使用普通攻击
                stateMachine_.ChangeState(boss.attackState);
            }
        }
        else
        {
            // 不在攻击范围内，向玩家移动
            Vector3 directionToPlayer = GetDirectionToPlayer();
            boss.SetVelocity(directionToPlayer.x * boss.battleMoveSpeed, null);

            // 如果距离较远，也尝试使用远程技能
            if (distanceToPlayer > boss.attackDistance * 2)
            {
                EnemySkillState availableSkill = boss.SelectAvailableSkill();

                if (availableSkill != null)
                {
                    boss.UseSkill(availableSkill);
                }
            }
        }
    }

    /// <summary>
    /// 退出追击状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();
        Debug.Log($"{boss.GetBossName()} 退出追击状态");
    }
}
