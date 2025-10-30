using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 游戏管理器
/// 负责管理游戏的核心系统，包括场景切换、玩家位置管理和数据持久化
/// 实现单例模式，确保游戏运行期间只有一个管理器实例
/// 与存档系统集成，支持场景间的无缝切换和状态保持
/// 提供平滑的淡入淡出过渡效果，增强用户体验
/// </summary>
public class GameManager : MonoBehaviour, ISaveable
{
    #region 单例模式
    /// <summary>
    /// 游戏管理器的全局实例
    /// 确保整个游戏中只有一个游戏管理器
    /// </summary>
    public static GameManager instance;
    #endregion

    #region 数据管理
    /// <summary>
    /// 数据加载完成标志
    /// 标记存档数据是否已经加载完成
    /// 用于控制场景切换的时机和同步
    /// </summary>
    private bool dataLoaded;
    
    /// <summary>
    /// 玩家最后位置
    /// 记录玩家在上一个场景中的最后位置
    /// 用于实现跨场景的位置恢复功能
    /// </summary>
    private Vector3 lastPlayerPosition;
    
    /// <summary>
    /// 最后游玩的场景名称
    /// 记录玩家最后游玩的场景，用于存档恢复
    /// 默认场景为"长春花谷"
    /// </summary>
    private string lastScenePlayed;
    #endregion

    /// <summary>
    /// 单例模式初始化
    /// 确保只有一个GameManager实例存在，并设置为跨场景持久化
    /// 如果已存在实例则销毁当前对象，避免重复创建
    /// </summary>
    private void Awake()
    {
        // 单例模式：如果已经存在实例且不是当前对象，则销毁当前对象
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        
        // 设置全局实例
        instance = this;
        
        // 设置对象在场景切换时不被销毁
        DontDestroyOnLoad(this.gameObject);
    }

    /// <summary>
    /// 场景切换方法
    /// 启动带有淡入淡出效果的场景切换流程
    /// 支持指定重生点类型，确保玩家在新场景中出现在正确位置
    /// </summary>
    /// <param name="sceneName">目标场景名称</param>
    /// <param name="respawnType">重生点类型，决定玩家在新场景中的出现位置</param>
    public void ChangeScene(string sceneName, RespawnType respawnType)
    {
        Debug.Log($"Starting scene change to: {sceneName} with respawn type: {respawnType}");
        StartCoroutine(ChangeSceneCo(sceneName, respawnType));
    }

    /// <summary>
    /// 场景切换协程
    /// 执行完整的场景切换流程，包括淡出、加载、数据同步、淡入和玩家定位
    /// 确保场景切换过程平滑且数据一致
    /// </summary>
    /// <param name="sceneName">目标场景名称</param>
    /// <param name="respawnType">重生点类型</param>
    private IEnumerator ChangeSceneCo(string sceneName, RespawnType respawnType)
    {
        // 1. 执行淡出效果
        UI_FadeScreen fadeScreen = FindFadeScreen();
        fadeScreen.FadeOut();
        yield return fadeScreen.fadeEffectCo; // 等待淡出动画完成

        // 2. 加载新场景
        SceneManager.LoadScene(sceneName);

        // 3. 标记数据已加载（加载场景后数据变为可用状态）
        dataLoaded = true;
        yield return null; // 等待一帧确保场景完全加载

        // 4. 等待数据加载完成（额外的安全检查）
        while (!dataLoaded)
        {
            yield return null;
        }

        // 5. 在新场景中查找淡入屏幕组件
        fadeScreen = FindFadeScreen();
        fadeScreen.FadeIn(); // 执行淡入效果

        // 6. 根据重生点类型定位玩家位置
        Vector3 position = GetWaypointPosition(respawnType);
        if (position != Vector3.zero)
        {
            Player.instance.TeleportPlayer(position);
            Debug.Log($"Player teleported to waypoint position: {position}");
        }
        else
        {
            Debug.LogWarning($"No waypoint found for respawn type: {respawnType}");
        }
    }

    /// <summary>
    /// 查找淡入淡出屏幕组件
    /// 优先从UI管理器获取，如果不存在则在场景中直接查找
    /// 确保场景切换效果的正常执行
    /// </summary>
    /// <returns>找到的UI_FadeScreen组件</returns>
    private UI_FadeScreen FindFadeScreen()
    {
        // 优先从UI管理器获取（更高效）
        if (UI.instance != null)
        {
            return UI.instance.fadeScreen;
        }
        else
        {
            // 备用方案：在场景中直接查找
            return FindFirstObjectByType<UI_FadeScreen>();
        }
    }

    /// <summary>
    /// 获取指定类型的路径点位置
    /// 在当前场景中查找匹配重生类型的路径点
    /// 找到后禁用该路径点的触发器，防止玩家立即重复触发
    /// </summary>
    /// <param name="respawnType">要查找的重生点类型</param>
    /// <returns>路径点的世界坐标，如果未找到则返回Vector3.zero</returns>
    private Vector3 GetWaypointPosition(RespawnType respawnType)
    {
        // 查找场景中所有的路径点
        var waypoints = FindObjectsByType<WayPoint>(FindObjectsSortMode.None);
        
        // 遍历查找匹配类型的路径点
        foreach (WayPoint waypoint in waypoints)
        {
            if (waypoint.GetWaypointType() == respawnType)
            {
                // 暂时禁用触发器，防止玩家传送后立即重复触发
                waypoint.SetCanBeTriggered(false);
                return waypoint.GetPosition();
            }
        }
        
        // 未找到匹配的路径点
        return Vector3.zero;
    }

