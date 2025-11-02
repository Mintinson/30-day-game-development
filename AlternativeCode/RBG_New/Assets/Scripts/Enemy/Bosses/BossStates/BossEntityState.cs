/// <summary>
/// Boss实体状态基类
/// 继承自EnemyEntityState，为Boss状态提供专门的基础功能
/// 包含Boss特有的引用和通用方法，简化具体Boss状态的实现
/// 所有Boss状态都应继承此类而不是直接继承EnemyEntityState
/// </summary>
public class BossEntityState : EnemyEntityState
{
    /// <summary>
    /// Boss实例引用（属性方式）
    /// 使用lambda表达式提供便捷的Boss组件访问
    /// 自动将Enemy引用转换为Boss引用，避免重复类型转换
    /// </summary>
    protected Boss boss => enemy_ as Boss;

    /// <summary>
    /// Boss状态构造函数
    /// 初始化Boss状态的基本信息和引用
    /// 继承Enemy状态的所有功能并扩展Boss特有功能
    /// </summary>
    /// <param name="boss">Boss对象引用</param>
    /// <param name="stateMachine">状态机引用</param>
    /// <param name="animBoolName">对应的动画布尔参数名</param>
    public BossEntityState(Boss boss, StateMachine stateMachine, string animBoolName) 
        : base(boss, stateMachine, animBoolName)
    {
        // 基类构造函数已经设置了enemy_引用
        // boss属性通过类型转换自动提供Boss特有功能的访问
    }

    /// <summary>
    /// Boss状态更新
    /// 重写基类的Update方法，添加Boss状态的通用更新逻辑
    /// 子类可以继续重写此方法添加具体状态的更新逻辑
    /// </summary>
    public override void Update()
    {
        base.Update();
        
        // 在这里可以添加所有Boss状态共同的更新逻辑
        // 例如：特殊动画参数更新、Boss特有的物理检测等
    }

    /// <summary>
    /// 检查玩家是否有效
    /// Boss状态通用的玩家有效性检查方法
    /// </summary>
    /// <returns>玩家是否存在且有效</returns>
    protected bool IsPlayerValid()
    {
        return boss.playerTransform != null && boss.playerTransform.gameObject.activeInHierarchy;
    }

    /// <summary>
    /// 获取到玩家的距离
    /// Boss状态通用的距离计算方法
    /// </summary>
    /// <returns>到玩家的距离，玩家无效时返回最大值</returns>
    protected float GetDistanceToPlayer()
    {
        if (!IsPlayerValid())
            return float.MaxValue;
            
        return UnityEngine.Vector3.Distance(boss.transform.position, boss.playerTransform.position);
    }

    /// <summary>
    /// 获取到玩家的方向
    /// Boss状态通用的方向计算方法
    /// </summary>
    /// <returns>指向玩家的方向向量，玩家无效时返回零向量</returns>
    protected UnityEngine.Vector3 GetDirectionToPlayer()
    {
        if (!IsPlayerValid())
            return UnityEngine.Vector3.zero;
            
        return (boss.playerTransform.position - boss.transform.position).normalized;
    }

    /// <summary>
    /// 检查是否应该面向玩家
    /// 根据玩家位置判断Boss是否需要翻转
    /// </summary>
    /// <returns>true表示需要翻转方向</returns>
    protected bool ShouldFacePlayer()
    {
        if (!IsPlayerValid())
            return false;

        bool playerOnRight = boss.playerTransform.position.x > boss.transform.position.x;
        return (playerOnRight && !boss.faceRight_) || (!playerOnRight && boss.faceRight_);
    }

    /// <summary>
    /// 面向玩家
    /// 如果需要，调整Boss朝向以面对玩家
    /// </summary>
    protected void FacePlayer()
    {
        if (ShouldFacePlayer())
        {
            boss.Flip();
        }
    }
}