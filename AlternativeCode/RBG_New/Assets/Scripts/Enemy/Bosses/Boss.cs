using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Boss基类 - 继承自Enemy
/// 管理Boss的特殊AI行为、技能系统和战斗区域控制
/// 与普通敌人不同，Boss具有更复杂的技能组合和战斗机制
/// 支持战斗区域限制、血量恢复、技能冷却等高级功能
///
/// Unity Inspector配置说明：
/// 1. 继承所有Enemy的配置项
/// 2. Boss Detection Range: Boss的玩家检测范围（触发战斗）
/// 3. Boss Battle Area Radius: Boss战斗区域半径（离开此范围Boss脱战）
/// 4. Original Position: Boss的初始位置（用于脱战后回归）
/// 5. Skills: Boss技能数组，自动管理冷却和触发条件
/// </summary>
public abstract class Boss : Enemy, ICounterable
{
    #region 单例保护
    /// <summary>
    /// 静态Boss实例引用（可选的单例模式）
    /// </summary>
    public static Boss instance;

    /// <summary>
    /// 是否启用单例模式
    /// </summary>
    [Header("Boss持久化设置")]
    [SerializeField]
    private bool enableSingleton = false;

    /// <summary>
    /// 防止销毁标志
    /// </summary>
    private bool isBeingDestroyed = false;
    #endregion

    #region 玩家信息（让boss更有针对性）
    private Player player_;
    #endregion


    #region Boss状态集合
    /// <summary>
    /// Boss守卫状态 - 等待玩家进入检测范围
    /// </summary>
    public Boss_GuardState guardState { get; protected set; }

    /// <summary>
    /// Boss追击状态 - 追击离开攻击范围的玩家
    /// </summary>
    public Boss_ChaseState chaseState { get; protected set; }

    /// <summary>
    /// Boss回归状态 - 返回初始位置并恢复血量
    /// </summary>
    public Boss_ReturnState returnState { get; protected set; }

    /// <summary>
    /// Boss死亡状态 - Boss专用的死亡处理状态
    /// </summary>
    //public  bossDeathState { get; protected set; }
    #endregion

    #region Boss配置参数
    [Header("Boss基础配置")]
    /// <summary>
    /// Boss名称 - 显示在UI上的Boss名字
    /// </summary>
    public string bossName = "Boss";

    /// <summary>
    /// Boss检测范围 - 触发战斗的距离
    /// </summary>
    public float bossDetectionRange = 8.0f;

    /// <summary>
    /// Boss战斗区域半径 - 战斗区域限制
    /// </summary>
    public float bossBattleAreaRadius = 15.0f;

    /// <summary>
    /// 回归移动速度 - Boss返回初始位置的速度
    /// </summary>
    public float returnSpeed = 2.0f;

    /// <summary>
    /// Boss初始位置 - 用于脱战后回归
    /// </summary>
    private Vector3 originalPosition;

    /// <summary>
    /// 战斗状态标志 - 是否处于战斗中
    /// </summary>
    private bool inBattle = false;

    #endregion

    #region 技能系统
    [Header("Boss技能系统")]
    /// <summary>
    /// Boss技能数组 - 所有技能由此数组管理
    /// 每个技能自己管理冷却时间和触发条件
    /// </summary>
    protected List<EnemySkillState> bossSkills_ = new();

    /// <summary>
    /// 技能使用间隔 - 防止连续使用技能
    /// </summary>
    public float globalSkillInterval = 2.0f;

    /// <summary>
    /// 上次使用技能的时间
    /// </summary>
    private float lastGlobalSkillTime = -999f;
    #endregion

    #region Boss事件系统
    /// <summary>
    /// Boss进入战斗事件
    /// </summary>
    public Action<Boss> OnBossEnterBattle;

    /// <summary>
    /// Boss退出战斗事件
    /// </summary>
    public Action OnBossExitBattle;

    /// <summary>
    /// Boss死亡事件
    /// </summary>
    public Action<Boss> OnBossDeath;
    #endregion

