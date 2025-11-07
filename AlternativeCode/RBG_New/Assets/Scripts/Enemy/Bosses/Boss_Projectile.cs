using UnityEngine;

/// <summary>
/// Boss炮弹类
/// 用于Boss技能3的远程炮弹攻击
/// 炮弹会向目标位置飞行，命中目标后造成伤害并销毁
/// 支持慢速飞行，给玩家躲避的机会
///
/// Unity Inspector配置说明：
/// 1. 将此脚本添加到炮弹预制体上
/// 2. 炮弹预制体需要包含：
///    - Rigidbody2D组件（用于物理移动）
///    - Collider2D组件（用于碰撞检测，设置为Trigger）
///    - 视觉组件（SpriteRenderer等）
/// 3. 设置炮弹的Layer为"EnemyProjectile"或类似的专用层
/// 4. 配置碰撞检测只与玩家层和地面层交互
/// </summary>
public class Boss_Projectile : MonoBehaviour
{
    #region 炮弹配置
    [Header("炮弹配置")]
    /// <summary>
    /// 炮弹移动速度
    /// 较慢的速度给玩家躲避机会
    /// </summary>
    [SerializeField]
    private float speed_ = 5f;

    /// <summary>
    /// 炮弹伤害值
    /// 由Boss初始化时设置
    /// </summary>
    private float damage_;

    /// <summary>
    /// 炮弹生命周期
    /// 超过此时间自动销毁，防止炮弹无限飞行
    /// </summary>
    [SerializeField]
    private float lifetime_ = 8f; // 增加生命周期，因为现在炮弹飞行更稳定

    /// <summary>
    /// 爆炸范围（可选）
    /// 如果大于0，炮弹爆炸时会造成范围伤害
    /// </summary>
    [SerializeField]
    private float explosionRadius_ = 0f;

    /// <summary>
    /// 命中特效预制体
    /// 炮弹命中时播放的特效
    /// </summary>
    [SerializeField]
    private GameObject hitEffectPrefab_;

    /// <summary>
    /// 爆炸特效预制体
    /// 炮弹爆炸时播放的特效
    /// </summary>
    [SerializeField]
    private GameObject explosionEffectPrefab_;

    [SerializeField]
    private AudioSource audioSource_;

    public AudioClip launchClip_;
    public AudioClip explosionClip_;
    #endregion

    #region 内部状态
    /// <summary>
    /// 目标位置
    /// </summary>
    private Vector3 targetPosition_;

    /// <summary>
    /// 移动方向
    /// </summary>
    private Vector3 direction_;

    /// <summary>
    /// 发射Boss的引用
    /// 用于伤害来源标识
    /// </summary>
    private Boss sourceBoss_;

    /// <summary>
    /// 刚体组件
    /// </summary>
    private Rigidbody2D rb_;

    /// <summary>
    /// 是否已经造成伤害
    /// 防止重复伤害
    /// </summary>
    private bool hasDealtDamage_ = false;

    /// <summary>
    /// 存活时间计数器
    /// </summary>
    private float aliveTime_ = 0f;

    /// <summary>
    /// 是否已初始化
    /// </summary>
    private bool isInitialized_ = false;

    /// <summary>
    /// 是否正在Dest
    /// </summary>
    private bool isDying_ = false;
    #endregion

    /// <summary>
    /// 炮弹组件初始化
    /// </summary>
    private void Awake()
    {
        rb_ = GetComponent<Rigidbody2D>();

        if (rb_ == null)
        {
            Debug.LogError("Boss_Projectile 需要 Rigidbody2D 组件！");
        }

        if (audioSource_ == null)
        {
            audioSource_ = GetComponent<AudioSource>();
            if (audioSource_ == null)
            {
                audioSource_ = gameObject.AddComponent<AudioSource>();
            }
        }
        audioSource_.spatialBlend = 0;
        audioSource_.loop = false;
        audioSource_.playOnAwake = false;
    }

