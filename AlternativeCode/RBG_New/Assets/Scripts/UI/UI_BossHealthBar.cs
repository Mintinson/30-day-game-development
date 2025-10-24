using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Boss UI管理器
/// 管理Boss战斗时显示在屏幕左下角的名字和血条
/// 监听Boss的战斗状态变化，自动显示/隐藏UI
/// 实时更新Boss的血量显示
/// 
/// Unity Inspector配置说明：
/// 1. 创建一个Canvas作为Boss UI的父对象
/// 2. 在Canvas下创建以下UI元素：
///    - Boss Panel（面板）
///      - Boss Name Text（Boss名字文本）
///      - Health Bar Background（血条背景）
///        - Health Bar Fill（血条填充）
/// 3. 将此脚本挂载到Boss Panel上
/// 4. 在Inspector中指定各个UI组件的引用
/// 5. 设置UI的锚点为左下角
/// </summary>
public class UI_BossHealthBar : MonoBehaviour
{
    #region UI组件引用
    [Header("Boss UI组件")]
    /// <summary>
    /// Boss名字显示文本
    /// 使用TextMeshPro以获得更好的文本显示效果
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI bossNameText_;

    ///// <summary>
    ///// Boss血条的填充图像
    ///// 通过调整fillAmount来显示血量百分比
    ///// </summary>
    //[SerializeField]
    //private Image healthBarFill;

    ///// <summary>
    ///// Boss血条的背景图像
    ///// 显示血条的完整背景
    ///// </summary>
    //[SerializeField]
    //private Image healthBarBackground;


    [SerializeField]
    private Slider healthBarSlider_;

    private Image sliderImage_;

    /// <summary>
    /// 整个Boss UI面板
    /// 用于控制整体的显示/隐藏
    /// </summary>
    [SerializeField]
    private GameObject bossUIPanel_;

    /// <summary>
    /// 血量文本（可选）
    /// 显示具体的血量数值，如 "850/1000"
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI healthText_;
    #endregion

    #region 动画配置
    [Header("动画配置")]
    /// <summary>
    /// UI淡入淡出动画组件
    /// 用于平滑的显示/隐藏效果
    /// </summary>
    [SerializeField]
    private CanvasGroup canvasGroup_;

    /// <summary>
    /// 淡入淡出动画速度
    /// </summary>
    [SerializeField]
    private float fadeSpeed_ = 2f;

    /// <summary>
    /// 血条颜色变化配置
    /// 根据血量百分比改变血条颜色
    /// </summary>
    [Header("血条颜色配置")]
    [SerializeField]
    private Color fullHealthColor = Color.green;

    [SerializeField]
    private Color halfHealthColor = Color.yellow;

    [SerializeField]
    private Color lowHealthColor = Color.red;
    #endregion

    #region 内部状态
    /// <summary>
    /// 当前绑定的Boss
    /// </summary>
    private Boss currentBoss_;

    /// <summary>
    /// Boss的生命值组件
    /// </summary>
    private Entity_Health bossHealth_;

    /// <summary>
    /// 目标Alpha值（用于淡入淡出动画）
    /// </summary>
    private float targetAlpha_ = 0f;

    /// <summary>
    /// 是否正在显示
    /// </summary>
    private bool isShowing_ = false;
    #endregion

    /// <summary>
    /// 组件初始化
    /// </summary>
    private void Awake()
    {
        // 确保Canvas Group组件存在
        if (canvasGroup_ == null)
        {
            canvasGroup_ = GetComponent<CanvasGroup>();
            if (canvasGroup_ == null)
            {
                Debug.LogWarning("CanvasGroup组件未设置，正在自动添加。");
                canvasGroup_ = gameObject.AddComponent<CanvasGroup>();
            }
            //else
            //{
            //    Debug.Log("CanvasGroup组件已自动获取。");
            //}
        }
        if (healthBarSlider_ == null)
        {
            healthBarSlider_ = GetComponentInChildren<Slider>();
        }
        sliderImage_ = healthBarSlider_.fillRect.GetComponent<Image>();

        // 初始化为隐藏状态

        canvasGroup_.alpha = 0f;
        targetAlpha_ = 0f;
    }

