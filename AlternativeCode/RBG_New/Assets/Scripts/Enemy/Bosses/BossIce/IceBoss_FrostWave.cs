using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 寒冰波纹效果类
/// 冰霜Boss闪烁冲刺技能留下的寒冰区域效果
/// 对玩家产生寒冷减速效果，对Boss和其他敌人产生加速效果
///
/// Unity Inspector配置说明：
/// 1. 将此脚本添加到寒冰波纹预制体上
/// 2. 寒冰波纹预制体需要包含：
///    - Collider2D组件（设置为Trigger）
///    - 视觉组件（粒子系统、精灵等）
/// 3. 设置波纹的Layer为"Environment"或类似层
/// 4. 配置碰撞检测与玩家和敌人层交互
/// </summary>
public class IceBoss_FrostWave : MonoBehaviour
{
    #region 波纹配置
    [Header("寒冰波纹配置")]
    /// <summary>
    /// 波纹范围半径
    /// </summary>
    [SerializeField]
    private float waveRange_ = 3f;

    /// <summary>
    /// 波纹持续时间
    /// </summary>
    [SerializeField]
    private float waveDuration_ = 3f;

    /// <summary>
    /// 玩家减速倍率
    /// </summary>
    [SerializeField]
    [Range(0.1f, 1f)]
    private float playerSlowMultiplier_ = 0.3f;

    /// <summary>
    /// 敌人加速倍率
    /// </summary>
    [SerializeField]
    [Range(1f, 2f)]
    private float enemySpeedMultiplier_ = 1.3f;

    /// <summary>
    /// 效果检测间隔
    /// </summary>
    [SerializeField]
    private float effectInterval_ = 0.5f;
    #endregion

    #region 内部状态
    /// <summary>
    /// 创建此波纹的Boss
    /// </summary>
    private IceBoss sourceBoss_;

    /// <summary>
    /// 波纹碰撞体
    /// </summary>
    private Collider2D waveCollider_;

    /// <summary>
    /// 当前在波纹中的玩家
    /// </summary>
    private List<Player> playersInWave_ = new List<Player>();

    /// <summary>
    /// 当前在波纹中的敌人
    /// </summary>
    private List<Enemy> enemiesInWave_ = new List<Enemy>();

    /// <summary>
    /// 波纹存活时间
    /// </summary>
    private float aliveTime_ = 0f;

    /// <summary>
    /// 效果应用计时器
    /// </summary>
    private float effectTimer_ = 0f;

    /// <summary>
    /// 是否已初始化
    /// </summary>
    //private bool isInitialized_ = false;
    #endregion

    /// <summary>
    /// 波纹组件初始化
    /// </summary>
    private void Awake()
    {
        waveCollider_ = GetComponent<Collider2D>();

        if (waveCollider_ == null)
        {
            Debug.LogError("[IceBoss_FrostWave] 寒冰波纹需要 Collider2D 组件！");
        }
        else
        {
            // 确保碰撞体设置为触发器
            waveCollider_.isTrigger = true;
        }
    }

    /// <summary>
    /// 波纹更新
    /// 处理效果应用和生命周期
    /// </summary>
    private void Update()
    {
        //if (!isInitialized_)
        //    return;

        // 更新存活时间
        aliveTime_ += Time.deltaTime;
        effectTimer_ += Time.deltaTime;

        // 定期应用效果
        if (effectTimer_ >= effectInterval_)
        {
            ApplyEffectsToEntitiesInRange();
            effectTimer_ = 0f;
        }

        // 检查是否超过持续时间
        if (aliveTime_ >= waveDuration_)
        {
            DestroyWave();
        }
    }

