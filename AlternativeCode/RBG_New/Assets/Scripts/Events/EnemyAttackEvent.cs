public class EnemyAttackEvent : BasicAttackEvent
{
    private Enemy enemy_;
    private Enemy_VFX enemyVFX_;
    protected override void Awake()
    {
        base.Awake();
        enemy_ = GetComponentInParent<Enemy>();
        enemyVFX_ = GetComponentInParent<Enemy_VFX>();
    }
    private void PlayAttackSound()
    {
        enemy_.soundManager.PlaySoundOnce("Attack");
    }
    private void EnableCounterWindow()
    {
        enemy_.SetCounterable(true);
        enemyVFX_.SetAttackAlert(true);
    }

    private void DisableCounterWindow()
    {
        enemy_.SetCounterable(false);
        enemyVFX_.SetAttackAlert(false);
    }
}
