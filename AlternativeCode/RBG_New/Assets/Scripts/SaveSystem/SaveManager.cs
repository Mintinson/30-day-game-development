using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 存档管理器
/// 游戏存档系统的核心管理类，负责协调所有可保存对象的数据持久化
/// 实现单例模式，提供全局的存档和读档功能
/// 自动发现和管理所有实现ISaveable接口的对象
/// 支持游戏退出时自动保存和启动时自动加载
/// </summary>
public class SaveManager : MonoBehaviour
{
    #region 单例模式
    /// <summary>
    /// 存档管理器的全局实例
    /// 确保整个游戏中只有一个存档管理器
    /// </summary>
    public static SaveManager instance;
    #endregion

    #region 核心组件
    /// <summary>
    /// 文件数据处理器
    /// 负责实际的文件读写操作和数据加密
    /// </summary>
    private FileDataHandler dataHandler;
    
    /// <summary>
    /// 当前的游戏数据
    /// 包含所有需要保存的游戏状态信息
    /// </summary>
    private GameData gameData;
    
    /// <summary>
    /// 所有可保存对象的列表
    /// 自动收集场景中所有实现ISaveable接口的对象
    /// </summary>
    private List<ISaveable> allSaveables;
    #endregion

    #region 配置参数
    [Header("存档配置")]
    /// <summary>
    /// 存档文件名
    /// 保存到本地的文件名称，包含文件扩展名
    /// </summary>
    [SerializeField] private string fileName = "unityalexdev.json";
    
    /// <summary>
    /// 数据加密开关
    /// 是否对存档数据进行加密保护
    /// </summary>
    [SerializeField] private bool encryptData = true;
    #endregion

    /// <summary>
    /// 单例模式初始化
    /// 确保只有一个存档管理器实例存在
    /// </summary>
    private void Awake()
    {
        // 设置单例实例
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 存档系统启动协程
    /// 初始化文件处理器，收集可保存对象，然后加载游戏数据
    /// 使用协程确保所有对象都已正确初始化
    /// </summary>
    private IEnumerator Start()
    {
        // 输出持久化数据路径，便于调试
        Debug.Log("Save path: " + Application.persistentDataPath);
        
        // 初始化文件数据处理器
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);
        
        // 收集所有可保存的对象
        allSaveables = FindISaveables();

        // 等待一小段时间确保所有对象都已初始化完毕
        //yield return new WaitForSeconds(.01f);
        yield return null;

        // 加载游戏数据
        LoadGame();
    }

    /// <summary>
    /// 加载游戏数据
    /// 从文件中读取存档数据，如果没有存档则创建新的游戏数据
    /// 然后通知所有可保存对象加载它们的数据
    /// </summary>
    public void LoadGame()
    {
        // 尝试从文件加载游戏数据
        gameData = dataHandler.LoadData();

        // 如果没有找到存档文件，创建新的游戏数据
        if (gameData == null)
        {
            Debug.Log("No save data found, creating new save!");
            gameData = new GameData();
            return;
        }

        Debug.Log("Save data loaded successfully!");

        // 通知所有可保存对象加载它们的数据
        foreach (var saveable in allSaveables)
            saveable.LoadData(gameData);
    }

    /// <summary>
    /// 保存游戏数据
    /// 收集所有可保存对象的当前状态并写入文件
    /// 可以主动调用进行手动存档
    /// </summary>
    public void SaveGame()
    {
        Debug.Log("Saving game data...");

        // 通知所有可保存对象保存它们的数据
        foreach (var saveable in allSaveables)
            saveable.SaveData(ref gameData);

        // 将数据写入文件
        dataHandler.SaveData(gameData);
        
        Debug.Log("Game data saved successfully!");
    }

    /// <summary>
    /// 获取当前游戏数据
    /// 提供对当前游戏数据的只读访问
    /// </summary>
    /// <returns>当前的游戏数据对象</returns>
    public GameData GetGameData() => gameData;

    /// <summary>
    /// 删除存档数据
    /// 删除存档文件，用于重置游戏进度
    /// 使用ContextMenu特性可以在Inspector中右键调用
    /// </summary>
    [ContextMenu("*** Delete save data ***")]
    public void DeleteSaveData()
    {
        Debug.Log("Deleting save data...");
        
        // 重新初始化数据处理器确保路径正确
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, encryptData);
        
        // 删除存档文件
        dataHandler.Delete();

        LoadGame(); // 重新加载游戏数据，创建新的存档

        Debug.Log("Save data deleted!");
    }

    /// <summary>
    /// 应用程序退出时自动保存
    /// 确保玩家的进度不会丢失
    /// </summary>
    private void OnApplicationQuit()
    {
        Debug.Log("Application quitting, auto-saving...");
        SaveGame();
    }

    /// <summary>
    /// 查找所有可保存对象
    /// 在场景中搜索所有实现ISaveable接口的MonoBehaviour组件
    /// 包括非激活的对象，确保不遗漏任何可保存数据
    /// </summary>
    /// <returns>所有可保存对象的列表</returns>
    private List<ISaveable> FindISaveables()
    {
        // 查找场景中所有MonoBehaviour（包括非激活的）
        // 然后筛选出实现了ISaveable接口的对象
        var saveables = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .OfType<ISaveable>()
            .ToList();

        Debug.Log($"Found {saveables.Count} saveable objects in the scene");
        
        return saveables;
    }
    
    /// <summary>
    /// 应用程序焦点改变时的处理
    /// 当应用失去焦点时自动保存，防止意外关闭导致数据丢失
    /// </summary>
    /// <param name="hasFocus">应用是否获得焦点</param>
    private void OnApplicationFocus(bool hasFocus)
    {
        // 当应用失去焦点时自动保存
        if (!hasFocus)
        {
            Debug.Log("Application lost focus, auto-saving...");
            SaveGame();
        }
    }
}
