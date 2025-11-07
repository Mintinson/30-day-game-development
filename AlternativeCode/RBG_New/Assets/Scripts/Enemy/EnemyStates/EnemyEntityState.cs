public class EnemyEntityState : EntityState
{
    /// <summary>
    /// 敌人实例引用
    /// 用于访问敌人的属性、方法和组件
    /// 提供状态与敌人对象之间的通信桥梁
    /// </summary>
    protected Enemy enemy_;

    /// <summary>
    /// 敌人状态构造函数
    /// 初始化敌人状态的基本信息和引用
    /// 自动获取敌人的动画控制器引用
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">对应的动画布尔参数名</param>
    public EnemyEntityState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        enemy_ = enemy;
        animator_ = enemy_.animator;  // 获取敌人的动画控制器
        //animator_ = enemy_.animator;  // 重复的注释行
        stats_ = enemy_.stats;
    }

    /// <summary>
    /// 敌人状态更新
    /// 重写基类的Update方法，目前保持基类的默认行为
    /// 子类可以在此基础上添加敌人特有的更新逻辑
    /// </summary>
    public override void Update()
    {
        base.Update();
        // 可在此添加敌人状态通用的更新逻辑
    }

    /// <summary>
    /// 更新动画参数
    /// 重写基类方法，添加敌人特有的动画参数更新
    /// 主要更新战斗动画速度、移动动画速度和X轴速度参数
    /// </summary>
    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();

        // 计算战斗动画速度倍率：战斗移动速度与普通移动速度的比值
        // 这样可以让动画播放速度与实际移动速度保持一致
        if (enemy_.battleMoveSpeed == 0 || enemy_.moveSpeed == 0)
        {
            animator_.SetFloat("battleAnimationSpeed", 1f); // 避免除以零
        }
        else
        {
            float battleAnimSpeed = enemy_.battleMoveSpeed / enemy_.moveSpeed;
            animator_.SetFloat("battleAnimationSpeed", battleAnimSpeed);

        }

        // 设置移动动画速度倍率
        // 控制移动动画的播放速度，影响视觉效果
        animator_.SetFloat("moveAnimationSpeed", enemy_.moveAnimSpeed);

        // 设置X轴速度参数，用于动画的混合和切换
        // 可用于控制移动动画的播放方向和强度
        animator_.SetFloat("xVelocity", enemy_.rb.velocity.x);
    }
}
