using UnityEngine;

/// <summary>
/// 迷你生命值条UI组件
/// 管理实体头顶的小型生命值显示条，确保UI元素始终保持正确的方向
/// 监听实体的翻转事件，当实体翻转时重置UI的旋转以保持可读性
/// 通常作为实体的子对象存在，跟随实体移动并显示生命值信息
/// </summary>
public class UI_MiniHealthBar : MonoBehaviour
{
    /// <summary>
    /// 父级实体引用
    /// 用于监听实体的翻转事件和获取生命值等信息
    /// 通过GetComponentInParent自动获取，确保UI与对应实体关联
    /// </summary>
    private Entity entity_;

    /// <summary>
    /// 组件初始化
    /// 从父对象层次中获取Entity组件的引用
    /// 这样设计允许UI组件作为实体的子对象灵活放置
    /// </summary>
    private void Awake()
    {
        entity_ = GetComponentInParent<Entity>();
    }

    /// <summary>
    /// 启用时订阅事件
    /// 当UI组件激活时，订阅实体的翻转事件
    /// 确保UI能够响应实体的方向变化
    /// </summary>
    private void OnEnable()
    {
        entity_.OnFlipped += HandleFlip;
    }

    /// <summary>
    /// 禁用时取消订阅事件
    /// 当UI组件失活时，取消订阅实体的翻转事件
    /// 防止内存泄漏和无效的事件调用
    /// </summary>
    private void OnDisable()
    {
        entity_.OnFlipped -= HandleFlip;
    }

    /// <summary>
    /// 处理实体翻转事件
    /// 当实体发生翻转时，重置UI的旋转为默认方向
    /// 确保生命值条等UI元素始终保持正确的朝向，便于玩家查看
    /// 使用lambda表达式简化代码，将旋转重置为无旋转状态
    /// </summary>
    private void HandleFlip() => transform.rotation = Quaternion.identity;
}