    //[Header("清除瓦片")]
    //public ClearAllTiles cleartiles;
    /// <summary>
    /// Boss初始化
    /// </summary>
    protected override void Awake()
    {
        // 单例保护逻辑
        if (enableSingleton)
        {
            if (instance != null && instance != this)
            {
                Debug.Log($"[Boss] 检测到重复的Boss实例，销毁新的实例: {name}");
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        base.Awake();

        player_ = FindObjectOfType<Player>();

        // 记录Boss初始位置
        originalPosition = transform.position;

        // 创建Boss特有状态
        guardState = new Boss_GuardState(this, stateMachine, "isGuarding");
        chaseState = new Boss_ChaseState(this, stateMachine, "isChasing");
        returnState = new Boss_ReturnState(this, stateMachine, "isReturning");
        deathState = new Boss_DeathState(this, stateMachine, "isDead");

        // 创建必要的Enemy状态
        attackState = new Enemy_AttackState(this, stateMachine, "isAttack");
        stunnedState = new Enemy_StunnedState(this, stateMachine, "isStunned");

        // 设置战斗状态
        onFightState = chaseState;
        normalState = guardState;

        // 创建Boss技能并添加到技能数组
        InitializeBossSkills();

        OnBossEnterBattle += (boss) => AudioManager.Instance.PlayBossBGM();
        OnBossDeath += (boss) => AudioManager.Instance.FadeOutBossBGM();
        OnBossExitBattle += () => AudioManager.Instance.FadeOutBossBGM();

        Debug.Log($"[Boss] {bossName} 初始化完成，共有 {bossSkills_.Count} 个技能");


    }

    /// <summary>
    /// 获取Boss技能列表
    /// 供子类访问和扩展技能列表
    /// </summary>
    /// <returns>Boss技能列表</returns>
    protected virtual List<EnemySkillState> GetBossSkillsList()
    {
        return bossSkills_;
    }

    /// <summary>
    /// 初始化Boss技能
    /// 创建所有技能实例并添加到技能数组
    /// 子类可以重写此方法来添加自定义技能
    /// </summary>
    protected abstract void InitializeBossSkills();

    /// <summary>
    /// 处理弹反攻击
    /// 当Boss被玩家成功弹反时调用
    /// 子类可以重写此方法添加特殊的弹反处理逻辑
    /// </summary>
    public virtual void HandleCounterAttack()
    {
        // 切换到眩晕状态
        if (stunnedState != null && stateMachine != null)
        {
            stateMachine.ChangeState(stunnedState);
        }

        Debug.Log($"[Boss] {bossName} 被弹反，进入眩晕状态");
    }

    private void OnValidate()
    {
        gameObject.name = "Boss_" + bossName;
    }

    /// <summary>
    /// Boss启动初始化
    /// </summary>
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(normalState);
    }

    /// <summary>
    /// Boss更新逻辑
    /// </summary>
    protected override void Update()
    {
        // 防止在销毁过程中执行更新
        if (isBeingDestroyed)
            return;

        base.Update();

        // 检查玩家是否离开战斗区域
        if (!isDead && inBattle && !IsPlayerInBattleArea())
        {
            ExitBattle();
        }
    }

    /// <summary>
    /// 选择可用的技能
    /// 遍历技能数组，找到冷却完毕且满足触发条件的技能
    /// </summary>
    /// <returns>可用的技能，没有则返回null</returns>
    public EnemySkillState SelectAvailableSkill()
    {
        float currentTime = Time.time;

        // 检查全局技能间隔
        if (currentTime < lastGlobalSkillTime + globalSkillInterval)
        {
            return null;
        }

        // 收集所有可用技能
        List<EnemySkillState> availableSkills = new();

        foreach (var skill in bossSkills_)
        {
            // 检查技能冷却 - 修复逻辑错误
            if (!skill.FinishCooldown(currentTime))
            {
                continue; // 还在冷却中，跳过
            }

            // 检查技能触发条件
            if (skill.SatisfyConditions())
            {
                availableSkills.Add(skill);
            }
        }

        // 如果有可用技能，随机选择一个
        if (availableSkills.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, availableSkills.Count);
            EnemySkillState selectedSkill = availableSkills[randomIndex];

            Debug.Log($"[Boss] 选择技能: {selectedSkill.GetType().Name}");
            return selectedSkill;
        }

        return null;
    }

    /// <summary>
    /// 使用技能
    /// 切换到指定技能状态并记录使用时间
    /// </summary>
    /// <param name="skill">要使用的技能</param>
    public void UseSkill(EnemySkillState skill)
    {
        if (skill == null)
            return;

        // 记录全局技能使用时间
        lastGlobalSkillTime = Time.time;

        // 切换到技能状态
        stateMachine.ChangeState(skill);

        Debug.Log($"[Boss] {bossName} 使用了技能: {skill.GetType().Name}");
    }

    public void UpdateAllSkillsCooldown()
    {
        lastGlobalSkillTime = Time.time;
        foreach (var skill in bossSkills_)
        {
            skill.UpdateUsedTime(lastGlobalSkillTime);
        }
        Debug.Log($"[Boss] {bossName} 所有技能冷却已重置");
    }

