using System.Collections;
using UnityEngine;

/// <summary>
/// 实体视觉效果管理器
/// 管理实体的各种视觉特效，如受伤闪烁、状态指示等
/// 通过材质切换实现受伤时的视觉反馈效果
/// 与Entity_Health组件协作，在受到伤害时提供即时的视觉反馈
/// </summary>
public class Entity_VFX : MonoBehaviour
{
    /// <summary>
    /// 精灵渲染器引用
    /// 用于控制实体的材质和渲染效果
    /// </summary>
    protected SpriteRenderer spriteRenderer_;

    #region 受伤视觉效果配置
    [Header("受伤视觉效果配置")]
    /// <summary>
    /// 受伤时使用的材质
    /// 通常是带有特殊效果的材质，如发光、变色等
    /// 用于在受伤时提供明显的视觉反馈
    /// </summary>
    [SerializeField] private Material onDamagedMaterial_;

    /// <summary>
    /// 受伤视觉效果持续时间
    /// 受伤材质显示的持续时间（秒）
    /// 时间结束后会自动恢复到原始材质
    /// </summary>
    [SerializeField] private float onDamagedVFXDuration_ = 0.25f;

    /// <summary>
    /// 原始材质
    /// 实体的默认材质，用于在视觉效果结束后恢复
    /// </summary>
    private Material originalMaterial_;

    /// <summary>
    /// 受伤视觉效果协程引用
    /// 用于管理受伤效果的执行和停止
    /// </summary>
    private Coroutine onDamagedVFXCoroutine_;
    #endregion

    #region 击打粒子效果
    [Header("On Hit VFX")]
    [SerializeField] private GameObject hitVFX_;
    private GameObject defaultHitVFX_;
    [SerializeField] private Color hitVFXColor_ = Color.yellow;  // 可以在运行时更换颜色


    [SerializeField] private Color chillVFX_ = Color.cyan;
    [SerializeField] private Color burnVFX_ = Color.red;
    private Color originalHitVFXColor_;

    #endregion

    //[Header("Status VFX")]
    //[SerializeField] private Color chillVFX_;
    //private Color originalColor;

    /// <summary>
    /// 视觉效果系统初始化
    /// 获取精灵渲染器组件并保存原始材质
    /// </summary>
    private void Awake()
    {
        spriteRenderer_ = GetComponentInChildren<SpriteRenderer>();
        originalMaterial_ = spriteRenderer_.material;  // 保存原始材质用于恢复
        originalHitVFXColor_ = hitVFXColor_;
        defaultHitVFX_ = hitVFX_;
    }

    public void CreateOnHitVFX(Transform target, Quaternion? quaternion = null)
    {
        if (quaternion == null)
        {
            quaternion = Quaternion.identity;
        }
        GameObject obj = Instantiate(hitVFX_, target.position, quaternion.Value);
        obj.GetComponentInChildren<SpriteRenderer>().color = hitVFXColor_;
    }

    public void CreateOnHitVFX(GameObject newVFX_,  Transform target, Quaternion? quaternion =null)
    {
        if (quaternion == null)
        {
            quaternion = Quaternion.identity;
        }
        GameObject obj = Instantiate(newVFX_, target.position, quaternion.Value);
        obj.GetComponentInChildren<SpriteRenderer>().color = hitVFXColor_;
    }

    public void UpdateOnHitColor(ElementType element)
    {
        if (element == ElementType.Ice)
        {
            hitVFXColor_ = chillVFX_;
        }
        else if (element == ElementType.Fire)
        {
            hitVFXColor_ = burnVFX_;
        }
        else if (element == ElementType.None)
        {
            hitVFXColor_ = originalHitVFXColor_;
        }
    }

    public void UpdateOnHitVFX(GameObject newVFX)
    {
        hitVFX_ = newVFX;
    }
    public void ResetOnHitVFX()
    {
        hitVFX_ = defaultHitVFX_;
    }

    /// <summary>
    /// 播放受伤视觉效果
    /// 切换到受伤材质并在指定时间后恢复
    /// 如果已有受伤效果在播放，会先停止之前的效果
    /// </summary>
    public void PlayOnDamagedVFX()
    {
        // 如果已有受伤效果在播放，先停止它
        if (onDamagedVFXCoroutine_ != null)
        {
            StopCoroutine(onDamagedVFXCoroutine_);
        }

        // 启动新的受伤视觉效果协程
        onDamagedVFXCoroutine_ = StartCoroutine(OnDamagedVFXCo());
    }

    /// <summary>
    /// 受伤视觉效果协程实现
    /// 切换到受伤材质，等待指定时间，然后恢复原始材质
    /// 提供受伤时的闪烁或变色效果
    /// </summary>
    /// <returns>协程迭代器</returns>
    private IEnumerator OnDamagedVFXCo()
    {
        // 切换到受伤材质
        spriteRenderer_.material = onDamagedMaterial_;

        // 等待效果持续时间
        yield return new WaitForSeconds(onDamagedVFXDuration_);

        // 恢复到原始材质
        spriteRenderer_.material = originalMaterial_;
    }

    public void PlayOnStatusVFX(float duration, ElementType currentEffect_)
    {
        if (currentEffect_ == ElementType.Ice)
        {
            StartCoroutine(PlayOnStatusVFXCo(duration, chillVFX_));
        }
        if (currentEffect_ == ElementType.Fire)
        {
            StartCoroutine(PlayOnStatusVFXCo(duration, burnVFX_));
        }
    }

    private IEnumerator PlayOnStatusVFXCo(float duration, Color effectColor)
    {
        float tickInterval = 0.25f;
        float timer = 0;

        Color lightColor = effectColor * 1.2f;
        Color darkColor = effectColor * 0.8f;

        bool toggle = false;

        while (timer < duration)
        {
            spriteRenderer_.color = toggle ? lightColor : darkColor;
            toggle = !toggle;
            yield return new WaitForSeconds(tickInterval);
            timer += tickInterval;
        }

        spriteRenderer_.color = Color.white;  // recover
    }


}
