using System.Collections;
using UnityEngine;

/// <summary>
/// 石魔飞石投射物
/// 用于石魔Boss技能2的飞石攻击
/// 飞石会一直向前，直到碰到墙体或达到最远距离
/// 对碰触到的玩家造成伤害和流血效果
///
/// Unity Inspector配置说明：
/// 1. 将此脚本添加到飞石预制体上
/// 2. 飞石预制体需要包含：
///    - Rigidbody2D组件（用于物理移动）
///    - Collider2D组件（用于碰撞检测，设置为Trigger）
///    - 视觉组件（SpriteRenderer等）
/// 3. 设置飞石的Layer为"EnemyProjectile"或类似的专用层
/// 4. 配置碰撞检测与玩家层和地面层交互
/// </summary>
public class Golem_RockProjectile : MonoBehaviour
{
    #region 飞石配置
    /// <summary>
    /// 飞石移动速度
    /// </summary>
    private float speed_;

    /// <summary>
    /// 飞石最大距离
    /// </summary>
    private float maxDistance_;

    /// <summary>
    /// 飞石伤害值
    /// </summary>
    private float damage_;

    /// <summary>
    /// 流血持续时间
    /// </summary>
    private float bleedDuration_;

    /// <summary>
    /// 流血每秒伤害
    /// </summary>
    private float bleedDamagePerSecond_;

    /// <summary>
    /// 发射Boss的引用
    /// </summary>
    private GolemBoss sourceBoss_;

    /// <summary>
    /// 移动方向
    /// </summary>
    private Vector3 direction_;

    /// <summary>
    /// 初始位置
    /// </summary>
    private Vector3 startPosition_;

    /// <summary>
    /// 是否已经命中目标
    /// </summary>
    private bool hasHit_ = false;

    /// <summary>
    /// Rigidbody2D组件
    /// </summary>
    private Rigidbody2D rb_;
    #endregion

    /// <summary>
    /// 初始化
    /// </summary>
    private void Awake()
    {
        rb_ = GetComponent<Rigidbody2D>();
        if (rb_ == null)
        {
            Debug.LogError("[Golem_RockProjectile] 缺少 Rigidbody2D 组件！");
        }
    }

    /// <summary>
    /// 初始化飞石
    /// 由GolemBoss调用设置飞石属性
    /// </summary>
    /// <param name="direction">飞行方向</param>
    /// <param name="speed">飞行速度</param>
    /// <param name="maxDistance">最大距离</param>
    /// <param name="damage">伤害值</param>
    /// <param name="bleedDuration">流血持续时间</param>
    /// <param name="bleedDamagePerSecond">流血每秒伤害</param>
    /// <param name="boss">发射Boss</param>
    public void Initialize(
        Vector3 direction,
        float speed,
        float maxDistance,
        float damage,
        float bleedDuration,
        float bleedDamagePerSecond,
        GolemBoss boss
    )
    {
        direction_ = direction.normalized;
        speed_ = speed;
        maxDistance_ = maxDistance;
        damage_ = damage;
        bleedDuration_ = bleedDuration;
        bleedDamagePerSecond_ = bleedDamagePerSecond;
        sourceBoss_ = boss;
        startPosition_ = transform.position;

        // 设置飞行方向（旋转飞石朝向飞行方向）
        if (direction_.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        Debug.Log($"[Golem_RockProjectile] 飞石已初始化，方向: {direction_}, 速度: {speed_}");
    }

    /// <summary>
    /// 更新逻辑
    /// </summary>
    private void Update()
    {
        if (hasHit_)
            return;

        // 移动飞石
        transform.position += direction_ * speed_ * Time.deltaTime;

        // 检查是否超过最大距离
        float traveledDistance = Vector3.Distance(startPosition_, transform.position);
        if (traveledDistance >= maxDistance_)
        {
            DestroyRock();
        }
    }

    /// <summary>
    /// 触发器碰撞检测
    /// </summary>
    /// <param name="other">碰撞的其他碰撞器</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit_)
            return;

        // 检测玩家
        if (other.CompareTag("Player"))
        {
            HitPlayer(other);
            return;
        }

        // 检测墙体或地面
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground") ||
            other.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            HitObstacle();
            return;
        }
    }

    /// <summary>
    /// 命中玩家
    /// </summary>
    /// <param name="playerCollider">玩家碰撞器</param>
    private void HitPlayer(Collider2D playerCollider)
    {
        hasHit_ = true;

        var damageable = playerCollider.GetComponent<IDamagable>();
        if (damageable != null)
        {
            // 造成直接伤害
            bool hit = damageable.TakeDamage(damage_, sourceBoss_.transform);
            
            if (hit)
            {
                // 应用流血效果
                var player = playerCollider.GetComponent<Player>();
                if (player != null)
                {
                    ApplyBleedEffect(player);
                }

                Debug.Log($"[Golem_RockProjectile] 飞石命中玩家，造成 {damage_} 伤害");
            }
        }

        // 播放命中特效
        PlayHitEffect();

        // 销毁飞石
        DestroyRock();
    }

    /// <summary>
    /// 应用流血效果
    /// </summary>
    /// <param name="player">玩家对象</param>
    private void ApplyBleedEffect(Player player)
    {
        // 启动流血协程
        StartCoroutine(BleedEffectCo(player));
    }

    /// <summary>
    /// 流血效果协程
    /// </summary>
    /// <param name="player">玩家对象</param>
    /// <returns></returns>
    private IEnumerator BleedEffectCo(Player player)
    {
        float elapsedTime = 0f;
        float tickInterval = 0.5f; // 每0.5秒造成一次伤害
        float nextTickTime = tickInterval;

        Debug.Log($"[Golem_RockProjectile] 流血效果开始，持续 {bleedDuration_} 秒");

        while (elapsedTime < bleedDuration_)
        {
            elapsedTime += Time.deltaTime;

            // 检查玩家是否还存在
            if (player == null)
                break;

            // 按间隔造成伤害
            if (elapsedTime >= nextTickTime)
            {
                var damageable = player.GetComponent<IDamagable>();
                if (damageable != null)
                {
                    float tickDamage = bleedDamagePerSecond_ * tickInterval;
                    damageable.TakeDamage(tickDamage, sourceBoss_.transform);
                    Debug.Log($"[Golem_RockProjectile] 流血效果造成 {tickDamage} 伤害");
                }

                nextTickTime += tickInterval;
            }

            yield return null;
        }

        Debug.Log($"[Golem_RockProjectile] 流血效果结束");
    }

    /// <summary>
    /// 命中障碍物
    /// </summary>
    private void HitObstacle()
    {
        hasHit_ = true;

        Debug.Log($"[Golem_RockProjectile] 飞石命中障碍物");

        // 播放命中特效
        PlayHitEffect();

        // 销毁飞石
        DestroyRock();
    }

    /// <summary>
    /// 播放命中特效
    /// </summary>
    private void PlayHitEffect()
    {
        // 这里可以添加命中粒子特效、音效等
        Debug.Log($"[Golem_RockProjectile] 播放命中特效");
    }

    /// <summary>
    /// 销毁飞石
    /// </summary>
    private void DestroyRock()
    {
        Debug.Log($"[Golem_RockProjectile] 飞石销毁");
        Destroy(gameObject);
    }

    /// <summary>
    /// 绘制调试信息
    /// 在Scene视图中显示飞石的飞行路径
    /// </summary>
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(startPosition_, transform.position);

        // 绘制最大距离范围
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(startPosition_, maxDistance_);
    }
}
