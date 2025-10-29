using UnityEngine;

/// <summary>
/// Boss攻击事件处理器
/// 继承自BasicAttackEvent，为Boss提供专门的攻击事件处理
/// 支持Boss的普通攻击和技能攻击的动画事件回调
/// 与Boss的状态机系统协作，确保攻击时机的准确性
/// 
/// Unity Inspector配置说明：
/// 1. 将此脚本作为子对象添加到Boss下
/// 2. 在Boss的Animator中设置动画事件，调用相应的方法：
///    - AttackHit: 普通攻击命中帧
///    - SkillHit: 技能攻击命中帧
///    - AttackEnd: 攻击结束帧
///    - SkillEnd: 技能结束帧
/// 3. 确保Boss有Entity_Combat组件用于处理伤害判定
/// </summary>
public class Boss_AttackEvent : BasicAttackEvent
{
    /// <summary>
    /// Boss引用
    /// 通过类型转换获取Boss特有功能的访问
    /// </summary>
    private Boss boss => entity_ as Boss;

    /// <summary>
    /// Boss战斗组件引用
    /// 直接获取战斗组件的引用，避免访问权限问题
    /// </summary>
    private Entity_Coombat bossEntityCombat;

    private Enemy_VFX enemyVFX_;

    /// <summary>
    /// Boss攻击事件组件初始化
    /// 重写基类的Awake方法，确保获取正确的组件引用
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        
        // 直接获取战斗组件引用
        bossEntityCombat = GetComponentInParent<Entity_Coombat>();

        enemyVFX_ = GetComponentInParent<Enemy_VFX>();

