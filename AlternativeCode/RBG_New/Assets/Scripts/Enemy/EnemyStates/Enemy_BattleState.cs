using UnityEngine;

/// <summary>
/// 敌人战斗状态
/// 继承自EnemyEntityState，处理敌人的战斗AI行为
/// 实现追击、攻击判定、撤退和战斗超时等复杂战斗逻辑
/// 是敌人AI系统的核心，协调各种战斗行为的决策和执行
/// </summary>
public class Enemy_BattleState : EnemyEntityState
{
    /// <summary>
    /// 玩家引用
    /// 缓存的玩家Transform，避免重复获取提高性能
    /// </summary>
    private Transform playerRef_;

    /// <summary>
    /// 上次战斗时间
    /// 记录最后一次检测到玩家的时间，用于战斗超时判断
    /// </summary>
    private float lastTimeWasInBattle_;

    /// <summary>
    /// 敌人战斗状态构造函数
    /// 初始化战斗状态的基本参数
    /// </summary>
    /// <param name="enemy">敌人对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">动画布尔参数名，通常为"isBattle"</param>
    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    /// <summary>
    /// 进入战斗状态
    /// 更新战斗时间，获取玩家引用，评估是否需要撤退
    /// </summary>
    public override void Enter()
    {
        //Debug.Log("Entering battle state");
        base.Enter();

        // 更新战斗时间，重置超时计时器
        UpdateBattleTime();

        // 获取玩家引用（如果尚未获取）
        if (playerRef_ == null)
        {
            playerRef_ = enemy_.GetPlayerReference();
        }

        // 检查是否需要撤退（距离过近时）
        if (ShouldRetreat())
        {
            // 施加撤退速度：水平方向远离玩家，垂直方向保持撤退设定
            enemy_.rb.velocity = new Vector2(enemy_.retreatVelocity.x * -DirectionToPlayer(), enemy_.retreatVelocity.y);

            // 确保敌人在撤退时仍然面向玩家
            enemy_.HandleFlip(DirectionToPlayer());
        }
    }

    /// <summary>
    /// 战斗状态更新
    /// 处理战斗AI的主要决策逻辑：追击、攻击、超时检测
    /// 继承敌人状态的通用逻辑（动画参数更新等）
    /// </summary>
    public override void Update()
    {
        base.Update();
        //Debug.Log("Player position: " + (playerRef_ != null ? playerRef_.position.ToString() : "null"));

        // 检测玩家并更新战斗时间
        if (enemy_.GetPlayerTransformInCircle())
        {
            //Debug.Log("Detected Player!");
            UpdateBattleTime();
        }

        // 战斗超时检测：长时间未检测到玩家则退出战斗状态
        if (BattleTimeExceeded())
        {
            stateMachine_.ChangeState(enemy_.idleState);
        }

        // 攻击判定：检测到玩家且在攻击范围内
        if (enemy_.GetPlayerTransformInCircle() && WithinAttackRangeX())
        {
            // 进入攻击状态
            //Debug.Log("Distance to Player X: " + DistanceToPlayerX());
            stateMachine_.ChangeState(enemy_.attackState);
        }
        else
        {
            // 追击移动：向玩家方向移动
            enemy_.SetVelocity(xVel: enemy_.battleMoveSpeed * DirectionToPlayer());
        }
    }

    /// <summary>
    /// 更新战斗时间
    /// 记录当前时间为最后战斗时间，重置超时计时器
    /// </summary>
    private void UpdateBattleTime() => lastTimeWasInBattle_ = Time.time;

    /// <summary>
    /// 检查战斗时间是否超时
    /// 比较当前时间与最后战斗时间，判断是否超过战斗持续时间阈值
    /// </summary>
    /// <returns>true表示战斗超时，应退出战斗状态</returns>
    private bool BattleTimeExceeded() => Time.time >= lastTimeWasInBattle_ + enemy_.battleTimeDuration;

    /// <summary>
    /// 检查是否在X轴攻击范围内
    /// 计算与玩家的水平距离，判断是否可以发起攻击
    /// </summary>
    /// <returns>true表示在攻击范围内</returns>
    private bool WithinAttackRangeX()
    {
        if (playerRef_ == null)
            return false;
        return DistanceToPlayerX() <= enemy_.attackDistance;
    }

    /// <summary>
    /// 检查是否在Y轴攻击范围内
    /// 计算与玩家的垂直距离，用于需要垂直攻击判定的情况
    /// </summary>
    /// <returns>true表示在垂直攻击范围内</returns>
    private bool WithinAttackRangeY()
    {
        if (playerRef_ == null)
            return false;
        return DistanceToPlayerY() <= enemy_.attackDistance;
    }

    /// <summary>
    /// 计算到玩家的X轴距离
    /// 返回敌人与玩家之间的水平距离绝对值
    /// </summary>
    /// <returns>水平距离值，玩家不存在时返回最大值</returns>
    private float DistanceToPlayerX()
    {
        if (playerRef_ == null)
            return float.MaxValue;
        return Mathf.Abs(enemy_.transform.position.x - playerRef_.position.x);
        // 是否考虑Y轴距离的注释版本：
        //return Vector2.Distance(enemy_.transform.position, playerPos_.position);
    }

    /// <summary>
    /// 计算到玩家的Y轴距离
    /// 返回敌人与玩家之间的垂直距离绝对值
    /// </summary>
    /// <returns>垂直距离值，玩家不存在时返回最大值</returns>
    private float DistanceToPlayerY()
    {
        if (playerRef_ == null)
            return float.MaxValue;
        return Mathf.Abs(enemy_.transform.position.y - playerRef_.position.y);
        // 是否考虑Y轴距离的注释版本：
        //return Vector2.Distance(enemy_.transform.position, playerPos_.position);
    }

    /// <summary>
    /// 计算指向玩家的方向
    /// 返回从敌人指向玩家的水平方向值
    /// </summary>
    /// <returns>1表示玩家在右侧，-1表示玩家在左侧，0表示玩家不存在</returns>
    private int DirectionToPlayer()
    {
        if (playerRef_ == null)
            return 0;
        return playerRef_.position.x > enemy_.transform.position.x ? 1 : -1;
    }

    /// <summary>
    /// 判断是否应该撤退
    /// 当与玩家距离过近时返回true，触发撤退行为
    /// </summary>
    /// <returns>true表示应该撤退</returns>
    private bool ShouldRetreat()
    {
        if (playerRef_ == null)
            return false;
        return DistanceToPlayerX() < enemy_.minRetreatDistance;
    }
}