    /// <summary>
    /// 初始化寒冰波纹
    /// 由IceBoss调用设置波纹属性
    /// </summary>
    /// <param name="boss">创建波纹的Boss</param>
    /// <param name="range">波纹范围</param>
    /// <param name="duration">持续时间</param>
    public void Initialize(IceBoss boss, float range, float duration)
    {
        sourceBoss_ = boss;
        waveRange_ = range;
        waveDuration_ = duration;

        // 设置碰撞体大小
        if (waveCollider_ != null)
        {
            if (waveCollider_ is CircleCollider2D circleCollider)
            {
                circleCollider.radius = waveRange_;
            }
            else if (waveCollider_ is BoxCollider2D boxCollider)
            {
                boxCollider.size = Vector2.one * waveRange_ * 2f;
            }
        }

        //isInitialized_ = true;

        Debug.Log(
            $"[IceBoss_FrostWave] 寒冰波纹已初始化，范围: {waveRange_}, 持续时间: {waveDuration_}"
        );
    }

    /// <summary>
    /// 实体进入波纹触发
    /// </summary>
    /// <param name="other">进入的碰撞体</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        //if (!isInitialized_)
        //    return;

        // 检查玩家
        var player = other.GetComponent<Player>();
        if (player != null && !playersInWave_.Contains(player))
        {
            playersInWave_.Add(player);
            ApplyPlayerSlowEffect(player);
            Debug.Log($"[IceBoss_FrostWave] 玩家 {player.name} 进入寒冰波纹");
        }

