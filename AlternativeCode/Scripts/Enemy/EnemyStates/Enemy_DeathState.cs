using UnityEngine;

/// <summary>
/// 敌人死亡状态
/// 继承自EnemyEntityState，处理敌人死亡时的表现和系统清理
/// 负责死亡动画效果、物理设置和状态机禁用
/// 确保敌人死亡后不会继续参与游戏逻辑
/// </summary>
public class Enemy_DeathState : EnemyEntityState
{
    /// <summary>
    /// 敌人死亡状态构造函数
    /// 初始化死亡状态的基本参数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isDead"</param>
    public Enemy_DeathState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 进入死亡状态
    /// 设置死亡效果：禁用动画器、调整物理参数、禁用碰撞器、关闭状态机
    /// 创建视觉上的死亡表现效果
    /// </summary>
    public override void Enter()
    {
        // 禁用动画器，停止所有动画播放
        // 死亡后不再需要动画状态控制
        animator_.enabled = false;

        // 增加重力权重，让敌人快速下落
        // 营造死亡后快速坠落的视觉效果
        enemy_.rb.gravityScale = 12;

        // 给敌人一个向上的初始速度，让死亡动画看起来更好
        // 模拟死亡时的"弹跳"效果，然后快速下落
        enemy_.rb.velocity = new Vector2(enemy_.rb.velocity.x, 15);

        // 禁用碰撞器，死亡后不再参与物理碰撞
        // 避免死亡敌人影响玩家移动或其他游戏逻辑
        enemy_.GetComponent<Collider2D>().enabled = false;

        // 关闭状态机，禁止任何状态切换
        // 确保敌人死亡后不会再有任何AI行为
        stateMachine_.SwitchOffStateMachine();
    }
}