    /// <summary>
    /// 炮弹更新
    /// 处理移动和生命周期
    /// </summary>
    private void Update()
    {
        // 更新存活时间
        aliveTime_ += Time.deltaTime;

        // 检查是否超过生命周期
        if (aliveTime_ >= lifetime_)
        {
            DestroyProjectile(false);
        }
    }

    /// <summary>
    /// 初始化炮弹
    /// 由Boss调用，设置炮弹的目标、伤害和来源
    /// </summary>
    /// <param name="target">目标位置</param>
    /// <param name="damage">炮弹伤害值</param>
    /// <param name="source">发射的Boss</param>
    public void Initialize(Vector3 target, float damage, Boss source)
    {
        if (isInitialized_)
            return; // 防止重复初始化

        this.targetPosition_ = target;
        this.damage_ = damage;
        this.sourceBoss_ = source;

        if (launchClip_ != null && audioSource_ != null)
            audioSource_.PlayOneShot(launchClip_);

        // 计算移动方向
        direction_ = (targetPosition_ - transform.position).normalized;

        // 设置炮弹朝向
        float angle = Mathf.Atan2(direction_.y, direction_.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        // 关闭重力，防止炮弹过快掉落
        if (rb_ != null)
        {
            rb_.gravityScale = 0f;
            rb_.velocity = direction_ * speed_;
        }

        isInitialized_ = true;

        Debug.Log(
            $"[Boss_Projectile] 炮弹已初始化，目标位置: {target}, 伤害: {damage}，重力已关闭"
        );
    }

    /// <summary>
    /// 碰撞触发事件
    /// 处理与玩家或环境的碰撞
    /// </summary>
    /// <param name="other">碰撞的其他碰撞体</param>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isInitialized_ || isDying_)
            return; // 未初始化时不处理碰撞

        // 检查是否碰撞玩家
        if (other.CompareTag("Player") && !hasDealtDamage_)
        {
            HitPlayer(other);
        }
        // 检查是否碰撞地面或墙体
        else if (
            other.gameObject.layer == LayerMask.NameToLayer("Ground")
            || other.gameObject.layer == LayerMask.NameToLayer("Wall")
        )
        {
            HitEnvironment();
        }
    }

    /// <summary>
    /// 命中玩家处理
    /// </summary>
    /// <param name="playerCollider">玩家碰撞体</param>
    private void HitPlayer(Collider2D playerCollider)
    {
        // 对玩家造成伤害
        IDamagable playerHealth = playerCollider.GetComponent<IDamagable>();
        if (playerHealth != null)
        {
            Transform damageSource = sourceBoss_ != null ? sourceBoss_.transform : transform;
            bool hit = playerHealth.TakeDamage(damage_, damageSource);

            if (hit)
            {
                hasDealtDamage_ = true;
                Debug.Log($"[Boss_Projectile] Boss炮弹命中玩家，造成 {damage_} 点伤害");

                // 播放命中特效
                //PlayHitEffect();
                //PlayExplosionEffect();

                // 处理爆炸伤害（如果有）
                if (explosionRadius_ > 0)
                {
                    CauseExplosionDamage();
                }
            }
        }

        // 销毁炮弹
        DestroyProjectile(true);
    }

    /// <summary>
    /// 命中环境处理
    /// </summary>
    private void HitEnvironment()
    {
        Debug.Log("[Boss_Projectile] Boss炮弹命中环境");

        // 播放爆炸特效
        //PlayExplosionEffect();

        // 处理爆炸伤害（如果有）
        if (explosionRadius_ > 0)
        {
            CauseExplosionDamage();
        }

        // 销毁炮弹
        DestroyProjectile(false);
    }