    /// <summary>
    /// 启用时订阅全局Boss事件
    /// </summary>
    private void Start()
    {
        // 查找场景中的所有Boss并订阅事件
        SubscribeToAllBosses();
        if (bossUIPanel_ != null)
        {
            bossUIPanel_.SetActive(false);
        }


    }

    /// <summary>
    /// 每帧更新
    /// 处理淡入淡出动画
    /// </summary>
    private void Update()
    {
        // 处理淡入淡出动画
        if (Mathf.Abs(canvasGroup_.alpha - targetAlpha_) > 0.01f)
        {
            canvasGroup_.alpha = Mathf.MoveTowards(
                canvasGroup_.alpha,
                targetAlpha_,
                fadeSpeed_ * Time.deltaTime
            );
        }
    }

    /// <summary>
    /// 订阅所有Boss的事件
    /// </summary>
    private void SubscribeToAllBosses()
    {
        Boss[] bosses = FindObjectsByType<Boss>(FindObjectsSortMode.None);
        foreach (Boss boss in bosses)
        {
            boss.OnBossEnterBattle += ShowBossUI;
            boss.OnBossExitBattle += HideBossUI;
            boss.OnBossDeath += OnBossDeath;
        }
    }

    /// <summary>
    /// 取消订阅所有Boss的事件
    /// </summary>
    private void UnsubscribeFromAllBosses()
    {
        Boss[] bosses = FindObjectsByType<Boss>(FindObjectsSortMode.None);
        foreach (Boss boss in bosses)
        {
            if (boss != null)
            {
                boss.OnBossEnterBattle -= ShowBossUI;
                boss.OnBossExitBattle -= HideBossUI;
                boss.OnBossDeath -= OnBossDeath;
            }
        }
    }

    /// <summary>
    /// 显示Boss UI
    /// 当Boss进入战斗时调用
    /// </summary>
    /// <param name="boss">进入战斗的Boss</param>
    public void ShowBossUI(Boss boss)
    {
        currentBoss_ = boss;
        bossHealth_ = boss.GetComponent<Entity_Health>();

        if (bossHealth_ == null)
        {
            Debug.LogError($"Boss {boss.name} 没有 Entity_Health 组件！");
            return;
        }

        // 设置Boss名字
        if (bossNameText_ != null)
        {
            bossNameText_.text = boss.GetBossName();
        }

        // 订阅血量变化事件
        bossHealth_.OnHealthUpdate += UpdateHealthDisplay;
        bossHealth_.OnTakeDamage += OnBossTakeDamage;

        // 初始化血量显示
        UpdateHealthDisplay();

        // 显示UI
        if (bossUIPanel_ != null)
        {
            bossUIPanel_.SetActive(true);
        }

        targetAlpha_ = 1f;
        isShowing_ = true;

        Debug.Log($"显示Boss UI: {boss.GetBossName()}");
    }

    /// <summary>
    /// 隐藏Boss UI
    /// 当Boss退出战斗时调用
    /// </summary>
    public void HideBossUI()
    {
        // 取消订阅血量事件
        if (bossHealth_ != null)
        {
            bossHealth_.OnHealthUpdate -= UpdateHealthDisplay;
            bossHealth_.OnTakeDamage -= OnBossTakeDamage;
        }

        // 隐藏UI
        targetAlpha_ = 0f;
        isShowing_ = false;

        // 延迟禁用Panel，等待淡出动画完成
        Invoke(nameof(DisablePanelDelayed), 1f / fadeSpeed_);

        Debug.Log("隐藏Boss UI");
    }

