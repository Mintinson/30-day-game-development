using UnityEngine;

/// <summary>
/// Boss回归状态
/// 当玩家离开战斗区域时，Boss进入此状态
/// Boss会返回初始位置并恢复满血，然后回到守卫状态
/// 提供平滑的脱战机制，让玩家有逃离Boss的选择
/// </summary>
public class Boss_ReturnState : BossEntityState
{
    /// <summary>
    /// 回归状态枚举
    /// </summary>
    private enum ReturnPhase
    {
        Returning,  // 返回中
        Healing,    // 恢复血量中
        Guarding    // 准备回到守卫状态
    }

    /// <summary>
    /// 当前回归阶段
    /// </summary>
    private ReturnPhase currentPhase_;

    /// <summary>
    /// 阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 目标位置（Boss初始位置）
    /// </summary>
    private Vector3 targetPosition_;

    /// <summary>
    /// 到达目标位置的容错距离
    /// </summary>
    private float arrivalThreshold_ = 1.0f;

    /// <summary>
    /// Boss回归状态构造函数
    /// </summary>
    /// <param name="boss">Boss对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public Boss_ReturnState(Boss boss, StateMachine stateMachine, string animBoolName) 
        : base(boss, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 进入回归状态
    /// 开始返回初始位置
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        
        currentPhase_ = ReturnPhase.Returning;
        phaseTimer_ = 0f;
        
        // 获取目标位置（Boss初始位置）
        targetPosition_ = boss.GetOriginalPosition();
        
        Debug.Log($"{boss.GetBossName()} 开始返回初始位置");
    }

    /// <summary>
    /// 回归状态更新
    /// 根据当前阶段执行不同逻辑
    /// </summary>
    public override void Update()
    {
        base.Update();
        
        phaseTimer_ += Time.deltaTime;
        // 检测玩家是否进入范围
        if (boss.IsPlayerInDetectionRange() && !boss.isDead)
        {
            // 获取玩家引用并进入战斗
            boss.GetPlayerReference();
            //boss.EnterBattle();

            // 面向玩家
            FacePlayer();

            // 切换到追击状态
            stateMachine_.ChangeState(boss.chaseState);
        }

        switch (currentPhase_)
        {
            case ReturnPhase.Returning:
                HandleReturningPhase();
                break;
            case ReturnPhase.Healing:
                HandleHealingPhase();
                break;
            case ReturnPhase.Guarding:
                HandleGuardingPhase();
                break;
        }
    }

    /// <summary>
    /// 处理返回阶段
    /// Boss向初始位置移动
    /// </summary>
    private void HandleReturningPhase()
    {
        // 计算到目标位置的距离
        float distanceToTarget = Vector3.Distance(boss.transform.position, targetPosition_);
        
        // 检查是否到达目标位置
        if (distanceToTarget <= arrivalThreshold_)
        {
            // 到达目标位置
            boss.transform.position = targetPosition_;
            boss.SetVelocity(0, 0);
            
            // 切换到恢复阶段
            currentPhase_ = ReturnPhase.Healing;
            phaseTimer_ = 0f;
            
            Debug.Log($"{boss.GetBossName()} 已回到初始位置，开始恢复");
        }
        else
        {
            // 向目标位置移动
            Vector3 direction = (targetPosition_ - boss.transform.position).normalized;
            
            // 设置移动速度（使用回归速度）
            boss.SetVelocity(direction.x * boss.GetReturnSpeed(), null);
            
            // 根据移动方向调整朝向
            if (direction.x > 0 && !boss.faceRight_)
            {
                boss.Flip();
            }
            else if (direction.x < 0 && boss.faceRight_)
            {
                boss.Flip();
            }
        }
    }

    /// <summary>
    /// 处理恢复阶段
    /// Boss恢复满血
    /// </summary>
    private void HandleHealingPhase()
    {
        // 保持静止
        boss.SetVelocity(0, 0);
        
        // 恢复满血
        boss.RestoreFullHealth();
        
        // 恢复阶段持续1秒（显示恢复效果）
        if (phaseTimer_ >= 1.0f)
        {
            currentPhase_ = ReturnPhase.Guarding;
            phaseTimer_ = 0f;
            
            Debug.Log($"{boss.GetBossName()} 恢复完毕，准备回到守卫状态");
        }
    }

    /// <summary>
    /// 处理准备守卫阶段
    /// 过渡到守卫状态
    /// </summary>
    private void HandleGuardingPhase()
    {
        // 保持静止
        boss.SetVelocity(0, 0);
        
        // 短暂延迟后切换到守卫状态
        if (phaseTimer_ >= 0.5f)
        {
            // 切换回守卫状态
            stateMachine_.ChangeState(boss.guardState);
        }
    }

    /// <summary>
    /// 退出回归状态
    /// </summary>
    public override void Exit()
    {
        base.Exit();
        
        // 确保Boss在正确位置且静止
        boss.transform.position = targetPosition_;
        boss.SetVelocity(0, 0);
        
        Debug.Log($"{boss.GetBossName()} 退出回归状态");
    }

    /// <summary>
    /// 动画事件触发
    /// 可以由动画事件调用，用于加速状态转换
    /// </summary>
    public void OnAnimationEvent()
    {
        // 根据当前阶段处理动画事件
        switch (currentPhase_)
        {
            case ReturnPhase.Returning:
                // 返回动画事件
                break;
            case ReturnPhase.Healing:
                // 恢复动画事件，可以提前完成恢复
                currentPhase_ = ReturnPhase.Guarding;
                phaseTimer_ = 0f;
                break;
            case ReturnPhase.Guarding:
                // 守卫准备动画事件，可以直接切换状态
                stateMachine_.ChangeState(boss.guardState);
                break;
        }
    }
}