    /// <summary>
    /// Boss进入战斗模式
    /// </summary>
    public void EnterBattle()
    {
        if (!inBattle && !isBeingDestroyed)
        {
            inBattle = true;
            OnBossEnterBattle?.Invoke(this);
            Debug.Log($"[Boss] {bossName} 进入战斗模式！");
        }
    }

    /// <summary>
    /// Boss退出战斗模式
    /// </summary>
    public void ExitBattle()
    {
        if (inBattle && !isBeingDestroyed)
        {
            inBattle = false;
            OnBossExitBattle?.Invoke();

            if (stateMachine != null && returnState != null)
            {
                stateMachine.ChangeState(returnState);
            }

            Debug.Log($"[Boss] {bossName} 退出战斗模式，准备回归！");
        }
    }

    protected override bool IsInFighting()
    {
        //if (stateMachine.currentState == onFightState
        //    || stateMachine.currentState == attackState
        //    || isDead)
        //return true;
        return IsInBattle();
    }

    /// <summary>
    /// 获取Boss位置X轴限制范围
    /// 返回Boss可移动的X轴范围[最小值, 最大值]
    /// 子类可以重写此方法自定义范围限制
    /// </summary>
    /// <returns>X轴位置范围数组[min, max]</returns>
    public virtual float[] GetBossPositionLimitX()
    {
        // 基于战斗区域计算位置限制
        float minX = originalPosition.x - bossBattleAreaRadius;
        float maxX = originalPosition.x + bossBattleAreaRadius;

        return new float[] { minX, maxX };
    }

    /// <summary>
    /// Boss死亡处理
    /// </summary>
    public override void Die()
    {
        if (isBeingDestroyed)
            return;

        Debug.Log($"[Boss] {bossName} 开始死亡流程");

        //// 切换到Boss专用的死亡状态
        //if (stateMachine != null && bossDeathState != null)
        //{
        //    stateMachine.ChangeState(bossDeathState);
        //}
        //else
        //{
        //    Debug.LogError($"[Boss] {bossName} 死亡状态或状态机为空！");
        //}
        base.Die();
        soundManager.PlaySoundOnce("Die");

        // 通知GameProgressManager Boss已被击败
        if (GameProgressManager.Instance != null)
        {
            // 根据Boss名称获取对应的进度标识
            string progressBossName = GetBossProgressName();
            if (!string.IsNullOrEmpty(progressBossName))
            {
                GameProgressManager.Instance.MarkBossAsDefeated(progressBossName);
                Debug.Log($"[Boss] {bossName} 击败进度已记录: {progressBossName}");
            }
        }
        else
        {
            Debug.LogWarning($"[Boss] GameProgressManager未找到，无法记录Boss击败进度");
        }

        //cleartiles.ClearAll();
        Debug.Log($"[Boss] {bossName} 已被击败！");
    }

    /// <summary>
    /// 获取Boss在进度系统中的名称
    /// 子类可以重写此方法来自定义进度名称
    /// </summary>
    /// <returns>进度系统中的Boss名称</returns>
    protected virtual string GetBossProgressName()
    {
        // 默认使用"Boss_" + bossName的格式
        // 例如："Ghost" -> "Boss_Ghost"
        return $"Boss_{bossName}";
    }

    /// <summary>
    /// 检查玩家是否在Boss检测范围内
    /// </summary>
    public bool IsPlayerInDetectionRange()
    {
        try
        {
            float distance = GetPlayerDistance();
            return distance <= bossDetectionRange;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[Boss] 检测玩家距离时出错: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// 获取到玩家的距离
    /// </summary>
    private float GetPlayerDistance()
    {
        if (playerTransform == null)
            GetPlayerReference();

        if (playerTransform == null)
            return float.MaxValue;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        return distance;
    }

    private float GetPlayerDistanceToBattleArea()
    {
        if (playerTransform == null)
            GetPlayerReference();

        if (playerTransform == null)
            return float.MaxValue;

        float distance = Vector3.Distance(originalPosition, playerTransform.position);
        return distance;
    }

    /// <summary>
    /// 检查玩家是否在Boss战斗区域内
    /// </summary>
    public bool IsPlayerInBattleArea()
    {
        try
        {
            float distance = GetPlayerDistanceToBattleArea();
            return distance <= bossBattleAreaRadius;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[Boss] 检查战斗区域时出错: {e.Message}");
            return false;
        }
    }

    /// <summary>
    /// 恢复满血
    /// </summary>
    public void RestoreFullHealth()
    {
        var healthComponent = GetComponent<Entity_Health>();
        if (healthComponent != null)
        {
            healthComponent.Heal(healthComponent.GetMaxHealth());
            Debug.Log($"[Boss] {bossName} 血量已恢复");
        }
    }

    #region 公共访问方法
    public string GetBossName() => bossName;

    public bool IsPlayerFacingRight()
    {
        return player_.faceRight_;
    }

    public Vector3 GetOriginalPosition() => originalPosition;

    public float GetReturnSpeed() => returnSpeed;

    public bool IsInBattle() => inBattle;
    #endregion

    #region 调试功能
    /// <summary>
    /// 绘制Boss调试信息
    /// </summary>
    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        // 绘制 Boss检测范围（黄色）
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, bossDetectionRange);

        // 绘制Boss战斗区域（比检测范围大，蓝色）
        Gizmos.color = Color.blue;
        Vector3 center = Application.isPlaying ? originalPosition : transform.position;
        Gizmos.DrawWireSphere(center, bossBattleAreaRadius);
    }

