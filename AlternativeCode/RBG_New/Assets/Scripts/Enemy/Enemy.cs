using System.Collections;
using UnityEngine;

/// <summary>
/// 敌人基类 - 继承自Entity
/// 管理敌人的AI行为、状态切换、玩家检测和战斗逻辑
/// 提供敌人的基础功能：巡逻、追击、攻击、死亡等状态管理
/// 与玩家系统交互，响应玩家死亡事件
/// </summary>
public class Enemy : Entity
{
    #region 敌人状态集合
    /// <summary>
    /// 敌人闲置状态 - 静止待机状态
    /// 处理基础的待机行为和向其他状态的转换
    /// </summary>
    public Enemy_IdleState idleState { get; protected set; }

    /// <summary>
    /// 敌人移动状态 - 巡逻移动状态
    /// 处理敌人的巡逻移动和路径导航
    /// </summary>
    public Enemy_MoveState moveState { get; protected set; }

    /// <summary>
    /// 敌人攻击状态 - 执行攻击动作状态
    /// 处理攻击动画、伤害判定和攻击效果
    /// </summary>
    public Enemy_AttackState attackState { get; protected set; }

    /// <summary>
    /// 敌人战斗状态 - 激活战斗模式状态
    /// 检测到玩家后的追击和战斗准备状态
    /// </summary>
    public Enemy_BattleState battleState { get; protected set; }

    /// <summary>
    /// 敌人死亡状态 - 死亡处理状态
    /// 播放死亡动画并处理死亡后的清理逻辑
    /// </summary>
    public EnemyEntityState deathState { get; protected set; }

    /// <summary>
    /// 敌人被格挡状态 - 眩晕或硬直状态
    /// 在攻击的过程中被玩家格挡时触发
    /// </summary>
    public EnemyEntityState stunnedState { get; protected set; }

    public EnemyEntityState onFightState { get; protected set; } // 战斗状态 （不同子类可以修改该类）

    public EnemyEntityState normalState { get; protected set; } // 普通状态 （不同子类可以修改该类）

    #endregion

    // 注释掉的未实现状态 - 为后续扩展预留
    //public Enemy_PlayerDetectedState playerDetectedState { get; private set; }
    //public Enemy_MeleeAttackState meleeAttackState { get; private set; }
    //public Enemy_LookForPlayerState lookForPlayerState { get; private set; }
    //public Enemy_StunState stunState { get; private set; }
    //public Enemy_DeadState deadState { get; private set; }

    #region 移动系统配置
    [Header("移动系统配置")]
    /// <summary>
    /// 普通移动速度
    /// 敌人在巡逻状态下的移动速度
    /// </summary>
    public float moveSpeed = 1.5f;

    /// <summary>
    /// 闲置持续时间
    /// 敌人在闲置状态下停留的时间长度
    /// </summary>
    public float idleDuration = 2.0f;

    /// <summary>
    /// 移动动画速度倍率
    /// 控制移动动画的播放速度，影响视觉效果
    /// </summary>
    [Range(0.1f, 2.0f)]
    public float moveAnimSpeed = 1.0f;
    #endregion

    #region 战斗系统配置
    [Header("战斗系统配置")]
    /// <summary>
    /// 战斗移动速度
    /// 进入战斗状态后的移动速度，通常比巡逻速度快
    /// </summary>
    public float battleMoveSpeed = 3.0f;

    /// <summary>
    /// 攻击距离
    /// 敌人开始攻击的最小距离阈值
    /// </summary>
    public float attackDistance = 1.5f;

    /// <summary>
    /// 战斗状态持续时间
    /// 失去玩家目标后继续保持战斗状态的时间
    /// </summary>
    public float battleTimeDuration = 5.0f;

    /// <summary>
    /// 最小撤退距离
    /// 当距离玩家过近时，敌人的撤退距离
    /// </summary>
    public float minRetreatDistance = 1.0f;

    /// <summary>
    /// 撤退速度向量
    /// 敌人执行撤退时的移动速度
    /// </summary>
    public Vector2 retreatVelocity;
    #endregion

    #region 玩家检测系统
    [Header("玩家检测系统")]
    /// <summary>
    /// 玩家层遮罩
    /// 定义哪些层被认为是玩家对象
    /// </summary>
    [SerializeField]
    protected LayerMask whatIsPlayer_;

    /// <summary>
    /// 玩家检测点
    /// 用于发射玩家检测射线的起始位置
    /// </summary>
    [SerializeField]
    protected Transform playerCheck_;

    /// <summary>
    /// 玩家检测距离
    /// 敌人能够检测到玩家的最大距离
    /// </summary>
    [SerializeField]
    protected float playerCheckDistance_ = 5.0f;

    /// <summary>
    /// 玩家引用
    /// 当前检测到的玩家Transform引用
    /// 用于追踪和攻击目标
    /// </summary>
    public Transform playerTransform { get; protected set; }
    #endregion

    #region 被反击参数
    [Header("被反击参数")]
    public float stunnedDuration = 1.0f; // 被反击后眩晕持续时间
    public Vector2 stunnedVelocity; // 被反击时的击退速度向量
    protected bool canBeStunned = true; // 是否可以被反击眩晕
    #endregion


    /// <summary>
    /// 获取玩家引用
    /// 如果尚未缓存玩家引用，则通过检测获取
    /// 提供延迟初始化的玩家引用获取机制
    /// </summary>
    /// <returns>玩家Transform引用</returns>
    public Transform GetPlayerReference()
    {
        if (playerTransform == null)
        {
            playerTransform = GetPlayerTransformInCircle();
        }
        return playerTransform;
    }

