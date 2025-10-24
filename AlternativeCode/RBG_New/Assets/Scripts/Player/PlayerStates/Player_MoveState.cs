using UnityEngine;

/// <summary>
/// 玩家移动状态
/// 继承自Player_GroundedState，处理玩家在地面上的水平移动
/// 根据输入系统的移动输入控制玩家的移动速度和方向
/// 当没有移动输入时自动切换回闲置状态
/// </summary>
public class Player_MoveState : Player_GroundedState
{
    private PlayerSound playerSound; // 用于调用播放走路音效
    private float footstepTimer = 0f; // 当前计时
    private float footstepInterval = 0.4f; // 每隔多久播放一次脚步声（可调整）
    /// <summary>
    /// 移动状态构造函数
    /// 初始化移动状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="stateName_">动画状态名称，通常为"isMove"</param>
    public Player_MoveState(Player player, StateMachine stateMachine, string stateName_) : base(player, stateMachine, stateName_)
    {
        // 从 Player 对象上获取 PlayerSound 组件
        playerSound = player.GetComponent<PlayerSound>();
    }

    /// <summary>
    /// 进入移动状态
    /// 调用基类的进入逻辑，开始移动动画
    /// 可在此添加移动状态特有的初始化逻辑
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        // Debug.Log("Player_MoveState");

        // 注释掉的代码为早期的输入检测逻辑
        //if (!Input.GetKeyDown(KeyCode.D))
        //{
        //    stateMachine_.ChangeState(player_.idleState);
        //}
    }

    /// <summary>
    /// 移动状态更新
    /// 处理玩家的水平移动和状态转换逻辑
    /// 继承地面状态的通用逻辑（跳跃、攻击、下落检测等）
    /// </summary>
    public override void Update()
    {
        base.Update();

        // 根据输入设置玩家的水平移动速度
        // movementInput.x的值范围是-1到1，乘以moveSpeed得到实际速度
        player_.SetVelocity(xVel: player_.movementInput.x * player_.moveSpeed);

        // 检测移动输入停止，如果没有水平输入则切换到闲置状态
        if (player_.movementInput.x == 0)
        {
            stateMachine_.ChangeState(player_.idleState);
        }

        if (playerSound != null)
        {
            footstepTimer += Time.deltaTime;

            if (footstepTimer >= footstepInterval)
            {
                playerSound.PlayWalkSound(); // 播放一次走路音效
                footstepTimer = 0f;         // 重置计时器
            }
        }
    }
}

