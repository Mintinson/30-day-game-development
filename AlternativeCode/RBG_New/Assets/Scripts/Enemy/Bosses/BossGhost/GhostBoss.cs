using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostBoss : Boss
{
    #region Boss技能参数 - 供技能状态使用
    [Header("技能1 - 波涛冲锋")]
    public float waveChargeSpeed = 10.0f;
    public float waveChargeDamage = 3.0f;
    public float waveChargeCooldown = 5.0f;

    [Header("技能2 - 跳跃重击")]
    public float jumpHeight = 8.0f;
    public float slamRange = 3.0f;
    public float slamDamage = 3.0f;
    public float jumpSlamCooldown = 8.0f;

    [Header("技能3 - 远程炮弹")]
    public float floatHeight = 8.0f;
    public GameObject projectilePrefab;
    public Transform firePoint;
    public int projectileCount = 3;
    public float projectileDamage = 4.0f;
    public float projectileInterval = 0.5f;
    public float projectileCooldown = 10.0f;
    #endregion

    public GhostSound soundManager;

    protected override void Awake()
    {
        base.Awake();

        soundManager = GetComponent<GhostSound>();
    }

    protected override void InitializeBossSkills()
    {
        // 创建技能1 - 波涛冲锋
        var skill1 = new GhostSkill_ChargeState(this, stateMachine, "isUsingSkill1");
        bossSkills_.Add(skill1);

        // 创建技能2 - 跳跃重击
        var skill2 = new GhostSkill_JumpAttackState(this, stateMachine, "isUsingSkill2");
        bossSkills_.Add(skill2);

        var skill3 = new GhostSkill_ProjectileState(this, stateMachine, "isUsingSkill3");
        // 创建技能3 - 远程炮弹
        bossSkills_.Add(skill3);

        Debug.Log($"[Boss] 基础技能初始化完成: {bossSkills_.Count} 个技能已创建");
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        // 绘制技能范围提示
        if (slamRange > 0)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, slamRange);
        }
    }
}
