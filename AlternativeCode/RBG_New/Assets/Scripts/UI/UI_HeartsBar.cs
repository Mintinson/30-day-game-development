using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_HeartsBar : UI_InGame
{
    private Player player_;

    [Header("爱心UI设置")]
    [SerializeField] private GameObject heartPrefab; // 爱心预制体
    [SerializeField] private Transform heartContainer; // 爱心容器

    // 用一个列表来存储所有生成的爱心UI组件的引用
    private List<UI_Heart> heartList = new List<UI_Heart>();

    // 定义每个爱心代表多少生命值（Minecraft中是2点）
    private readonly int healthPerHeart = 2;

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

        // 第一次进入游戏时，手动更新一次血条以显示初始状态
        UpdateHealthBar();
    }

    private void OnDestroy()
    {
        // 在对象销毁时取消订阅，防止内存泄漏
        if (player_ != null && player_.health != null)
        {
            player_.health.OnHealthUpdate -= UpdateHealthBar;
        }
    }

    /// <summary>
    /// 根据玩家最大生命值，初始化并生成所有爱心UI对象
    /// </summary>
    private void SetupHearts()
    {
        // 清理旧的爱心（如果需要重新生成的话）
        foreach (Transform child in heartContainer)
        {
            Destroy(child.gameObject);
        }
        heartList.Clear();

        // 计算需要多少个爱心容器
        // 使用 CeilToInt 来确保即使只有1点最大生命值，也会有一个爱心
        float maxHealth = player_.stats.GetMaxHealth();
        int heartCount = Mathf.CeilToInt(maxHealth / healthPerHeart);

        // 循环生成爱心
        for (int i = 0; i < heartCount; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab, heartContainer);
            UI_Heart heartComponent = newHeart.GetComponent<UI_Heart>();
            if (heartComponent != null)
            {
                heartList.Add(heartComponent);
            }
        }
    }

    /// <summary>
    /// 当生命值变化时，更新所有爱心的显示状态
    /// </summary>
    protected override void UpdateHealthBar()
    {
        float currentHealth = player_.health.GetCurrentHp();

        // 遍历我们拥有的所有爱心UI
        for (int i = 0; i < heartList.Count; i++)
        {
            // 计算这个爱心代表的生命值上限（例如第1个心是2，第2个心是4）
            int heartHealthBoundary = (i + 1) * healthPerHeart;

            if (currentHealth >= heartHealthBoundary)
            {
                // 如果当前生命值大于等于这个爱心的生命值上限，则这个心是满的
                heartList[i].SetHeartImage(UI_Heart.HeartStatus.Full);
            }
            else if (currentHealth >= heartHealthBoundary - (healthPerHeart / 2.0f))
            {
                // 如果当前生命值介于[上限-1, 上限)之间，则是半心
                // (例如，上限是4，当前血量是3，则显示半心)
                heartList[i].SetHeartImage(UI_Heart.HeartStatus.Half);
            }
            else
            {
                // 否则，这个心是空的
                heartList[i].SetHeartImage(UI_Heart.HeartStatus.Empty);
            }
        }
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