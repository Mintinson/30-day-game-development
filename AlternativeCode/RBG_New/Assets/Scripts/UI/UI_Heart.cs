using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UI_Heart : MonoBehaviour
{
    // 在 Inspector 中指定三种状态的图片
    [Header("状态图片")]
    [SerializeField]
    private Sprite fullHeartSprite_;

    [SerializeField]
    private Sprite halfHeartSprite_;

    [SerializeField]
    private Sprite emptyHeartSprite_;

    // --- 引用现在指向子对象 ---
    [Header("组件引用")]
    [SerializeField]
    private Image heartImage_; // 将 Visuals 上的 Image 组件拖到这里

    [SerializeField]
    private RectTransform visualsTransform_; // 将 Visuals 对象

    // 定义爱心的三种状态
    public enum HeartStatus
    {
        Empty,
        Half,
        Full,
    }

    [Header("Animation Parameters")]
    [SerializeField]
    private float flashDuration_ = 0.2f;

    [SerializeField]
    private Color flashColor_ = Color.black;

    [SerializeField]
    private Material onDamagedMaterial_;

    [SerializeField]
    private float shakeDuration_ = 0.3f;

    [SerializeField]
    private float shakeIntensity_ = 10f;

    private Coroutine flashCoroutine_;
    private Coroutine shakeCoroutine_;

    //private void Awake()
    //{
    //    // 获取自身的 Image 组件
    //    heartImage_ = GetComponentInChildren<Image>();
    //    rectTransform_ = GetComponentInChildren<RectTransform>();
    //    //originalPosition_ = rectTransform_.anchoredPosition;
    //}

    /// <summary>
    /// 设置爱心的显示状态
    /// </summary>
    /// <param name="status">目标状态</param>
    public void SetHeartImage(HeartStatus status)
    {
        switch (status)
        {
            case HeartStatus.Full:
                heartImage_.sprite = fullHeartSprite_;
                break;
            case HeartStatus.Half:
                heartImage_.sprite = halfHeartSprite_;
                break;
            case HeartStatus.Empty:
                heartImage_.sprite = emptyHeartSprite_;
                break;
        }
    }

    /// <summary>
    /// 公共方法，用于从外部触发受伤动画
    /// </summary>
    public void PlayDamageEffect()
    {
        // 停止之前可能在运行的动画，以防连续受伤时效果叠加
        if (flashCoroutine_ != null)
        {
            StopCoroutine(flashCoroutine_);
        }
        if (shakeCoroutine_ != null)
        {
            StopCoroutine(shakeCoroutine_);
        }
        // 恢复正常颜色和位置，以防上次动画被打断
        heartImage_.color = Color.white;
        visualsTransform_.anchoredPosition = Vector2.zero;

        // 同时开始闪烁和抖动
        flashCoroutine_ = StartCoroutine(FlashEffectCo());
        shakeCoroutine_ = StartCoroutine(ShakeEffectCo());
    }

    /// <summary>
    /// 闪烁效果的协程
    /// </summary>
    private IEnumerator FlashEffectCo()
    {
        // 步骤1：立即变为闪烁颜色
        //heartImage_.color = flashColor_;
        var originalMaterial = heartImage_.material;

        // 步骤2：在 flashDuration 时间内平滑地变回原色（白色）
        float timer = 0;
        while (timer < flashDuration_)
        {
            timer += Time.deltaTime;
            //heartImage_.color = Color.Lerp(flashColor_, Color.white, timer / flashDuration_);
            heartImage_.material = onDamagedMaterial_;
            yield return null; // 等待下一帧
        }

        // 步骤3：确保最终颜色是原色
        heartImage_.material = originalMaterial;
        //heartImage_.color = Color.white;
    }

    /// <summary>
    /// 抖动效果的协程
    /// </summary>
    private IEnumerator ShakeEffectCo()
    {
        float timer = 0;
        //originalPosition_ = rectTransform_.position; // 确保获取的是最新的原始位置
        // 子对象的“原始位置”永远是 Vector2.zero
        Vector2 originalPosition = Vector2.zero;
        //rectTransform_.position

        while (timer < shakeDuration_)
        {
            timer += Time.deltaTime;
            // 在原始位置基础上，添加一个随机的圆形范围内的偏移
            Vector2 randomOffset = Random.insideUnitCircle * shakeIntensity_;
            //rectTransform_.position = originalPosition_ + randomOffset;
            visualsTransform_.anchoredPosition = originalPosition + randomOffset;
            yield return null; // 等待下一帧
        }

        // 动画结束后，确保爱心回到它本来的位置
        visualsTransform_.anchoredPosition = originalPosition;
    }
}
