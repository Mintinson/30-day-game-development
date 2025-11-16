using System;
using UnityEngine;

/// <summary>
/// 用于存储单个连接的详细信息。
/// 这个类是可序列化的，意味着它的公共字段可以在 Unity Inspector 中显示和编辑。
/// </summary>
[Serializable]
public class UI_TreeConnectionDetails
{
    // 对子节点的 UI_TreeConnectionHandler 组件的引用。
    // 你需要从 Inspector 面板中把子节点对象拖拽到这里。
    public UI_TreeConnectionHandler childNode;

    // 连接线的方向，使用 NodeDirType 枚举来定义（例如：上、下、左、右等）。
    public NodeDirType direction;

    // 连接线的长度。
    // Range 属性使得这个字段在 Inspector 中显示为一个滑块，方便调节。
    [Range(100f, 350f)]
    public float length;
}

/// <summary>
/// UI 树形结构的节点处理器。
/// 这个组件负责管理一个节点及其到所有子节点的连接。
/// [ExecuteAlways] 属性让此脚本在编辑器模式下也能运行 Update/LateUpdate。
/// </summary>
[ExecuteAlways]
public class UI_TreeConnectionHandler : MonoBehaviour
{
    // 对自身 RectTransform 组件的缓存引用，用于位置操作。
    private RectTransform rect_ => GetComponent<RectTransform>();

    // 连接信息的数组。存储了所有从当前节点出发的连接的详细设置（子节点、方向、长度）。
    // 这个数组的内容需要在 Unity Inspector 中进行配置。
    [SerializeField]
    private UI_TreeConnectionDetails[] connectionDetails_;

    // 对实际的“连接线”UI对象的引用数组。
    // connectionDetails_ 中的每个元素都对应这里的'一个连接线'对象。
    [SerializeField]
    private UI_TreeConnection[] connections_;

    /// <summary>
    /// 脏标记
    /// 当Inspector中的值发生变化时设置为true
    /// 用于控制何时执行连接更新，避免不必要的性能消耗
    /// </summary>
    private bool isDirty_ = false;

    /// <summary>
    /// Unity 编辑器回调方法
    /// 当脚本被加载或 Inspector 中的值被修改时调用
    /// 设置脏标记，延迟到LateUpdate中执行更新以提高性能
    /// </summary>
    private void OnValidate()
    {
        // 设置脏标记，实际更新延迟到LateUpdate中执行
        // 这样可以避免在Inspector编辑时的频繁更新
        isDirty_ = true;
    }

    /// <summary>
    /// 延迟更新方法
    /// 在每帧的最后执行，用于处理UI布局更新
    /// 只有在标记为脏时才执行更新，优化性能
    /// </summary>
    private void LateUpdate()
    {
        // 只有在编辑器中并且标记位为 true 时才执行更新
        // Application.isPlaying 检查可以防止在运行时重复执行不必要的更新
        if (isDirty_)
        {
            // 处理数组为空的情况
            if (connectionDetails_.Length == 0 || connections_.Length == 0)
            {
                isDirty_ = false;
                UpdateAllConnections();
                return;
            }

            // 安全检查：确保两个数组长度一致
            if (connectionDetails_.Length != connections_.Length)
            {
                Debug.LogWarning($"[{gameObject.name}] Connection details length ({connectionDetails_.Length}) " +
                               $"does not match connections length ({connections_.Length}).");
                // 即使配置错误，也要重置标记，避免反复打印警告
                isDirty_ = false;
                return;
            }

            // 执行连接更新
            UpdateAllConnections();

            // 更新完成后，重置标记位，等待下一次更改
            isDirty_ = false;
        }
    }

    /// <summary>
    /// 更新所有连接线和子节点位置的核心方法
    /// 首先隐藏所有子连接，然后根据配置重新显示和定位指定的连接
    /// 确保UI树形结构的正确显示和布局
    /// </summary>
    public void UpdateConnections()
    {
        var allChildConnections = GetComponentsInChildren<UI_TreeConnection>(true);

        // 先将它们全部隐藏。
        // 这样可以确保任何未在 connections_ 数组中指定的“幽灵”连接线都不会显示。
        foreach (var conn in allChildConnections)
        {
            conn.DirectConnection(NodeDirType.None, 0);
        }

        for (int i = 0; i < connections_.Length; i++)
        {
            var detail = connectionDetails_[i];
            var conn = connections_[i];
            // 防止在某些情况下引用为空
            if (detail == null || conn == null || detail.childNode == null)
                continue;

            // 1. 指示连接线对象根据指定方向和长度来更新自己的外观（旋转和大小）。
            conn.DirectConnection(detail.direction, detail.length);
            // 2. 从连接线对象获取其末端的精确位置坐标（这个坐标是相对于父节点的局部坐标）。
            Vector2 targetConnection = conn.GetConnectionPoint(rect_);
            // 3. 指示对应的子节点移动到刚刚获取到的目标位置。
            detail?.childNode.SetPosition(targetConnection);


            // 再调整渲染顺序
            detail.childNode.transform.SetAsLastSibling();
            //detail.childNode.transform.SetAsLastSibling();
        }
    }

    /// <summary>
    /// 递归更新所有连接
    /// 更新当前节点的连接，然后递归更新所有子节点的连接
    /// 用于一次性更新整个树形结构
    /// </summary>
    public void UpdateAllConnections()
    {
        // 先更新当前节点的连接
        UpdateConnections();
        
        // 递归更新所有子节点的连接
        foreach (var detail in connectionDetails_)
        {
            detail?.childNode?.UpdateAllConnections();
        }
    }

    /// <summary>
    /// 公共方法，用于设置此节点的位置。
    /// 通常由父节点在布局时调用。
    /// </summary>
    /// <param name="position">目标位置（锚定位置）</param>
    public void SetPosition(Vector2 position) => rect_.anchoredPosition = position;

    /// <summary>
    /// Unity初始化方法
    /// 游戏开始时调用，预留用于运行时初始化逻辑
    /// </summary>
    void Start() 
    {
        // 预留用于运行时初始化
    }

    // Unity每帧更新方法 - 当前不需要使用
    //void Update() { }
}