    /// <summary>
    /// 尝试进入战斗状态
    /// 检测到玩家时调用，切换到战斗模式
    /// 如果已经在战斗或攻击状态则忽略请求
    /// </summary>
    /// <param name="player">检测到的玩家Transform</param>
    public void TryEnterFightState(Transform player)
    {
        // 避免在战斗或攻击状态时重复切换
        //if (stateMachine.currentState == battleState || stateMachine.currentState == attackState || isDead)
        //    return;
        if (IsInFighting())
        {
            return;
        }

        this.playerTransform = player;
        stateMachine.ChangeState(onFightState);
    }

    protected virtual bool IsInFighting()
    {
        return stateMachine.currentState == onFightState || stateMachine.currentState == attackState || isDead;
    }

    /// <summary>
    /// 敌人初始化
    /// 创建所有敌人状态实例
    /// 注释部分为未来扩展预留的状态
    /// </summary>
    protected override void Awake()
    {
        base.Awake();

        // 未来扩展的状态实例化（当前注释掉）
        //playerDetectedState = new Enemy_PlayerDetectedState(this, stateMachine, "isPlayerDetected", this);
        //meleeAttackState = new Enemy_MeleeAttackState(this, stateMachine, "isMeleeAttacking", this);
        //lookForPlayerState = new Enemy_LookForPlayerState(this, stateMachine, "isLookingForPlayer", this);
        //stunState = new Enemy_StunState(this, stateMachine, "isStunned", this);
        //deadState = new Enemy_DeadState(this, stateMachine, "isDead", this);
    }

    // 注释掉的启动和更新方法 - 由子类实现
    //protected override void Start()
    //{
    //    base.Start();
    //    stateMachine.Initialize(idleState);
    //}
    //protected override void Update()
    //{
    //    base.Update();
    //    //inGameTime = Time.time;
    //}

    /// <summary>
    /// 敌人死亡处理
    /// 重写基类死亡方法，切换到死亡状态
    /// 执行敌人特有的死亡逻辑
    /// </summary>
    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deathState);
    }

    /// <summary>
    /// 处理玩家死亡事件
    /// 当玩家死亡时，敌人回到闲置状态
    /// 这是对玩家死亡事件的响应处理
    /// </summary>
    public void HandlePlayerDeath()
    {

        stateMachine.ChangeState(normalState);
    }

    /// <summary>
    /// 检测玩家
    /// 使用射线检测来发现玩家，考虑障碍物阻挡
    /// 返回检测结果，如果没有检测到玩家或被障碍物阻挡则返回空结果
    /// </summary>
    /// <returns>射线检测结果，包含玩家信息或空结果</returns>
    public virtual Transform GetPlayerTransformInCircle()
    {
        // 发射射线检测玩家和地面
        RaycastHit2D result = Physics2D.Raycast(
            playerCheck_.position,
            faceRight_ ? Vector2.right : Vector2.left,
            playerCheckDistance_,
            whatIsPlayer_ | whatIsGround_
        );
        // 确保检测到的确实是玩家层的对象（排除墙体等障碍物）
        if (
            result.collider == null
            || result.collider.gameObject.layer != LayerMask.NameToLayer("Player")
        )
        {
            return default;
        }
        return result.transform;
    }

    /// <summary>
    /// 绘制调试辅助线
    /// 在Scene视图中显示玩家检测射线和撤退距离
    /// 红线：玩家检测范围，绿线：最小撤退距离
    /// </summary>
    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        if (playerCheck_ != null)
        {
            // 玩家检测射线（红色）
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                playerCheck_.position,
                playerCheck_.position + (faceRight_ ? 1 : -1) * playerCheckDistance_ * Vector3.right
            );

            // 最小撤退距离（绿色）
            Gizmos.color = Color.green;
            Gizmos.DrawLine(
                playerCheck_.position,
                playerCheck_.position + (faceRight_ ? 1 : -1) * minRetreatDistance * Vector3.right
            );

            // 普攻距离
            Gizmos.color = new Color(1, 0.5f, 0.5f); 
            //Gizmos.DrawLine(
            //    transform.position,
            //    transform.position + (faceRight_ ? 1 : -1) * attackDistance * Vector3.right
            //);
            Gizmos.DrawCube(
                transform.position + (faceRight_ ? 1 : -1) * attackDistance * Vector3.right,
                new Vector3(0.5f, 0.5f, 0.5f)
            );
            //Gizmos.DrawLine()
        }
    }

    /// <summary>
    /// 启用事件监听
    /// 订阅玩家死亡事件，用于响应玩家死亡
    /// </summary>
    private void OnEnable()
    {
        Player.OnPlayerDeath += HandlePlayerDeath; // 订阅玩家死亡事件
    }

    /// <summary>
    /// 禁用事件监听
    /// 取消订阅玩家死亡事件，防止内存泄漏
    /// </summary>
    private void OnDisable()
    {
        Player.OnPlayerDeath -= HandlePlayerDeath; // 取消订阅玩家死亡事件
    }

    /// <summary>
    /// 设置该目标是否可以被反击
    /// </summary>
    /// <param name="value"></param>
    public void SetCounterable(bool value) => canBeStunned = value;


    protected override IEnumerator SetEntitySpeedCo(float duration, float speedMultiplier)
    {
        float originalMoveSpeed = moveSpeed;
        float originalBattleMoveSpeed = battleMoveSpeed;

        float originalAnimSpeed = animator.speed;

        moveSpeed *= speedMultiplier;
        battleMoveSpeed *= speedMultiplier;
        animator.speed *= speedMultiplier;

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        battleMoveSpeed = originalBattleMoveSpeed;
        animator.speed = originalAnimSpeed;
    }
}
