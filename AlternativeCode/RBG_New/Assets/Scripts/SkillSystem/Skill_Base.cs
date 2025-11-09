using UnityEngine;

public abstract class Skill_Base : MonoBehaviour
{
    [Header("General Details")]
    [SerializeField]
    protected SkillType skillType;

    [SerializeField]
    protected SkillUpgradeType upgradeType;

    [SerializeField]
    private float coolDown_;
    private float lastTimeUsed_;

    public bool isUnlocked = false; // ✅ 新增字段：是否解锁

    public bool IsUnlocked => isUnlocked; // ✅ 公开访问器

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

        if (!IsUnlocked) // ✅ 可以复用 IsUnlocked
        {
            Debug.Log(gameObject.name + " is not unlocked.");
            return false;
        }

        return true;
    }
}
