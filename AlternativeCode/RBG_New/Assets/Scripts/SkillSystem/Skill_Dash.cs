public class Skill_Dash : Skill_Base
{
    public void OnStartEffect()
    {
        if (Unlocked(SkillUpgradeType.Dash_DashEnable)) {
            //Player.instance.dashState
            isUnlocked = true;
        }
        if (Unlocked(SkillUpgradeType.Dash_DecreaseCooldown)) { }
        if (Unlocked(SkillUpgradeType.Dash_IncreaseDistance)) { }
        if (Unlocked(SkillUpgradeType.Dash_Invincibility)) { }
    }

    protected override void Awake()
    {
        base.Awake(); // ✅ 可选：先调用基类逻辑（比如设置 lastTimeUsed_）

        isUnlocked = false; // ✅ 你的自定义逻辑，比如默认未解锁
    }
}
