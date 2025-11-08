using UnityEngine;


public class Golem_AttackEvent: Boss_AttackEvent
{
    private GolemBoss boss_ => entity_ as GolemBoss;

    protected override void Awake()
    {
        base.Awake();

        // 验证是否正确获取了Boss组件
        if (boss_ == null)
        {
            Debug.LogError("Boss_AttackEvent: 未找到Boss组件！");
        }
    }

    private void RockFireEvent()
    {
        boss_.ThrowRock();

        Debug.Log($"{boss_.GetBossName()} 发射飞石！");
    }
}
