/// <summary>
/// 玩家下落状态
/// 继承自Player_AirState，处理玩家在空中下落的行为
/// 监控着陆和墙体接触，实现状态的自动切换
/// 支持从下落直接转入墙滑或着陆后的地面状态
/// </summary>
public class Player_FallState : Player_AirState
{
    private PlayerSound playerSound;  // 用于播放落地音效
    /// <summary>
    /// 下落状态构造函数
    /// 初始化下落状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isJumpFall"</param>
    public Player_FallState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        // 从 Player 对象上获取 PlayerSound 组件
        playerSound = player.GetComponent<PlayerSound>();
    }

    /// <summary>
    /// 下落状态更新
    /// 处理下落过程中的状态转换检测
    /// 继承空中状态的通用逻辑（空中移动控制、空中攻击等）
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 墙体接触检测：如果接触到墙体，切换到墙滑状态
        // 这允许玩家在下落过程中利用墙体进行墙滑和墙跳
        if (player_.isTouchingWall)
        {
            stateMachine_.ChangeState(player_.wallSlideState);
        }

        // 着陆检测：如果接触到地面，切换到闲置状态
        // 结束空中状态，回到地面行为模式
        if (player_.isGrounded)
        {
            if (playerSound != null)
            {
                playerSound.PlayLandSound(); // 播放落地音效
            }
            player_.SetHasJumpAttack(false); // 重置跳跃攻击标志
            stateMachine_.ChangeState(player_.idleState);
        }
    }
}
