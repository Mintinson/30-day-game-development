using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    [Header("General Details")]
    [SerializeField]
    protected SkillType skillType;

    [SerializeField]
    protected SkillUpgradeType upgradeType;

    [SerializeField]
    private float coolDown_;
    private float lastTimeUsed_;

    protected virtual void Awake()
    {
        lastTimeUsed_ = lastTimeUsed_ - coolDown_;
    }

    public void SetSkillUpgrade(UpgradeData upgradeData)
    {
        this.upgradeType = upgradeData.upgradeType;
        this.coolDown_ = upgradeData.coolDown;
    }

    private bool OnCooldown() => Time.time < lastTimeUsed_ + coolDown_;

    public void SetSkillOnCooldown() => lastTimeUsed_ = Time.time;

    public void ResetCooldownBy(float cooldownReduction) => lastTimeUsed_ += cooldownReduction;

    public void ResetCooldown() => lastTimeUsed_ = Time.time;

    protected bool Unlocked(SkillUpgradeType upgradeToCheck) => upgradeType == upgradeToCheck;

    public virtual bool CanUseSkill()
    {
        if (OnCooldown())
        {
            Debug.Log(gameObject.name + " is on cooldown.");
            return false;
        }
        return true;
    }
}
