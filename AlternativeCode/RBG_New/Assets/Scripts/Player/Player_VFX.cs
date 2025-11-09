using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_VFX : Entity_VFX
{
    #region 冲刺残影特效配置
    [Header("冲刺残影特效配置")]
    /// <summary>
    /// 残影生成间隔时间
    /// 控制残影生成的频率，值越小残影越密集
    /// 范围：0.1秒 到 0.5秒
    /// 推荐值：0.15秒
    /// </summary>
    [Range(0.1f, 0.5f)]
    [SerializeField]
    private float imageDashVFXInterval_ = 0.15f;

    /// <summary>
    /// 残影预制体
    /// 用于生成冲刺残影的GameObject模板
    /// 预制体应包含SpriteRenderer组件用于显示角色精灵
    /// </summary>
    [SerializeField]
    private GameObject imageDashPrefab_;

    /// <summary>
    /// 残影生成协程引用
    /// 用于管理和停止残影生成过程
    /// 确保同一时间只有一个残影协程在运行
    /// </summary>
    private Coroutine imageDashCo;
    #endregion

    #region 元素附魔特效预制体
    [Header("元素附魔特效预制体")]
    /// <summary>
    /// 火焰剑刃特效预制体
    /// 激活火焰附魔时在武器上显示的火焰效果
    /// 与Blade_Fire技能配合使用
    /// </summary>
    [SerializeField]
    private GameObject fireBladePrefab_;

    /// <summary>
    /// 冰霜剑刃特效预制体
    /// 激活冰霜附魔时在武器上显示的冰霜效果
    /// 与Blade_Ice技能配合使用
    /// </summary>
    [SerializeField]
    private GameObject iceBladePrefab_;
    #endregion

    #region 冲刺残影效果系统

    /// <summary>
    /// 执行残影回声效果
    /// 在指定持续时间内按间隔生成角色残影
    /// 通常在玩家使用冲刺技能时调用
    /// 如果已有残影效果在运行，会先停止旧的再启动新的
    /// </summary>
    /// <param name="duration">残影效果的持续时间（秒）</param>
    /// <example>
    /// // 在冲刺状态中调用
    /// playerVFX.DoImageEchoEffect(dashDuration);
    /// </example>
    public void DoImageEchoEffect(float duration)
    {
        // 停止之前的残影协程（如果存在）
        if (imageDashCo != null)
        {
            StopCoroutine(imageDashCo);
        }

        // 启动新的残影协程
        imageDashCo = StartCoroutine(ImageDashCo(duration));
    }

    /// <summary>
    /// 残影生成协程实现
    /// 在指定时间内按固定间隔持续生成残影
    /// 每次生成残影后等待指定间隔，然后继续生成下一个
    /// </summary>
    /// <param name="duration">持续时间（秒）</param>
    /// <returns>协程迭代器</returns>
    private IEnumerator ImageDashCo(float duration)
    {
        float timeTracker = 0;

        // 在持续时间内循环生成残影
        while (timeTracker < duration)
        {
            // 生成一个残影
            CreateImageShadow();

            // 等待指定间隔
            yield return new WaitForSeconds(imageDashVFXInterval_);

            // 累加已经过的时间
            timeTracker += imageDashVFXInterval_;
        }
    }

    /// <summary>
    /// 创建单个残影实例
    /// 在玩家当前位置实例化残影预制体
    /// 并将残影的精灵设置为玩家当前的精灵图像
    /// 残影对象通常包含淡出和自动销毁的脚本
    /// </summary>
    /// <remarks>
    /// 残影效果的实现要点：
    /// 1. 在当前位置和朝向生成残影
    /// 2. 复制玩家当前的精灵图像
    /// 3. 残影预制体应有淡出动画
    /// 4. 残影应在一定时间后自动销毁
    /// </remarks>
    private void CreateImageShadow()
    {
        // 在玩家位置实例化残影
        GameObject imageShadow = Instantiate(
            imageDashPrefab_,
            transform.position,
            transform.rotation
        );

        // 将残影的精灵设置为玩家当前精灵
        // GetComponentInChildren用于支持子对象中的SpriteRenderer
        imageShadow.GetComponentInChildren<SpriteRenderer>().sprite = spriteRenderer_.sprite;
    }

    #endregion

    #region 元素附魔特效管理

    // TODO: 实现元素附魔特效管理
    // 未来可以添加以下功能：

    /// <summary>
    /// 激活火焰剑刃特效
    /// 在武器上显示火焰燃烧效果
    /// </summary>
    /// <example>
    /// public void ActivateFireBladeVFX()
    /// {
    ///     if (fireBladePrefab_ != null)
    ///     {
    ///         // 实例化火焰特效到武器位置
    ///         // 作为武器的子对象，跟随武器移动
    ///     }
    /// }
    /// </example>

    /// <summary>
    /// 激活冰霜剑刃特效
    /// 在武器上显示冰霜寒气效果
    /// </summary>
    /// <example>
    /// public void ActivateIceBladeVFX()
    /// {
    ///     if (iceBladePrefab_ != null)
    ///     {
    ///         // 实例化冰霜特效到武器位置
    ///         // 作为武器的子对象，跟随武器移动
    ///     }
    /// }
    /// </example>

    /// <summary>
    /// 停用所有元素附魔特效
    /// 清除当前激活的附魔视觉效果
    /// </summary>
    /// <example>
    /// public void DeactivateAllEnchantVFX()
    /// {
    ///     // 销毁或停用所有附魔特效对象
    /// }
    /// </example>

    #endregion

    #region 扩展功能建议

    // 以下是可以扩展的功能建议：

    // 1. 技能释放特效
    //    - 冲刺启动特效
    //    - 跳跃攻击落地特效
    //    - 弹反成功特效

    // 2. 状态指示特效
    //    - 无敌状态闪烁
    //    - 低血量警告特效
    //    - 技能冷却完成提示

    // 3. 环境交互特效
    //    - 脚步灰尘
    //    - 着陆冲击波
    //    - 墙滑粒子效果

    // 4. 战斗特效增强
    //    - 连击段数特效
    //    - 暴击特效
    //    - 击败敌人特效

    #endregion
}
