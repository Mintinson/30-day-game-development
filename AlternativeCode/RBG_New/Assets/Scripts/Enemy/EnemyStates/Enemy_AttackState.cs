using UnityEngine;

/// <summary>
/// 敌人攻击状态
/// 继承自EnemyEntityState，处理敌人的攻击行为
/// 执行攻击动画并在完成后返回战斗状态
/// 是敌人AI战斗循环中的核心攻击执行状态
/// </summary>
public class Enemy_AttackState : EnemyEntityState
{
    private EnemySound enemySound;
    /// <summary>
    /// 敌人攻击状态构造函数
    /// 初始化攻击状态的基本参数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isAttack"</param>
    public Enemy_AttackState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName) {
        enemySound = enemy.GetComponent<EnemySound>();
    }

    /// <summary>
    /// 进入攻击状态
    /// 开始播放攻击动画，准备执行攻击判定
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        if (enemySound != null)
        {
            enemySound.PlayAttackSound(); // 播放攻击音效
        }
        else
        {
            Debug.Log("未检测到音效");
        }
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

        // 检查动画触发事件（通常在攻击动画结束时触发）
        if (triggerCalled_)
        {
            Debug.Log("Attack animation ended, switching to battle state");
            // 攻击完成，返回战斗状态继续追击或评估下一步行动
            //if (enemy_.battleState != null)
                stateMachine_.ChangeState(enemy_.onFightState);
            //else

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
