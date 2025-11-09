/// <summary>
/// 玩家死亡状态
/// 继承自PlayerEntityState，处理玩家死亡时的状态管理
/// 目前提供基础的死亡状态框架，可扩展添加重生逻辑、死亡效果等
/// 与Player类的Die方法配合，完成完整的玩家死亡处理流程
/// </summary>
using UnityEngine.SceneManagement;
public class Player_DeathState : PlayerEntityState
{
    /// <summary>
    /// 玩家死亡状态构造函数
    /// 初始化死亡状态的基本参数
    /// </summary>
    /// <param name="player">玩家对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isDead"</param>
    public Player_DeathState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 进入死亡状态
    /// 调用基类进入逻辑，开始播放死亡动画
    /// 可在此扩展添加死亡特效、重生计时器等逻辑
    /// 
    /// 注意：实际的死亡处理逻辑主要在Player.Die()方法中：
    /// - 触发死亡事件通知其他系统
    /// - 禁用玩家输入控制
    /// - 禁用物理模拟
    /// - 切换到此死亡状态
    /// </summary>
    public override void Enter()
    {
        base.Enter();
        //SceneManager.LoadScene("死亡界面");
        // 当前为基础实现，未来可在此添加：
        // - 死亡粒子效果
        // - 死亡音效播放
        // - 重生倒计时
        // - UI死亡界面显示
        // - 分数结算等逻辑
    }
}
