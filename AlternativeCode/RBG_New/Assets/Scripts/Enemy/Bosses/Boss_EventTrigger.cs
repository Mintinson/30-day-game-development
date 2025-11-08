using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Boss事件触发器
/// 监听Boss的死亡事件，触发相应的游戏事件
/// 例如：墙体消失、门打开、道具掉落等
/// 支持通过Unity Events配置各种响应行为
/// 
/// Unity Inspector配置说明：
/// 1. 将此脚本添加到场景中的任意GameObject上
/// 2. 在Target Boss字段中指定要监听的Boss
/// 3. 在Unity Events中配置Boss死亡后要执行的操作：
///    - OnBossDefeated：Boss被击败时触发
///    - OnWallDisappear：墙体消失事件
///    - OnItemSpawn：道具生成事件
///    - OnSceneTransition：场景转换事件
/// 4. 可以连接多个响应对象和方法
/// </summary>
public class Boss_EventTrigger : MonoBehaviour
{
    #region 配置参数
    [Header("Boss配置")]
    /// <summary>
    /// 目标Boss
    /// 要监听的Boss对象，如果为空则监听场景中的第一个Boss
    /// </summary>
    [SerializeField]
    private Boss targetBoss_;

    /// <summary>
    /// 自动查找Boss
    /// 如果为true且targetBoss为空，则自动查找场景中的Boss
    /// </summary>
    [SerializeField]
    private bool autoFindBoss = true;

    [Header("事件延迟配置")]
    /// <summary>
    /// 事件触发延迟
    /// Boss死亡后延迟多少秒触发事件，用于播放死亡动画
    /// </summary>
    [SerializeField]
    private float eventDelay_ = 3f;

    /// <summary>
    /// 是否只触发一次
    /// 防止Boss复活时重复触发事件
    /// </summary>
    [SerializeField]
    private bool triggerOnce_ = true;
    #endregion

    #region Unity Events
    [Header("Boss事件响应")]
    /// <summary>
    [SerializeField]
    private UnityEvent OnBossInFight_;


    /// Boss被击败时触发的事件
    /// 可以连接任意数量的响应方法
    /// </summary>
    [SerializeField]
    private UnityEvent OnBossDefeated_;

    /// <summary>
    /// 墙体消失事件
    /// 专门用于处理墙体/障碍物的移除
    /// </summary>
    [SerializeField]
    private UnityEvent OnWallDisappear_;

    /// <summary>
    /// 道具生成事件
    /// 用于在Boss死亡后生成奖励道具
    /// </summary>
    [SerializeField]
    private UnityEvent OnItemSpawn_;

    /// <summary>
    /// 场景转换事件
    /// 用于开启新的区域或传送门
    /// </summary>
    [SerializeField]
    private UnityEvent OnSceneTransition_;
    #endregion

    #region 特殊效果配置
    [Header("特殊效果配置")]
    /// <summary>
    /// 要移除的墙体对象数组
    /// Boss死亡后这些对象将被销毁或禁用
    /// </summary>
    [SerializeField]
    private GameObject[] wallsToRemove_;

    /// <summary>
    /// 墙体消失方式
    /// </summary>
    [SerializeField]
    private WallRemovalType wallRemovalType_ = WallRemovalType.Destroy;

    /// <summary>
    /// 墙体消失动画时间
    /// </summary>
    [SerializeField]
    private float wallDisappearDuration_ = 1f;

    /// <summary>
    /// 要生成的道具预制体数组
    /// </summary>
    [SerializeField]
    private GameObject[] itemsToSpawn_;

    /// <summary>
    /// 道具生成位置
    /// 如果为空，则在Boss位置生成
    /// </summary>
    [SerializeField]
    private Transform[] itemSpawnPoints_;

    //[SerializeField]
    //private GameObject[] itemsInFightCreated_;
    #endregion

    #region 内部状态
    /// <summary>
    /// 是否已经触发过事件
    /// </summary>
    private bool hasTriggered_ = false;
    #endregion

    /// <summary>
    /// 墙体移除方式枚举
    /// </summary>
    public enum WallRemovalType
    {
        Destroy,        // 直接销毁
        Disable,        // 禁用对象
        FadeOut,        // 淡出效果
        Animate         // 播放动画
    }

    /// <summary>
    /// 组件启动
    /// </summary>
    private void Start()
    {
        // 查找并绑定Boss
        FindAndBindBoss();
    }

    /// <summary>
    /// 查找并绑定Boss
    /// </summary>
    private void FindAndBindBoss()
    {
        // 如果没有指定Boss且允许自动查找
        if (targetBoss_ == null && autoFindBoss)
        {
            targetBoss_ = FindFirstObjectByType<Boss>();
        }

        // 如果找到了Boss，绑定事件
        if (targetBoss_ != null)
        {
            targetBoss_.OnBossDeath += HandleBossDeath;
            targetBoss_.OnBossEnterBattle += (boss) => HandleBossBattle();
            Debug.Log($"Boss事件触发器已绑定到: {targetBoss_.GetBossName()}");
        }
        else
        {
            Debug.LogWarning("Boss事件触发器：未找到目标Boss！");
        }
    }

    /// <summary>
    /// 处理Boss死亡事件
    /// </summary>
    /// <param name="boss">死亡的Boss</param>
    private void HandleBossDeath(Boss boss)
    {
        // 检查是否只触发一次
        if (triggerOnce_ && hasTriggered_)
            return;

        hasTriggered_ = true;

        Debug.Log($"Boss {boss.GetBossName()} 已死亡，准备触发事件...");

        // 延迟触发事件
        Invoke(nameof(TriggerBossDefeatedEvents), eventDelay_);
    }
    private void HandleBossBattle()
    {
        foreach(GameObject item in wallsToRemove_)
        {
            item.SetActive(true);
        }
    }