        // 检查敌人（但不包括源 Boss）
        var enemy = other.GetComponent<Enemy>();
        if (enemy != null && enemy != sourceBoss_ && !enemiesInWave_.Contains(enemy))
        {
            enemiesInWave_.Add(enemy);
            ApplyEnemySpeedEffect(enemy);
            Debug.Log($"[IceBoss_FrostWave] 敌人 {enemy.name} 进入寒冰波纹");
        }
    }

    /// <summary>
    /// 实体离开波纹触发
    /// </summary>
    /// <param name="other">离开的碰撞体</param>
    private void OnTriggerExit2D(Collider2D other)
    {
        //if (!isInitialized_)
        //    return;

        // 检查玩家
        var player = other.GetComponent<Player>();
        if (player != null && playersInWave_.Contains(player))
        {
            playersInWave_.Remove(player);
            RemovePlayerSlowEffect(player);
            Debug.Log($"[IceBoss_FrostWave] 玩家 {player.name} 离开寒冰波纹");
        }

        // 检查敌人
        var enemy = other.GetComponent<Enemy>();
        if (enemy != null && enemiesInWave_.Contains(enemy))
        {
            enemiesInWave_.Remove(enemy);
            RemoveEnemySpeedEffect(enemy);
            Debug.Log($"[IceBoss_FrostWave] 敌人 {enemy.name} 离开寒冰波纹");
        }
    }

    /// <summary>
    /// 对范围内的实体应用效果
    /// </summary>
    private void ApplyEffectsToEntitiesInRange()
    {
        // 对玩家应用减速效果
        foreach (var player in playersInWave_)
        {
            if (player != null)
            {
                ApplyPlayerSlowEffect(player);
            }
        }

        // 对敌人应用加速效果（包括源Boss）
        foreach (var enemy in enemiesInWave_)
        {
            if (enemy != null)
            {
                ApplyEnemySpeedEffect(enemy);
            }
        }

        // 特别对源Boss应用效果
        if (sourceBoss_ != null)
        {
            float distanceToBoss = Vector3.Distance(
                transform.position,
                sourceBoss_.transform.position
            );
            if (distanceToBoss <= waveRange_)
            {
                ApplyEnemySpeedEffect(sourceBoss_);
            }
        }
    }

    /// <summary>
    /// 对玩家应用减速效果
    /// </summary>
    /// <param name="player">玩家对象</param>
    private void ApplyPlayerSlowEffect(Player player)
    {
        if (player == null)
            return;

        // 优先使用StatusHandler系统的ApplyChilledEffect
        var statusHandler = player.GetComponent<Entity_StatusHandler>();
        if (statusHandler != null)
        {
            // 检查是否已经有冰冻效果，避免叠加
            if (statusHandler.GetCurrentElementEffect() == ElementType.Ice)
            {
                // 已经有冰冻效果，不需要重新应用
                Debug.Log($"[IceBoss_FrostWave] 玩家 {player.name} 已有冰冻效果，跳过应用");
                return;
            }

            // 使用ApplyChilledEffect应用减速效果
            float slowPercentage = 1f - playerSlowMultiplier_; // 转换为减速百分比
            statusHandler.ApplyChilledEffect(effectInterval_ + 0.1f, slowPercentage);

            Debug.Log(
                $"[IceBoss_FrostWave] 对玩家 {player.name} 应用寒冰减速: {slowPercentage * 100}%"
            );
        }
        else
        {
            // 兼容旧系统：如果没有StatusHandler，使用原来的SetEntitySpeed方法
            player.SetEntitySpeed(effectInterval_ + 0.1f, playerSlowMultiplier_);
            Debug.Log($"[IceBoss_FrostWave] 使用旧系统对玩家 {player.name} 应用减速");
        }

        // 可以添加寒冷视觉效果
        ApplyPlayerFrostEffect(player);
    }

    /// <summary>
    /// 移除玩家减速效果
    /// </summary>
    /// <param name="player">玩家对象</param>
    private void RemovePlayerSlowEffect(Player player)
    {
        if (player == null)
            return;

        // 优先使用StatusHandler系统
        var statusHandler = player.GetComponent<Entity_StatusHandler>();
        if (statusHandler != null)
        {
            // 只有当前有冰冻效果时才移除
            if (statusHandler.GetCurrentElementEffect() == ElementType.Ice)
            {
                statusHandler.RemoveCurrentElementEffect();
                Debug.Log($"[IceBoss_FrostWave] 移除玩家 {player.name} 的冰冻效果");
            }
        }
        else
        {
            // 兼容旧系统：恢复正常速度
            player.SetEntitySpeed(0.1f, 1f);
            Debug.Log($"[IceBoss_FrostWave] 使用旧系统恢复玩家 {player.name} 正常速度");
        }

        // 移除寒冷视觉效果
        RemovePlayerFrostEffect(player);
    }

    /// <summary>
    /// 对敌人应用加速效果
    /// </summary>
    /// <param name="enemy">敌人对象</param>
    private void ApplyEnemySpeedEffect(Enemy enemy)
    {
        if (enemy == null)
            return;

        // 优先使用StatusHandler系统
        var statusHandler = enemy.GetComponent<Entity_StatusHandler>();
        if (statusHandler != null)
        {
            // 检查是否已经有寒冰加速效果，避免叠加
            if (statusHandler.HasStatusEffect("FrostBoost"))
            {
                // 只刷新持续时间，不叠加效果
                statusHandler.RefreshStatusEffect("FrostBoost", effectInterval_ + 0.1f);
                Debug.Log($"[IceBoss_FrostWave] 刷新敌人 {enemy.name} 的寒冰加速效果");
                return;
            }

            // 应用新的加速效果
            statusHandler.ApplyStatusEffect(
                "FrostBoost",
                effectInterval_ + 0.1f,
                enemySpeedMultiplier_
            );
            Debug.Log(
                $"[IceBoss_FrostWave] 对敌人 {enemy.name} 应用寒冰加速: {enemySpeedMultiplier_}x"
            );
        }
        else
        {
            // 兼容旧系统：如果没有StatusHandler，使用原来的SetEntitySpeed方法
            enemy.SetEntitySpeed(effectInterval_ + 0.1f, enemySpeedMultiplier_);
            Debug.Log($"[IceBoss_FrostWave] 使用旧系统对敌人 {enemy.name} 应用加速");
        }

        // 可以添加冰霜强化视觉效果
        ApplyEnemyFrostBoostEffect(enemy);
    }

    /// <summary>
    /// 移除敌人加速效果
    /// </summary>
    /// <param name="enemy">敌人对象</param>
    private void RemoveEnemySpeedEffect(Enemy enemy)
    {
        if (enemy == null)
            return;

        // 优先使用StatusHandler系统
        var statusHandler = enemy.GetComponent<Entity_StatusHandler>();
        if (statusHandler != null)
        {
            statusHandler.RemoveStatusEffect("FrostBoost");
            Debug.Log($"[IceBoss_FrostWave] 移除敌人 {enemy.name} 的寒冰加速效果");
        }
        else
        {
            // 兼容旧系统：恢复正常速度
            enemy.SetEntitySpeed(0.1f, 1f);
            Debug.Log($"[IceBoss_FrostWave] 使用旧系统恢复敌人 {enemy.name} 正常速度");
        }

        // 移除冰霜强化视觉效果
        RemoveEnemyFrostBoostEffect(enemy);
    }

    /// <summary>
    /// 对玩家应用寒冷视觉效果
    /// </summary>
    /// <param name="player">玩家对象</param>
    private void ApplyPlayerFrostEffect(Player player)
    {
        // 这里可以添加寒冷特效，比如：
        // - 改变玩家颜色（偏蓝色）
        // - 添加寒冷粒子效果
        // - 播放寒冷音效
        Debug.Log($"[IceBoss_FrostWave] 对 {player.name} 应用寒冷效果");
    }

    /// <summary>
    /// 移除玩家寒冷视觉效果
    /// </summary>
    /// <param name="player">玩家对象</param>
    private void RemovePlayerFrostEffect(Player player)
    {
        // 恢复玩家正常外观
        Debug.Log($"[IceBoss_FrostWave] 移除 {player.name} 的寒冷效果");
    }

    /// <summary>
    /// 对敌人应用冰霜强化视觉效果
    /// </summary>
    /// <param name="enemy">敌人对象</param>
    private void ApplyEnemyFrostBoostEffect(Enemy enemy)
    {
        // 这里可以添加冰霜强化特效，比如：
        // - 改变敌人颜色（偏白蓝色）
        // - 添加冰霜强化粒子效果
        // - 播放强化音效
        Debug.Log($"[IceBoss_FrostWave] 对 {enemy.name} 应用冰霜强化效果");
    }

    /// <summary>
    /// 移除敌人冰霜强化视觉效果
    /// </summary>
    /// <param name="enemy">敌人对象</param>
    private void RemoveEnemyFrostBoostEffect(Enemy enemy)
    {
        // 恢复敌人正常外观
        Debug.Log($"[IceBoss_FrostWave] 移除 {enemy.name} 的冰霜强化效果");
    }

    /// <summary>
    /// 销毁波纹
    /// </summary>
    private void DestroyWave()
    {
        // 清理所有效果
        foreach (var player in playersInWave_)
        {
            if (player != null)
            {
                RemovePlayerSlowEffect(player);
            }
        }

        foreach (var enemy in enemiesInWave_)
        {
            if (enemy != null)
            {
                RemoveEnemySpeedEffect(enemy);
            }
        }

        Debug.Log($"[IceBoss_FrostWave] 寒冰波纹销毁，存活时间: {aliveTime_:F1}秒");

        // 销毁游戏对象
        Destroy(gameObject);
    }

    /// <summary>
    /// 强制销毁波纹（外部调用）
    /// </summary>
    public void ForceDestroy()
    {
        DestroyWave();
    }

    /// <summary>
    /// 获取波纹剩余时间
    /// </summary>
    /// <returns>剩余时间</returns>
    public float GetRemainingTime()
    {
        return waveDuration_ - aliveTime_;
    }

    /// <summary>
    /// 绘制调试信息
    /// 在Scene视图中显示波纹范围
    /// </summary>
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, waveRange_);

        //if (isInitialized_)
        //{
            // 显示剩余时间
            Gizmos.color = Color.blue;
            float remainingPercent = 1f - (aliveTime_ / waveDuration_);
            Gizmos.DrawSphere(transform.position, waveRange_ * remainingPercent * 0.1f);
        //}
    }
}