        // 验证是否正确获取了Boss组件
        if (boss == null)
        {
            Debug.LogError("Boss_AttackEvent: 未找到Boss组件！");
        }
    }

    /// <summary>
    /// Boss普通攻击命中事件
    /// 由动画事件在Boss普通攻击的命中帧调用
    /// 执行范围伤害判定，可能命中多个目标
    /// </summary>
    private void BossAttackHit()
    {
        if (bossEntityCombat == null)
        {
            Debug.LogWarning("Boss_AttackEvent: Entity_Combat组件未找到！");
            return;
        }

        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 普通攻击命中！");
        
        // 执行攻击判定
        bossEntityCombat.PerformAttack();
        
        // 可以在这里添加Boss特有的攻击效果
        PlayBossAttackEffects();
    }

    /// <summary>
    /// Boss技能命中事件
    /// 由动画事件在Boss技能攻击的命中帧调用
    /// 根据当前使用的技能类型执行不同的伤害判定
    /// </summary>
    private void BossSkillHit()
    {
        if (boss == null) return;

        Debug.Log($"{boss.GetBossName()} 技能攻击命中！");
        
        // 检查当前状态并执行相应的技能命中逻辑
        var currentState = GetCurrentBossState();
        
        if (currentState == "Skill1")
        {
            HandleSkill1Hit();
        }
        else if (currentState == "Skill2")
        {
            HandleSkill2Hit();
        }
        else if (currentState == "Skill3")
        {
            HandleSkill3Hit();
        }
        else
        {
            // 如果不是技能状态，执行普通攻击
            BossAttackHit();
        }
    }

    /// <summary>
    /// 获取当前Boss状态
    /// 通过动画参数判断当前状态
    /// </summary>
    /// <returns>当前状态的字符串标识</returns>
    private string GetCurrentBossState()
    {
        if (boss == null || boss.animator == null) return "Unknown";
        
        // 通过动画参数判断当前状态
        if (boss.animator.GetBool("isUsingSkill1"))
            return "Skill1";
        else if (boss.animator.GetBool("isUsingSkill2"))
            return "Skill2";
        else if (boss.animator.GetBool("isUsingSkill3"))
            return "Skill3";
        else
            return "Normal";
    }

    /// <summary>
    /// Boss攻击结束事件
    /// 由动画事件在Boss攻击动画结束时调用
    /// 通知状态机攻击动画已完成，可以进行状态转换
    /// </summary>
    private void BossAttackEnd()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 攻击结束");

        // 调用基类的攻击结束处理
        //entity_?.CurrentStateAnimationTrigger();
        AttackEnds();
        
    }

    /// <summary>
    /// Boss技能结束事件
    /// 由动画事件在Boss技能动画结束时调用
    /// 专门用于技能状态的动画事件处理
    /// </summary>
    private void BossSkillEnd()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 技能结束");
        
        // 通知状态机技能动画已完成
        entity_?.CurrentStateAnimationTrigger();
    }

    /// <summary>
    /// 处理技能1命中（波涛冲锋）
    /// 技能1在状态内部处理碰撞检测，这里可以添加额外效果
    /// </summary>
    private void HandleSkill1Hit()
    {
        Debug.Log($"{boss.GetBossName()} 波涛冲锋技能命中！");
        
        // 技能1的伤害判定在Boss_Skill1State中处理
        // 这里可以添加额外的视觉或音效
        PlaySkill1Effects();
    }

    /// <summary>
    /// 处理技能2命中（跳跃重击）
    /// 技能2在状态内部处理碰撞检测，这里可以添加额外效果
    /// </summary>
    private void HandleSkill2Hit()
    {
        Debug.Log($"{boss.GetBossName()} 跳跃重击技能命中！");
        
        // 技能2的伤害判定在Boss_Skill2State中处理
        // 这里可以添加额外的视觉或音效
        PlaySkill2Effects();
    }

    /// <summary>
    /// 处理技能3命中（远程炮弹）
    /// 技能3的伤害由炮弹本身处理，这里可以添加发射效果
    /// </summary>
    private void HandleSkill3Hit()
    {
        Debug.Log($"{boss.GetBossName()} 远程炮弹技能发射！");
        
        // 技能3的实际命中由炮弹处理
        // 这里可以添加发射时的效果
        PlaySkill3Effects();
    }

    /// <summary>
    /// 播放Boss普通攻击特效
    /// </summary>
    private void PlayBossAttackEffects()
    {
        // 这里可以添加Boss特有的攻击特效
        // 例如：屏幕震动、粒子效果、音效等
        
        // 示例：简单的Log输出，实际项目中替换为特效系统调用
        Debug.Log("播放Boss普通攻击特效");
        
        // 示例特效调用（需要根据实际项目调整）：
        // CameraShake.instance?.ShakeCamera(0.2f, 0.1f);
        // boss.GetComponent<Entity_VFX>()?.PlayBossAttackVFX();
        // AudioManager.instance?.PlaySFX("boss_attack");
    }

    /// <summary>
    /// 播放技能1特效
    /// </summary>
    private void PlaySkill1Effects()
    {
        Debug.Log("播放波涛冲锋特效");
        
        // 示例特效调用：
        // boss.GetComponent<Entity_VFX>()?.PlaySkill1VFX();
        // AudioManager.instance?.PlaySFX("boss_wave_charge");
    }

    /// <summary>
    /// 播放技能2特效
    /// </summary>
    private void PlaySkill2Effects()
    {
        Debug.Log("播放跳跃重击特效");
        
        // 示例特效调用：
        // boss.GetComponent<Entity_VFX>()?.PlaySkill2VFX();
        // AudioManager.instance?.PlaySFX("boss_jump_slam");
    }

    /// <summary>
    /// 播放技能3特效
    /// </summary>
    private void PlaySkill3Effects()
    {
        Debug.Log("播放远程炮弹发射特效");
        
        // 示例特效调用：
        // boss.GetComponent<Entity_VFX>()?.PlaySkill3VFX();
        // AudioManager.instance?.PlaySFX("boss_projectile_launch");
    }

    /// <summary>
    /// Boss准备攻击事件（可选）
    /// 可以在攻击准备阶段调用，用于播放预警效果
    /// </summary>
    private void BossAttackPrepare()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 准备攻击");
        
        // 可以添加攻击预警效果
        // 例如：Boss发光、地面标记、音效提示等
    }

    /// <summary>
    /// Boss技能准备事件（可选）
    /// 可以在技能准备阶段调用，用于播放技能预警效果
    /// </summary>
    private void BossSkillPrepare()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 准备使用技能");
        
        // 可以添加技能预警效果
        // 不同技能可以有不同的预警方式
    }

    /// <summary>
    /// Boss受伤反应事件（可选）
    /// 可以在Boss受到伤害时的动画中调用
    /// </summary>
    private void BossHurtReaction()
    {
        Debug.Log($"{boss?.GetBossName() ?? "Boss"} 受伤反应");
        
        // 可以添加受伤时的特殊效果
        // 例如：Boss愤怒表现、防御姿态等
    }

    private void EnableCounterWindow()
    {
        boss.SetCounterable(true);
        enemyVFX_.SetAttackAlert(true);

    }

    private void DisableCounterWindow()
    {
        boss.SetCounterable(false);
        enemyVFX_.SetAttackAlert(false);

    }
}