    /// <summary>
    /// Boss死亡处理
    /// </summary>
    /// <param name="boss">死亡的Boss</param>
    private void OnBossDeath(Boss boss)
    {
        // 保持UI显示一段时间，然后隐藏
        Invoke(nameof(HideBossUI), 2f);
    }

    /// <summary>
    /// Boss受伤处理
    /// 可以添加受伤时的特殊效果
    /// </summary>
    /// <param name="oldHealth">受伤前的血量</param>
    /// <param name="newHealth">受伤后的血量</param>
    private void OnBossTakeDamage(float oldHealth, float newHealth)
    {
        // 可以在这里添加受伤时的血条闪烁效果
        // 例如：StartCoroutine(FlashHealthBar());
    }

    /// <summary>
    /// 更新血量显示
    /// </summary>
    private void UpdateHealthDisplay()
    {
        if (bossHealth_ == null || healthBarSlider_ == null)
            return;

        // 更新血条填充
        float healthPercentage = bossHealth_.GetHpPercentage();
        //healthBarFill.fillAmount = healthPercentage;
        healthBarSlider_.value = healthPercentage;

        // 更新血条颜色
        UpdateHealthBarColor(healthPercentage);

        // 更新血量文本
        if (healthText_ != null)
        {
            int currentHp = Mathf.RoundToInt(bossHealth_.GetCurrentHp());
            int maxHp = Mathf.RoundToInt(bossHealth_.GetMaxHealth());
            healthText_.text = $"{currentHp}/{maxHp}";
        }
    }

    /// <summary>
    /// 更新血条颜色
    /// 根据血量百分比改变颜色
    /// </summary>
    /// <param name="healthPercentage">血量百分比</param>
    private void UpdateHealthBarColor(float healthPercentage)
    {
        if (healthBarSlider_ == null)
            return;

        Color targetColor;

        if (healthPercentage > 0.6f)
        {
            // 高血量：绿色到黄色
            targetColor = Color.Lerp(halfHealthColor, fullHealthColor, (healthPercentage - 0.6f) / 0.4f);
        }
        else if (healthPercentage > 0.2f)
        {
            // 中血量：黄色到红色
            targetColor = Color.Lerp(lowHealthColor, halfHealthColor, (healthPercentage - 0.2f) / 0.4f);
        }
        else
        {
            // 低血量：红色
            targetColor = lowHealthColor;
        }
        //healthBarSlider.colors
        //healthBarSlide.color = targetColor;
        sliderImage_.color = targetColor; 

    }

    /// <summary>
    /// 延迟禁用Panel
    /// </summary>
    private void DisablePanelDelayed()
    {
        if (!isShowing_ && bossUIPanel_ != null)
        {
            bossUIPanel_.SetActive(false);
        }
    }

    /// <summary>
    /// 组件销毁时清理
    /// </summary>
    private void OnDestroy()
    {
        UnsubscribeFromAllBosses();

        if (bossHealth_ != null)
        {
            bossHealth_.OnHealthUpdate -= UpdateHealthDisplay;
            bossHealth_.OnTakeDamage -= OnBossTakeDamage;
        }
    }

    /// <summary>
    /// 手动设置Boss UI的位置
    /// 可以在运行时调用来调整UI位置
    /// </summary>
    /// <param name="position">新的屏幕位置</param>
    public void SetUIPosition(Vector2 position)
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = position;
        }
    }

    /// <summary>
    /// 血条闪烁效果协程（示例）
    /// 可以在Boss受伤时调用
    /// </summary>
    private System.Collections.IEnumerator FlashHealthBar()
    {
        if (healthBarSlider_ == null)
            yield break;

        //Color originalColor = healthBarFill.color;
        Color originalColor = sliderImage_.color;

        for (int i = 0; i < 3; i++)
        {
            sliderImage_.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            sliderImage_.color = originalColor;
            yield return new WaitForSeconds(0.1f);
        }
    }
}