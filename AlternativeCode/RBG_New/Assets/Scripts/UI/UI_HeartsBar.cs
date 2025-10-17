using System.Collections.Generic;
using UnityEngine;

public class UI_HeartsBar : MonoBehaviour
{
    private Player player_;

    [Header("爱心UI设置")]
    [SerializeField]
    private GameObject heartPrefab_; // 爱心预制体

    [SerializeField]
    private Transform heartContainer_; // 爱心容器

    // 用一个列表来存储所有生成的爱心UI组件的引用
    private List<UI_Heart> heartList_ = new();

    // 定义每个爱心代表多少生命值（假设是 2 点）
    private readonly int healthPerHeart_ = 2;

    private void Start()
    {
        player_ = FindFirstObjectByType<Player>();
        if (player_ == null)
        {
            Debug.LogError("Player not found in the scene!");
            return;
        }

        // 首次生成爱心UI
        SetupHearts();

        // 订阅生命值更新事件
        player_.health.OnHealthUpdate += UpdateHealthBar;

        // --- 新增代码 ---
        // 订阅最大生命值更新事件
        player_.health.OnMaxHealthUpdate += HandleMaxHealthChanged;

        player_.health.OnTakeDamage += HandlePlayerTookDamage;
        // 第一次进入游戏时，手动更新一次血条以显示初始状态
        UpdateHealthBar();
    }

    private void OnDestroy()
    {
        // 在对象销毁时取消订阅，防止内存泄漏
        if (player_ != null && player_.health != null)
        {
            player_.health.OnHealthUpdate -= UpdateHealthBar;
            player_.health.OnMaxHealthUpdate -= HandleMaxHealthChanged;
            player_.health.OnTakeDamage -= HandlePlayerTookDamage;
        }
    }

    /// <summary>
    /// 根据玩家最大生命值，初始化并生成所有爱心UI对象
    /// </summary>
    private void SetupHearts()
    {
        // 清理旧的爱心（如果需要重新生成的话）
        foreach (Transform child in heartContainer_)
        {
            Destroy(child.gameObject);
        }
        heartList_.Clear();

        // 计算需要多少个爱心容器
        // 使用 CeilToInt 来确保即使只有1点最大生命值，也会有一个爱心
        float maxHealth = player_.health.GetMaxHealth();
        //Debug.Log("Max Health: " + maxHealth);
        int heartCount = Mathf.CeilToInt(maxHealth / healthPerHeart_);

        // 循环生成爱心
        for (int i = 0; i < heartCount; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab_, heartContainer_);
            UI_Heart heartComponent = newHeart.GetComponent<UI_Heart>();
            if (heartComponent != null)
            {
                heartList_.Add(heartComponent);
            }
        }
    }

    /// <summary>
    /// 当生命值变化时，更新所有爱心的显示状态
    /// </summary>
    public void UpdateHealthBar()
    {
        float currentHealth = player_.health.GetCurrentHp();
        Debug.Log("Current Health: " + currentHealth);

        // 遍历我们拥有的所有爱心UI
        for (int i = 0; i < heartList_.Count; i++)
        {
            // 计算这个爱心代表的生命值上限（例如第1个心是2，第2个心是4）
            int heartHealthBoundary = (i + 1) * healthPerHeart_;

            if (currentHealth >= heartHealthBoundary)
            {
                // 如果当前生命值大于等于这个爱心的生命值上限，则这个心是满的
                heartList_[i].SetHeartImage(UI_Heart.HeartStatus.Full);
            }
            else if (currentHealth >= heartHealthBoundary - (healthPerHeart_ / 2.0f))
            {
                // 如果当前生命值介于[上限-1, 上限)之间，则是半心
                // (例如，上限是4，当前血量是3，则显示半心)
                heartList_[i].SetHeartImage(UI_Heart.HeartStatus.Half);
            }
            else
            {
                // 否则，这个心是空的
                heartList_[i].SetHeartImage(UI_Heart.HeartStatus.Empty);
            }
            //heartList_[i].PlayDamageEffect();
        }
    }

    /// <summary>
    /// 处理玩家受伤事件的回调
    /// </summary>
    /// <param name="oldHealth">受伤前的生命值</param>
    /// <param name="newHealth">受伤后的生命值</param>
    private void HandlePlayerTookDamage(float oldHealth, float newHealth)
    {
        // 遍历所有爱心，判断哪些爱心受到了此次伤害的影响
        for (int i = 0; i < heartList_.Count; i++)
        {
            // 这个爱心代表的生命值范围的上限
            float heartCeiling = (i + 1) * healthPerHeart_;
            // 这个爱心代表的生命值范围的下限
            float heartFloor = i * healthPerHeart_;

            // 如果旧的生命值在这个爱心代表的范围内，或者更高
            // 并且新的生命值已经低于这个爱心的上限
            // 这就意味着这个爱心在此次伤害中“状态发生了变化”或“被波及”
            if (oldHealth > heartFloor && newHealth < heartCeiling)
            {
                heartList_[i].PlayDamageEffect();
            }
        }
    }

    // --- 新增方法 ---
    /// <summary>
    /// 处理最大生命值变化的事件回调
    /// </summary>
    private void HandleMaxHealthChanged()
    {
        Debug.Log("最大生命值已更新，正在重新生成爱心UI...");
        // 1. 重新根据新的最大生命值生成爱心UI
        SetupHearts();
        // 2. 刷新一次所有爱心的状态
        UpdateHealthBar();
    }


}
//using System.Collections.Generic;
//using UnityEngine;

