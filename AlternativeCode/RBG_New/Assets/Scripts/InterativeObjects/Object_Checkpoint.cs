using TMPro;
using UnityEngine;

/// <summary>
/// 检查点对象
/// 实现ISaveable接口的交互式检查点系统
/// 负责管理玩家的重生点设置和检查点的激活状态
/// 支持存档系统，能够保存和恢复检查点的激活状态
/// 当玩家触碰时自动设置为当前重生点并保存游戏进度
/// </summary>
public class Object_Checkpoint : MonoBehaviour, ISaveable
{
    #region 组件引用
    /// <summary>
    /// 场景中所有检查点对象的数组
    /// 用于在激活新检查点时关闭其他检查点的视觉效果
    /// </summary>
    private Object_Checkpoint[] allCheckpoints;
    
    /// <summary>
    /// 检查点的动画控制器
    /// 用于控制检查点激活/未激活状态的动画播放
    /// </summary>
    private Animator anim;

    [Header("开关音效")]
    public AudioClip checkpointsClip;
    private AudioSource audioSource;   // 用于播放音效的 AudioSource 组件

    public TextMeshProUGUI activationTextMeshPro; // 拖入你 Canvas 下创建好的 TMP 文本
    #endregion

    /// <summary>
    /// 检查点初始化
    /// 获取动画控制器组件和场景中所有检查点对象
    /// </summary>
    private void Awake()
    {
        // 获取子对象中的动画控制器组件
        anim = GetComponentInChildren<Animator>();
        
        // 查找场景中所有的检查点对象
        allCheckpoints = FindObjectsByType<Object_Checkpoint>(FindObjectsSortMode.None);

        // 获取或添加一个 AudioSource 组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 设置为 2D 音效，不循环，不自动播放
        audioSource.spatialBlend = 0; // 2D 音频
        audioSource.loop = false;
        audioSource.playOnAwake = false;
    }

    /// <summary>
    /// 激活或关闭检查点
    /// 控制检查点的视觉状态，通过动画表现激活/未激活状态
    /// </summary>
    /// <param name="activate">true激活检查点，false关闭检查点</param>
    public void ActivateCheckpoint(bool activate)
    {
        // 如果动画控制器存在，则设置激活状态的动画参数
        if (anim != null)
            anim.SetBool("isActive", activate);
    }

    /// <summary>
    /// 碰撞触发器事件处理
    /// 当玩家进入检查点的触发器范围时调用
    /// 关闭所有其他检查点，激活当前检查点，并保存游戏进度
    /// </summary>
    /// <param name="collision">进入触发器的碰撞体</param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 检查是否是玩家触发（可以根据标签或组件进行更精确的判断）
        if (!collision.CompareTag("Player")) return; // 可以添加这行进行玩家检测

        // 关闭所有检查点的激活状态
        foreach (var point in allCheckpoints)
            point.ActivateCheckpoint(false);

        // 将当前检查点位置保存到游戏数据中
        SaveManager.instance.GetGameData().savedCheckpoint = transform.position;
        
        // 激活当前检查点的视觉效果
        ActivateCheckpoint(true);

        // 可以在这里添加音效播放
        // AudioManager.instance?.PlayCheckpointSound();
        if (checkpointsClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(checkpointsClip);
        }

        // 显示 TMP 文本提示（Inspector 拖入的那个）
        if (activationTextMeshPro != null)
        {
            activationTextMeshPro.gameObject.SetActive(true);      // 显示

            // 2 秒后隐藏
            Invoke(nameof(HideActivationText), 2f);
        }
        Debug.Log($"Checkpoint activated at position: {transform.position}");
    }

    void HideActivationText()
    {
        if (activationTextMeshPro != null)
        {
            activationTextMeshPro.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 加载存档数据
    /// 从游戏数据中读取检查点状态，如果是保存的检查点则激活并传送玩家
    /// </summary>
    /// <param name="data">包含存档信息的游戏数据</param>
    public void LoadData(GameData data)
    {
        // 检查当前检查点是否是保存的检查点
        // 通过比较位置坐标判断（使用Vector3的等号运算符）
        bool active = data.savedCheckpoint == transform.position;
        
        // 设置检查点的激活状态
        ActivateCheckpoint(active);

        // 如果这是激活的检查点，将玩家传送到此位置
        if (active && Player.instance != null)
        {
            Player.instance.TeleportPlayer(transform.position);
            Debug.Log($"Player teleported to checkpoint: {transform.position}");
        }
    }

    /// <summary>
    /// 保存数据到存档
    /// 检查点本身不需要主动保存数据，因为位置信息在触发时已经保存
    /// 这个方法保持空实现以满足ISaveable接口要求
    /// </summary>
    /// <param name="data">用于保存数据的游戏数据对象</param>
    public void SaveData(ref GameData data)
    {
        // 检查点的数据在OnTriggerEnter2D中已经保存
        // 这里不需要额外的保存逻辑
    }

    /// <summary>
    /// 在Scene视图中绘制检查点范围
    /// 显示触发器的范围，便于关卡设计和调试
    /// </summary>
    private void OnDrawGizmos()
    {
        // 绘制检查点的触发范围
        Gizmos.color = Color.green;
        var collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            Gizmos.DrawWireCube(transform.position, collider.bounds.size);
        }
        
        // 绘制检查点图标
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