    #region ISaveable接口实现
    /// <summary>
    /// 加载游戏数据
    /// 从存档中恢复玩家位置和场景信息
    /// 如果场景名称为空则设置默认场景
    /// </summary>
    /// <param name="gameData">包含存档信息的游戏数据</param>
    public void LoadData(GameData gameData)
    {
        lastPlayerPosition = gameData.lastPlayerPosition;
        lastScenePlayed = gameData.lastScenePlayed;

        // 设置默认场景（如果存档中没有场景信息）
        if (string.IsNullOrEmpty(lastScenePlayed))
        {
            lastScenePlayed = "长春花谷";
            Debug.Log("No scene data found, setting default scene: 长春花谷");
        }
        
        dataLoaded = true;
        Debug.Log($"GameManager data loaded - Last scene: {lastScenePlayed}, Last position: {lastPlayerPosition}");
    }
    
    /// <summary>
    /// 保存游戏数据
    /// 将当前玩家位置和场景信息保存到存档中
    /// 排除主菜单场景，避免保存菜单状态
    /// </summary>
    /// <param name="gameData">用于保存数据的游戏数据对象</param>
    public void SaveData(ref GameData gameData)
    {
        string currentScene = SceneManager.GetActiveScene().name;

        // 不保存主菜单场景的数据
        if (currentScene == "主界面")
        {
            Debug.Log("Skipping save for 主界面 scene");
            return;
        }
        
        // 保存当前玩家位置和场景信息
        if (Player.instance != null)
        {
            gameData.lastPlayerPosition = Player.instance.transform.position;
            gameData.lastScenePlayed = currentScene;
            dataLoaded = true;
            
            Debug.Log($"GameManager data saved - Scene: {currentScene}, Position: {gameData.lastPlayerPosition}");
        }
        else
        {
            Debug.LogWarning("Player instance not found, cannot save position data");
        }
    }
    #endregion

    #region Unity生命周期方法
    /// <summary>
    /// 游戏开始时调用
    /// 当前为空实现，预留用于初始化逻辑
    /// </summary>
    void Start() 
    {
        // 预留用于初始化逻辑
        Debug.Log("GameManager started");
    }

    /// <summary>
    /// 每帧更新
    /// 当前为空实现，预留用于持续更新逻辑
    /// </summary>
    void Update() 
    {
        // 预留用于每帧更新逻辑
        // 可以在这里添加游戏状态监控、输入处理等
    }
    #endregion

    #region 公共工具方法
    /// <summary>
    /// 获取最后游玩的场景名称
    /// 供外部系统查询玩家上次游玩的场景
    /// </summary>
    /// <returns>最后游玩的场景名称</returns>
    public string GetLastScenePlayed()
    {
        return lastScenePlayed;
    }
    
    /// <summary>
    /// 获取玩家最后位置
    /// 供外部系统查询玩家的上次位置
    /// </summary>
    /// <returns>玩家最后的世界坐标</returns>
    public Vector3 GetLastPlayerPosition()
    {
        return lastPlayerPosition;
    }
    
    /// <summary>
    /// 检查数据是否已加载
    /// 供外部系统检查数据加载状态
    /// </summary>
    /// <returns>数据加载状态</returns>
    public bool IsDataLoaded()
    {
        return dataLoaded;
    }

    #endregion


    internal void ContinuePlay()
    {
        //ChangeScene(GetLastScenePlayed(), RespawnType.None);
        // 1. 加载存档数据
        SaveManager.instance.LoadGame();

        // 2. 获取存档数据
        GameData data = SaveManager.instance.GetGameData();

        // 3. 检查是否存档有效（有场景名 + 存档点位置）
        if (data == null || string.IsNullOrEmpty(data.lastScenePlayed) || data.savedCheckpoint == Vector3.zero)
        {
            Debug.LogWarning("没有有效的存档（场景或存档点），无法继续游戏。");
            return;
        }

        // 4. 加载玩家死亡时所在的场景
        string lastScene = data.lastScenePlayed;
        SceneManager.LoadScene(lastScene);

        // 5. 等待场景加载后，设置玩家位置（通过协程）
        // 由于我们不能直接用协程，这里用一个简易方法：加载完场景后，下一帧查找玩家并传送
        StartCoroutine(SetPlayerToCheckpointAfterLoad(data.savedCheckpoint));
    }

    /// <summary>
    /// 在场景加载后，设置玩家位置到存档点
    /// </summary>
    /// <param name="checkpointPos">存档点位置</param>
    private IEnumerator SetPlayerToCheckpointAfterLoad(Vector3 checkpointPos)
    {
        // 等待一帧，确保新场景加载完成
        yield return null;

        // 查找玩家（现在场景中应该有了）
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = checkpointPos;
            Debug.Log($"玩家已复活到存档点: {checkpointPos}");
        }
        else
        {
            Debug.LogWarning("未找到玩家（Tag: Player）。请确保玩家存在并设置了 Player 标签。");
        }
    }
}