    /// <summary>
    /// 触发Boss被击败的所有事件
    /// </summary>
    private void TriggerBossDefeatedEvents()
    {
        Debug.Log("触发Boss被击败事件");

        // 触发主要的Boss被击败事件
        OnBossDefeated_?.Invoke();

        // 处理墙体移除
        if (wallsToRemove_ != null && wallsToRemove_.Length > 0)
        {
            RemoveWalls();
            OnWallDisappear_?.Invoke();
        }

        // 处理道具生成
        if (itemsToSpawn_ != null && itemsToSpawn_.Length > 0)
        {
            SpawnItems();
            OnItemSpawn_?.Invoke();
        }

        // 触发场景转换事件
        OnSceneTransition_?.Invoke();
    }

    /// <summary>
    /// 移除墙体
    /// </summary>
    private void RemoveWalls()
    {
        foreach (GameObject wall in wallsToRemove_)
        {
            if (wall == null) continue;

            switch (wallRemovalType_)
            {
                case WallRemovalType.Destroy:
                    DestroyWall(wall);
                    break;
                case WallRemovalType.Disable:
                    DisableWall(wall);
                    break;
                case WallRemovalType.FadeOut:
                    StartCoroutine(FadeOutWall(wall));
                    break;
                case WallRemovalType.Animate:
                    AnimateWallRemoval(wall);
                    break;
            }
        }
    }

    /// <summary>
    /// 直接销毁墙体
    /// </summary>
    /// <param name="wall">要销毁的墙体</param>
    private void DestroyWall(GameObject wall)
    {
        Debug.Log($"销毁墙体: {wall.name}");
        Destroy(wall);
    }

    /// <summary>
    /// 禁用墙体
    /// </summary>
    /// <param name="wall">要禁用的墙体</param>
    private void DisableWall(GameObject wall)
    {
        Debug.Log($"禁用墙体: {wall.name}");
        wall.SetActive(false);
    }

    /// <summary>
    /// 淡出墙体协程
    /// </summary>
    /// <param name="wall">要淡出的墙体</param>
    private System.Collections.IEnumerator FadeOutWall(GameObject wall)
    {
        Debug.Log($"淡出墙体: {wall.name}");
        
        SpriteRenderer renderer = wall.GetComponent<SpriteRenderer>();
        if (renderer == null) yield break;

        Color originalColor = renderer.color;
        float elapsedTime = 0f;

        while (elapsedTime < wallDisappearDuration_)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / wallDisappearDuration_);
            renderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        // 淡出完成后销毁对象
        Destroy(wall);
    }

    /// <summary>
    /// 动画墙体移除
    /// </summary>
    /// <param name="wall">要播放动画的墙体</param>
    private void AnimateWallRemoval(GameObject wall)
    {
        Debug.Log($"播放墙体移除动画: {wall.name}");
        
        Animator animator = wall.GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Remove");
        }
        else
        {
            // 如果没有动画组件，使用缩放动画
            StartCoroutine(ScaleDownWall(wall));
        }
    }

    /// <summary>
    /// 缩放移除墙体协程
    /// </summary>
    /// <param name="wall">要缩放的墙体</param>
    private System.Collections.IEnumerator ScaleDownWall(GameObject wall)
    {
        Vector3 originalScale = wall.transform.localScale;
        float elapsedTime = 0f;

        while (elapsedTime < wallDisappearDuration_)
        {
            elapsedTime += Time.deltaTime;
            float scale = Mathf.Lerp(1f, 0f, elapsedTime / wallDisappearDuration_);
            wall.transform.localScale = originalScale * scale;
            yield return null;
        }

        Destroy(wall);
    }

    /// <summary>
    /// 生成道具
    /// </summary>
    private void SpawnItems()
    {
        for (int i = 0; i < itemsToSpawn_.Length; i++)
        {
            if (itemsToSpawn_[i] == null) continue;

            // 确定生成位置
            Vector3 spawnPosition;
            if (itemSpawnPoints_ != null && i < itemSpawnPoints_.Length && itemSpawnPoints_[i] != null)
            {
                spawnPosition = itemSpawnPoints_[i].position;
            }
            else if (targetBoss_ != null)
            {
                spawnPosition = targetBoss_.transform.position;
            }
            else
            {
                spawnPosition = transform.position;
            }

            // 生成道具
            GameObject spawnedItem = Instantiate(itemsToSpawn_[i], spawnPosition, Quaternion.identity);
            Debug.Log($"生成道具: {spawnedItem.name} 在位置: {spawnPosition}");
        }
    }

    /// <summary>
    /// 手动触发事件（用于测试）
    /// </summary>
    [ContextMenu("手动触发Boss被击败事件")]
    public void ManualTriggerEvents()
    {
        if (!hasTriggered_ || !triggerOnce_)
        {
            TriggerBossDefeatedEvents();
        }
    }

    /// <summary>
    /// 重置触发状态（用于测试）
    /// </summary>
    [ContextMenu("重置触发状态")]
    public void ResetTriggerState()
    {
        hasTriggered_ = false;
        Debug.Log("Boss事件触发器状态已重置");
    }

    /// <summary>
    /// 组件销毁时清理
    /// </summary>
    private void OnDestroy()
    {
        if (targetBoss_ != null)
        {
            targetBoss_.OnBossDeath -= HandleBossDeath;
            targetBoss_.OnBossEnterBattle -= (boss) => HandleBossBattle();
        }
    }
}