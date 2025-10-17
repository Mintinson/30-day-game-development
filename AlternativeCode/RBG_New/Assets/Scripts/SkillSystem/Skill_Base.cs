using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    [Header("General Details")]
    [SerializeField]
    private float coolDown_;
    private float lastTimeUsed_;
    protected virtual void Awake()
    {
        lastTimeUsed_ = lastTimeUsed_ - coolDown_;
    }
    private bool OnCooldown() => Time.time < lastTimeUsed_ + coolDown_;

    private void SetSkillOnCooldown() => lastTimeUsed_ = Time.time;

    public void ResetCooldownBy(float cooldownReduction) => lastTimeUsed_ += cooldownReduction;

    public void ResetCooldown() => lastTimeUsed_ = Time.time;

    public virtual bool CanUseSkill()
    {
        if (OnCooldown())
            return false;
        return true;
    }
}
