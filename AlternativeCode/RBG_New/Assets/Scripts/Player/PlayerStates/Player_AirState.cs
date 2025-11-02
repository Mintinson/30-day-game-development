/// <summary>
/// 玩家空中状态基类
/// 继承自PlayerEntityState，表示玩家在空中的所有状态的基类
/// 处理空中状态通用的移动控制和输入逻辑
/// 所有空中相关状态（跳跃、下落、墙跳等）都应继承此类
/// </summary>
public class Player_AirState : PlayerEntityState
{
    //private bool hasJumpAttacked = false; // 标记是否已经执行过跳跃攻击

    /// <summary>
    /// 空中状态构造函数
    /// 初始化空中状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名</param>
    public Player_AirState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        //hasJumpAttacked = false; // 重置跳跃攻击标志
    }

    /// <summary>
    /// 空中状态更新
    /// 重写基类Update方法，添加空中状态特有的移动控制和输入处理
    /// 处理：空中移动控制、空中攻击输入
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 空中移动控制：应用空中阻力系数
        // 空中移动速度 = 基础移动速度 × 空中阻力系数 × 输入值
        // 这样设计使得空中控制比地面控制稍弱，更符合物理直觉
        player_.SetVelocity(xVel: player_.movementInput.x * player_.moveSpeed * player_.airDragCoeff);

        // 空中攻击输入处理：检测到攻击输入时切换到跳跃攻击状态
        // 跳跃攻击通常有特殊的攻击效果，如下砸攻击
        if (!player_.hasJumpAttacked && player_.inputActions.Player.BasicAttack.WasPerformedThisFrame())
        {
            player_.SetHasJumpAttack(true); // 标记已执行跳跃攻击，防止重复触发
            stateMachine_.ChangeState(player_.jumpAttackState);
        }
    }

}