//public class UI_InGame : MonoBehaviour
//{
//    private Player player_;

//    [Header("爱心UI设置")]
//    [SerializeField] private GameObject heartPrefab; // 爱心预制体
//    [SerializeField] private Transform heartContainer; // 爱心容器

//    // 用一个列表来存储所有生成的爱心UI组件的引用
//    private List<UI_Heart> heartList = new List<UI_Heart>();

//    // 定义每个爱心代表多少生命值（Minecraft中是2点）
//    private readonly int healthPerHeart = 2;

//    private void Start()
//    {
//        player_ = FindFirstObjectByType<Player>();
//        if (player_ == null)
//        {
//            Debug.LogError("Player not found in the scene!");
//            return;
//        }

//        // 首次生成爱心UI
//        SetupHearts();

//        // 订阅生命值更新事件
//        player_.health.OnHealthUpdate += UpdateHealthBar;

//        // 第一次进入游戏时，手动更新一次血条以显示初始状态
//        UpdateHealthBar();
//    }

//    private void OnDestroy()
//    {
//        // 在对象销毁时取消订阅，防止内存泄漏
//        if (player_ != null && player_.health != null)
//        {
//            player_.health.OnHealthUpdate -= UpdateHealthBar;
//        }
//    }

//    /// <summary>
//    /// 根据玩家最大生命值，初始化并生成所有爱心UI对象
//    /// </summary>
//    private void SetupHearts()
//    {
//        // 清理旧的爱心（如果需要重新生成的话）
//        foreach (Transform child in heartContainer)
//        {
//            Destroy(child.gameObject);
//        }
//        heartList.Clear();

//        // 计算需要多少个爱心容器
//        // 使用 CeilToInt 来确保即使只有1点最大生命值，也会有一个爱心
//        float maxHealth = player_.stats.GetMaxHealth();
//        int heartCount = Mathf.CeilToInt(maxHealth / healthPerHeart);

//        // 循环生成爱心
//        for (int i = 0; i < heartCount; i++)
//        {
//            GameObject newHeart = Instantiate(heartPrefab, heartContainer);
//            UI_Heart heartComponent = newHeart.GetComponent<UI_Heart>();
//            if (heartComponent != null)
//            {
//                heartList.Add(heartComponent);
//            }
//        }
//    }

//    /// <summary>
//    /// 当生命值变化时，更新所有爱心的显示状态
//    /// </summary>
//    private void UpdateHealthBar()
//    {
//        float currentHealth = player_.health.GetCurrentHp();

//        // 遍历我们拥有的所有爱心UI
//        for (int i = 0; i < heartList.Count; i++)
//        {
//            // 计算这个爱心代表的生命值上限（例如第1个心是2，第2个心是4）
//            int heartHealthBoundary = (i + 1) * healthPerHeart;

//            if (currentHealth >= heartHealthBoundary)
//            {
//                // 如果当前生命值大于等于这个爱心的生命值上限，则这个心是满的
//                heartList[i].SetHeartImage(UI_Heart.HeartStatus.Full);
//            }
//            else if (currentHealth >= heartHealthBoundary - (healthPerHeart / 2.0f))
//            {
//                // 如果当前生命值介于[上限-1, 上限)之间，则是半心
//                // (例如，上限是4，当前血量是3，则显示半心)
//                heartList[i].SetHeartImage(UI_Heart.HeartStatus.Half);
//            }
//            else
//            {
//                // 否则，这个心是空的
//                heartList[i].SetHeartImage(UI_Heart.HeartStatus.Empty);
//            }
//        }
//    }
//}
