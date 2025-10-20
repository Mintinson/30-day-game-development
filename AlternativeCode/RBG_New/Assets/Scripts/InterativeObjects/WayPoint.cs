using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 路径点（传送点）
/// 用于场景间传送的交互式对象
/// 支持进入点和退出点的配对连接，实现场景切换功能
/// 自动保存游戏进度并防止重复触发
/// </summary>
public class WayPoint : MonoBehaviour
{
    #region 传送配置
    [Header("传送设置")]
    /// <summary>
    /// 目标场景名称
    /// 触发传送时要加载的场景名称，必须在Build Settings中注册
    /// </summary>
    [SerializeField]
    private string transferToScene_;

    [Space]
    /// <summary>
    /// 路径点类型
    /// 定义当前路径点的功能类型（进入点或退出点）
    /// </summary>
    [SerializeField]
    private RespawnType waypointType_;

    /// <summary>
    /// 连接的路径点类型
    /// 自动根据当前类型设置对应的连接点类型
    /// 进入点对应退出点，退出点对应进入点
    /// </summary>
    [SerializeField]
    private RespawnType connectedWaypoint_;

    [SerializeField]
    private Transform respawnPoint_;

    /// <summary>
    /// 是否可以被触发
    /// 防止玩家在传送后立即重复触发传送的标志
    /// </summary>
    [SerializeField]
    private bool canBeTriggered = true;
    #endregion

    /// <summary>
    /// 设置是否可以被触发
    /// 用于外部控制路径点的触发状态
    /// 通常在玩家传送后暂时禁用，防止重复触发
    /// </summary>
    /// <param name="value">true表示可以触发，false表示不可触发</param>
    public void SetCanBeTriggered(bool value) => canBeTriggered = value;

    /// <summary>
    /// 获取路径点类型
    /// 供外部系统查询当前路径点的类型（进入点或退出点）
    /// </summary>
    /// <returns>当前路径点的类型</returns>
    public RespawnType GetWaypointType() => waypointType_;

    /// <summary>
    /// 获取路径点的实际位置
    /// 如果设置了专门的重生点，返回重生点位置；否则返回路径点自身位置
    /// 用于精确控制玩家传送后的出现位置
    /// </summary>
    /// <returns>路径点的世界坐标位置</returns>
    public Vector3 GetPosition()
    {
        return respawnPoint_ == null ? transform.position : respawnPoint_.position;
    }

    /// <summary>
    /// 编辑器验证方法
    /// 在Inspector中修改属性时自动调用，用于自动设置相关属性
    /// 自动命名GameObject并设置连接的路径点类型
    /// </summary>
    private void OnValidate()
    {
        // 自动设置GameObject名称，格式：WayPoint_类型_目标场景
        gameObject.name = "WayPoint_" + waypointType_.ToString() + "_" + transferToScene_;

        // 自动设置连接的路径点类型
        if (waypointType_ == RespawnType.Enter)
        {
            connectedWaypoint_ = RespawnType.Exit; // 进入点连接退出点
        }

        if (waypointType_ == RespawnType.Exit)
        {
            connectedWaypoint_ = RespawnType.Enter; // 退出点连接进入点
        }
    }

    /// <summary>
    /// 触发器进入事件处理
    /// 当玩家进入传送点触发器时执行场景切换
    /// 先保存游戏进度，然后加载目标场景
    /// </summary>
    /// <param name="collision">进入触发器的碰撞体</param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 检查是否可以被触发，防止重复传送
        if (!canBeTriggered)
            return;

        // 检查是否是玩家触发（可以添加更严格的检查）
        // if (!collision.CompareTag("Player")) return;

        Debug.Log($"WayPoint triggered: {waypointType_} -> {transferToScene_}");

        // 在场景切换前保存游戏进度
        SaveManager.instance.SaveGame();

        // 可以在这里添加传送特效
        // EffectManager.instance?.PlayTeleportEffect();

        // 加载目标场景
        //SceneManager.LoadScene(transferToScene_);
        GameManager.instance.ChangeScene(transferToScene_, connectedWaypoint_);
    }

    /// <summary>
    /// 触发器退出事件处理
    /// 当玩家离开传送点触发器时重新启用触发功能
    /// 防止玩家在传送后立即重复传送
    /// </summary>
    /// <param name="collision">离开触发器的碰撞体</param>
    private void OnTriggerExit2D(Collider2D collision)
    {
        // 重新启用触发功能
        canBeTriggered = true;

        Debug.Log($"WayPoint can be triggered again: {waypointType_}");
    }

    /// <summary>
    /// 获取连接的路径点类型
    /// 供外部系统查询与此路径点配对的连接点类型
    /// </summary>
    /// <returns>连接的路径点类型</returns>
    public RespawnType GetConnectedWaypointType()
    {
        return connectedWaypoint_;
    }

    /// <summary>
    /// 获取目标场景名称
    /// 供外部系统查询传送的目标场景
    /// </summary>
    /// <returns>目标场景名称</returns>
    public string GetTargetScene()
    {
        return transferToScene_;
    }

    /// <summary>
    /// 在Scene视图中绘制路径点信息
    /// 显示传送范围和传送方向，便于关卡设计
    /// </summary>
    private void OnDrawGizmos()
    {
        // 绘制触发器范围
        Gizmos.color = waypointType_ == RespawnType.Enter ? Color.green : Color.red;
        var collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            Gizmos.DrawWireCube(transform.position, collider.bounds.size);
        }

        // 绘制路径点图标
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.8f);

        // 绘制传送方向指示
        if (waypointType_ == RespawnType.Enter)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, Vector3.up * 2f); // 向上箭头表示进入
        }
    }

    /// <summary>
    /// 在Scene视图中绘制文本标签
    /// 显示路径点类型和目标场景信息
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // 使用Handles可以绘制文本（需要UnityEditor命名空间）
#if UNITY_EDITOR
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 2f,
            $"{waypointType_}\n→ {transferToScene_}"
        );
#endif
    }
}
