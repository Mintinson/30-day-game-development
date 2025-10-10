using UnityEngine;

/// <summary>
/// 敌人视觉效果管理器
/// 继承自Entity_VFX，专门处理敌人特有的视觉效果
/// 扩展了基础视觉效果系统，添加了敌人专属的UI和特效功能
/// 主要用于敌人攻击预警、状态指示等玩家交互相关的视觉反馈
/// </summary>
public class Enemy_VFX : Entity_VFX
{
    #region 反击窗口配置
    [Header("反击窗口配置")]
    /// <summary>
    /// 攻击警告UI对象
    /// 在敌人准备攻击时显示的视觉警告指示器
    /// 为玩家提供反应时间，增强游戏的公平性和可读性
    /// 通常是一个感叹号、红色光晕或其他明显的视觉提示
    /// </summary>
    [SerializeField]
    private GameObject attackAlert_;
    #endregion

    /// <summary>
    /// 设置攻击警告显示状态
    /// 控制攻击警告UI的显示和隐藏
    /// 通常在敌人进入攻击状态前显示，攻击完成后隐藏
    /// 为玩家提供视觉预警，使玩家能够准备反击或躲避
    /// </summary>
    /// <param name="value">true显示警告，false隐藏警告</param>
    public void SetAttackAlert(bool value)
    {
        // 安全检查：确保警告对象存在
        if (attackAlert_ == null)
            return;
            
        // 设置警告UI的激活状态
        attackAlert_.SetActive(value);
    }
    
    // TODO: 未来可扩展的敌人特效功能
    // public void PlayDeathExplosion()      // 播放死亡爆炸特效
    // public void ShowDamageNumber(int damage)  // 显示伤害数字
    // public void PlayElementalEffect(ElementType type)  // 播放元素特效
    // public void SetShieldEffect(bool active)  // 设置护盾特效
}
