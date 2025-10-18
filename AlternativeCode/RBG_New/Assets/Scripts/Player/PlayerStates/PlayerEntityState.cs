using UnityEngine;

public abstract class PlayerEntityState : EntityState
{
    /// <summary>
    /// 玩家实例引用
    /// 用于访问玩家的属性、方法和组件
    /// 提供状态与玩家对象之间的通信桥梁
    /// </summary>
    protected Player player_;
    protected Player_SkillManager skillManager_;

    //private bool isDashOnCooldown_ = false; //冲刺是否处于冷却
    //private float dashCooldownTimer_ = 0f; //冲刺冷却时间
    //private bool hasDashedInAir_ = false; // 是否已经在空中冲刺过

    /// <summary>
    /// 玩家状态构造函数
    /// 初始化玩家状态的基本信息和引用
    /// 自动获取玩家的动画控制器引用
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">对应的动画布尔参数名</param>
    public PlayerEntityState(Player player, StateMachine stateMachine, string animBoolName)
        : base(stateMachine, animBoolName)
    {
        player_ = player;

        animator_ = player_.animator; // 获取玩家的动画控制器

        stats_ = player_.stats;
        skillManager_ = player_.skillManager;
    }

    /// <summary>
    /// 玩家状态更新
    /// 重写基类的Update方法，添加玩家特有的输入处理逻辑
    /// 处理冲刺输入：在大多数状态下都可以触发冲刺
    /// </summary>
    public override void Update()
    {
        base.Update();

        //Debug.Log("Updating state: " + animBoolName_);
        ////判断冲刺是否处于冷却中
        //if (isDashOnCooldown_)
        //{
        //    dashCooldownTimer_ -= Time.deltaTime;
        //    if (dashCooldownTimer_ <= 0)
        //    {
        //        // 冷却结束
        //        isDashOnCooldown_ = false;
        //    }
        //}
        //if (player_.isGrounded || player_.isTouchingWall)
        //{
        //    hasDashedInAir_ = false;
        //}
        //// 处理冲刺输入
        //// 检测到冲刺输入且满足条件时切换到冲刺状态
        //if (player_.inputActions.Player.Dash.WasPerformedThisFrame())
        //{
        //    if (!isDashOnCooldown_)
        //    {
        //        if (player_.isGrounded)
        //        {
        //            if (!player_.isTouchingWall)
        //            {
        //                stateMachine_.ChangeState(player_.dashState);
        //                isDashOnCooldown_ = true;
        //                dashCooldownTimer_ = player_.dashCooldownTime;
        //                // 地面冲刺，不影响空中状态
        //            }
        //        }
        //        else // 空中
        //        {
        //            if (!player_.isTouchingWall && !hasDashedInAir_)
        //            {
        //                stateMachine_.ChangeState(player_.dashState);
        //                isDashOnCooldown_ = true;
        //                dashCooldownTimer_ = player_.dashCooldownTime;
        //                hasDashedInAir_ = true; // 空中已冲刺
        //            }
        //            // else：已经空中冲刺过，不允许
        //        }
        //    }
        //}

        if (player_.inputActions.Player.Dash.WasPerformedThisFrame() && CanDash())
        {
            skillManager_.dash.SetSkillOnCooldown();
            stateMachine_.ChangeState(player_.dashState);
        }
    }

    private bool CanDash()
    {
        if (!skillManager_.dash.CanUseSkill())
            return false;
        if (player_.isTouchingWall)
        {
            return false;
        }
        if (stateMachine_.currentState == player_.dashState)
        {
            return false;
        }
        return true;
    }

    /// <summary>
    /// 更新动画参数
    /// 重写基类方法，添加玩家特有的动画参数更新
    /// 主要更新Y轴速度参数，用于控制跳跃和下落动画
    /// </summary>
    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();

        // 更新Y轴速度参数，用于跳跃和下落动画的控制
        // 正值表示上升，负值表示下落，零值表示静止
        player_.animator.SetFloat("yVelocity", player_.rb.velocity.y);
    }
}
