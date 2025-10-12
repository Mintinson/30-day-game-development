using UnityEngine;

/// <summary>
/// 视差背景管理器
/// 管理多层视差滚动背景效果，根据摄像机移动创建景深感
/// 每个背景层都有不同的移动倍率，模拟远近不同的视觉效果
/// 自动处理背景的循环重复，确保无缝滚动
/// </summary>
public class ParallelBackground : MonoBehaviour
{
    /// <summary>
    /// 视差背景层数组
    /// 包含所有参与视差效果的背景层
    /// 每层可以设置不同的移动倍率和循环参数
    /// </summary>
    [SerializeField] private ParallelLayer[] parallelLayers_;

    /// <summary>
    /// 主摄像机引用
    /// 用于获取摄像机位置变化，驱动背景移动
    /// </summary>
    private Camera mainCamera_;

    /// <summary>
    /// 上一帧摄像机X位置
    /// 用于计算摄像机的移动偏移量
    /// </summary>
    private float lastCameraPositionX_;
    private float lastCameraPositionY_;

    /// <summary>
    /// 摄像机可视宽度
    /// 基于摄像机的正交尺寸和宽高比计算得出
    /// 用于背景循环的边界检测
    /// </summary>
    private float cameraWidth_;

    /// <summary>
    /// 初始化视差背景系统
    /// 获取摄像机引用，计算摄像机宽度，初始化背景层
    /// </summary>
    void Awake()
    {
        mainCamera_ = Camera.main;
        lastCameraPositionX_ = mainCamera_.transform.position.x;
        lastCameraPositionY_ = mainCamera_.transform.position.y;

        // 计算摄像机可视宽度：正交尺寸 × 宽高比 × 2
        cameraWidth_ = mainCamera_.orthographicSize * mainCamera_.aspect * 2;

        // 获取所有背景层的图片宽度信息
        getAllBackgroundWidth();
        Debug.Log("CamerWidth = " + cameraWidth_);
    }

    /// <summary>
    /// 固定更新 - 视差背景更新
    /// 在固定时间间隔内更新，确保平滑的背景移动效果
    /// 计算摄像机移动偏移，更新所有背景层的位置和循环
    /// </summary>
    void FixedUpdate()
    {
        // 计算摄像机在这一帧的移动偏移
        float currentCameraPositionX = mainCamera_.transform.position.x;
        float offset = currentCameraPositionX - lastCameraPositionX_;
        lastCameraPositionX_ = currentCameraPositionX;

        float currentCameraPositionY = mainCamera_.transform.position.y;
        float offsety = currentCameraPositionY - lastCameraPositionY_;
        lastCameraPositionY_ = currentCameraPositionY;

        // 计算摄像机的可视边界
        float cameraLeftEdge = currentCameraPositionX - cameraWidth_ / 2;
        float cameraRightEdge = currentCameraPositionX + cameraWidth_ / 2;

        // 更新所有背景层
        foreach (ParallelLayer layer in parallelLayers_)
        {
            layer.Move(offset);  // 根据倍率移动背景层
            layer.MoveY(offsety);
            layer.loopBackground(cameraLeftEdge, cameraRightEdge);  // 处理背景循环
        }
    }

    /// <summary>
    /// 获取所有背景层的图片宽度
    /// 初始化时调用，让每个背景层计算其图片的实际宽度
    /// 这些宽度信息用于后续的循环计算
    /// </summary>
    void getAllBackgroundWidth()
    {
        foreach (ParallelLayer layer in parallelLayers_)
        {
            layer.GetImageWidth();
        }
    }
}
