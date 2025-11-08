using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_AttackState : BossEntityState
{
    /// <summary>
    /// 敌人攻击状态构造函数
    /// 初始化攻击状态的基本参数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isAttack"</param>
    public Boss_AttackState(Boss boss, StateMachine stateMachine, string animBoolName)
        : base(boss, stateMachine, animBoolName) { }

    /// <summary>
    /// 进入攻击状态
    /// 开始播放攻击动画，准备执行攻击判定
    /// </summary>
    public override void Enter()
    {
        //Debug.Log("")
        Debug.Log($"{boss.GetBossName()} 进入攻击状态");
        //base.Enter();
        SyncAttackSpeed();
        //Debug.Log("Attack Enter");
    }

    /// <summary>
    /// 攻击状态更新
    /// 监控攻击动画完成，完成后切换回战斗状态
    /// 继承敌人状态的通用逻辑（动画参数更新等）
    /// </summary>
    public override void Update()
    {
        base.Update();
        Debug.Log($"{boss.GetBossName()} 攻击更新");

        // 检查动画触发事件（通常在攻击动画结束时触发）
        if (triggerCalled_)
        {
            Debug.Log("Attack animation ended, switching to battle state");
            // 攻击完成，返回战斗状态继续追击或评估下一步行动
            stateMachine_.ChangeState(enemy_.battleState);
        }
    }

    /// <summary>
    /// 退出攻击状态
    /// 执行攻击状态的清理逻辑
    /// </summary>
    public override void Exit()
    {
        base.Exit();
        Debug.Log("Attack Exit");
    }
}