    /// <summary>
    /// 造成爆炸范围伤害
    /// </summary>
    private void CauseExplosionDamage()
    {
        if (hasDealtDamage_)
            return; // 防止重复伤害

        // 获取爆炸范围内的所有目标
        Collider2D[] targetsInRange = Physics2D.OverlapCircleAll(
            transform.position,
            explosionRadius_,
            LayerMask.GetMask("Player")
        );

        foreach (Collider2D target in targetsInRange)
        {
            IDamagable targetHealth = target.GetComponent<IDamagable>();
            if (targetHealth != null)
            {
                Transform damageSource = sourceBoss_ != null ? sourceBoss_.transform : transform;
                bool hit = targetHealth.TakeDamage(damage_ * 0.8f, damageSource); // 爆炸伤害稍微降低

                if (hit)
                {
                    Debug.Log($"[Boss_Projectile] Boss炮弹爆炸波及 {target.name}");
                }
            }
        }

        hasDealtDamage_ = true;
    }

    /// <summary>
    /// 播放命中特效
    /// </summary>
    private void PlayHitEffect()
    {
        if (hitEffectPrefab_ != null)
        {
            GameObject effect = Instantiate(
                hitEffectPrefab_,
                transform.position,
                Quaternion.identity
            );

            // 自动销毁特效（如果特效没有自己的销毁逻辑）
            Destroy(effect, 2f);
        }
    }

    /// <summary>
    /// 播放爆炸特效
    /// </summary>
    private void PlayExplosionEffect()
    {
        //if (explosionClip_ != null && audioSource_ != null)
        //{
        //    audioSource_.PlayOneShot(explosionClip_);
        //}
        if (explosionEffectPrefab_ != null)
        {
            GameObject effect = Instantiate(
                explosionEffectPrefab_,
                transform.position,
                Quaternion.identity
            );

            // 自动销毁特效
            Destroy(effect, 2f);
        }
    }

    /// <summary>
    /// 销毁炮弹
    /// </summary>
    /// <param name="hitTarget">是否命中目标</param>
    private void DestroyProjectile(bool hitTarget)
    {
        //// 如果没有命中目标且有爆炸效果，播放爆炸特效
        //if (!hitTarget && explosionEffectPrefab_ != null)
        //{
        //    PlayExplosionEffect();
        //}

        //Debug.Log(
        //    $"[Boss_Projectile] 炮弹销毁，命中目标: {hitTarget}，存活时间: {aliveTime_:F1}秒"
        //);

        //// 销毁炮弹对象
        //Destroy(gameObject);

        // 8. (重构) 整个方法替换为以下内容

        if (isDying_)
            return; // 防止重复调用
        isDying_ = true;
        isInitialized_ = false; // 停止 Update 和 OnTrigger

        // 停止移动和碰撞
        if (rb_ != null)
            rb_.velocity = Vector2.zero;
        var collider = GetComponent<Collider2D>();
        if (collider != null)
            collider.enabled = false;

        // 隐藏视觉
        var renderer = GetComponentInChildren<SpriteRenderer>();
        if (renderer != null)
            renderer.enabled = false;

        // 播放所有命中/爆炸效果
        if (hitTarget)
            PlayHitEffect();
        PlayExplosionEffect(); // 播放粒子

        // 播放音效并计算销毁延迟
        float destroyDelay = 0f;
        if (explosionClip_ != null && audioSource_ != null)
        {
            // 播放你设置的 2D 音效
            audioSource_.PlayOneShot(explosionClip_);
            destroyDelay = explosionClip_.length; // 延迟时间 = 音频长度
        }

        Debug.Log(
            $"[Boss_Projectile] 炮弹销毁，命中目标: {hitTarget}，存活时间: {aliveTime_:F1}秒"
        );

        // 在音效播放完毕后销毁 GameObject
        Destroy(gameObject, destroyDelay);
    }

    /// <summary>
    /// 强制销毁炮弹（外部调用）
    /// </summary>
    public void ForceDestroy()
    {
        DestroyProjectile(false);
    }

    /// <summary>
    /// 绘制调试信息
    /// 在Scene视图中显示爆炸范围和飞行轨迹
    /// </summary>
    private void OnDrawGizmos()
    {
        if (explosionRadius_ > 0)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius_);
        }

        // 绘制飞行轨迹
        if (isInitialized_)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, targetPosition_);
        }
    }
}
