public interface IEnemySkill
{
    public bool FinishCooldown(float currentTime);
    public bool SatisfyConditions();
}
