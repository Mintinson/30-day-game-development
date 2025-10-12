using System;
using UnityEngine;

/// <summary>
/// 视差背景层
/// 表示视差背景系统中的单个背景层
/// 每个层都有独立的移动倍率和循环逻辑
/// 通过移动倍率的差异创建视差效果，实现景深感
/// </summary>
[Serializable]
public class ParallelLayer
{
    /// <summary>
    /// 背景层Transform引用
    /// 指向背景精灵的Transform组件，用于控制位置
    /// </summary>
    [SerializeField] private Transform transform_;

    /// <summary>
    /// 移动倍率
    /// 控制背景层相对于摄像机移动的速度比例
    /// 值越小表示层距离越远，移动越慢；值越大表示距离越近，移动越快
    /// 通常远景层使用0.1-0.5，近景层使用0.8-1.0
    /// </summary>
    [SerializeField] private float multiplier_;

    /// <summary>
    /// 图片宽度偏移量
    /// 用于微调背景循环的边界检测
    /// 可以解决背景拼接时的细微间隙问题
    /// </summary>
    [SerializeField] private float imageWidthOffset_;

    /// <summary>
    /// 背景图片的实际宽度
    /// 通过SpriteRenderer获取的图片实际宽度
    /// 用于计算背景循环的位置
    /// </summary>
    private float imageWidth_;

    /// <summary>
    /// 获取背景图片宽度
    /// 从SpriteRenderer组件获取背景精灵的实际渲染宽度
    /// 在初始化时调用，为循环计算提供基础数据
    /// </summary>
    public void GetImageWidth()
    {
        imageWidth_ = transform_.GetComponent<SpriteRenderer>().bounds.size.x;
    }

    /// <summary>
    /// 移动背景层
    /// 根据摄像机的移动偏移和层的移动倍率来移动背景
    /// 实现视差效果的核心方法
    /// </summary>
    /// <param name="xOffset">摄像机在X轴上的移动偏移量</param>
    public void Move(float xOffset)
    {
        // 根据移动倍率计算实际移动距离
        transform_.position += Vector3.right * (xOffset * multiplier_);
    }

    public void MoveY(float yOffset)
    {
        // 根据移动倍率计算实际移动距离
        transform_.position += Vector3.up * (yOffset);
    }
    /// <summary>
    /// 背景循环处理
    /// 当背景层移出摄像机可视范围时，将其移动到另一端实现无缝循环
    /// 检测背景的左右边界，在适当时机进行位置重置
    /// </summary>
    /// <param name="cameraLeftEdge">摄像机可视区域的左边界</param>
    /// <param name="camerRightEdge">摄像机可视区域的右边界</param>
    public void loopBackground(float cameraLeftEdge, float camerRightEdge)
    {
        // 计算背景图片的实际边界（考虑偏移量）
        float imageRight = transform_.position.x + imageWidth_ / 2 - imageWidthOffset_;
        float imageLeft = transform_.position.x - imageWidth_ / 2 + imageWidthOffset_;

        // 如果背景完全移出左边界，将其移动到右侧
        if (imageRight < cameraLeftEdge)
            transform_.position += Vector3.right * imageWidth_;
        // 如果背景完全移出右边界，将其移动到左侧
        else if (imageLeft > camerRightEdge)
            transform_.position += Vector3.left * imageWidth_;
    }
}
