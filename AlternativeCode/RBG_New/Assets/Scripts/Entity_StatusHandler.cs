using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity_StatusHandler : MonoBehaviour
{
    private Entity entity_;
    private Entity_VFX entityVFX_;
    private Entity_Stats stats_;
    private Entity_Health entityHealth_;
    private ElementType currentEffect_ = ElementType.None;

    private void Awake()
    {
        entity_ = GetComponent<Entity>();
        entityVFX_ = GetComponent<Entity_VFX>();
        stats_ = GetComponent<Entity_Stats>();
        entityHealth_ = GetComponent<Entity_Health>();
    }
    public bool CanBeApplied(ElementType newEffect)
    {
        // 如果当前没有任何效果，任何效果都可以应用
        if (currentEffect_ == ElementType.None)
        {
            return true;
        }
        // 如果当前效果是火元素，不能应用冰元素
        if (currentEffect_ == ElementType.Fire && newEffect == ElementType.Ice)
        {
            return false;
        }
        // 如果当前效果是冰元素，不能应用火元素
        if (currentEffect_ == ElementType.Ice && newEffect == ElementType.Fire)
        {
            return false;
        }
        // 其他情况下，可以应用新效果
        return true;
    }

    public void ApplyChilledEffect(float duration, float slowPercentage)
    {
        //if (currentEffect_ == ElementType.Ice)
        //{
        //    return; // 已经有冰冻效果，直接返回
        //}
        //// 如果当前有火元素效果，先移除它
        //if (currentEffect_ == ElementType.Fire)
        //{
        //    //StopAllCoroutines(); // 停止所有正在运行的协程
        //    // 这里可以添加移除火元素效果的逻辑
        //}
        duration = duration * (1 - stats_.GetMagicEffectDurationMitigation());
        slowPercentage = slowPercentage * (1 + stats_.GetChillSlowDownMitigation());
        slowPercentage = Mathf.Clamp01(slowPercentage);
        entity_.SetEntitySpeed(duration, 1 - slowPercentage);
        StartCoroutine(ChilledEffectCo(duration));
        //currentEffect_ = ElementType.Ice;
        //StartCoroutine(ChilledEffectCoroutine(duration, slowPercentage));
    }
    public void ApplyBurnedEffect(float duration, float fireDamgae)
    {
        duration = duration * (1 - stats_.GetMagicEffectDurationMitigation());
        fireDamgae = fireDamgae * (1 - stats_.GetFireDamage());
        StartCoroutine(BurnedEffectCo(duration, fireDamgae));
    }
    private IEnumerator ChilledEffectCo(float duration)  // whether introduce cold injury?
    {
        currentEffect_ = ElementType.Ice;
        entityVFX_.PlayOnStatusVFX(duration, currentEffect_);

        yield return new WaitForSeconds(duration);
        currentEffect_ = ElementType.None;
    }

    private IEnumerator BurnedEffectCo(float duration, float totalDamage)
    {
        currentEffect_ = ElementType.Fire;
        entityVFX_.PlayOnStatusVFX(duration, currentEffect_);

        int tickPerSecond = 1;
        int tickCount = Mathf.RoundToInt(tickPerSecond * duration);

        float damagePerTick = totalDamage / tickCount;
        float tickInterval = 1f / tickPerSecond;

        for (int i = 0; i < tickCount; i++)
        {
            entityHealth_.ReduceHp(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
        }

        currentEffect_ = ElementType.None;
    }
}
