using UnityEngine;

/// <summary>
/// Boss守卫状态
/// Boss的默认状态，替代普通敌人的Idle状态
/// Boss在此状态下不会移动，只会原地等待玩家进入检测范围
/// 一旦检测到玩家，立即切换到追击状态并进入战斗模式
/// </summary>
public class Boss_GuardState : BossEntityState
{
    /// <summary>
    /// Boss守卫状态构造函数
    /// </summary>
    /// <param name="boss">Boss对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public Boss_GuardState(Boss boss, StateMachine stateMachine, string animBoolName)
        : base(boss, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 进入守卫状态
    /// 停止所有移动，播放守卫动画
    /// </summary>
    public override void Enter()
    {
        base.Enter();

        // 停止移动
        boss.SetVelocity(0, null);

        Debug.Log($"{boss.GetBossName()} 进入守卫状态");
    }

    /// <summary>
    /// 守卫状态更新
    /// 持续检测玩家是否进入Boss的检测范围
    /// </summary>
    public override void Update()
    {
        base.Update();
        // 保持静止
        boss.SetVelocity(0, null);

        // 检测玩家是否进入范围
        if (boss.IsPlayerInDetectionRange() && !boss.isDead)
        {
            //Debug.Log()
            // 获取玩家引用并进入战斗
            boss.GetPlayerReference();
            //boss.EnterBattle();

            // 面向玩家
            FacePlayer();

            // 切换到追击状态
            stateMachine_.ChangeState(boss.chaseState);
        }
    }

    /// <summary>
    /// 退出守卫状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();
        // 重置所有技能冷却，防止一开始就放技能
        boss.UpdateAllSkillsCooldown();
        Debug.Log($"{boss.GetBossName()} 退出守卫状态");
    }
}