using UnityEngine;

/// <summary>
/// Boss死亡状态
/// 继承自BossEntityState，处理Boss死亡时的特殊表现
/// 与普通敌人不同，Boss死亡后不会立即销毁，而是保持在场景中
/// 提供更加戏剧性的Boss死亡效果和后续事件触发
/// 
/// Unity Inspector配置说明：
/// 需要在Animator中设置动画参数：isDead
/// Boss死亡动画应该比普通敌人更加华丽和持久
/// </summary>
public class Boss_DeathState : BossEntityState
{
    /// <summary>
    /// 死亡阶段枚举
    /// </summary>
    private enum DeathPhase
    {
        Dying,      // 死亡中（播放死亡动画）
        Dead        // 已死亡（保持死亡状态）
    }

    /// <summary>
    /// 当前死亡阶段
    /// </summary>
    private DeathPhase currentPhase_;

    /// <summary>
    /// 死亡阶段计时器
    /// </summary>
    private float phaseTimer_;

    /// <summary>
    /// 死亡动画持续时间
    /// </summary>
    private float deathAnimationDuration_ = 1.0f;

    private float bodyExistDuration_ = 3.0f; // 死亡尸体存在时间（可选）

    /// <summary>
    /// Boss死亡状态构造函数
    /// </summary>
    /// <param name="boss">Boss对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public Boss_DeathState(Boss boss, StateMachine stateMachine, string animBoolName)
        : base(boss, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 进入死亡状态
    /// 开始Boss死亡流程，但不像普通敌人那样立即销毁
    /// </summary>
    public override void Enter()
    {
        base.Enter();

        // 设置死亡阶段
        currentPhase_ = DeathPhase.Dying;
        phaseTimer_ = 0f;

        // 停止所有移动
        boss.SetVelocity(0, 0);

        // 触发Boss死亡事件
        boss.OnBossDeath?.Invoke(boss);

        // 禁用碰撞器，但保留对象
        //var collider = boss.GetComponent<Collider2D>();
        //if (collider != null)
        //{
        //    //collider.enabled = false;
        //}

        // 调整物理设置，但不像普通敌人那样夸张
        if (boss.rb != null)
        {
            boss.rb.gravityScale = 3f; // 轻微增加重力
            boss.rb.velocity = Vector2.zero; // 停止移动
        }

        Debug.Log($"[Boss] {boss.GetBossName()} 进入死亡状态");
    }

    /// <summary>
    /// 死亡状态更新
    /// 处理死亡动画和阶段转换
    /// </summary>
    public override void Update()
    {
        base.Update();

        phaseTimer_ += Time.deltaTime;

        switch (currentPhase_)
        {
            case DeathPhase.Dying:
                HandleDyingPhase();
                break;
            case DeathPhase.Dead:
                HandleDeadPhase();
                break;
        }
    }

    /// <summary>
    /// 处理死亡中阶段
    /// 播放死亡动画
    /// </summary>
    private void HandleDyingPhase()
    {
        // 死亡动画播放完成后转入死亡阶段
        if (phaseTimer_ >= deathAnimationDuration_)
        {
            currentPhase_ = DeathPhase.Dead;
            boss.DestroyEntity(bodyExistDuration_);
            phaseTimer_ = 0f;

            // 可以在这里添加死亡完成的特效
            PlayDeathCompleteEffects();
        }
    }

    /// <summary>
    /// 处理已死亡阶段
    /// Boss保持死亡状态，不销毁
    /// </summary>
    private void HandleDeadPhase()
    {
        // Boss保持死亡状态
        // 可以在这里添加持续的死亡效果，如粒子特效等

        // 确保 Boss 保持静止
        if (boss.rb != null && boss.rb.velocity.magnitude > 0.1f)
        {
            boss.rb.velocity = Vector2.zero;
        }
    }

    /// <summary>
    /// 播放死亡完成特效
    /// </summary>
    private void PlayDeathCompleteEffects()
    {
        // 可以在这里添加特效代码
        // 例如：爆炸效果、光效、粒子等
        Debug.Log($"[Boss] {boss.GetBossName()} 死亡动画播放完成");

        // 可以选择在这里禁用动画器来节省性能
        if (animator_ != null)
        {
            // 注释掉这行以保持动画器活跃，用于死亡后的静态显示
            // animator_.enabled = false;
        }
    }

    /// <summary>
    /// 退出死亡状态
    /// 通常Boss不会从死亡状态退出，但为了完整性提供此方法
    /// </summary>
    public override void Exit()
    {
        base.Exit();
        Debug.Log($"[Boss] {boss.GetBossName()} 退出死亡状态（异常情况）");
    }

    /// <summary>
    /// 动画事件触发
    /// 可以由死亡动画事件调用，用于同步死亡阶段
    /// </summary>
    public void OnAnimationEvent()
    {
        // 可以用于跳过死亡动画的特定阶段
        if (currentPhase_ == DeathPhase.Dying)
        {
            currentPhase_ = DeathPhase.Dead;
            phaseTimer_ = 0f;
            PlayDeathCompleteEffects();
        }
    }

    /// <summary>
    /// 检查是否已完全死亡
    /// </summary>
    /// <returns>是否处于已死亡阶段</returns>
    public bool IsCompletelyDead()
    {
        return currentPhase_ == DeathPhase.Dead;
    }

    /// <summary>
    /// 强制完成死亡流程（调试用）
    /// </summary>
    [System.Obsolete("仅用于调试目的")]
    public void ForceCompleteDeath()
    {
        currentPhase_ = DeathPhase.Dead;
        phaseTimer_ = 0f;
        PlayDeathCompleteEffects();
    }
}