    /// <summary>
    /// 手动重置Boss状态（调试用）
    /// </summary>
    [ContextMenu("重置Boss状态")]
    public void ResetBossState()
    {
        if (stateMachine != null && guardState != null)
        {
            inBattle = false;
            transform.position = originalPosition;
            stateMachine.ChangeState(guardState);
            RestoreFullHealth();

            // 重置所有技能冷却
            foreach (var skill in bossSkills_)
            {
                skill.UpdateUsedTime(-999f);
            }
            lastGlobalSkillTime = -999f;

            // 重新启用碰撞器
            var collider = GetComponent<Collider2D>();
            if (collider != null)
            {
                collider.enabled = true;
            }

            // 重置物理参数
            if (rb != null)
            {
                rb.gravityScale = 1f;
                rb.velocity = Vector2.zero;
            }

            // 重新启用动画器
            if (animator != null)
            {
                animator.enabled = true;
            }

            Debug.Log($"[Boss] {bossName} 状态已重置");
        }
    }

    /// <summary>
    /// 强制Boss复活（调试用）
    /// </summary>
    [ContextMenu("复活Boss")]
    public void ReviveBoss()
    {
        RestoreFullHealth();
        ResetBossState();
        Debug.Log($"[Boss] {bossName} 已复活");
    }

    /// <summary>
    /// 强制保护Boss不被销毁（调试用）
    /// </summary>
    [ContextMenu("保护Boss不被销毁")]
    public void ProtectFromDestroy()
    {
        if (!enableSingleton)
        {
            enableSingleton = true;
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log($"[Boss] {bossName} 已设置为受保护状态");
            }
        }
    }

    /// <summary>
    /// 组件销毁时的清理
    /// </summary>
    void OnDestroy()
    {
        isBeingDestroyed = true;

        // 清理单例引用
        if (enableSingleton && instance == this)
        {
            instance = null;
        }

        // 清理事件订阅
        OnBossEnterBattle = null;
        OnBossExitBattle = null;
        OnBossDeath = null;

        Debug.Log($"[Boss] {bossName} 正在被销毁，堆栈如下：\n{Environment.StackTrace}", this);
    }
    #endregion

    public override Transform GetPlayerTransformInCircle()
    {
        //// 发射射线检测玩家和地面
        var result = Physics2D.OverlapCircle(
            playerCheck_.position,
            bossDetectionRange,
            whatIsPlayer_
        );
        if (result != null && result.CompareTag("Player"))
        {
            playerTransform = result.transform;
            return result.transform;
        }
        playerTransform = null;
        return default;
    }

    #region ICounterable接口实现
    /// <summary>
    /// 是否可以被弹反
    /// Boss在攻击状态时可以被弹反
    /// </summary>
    public bool CanBeCountered
    {
        //get
        //{
        //    // Boss在攻击状态或使用某些技能时可以被弹反
        //    return stateMachine?.currentState == attackState
        //        || (stateMachine?.currentState is EnemySkillState && canBeStunned);
        //}
        get { return canBeStunned; }
    }

    /// <summary>
    /// 处理弹反
    /// 实现ICounterable接口，当被玩家弹反时调用
    /// </summary>
    public void HandleCounter()
    {
        HandleCounterAttack();
    }

    public virtual void OnMidHealthReaction() { }

    public virtual void OnLowHealthReaction() { }

    public virtual void OnHeavyDamageReaction() { }

    #endregion
}
