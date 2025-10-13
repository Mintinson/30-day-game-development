using UnityEngine;

/// <summary>
/// 定义节点连接方向的枚举。
/// 包含无、上下左右以及四个斜向。
/// </summary>
public enum NodeDirType
{
    None,
    Up,
    Down,
    Left,
    Right,
    UpLeft,
    UpRight,
    DownLeft,
    DownRight,
}

/// <summary>
/// UI 树形结构的连接线。
/// 这个组件负责在视觉上呈现一条从父节点到子节点的线。
/// </summary>
public class UI_TreeConnection : MonoBehaviour
{
    // 连接线的根节点。通过旋转这个对象来控制整条线的方向。
    [SerializeField]
    private RectTransform connectionPoint_;

    // 代表连接线长度的UI元素。通过改变它的 sizeDelta.x (宽度) 来控制线的长短。
    [SerializeField]
    private RectTransform connectionLength_;

    // 位于连接线末端的一个空UI对象，作为一个“标记点”。
    // 用它的世界坐标来计算子节点应该被放置的位置。
    [SerializeField]
    private RectTransform childNodeConnectionPoint_;

    /// <summary>
    /// 根据给定的方向和长度，直接设置连接线的外观。
    /// </summary>
    /// <param name="direction">目标方向</param>
    /// <param name="length">目标长度</param>
    internal void DirectConnection(NodeDirType direction, float length)
    {
        bool shouldBeActive = direction != NodeDirType.None;
        float finalLength = shouldBeActive ? length : 0f;
        float angle = GetDirectionAngle(direction);
        // 设置根节点的Z轴旋转，从而让整条线指向目标方向。
        connectionPoint_.localRotation = Quaternion.Euler(0f, 0f, angle);
        // 设置长度元素的宽度，从而让线达到目标长度。
        connectionLength_.sizeDelta = new Vector2(finalLength, connectionLength_.sizeDelta.y);
    }

    // Start is called before the first frame update
    void Start() { }

    // Update is called once per frame
    void Update() { }

    /// <summary>
    /// 获取连接线末端标记点的局部坐标。
    /// 这个坐标是子节点应该放置的位置。
    /// </summary>
    /// <param name="rect_">父节点的 RectTransform，用于坐标转换的参考系。</param>
    /// <returns>相对于父节点的局部二维坐标</returns>
    public Vector2 GetConnectionPoint(RectTransform rect_)
    {
        // RectTransformUtility.ScreenPointToLocalPointInRectangle 是一个强大的Unity UI工具函数。
        // 它能将一个屏幕空间点（这里是末端标记点的世界坐标 childNodeConnectionPoint_.position）
        // 转换成另一个 RectTransform（这里是父节点的父级 rect_.parent）的局部空间坐标。
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect_.parent as RectTransform, // 坐标转换的目标参考系
            childNodeConnectionPoint_.position, // 要转换的点（世界坐标）
            null, // 使用的相机（对于 Screen Space - Overlay 画布，传 null 即可）
            out Vector2 localPoint // 输出转换后的局部坐标
        );
        return localPoint;
    }

    private float GetDirectionAngle(NodeDirType direction)
    {
        return direction switch
        {
            NodeDirType.Up => 90f,
            NodeDirType.Down => 270f,
            NodeDirType.Left => 180f,
            NodeDirType.Right => 0f,
            NodeDirType.UpLeft => 135f,
            NodeDirType.UpRight => 45f,
            NodeDirType.DownLeft => 225f,
            NodeDirType.DownRight => 315f,
            _ => 0f,
        };
    }
}
