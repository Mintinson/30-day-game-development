using UnityEngine;

public abstract class EnemySkillState : EnemyEntityState
{
    /// <summary>
    /// 技能冷却时间
    /// </summary>
    protected float coolDown_;

    /// <summary>
    /// 上次使用时间
    /// </summary>
    private float lastUseTime_ = -999f; // 初始化为很久之前，确保第一次可以使用

    protected Entity_Coombat bossCombat_;

    /// <summary>
    /// 敌人技能状态构造函数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public EnemySkillState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        bossCombat_ = enemy.GetComponent<Entity_Coombat>();
    }

    /// <summary>
    /// 进入技能状态
    /// 自动更新使用时间
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        lastUseTime_ = Time.time;
    }

    /// <summary>
    /// 检查技能是否冷却完毕
    /// </summary>
    /// <param name="currentTime">当前时间</param>
    /// <returns>true表示冷却完毕可以使用，false表示还在冷却中</returns>
    public bool FinishCooldown(float currentTime)
    {
        return currentTime >= (lastUseTime_ + coolDown_);
    }

    /// <summary>
    /// 手动更新技能使用时间
    /// 用于重置技能冷却或调试
    /// </summary>
    /// <param name="currentTime">要设置的时间</param>
    public void UpdateUsedTime(float currentTime)
    {
        lastUseTime_ = currentTime;
    }

    /// <summary>
    /// 获取剩余冷却时间
    /// </summary>
    /// <returns>剩余冷却时间，0或负数表示可以使用</returns>
    public float GetRemainingCooldown()
    {
        return (lastUseTime_ + coolDown_) - Time.time;
    }

    /// <summary>
    /// 检查技能触发条件
    /// 由具体技能实现，用于判断当前情况是否适合使用此技能
    /// </summary>
    /// <returns>是否满足触发条件</returns>
    public abstract bool SatisfyConditions();
}
