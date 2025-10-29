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

    /// <summary>
    /// 当前元素效果协程
    /// </summary>
    private Coroutine currentElementEffectCo_;

    /// <summary>
    /// 通用状态效果字典
    /// 存储当前实体身上的所有状态效果
    /// </summary>
    private Dictionary<string, StatusEffectData> activeStatusEffects_ = new Dictionary<string, StatusEffectData>();

    /// <summary>
    /// 状态效果数据结构
    /// </summary>
    private class StatusEffectData
    {
        public float remainingTime;
        public float speedMultiplier;
        public Coroutine effectCoroutine;
    }

    private void Awake()
    {
        entity_ = GetComponent<Entity>();
        entityVFX_ = GetComponent<Entity_VFX>();
        stats_ = GetComponent<Entity_Stats>();
        entityHealth_ = GetComponent<Entity_Health>();
    }

    /// <summary>
    /// 获取当前元素效果类型
    /// </summary>
    /// <returns>当前的元素效果</returns>
    public ElementType GetCurrentElementEffect()
    {
        return currentEffect_;
    }

    /// <summary>
    /// 检查是否有特定的状态效果
    /// </summary>
    /// <param name="effectName">状态效果名称</param>
    /// <returns>是否存在该状态效果</returns>
    public bool HasStatusEffect(string effectName)
    {
        return activeStatusEffects_.ContainsKey(effectName);
    }

    /// <summary>
    /// 应用通用状态效果
    /// </summary>
    /// <param name="effectName">状态效果名称</param>
    /// <param name="duration">持续时间</param>
    /// <param name="speedMultiplier">速度倍率</param>
    public void ApplyStatusEffect(string effectName, float duration, float speedMultiplier)
    {
        // 如果已存在该效果，先移除
        if (activeStatusEffects_.ContainsKey(effectName))
        {
            RemoveStatusEffect(effectName);
        }

        // 应用新效果
        entity_.SetEntitySpeed(duration, speedMultiplier);

        // 记录效果数据
        var effectData = new StatusEffectData
        {
            remainingTime = duration,
            speedMultiplier = speedMultiplier,
            effectCoroutine = StartCoroutine(StatusEffectCo(effectName, duration))
        };

        activeStatusEffects_[effectName] = effectData;

        Debug.Log($"[Entity_StatusHandler] 对 {gameObject.name} 应用状态效果: {effectName}, 持续时间: {duration}, 速度倍率: {speedMultiplier}");
    }

    /// <summary>
    /// 刷新状态效果的持续时间（不叠加效果）
    /// </summary>
    /// <param name="effectName">状态效果名称</param>
    /// <param name="newDuration">新的持续时间</param>
    public void RefreshStatusEffect(string effectName, float newDuration)
    {
        if (!activeStatusEffects_.ContainsKey(effectName))
            return;

        var effectData = activeStatusEffects_[effectName];

        // 停止旧的协程
        if (effectData.effectCoroutine != null)
        {
            StopCoroutine(effectData.effectCoroutine);
        }

        // 重新应用效果（保持相同的倍率）
        entity_.SetEntitySpeed(newDuration, effectData.speedMultiplier);

        // 更新数据并启动新协程
        effectData.remainingTime = newDuration;
        effectData.effectCoroutine = StartCoroutine(StatusEffectCo(effectName, newDuration));

        Debug.Log($"[Entity_StatusHandler] 刷新 {gameObject.name} 的状态效果: {effectName}, 新持续时间: {newDuration}");
    }

    /// <summary>
    /// 移除指定的状态效果
    /// </summary>
    /// <param name="effectName">状态效果名称</param>
    public void RemoveStatusEffect(string effectName)
    {
        if (!activeStatusEffects_.ContainsKey(effectName))
            return;

        var effectData = activeStatusEffects_[effectName];

        // 停止协程
        if (effectData.effectCoroutine != null)
        {
            StopCoroutine(effectData.effectCoroutine);
        }

        // 移除效果
        activeStatusEffects_.Remove(effectName);

        // 恢复正常速度（如果没有其他速度效果）
        if (activeStatusEffects_.Count == 0)
        {
            entity_.SetEntitySpeed(0.1f, 1f);
        }

        Debug.Log($"[Entity_StatusHandler] 移除 {gameObject.name} 的状态效果: {effectName}");
    }

    /// <summary>
    /// 状态效果协程
    /// </summary>
    /// <param name="effectName">效果名称</param>
    /// <param name="duration">持续时间</param>
    /// <returns></returns>
    private IEnumerator StatusEffectCo(string effectName, float duration)
    {
        yield return new WaitForSeconds(duration);

        // 时间到后自动移除效果
        if (activeStatusEffects_.ContainsKey(effectName))
        {
            activeStatusEffects_.Remove(effectName);

            // 如果没有其他状态效果，恢复正常速度
            if (activeStatusEffects_.Count == 0)
            {
                entity_.SetEntitySpeed(0.1f, 1f);
            }
        }

        Debug.Log($"[Entity_StatusHandler] 状态效果 {effectName} 自然结束");
    }

    /// <summary>
    /// 清除所有状态效果
    /// </summary>
    public void ClearAllStatusEffects()
    {
        // 停止所有协程
        foreach (var effectData in activeStatusEffects_.Values)
        {
            if (effectData.effectCoroutine != null)
            {
                StopCoroutine(effectData.effectCoroutine);
            }
        }

        // 清空字典
        activeStatusEffects_.Clear();

        // 停止元素效果协程
        if (currentElementEffectCo_ != null)
        {
            StopCoroutine(currentElementEffectCo_);
            currentElementEffectCo_ = null;
        }

        // 重置元素效果
        currentEffect_ = ElementType.None;

        // 恢复正常速度
        entity_.SetEntitySpeed(0.1f, 1f);

        Debug.Log($"[Entity_StatusHandler] 清除 {gameObject.name} 的所有状态效果");
    }

    /// <summary>
    /// 获取当前活跃的状态效果数量
    /// </summary>
    /// <returns>状态效果数量</returns>
    public int GetActiveStatusEffectCount()
    {
        return activeStatusEffects_.Count;
    }

    /// <summary>
    /// 获取特定状态效果的剩余时间
    /// </summary>
    /// <param name="effectName">状态效果名称</param>
    /// <returns>剩余时间，如果效果不存在返回0</returns>
    public float GetStatusEffectRemainingTime(string effectName)
    {
        if (activeStatusEffects_.ContainsKey(effectName))
        {
            return activeStatusEffects_[effectName].remainingTime;
        }
        return 0f;
    }

    // 保持原有的元素效果方法以向后兼容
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

    /// <summary>
    /// 应用冰冻减速效果（改进版，避免叠加）
    /// </summary>
    /// <param name="duration">持续时间</param>
    /// <param name="slowPercentage">减速百分比（0-1）</param>
    public void ApplyChilledEffect(float duration, float slowPercentage)
    {
        // 检查是否已经有冰冻效果，避免叠加
        if (currentEffect_ == ElementType.Ice)
        {
            Debug.Log($"[Entity_StatusHandler] {gameObject.name} 已有冰冻效果，跳过重复应用");
            return;
        }

        // 停止当前的元素效果协程
        if (currentElementEffectCo_ != null)
        {
            StopCoroutine(currentElementEffectCo_);
        }

        // 应用属性调整
        duration = duration * (1 - stats_.GetMagicEffectDurationMitigation());
        slowPercentage = slowPercentage * (1 + stats_.GetChillSlowDownMitigation());
        slowPercentage = Mathf.Clamp01(slowPercentage);

        // 应用速度效果
        entity_.SetEntitySpeed(duration, 1 - slowPercentage);

        // 启动新的冰冻效果协程
        currentElementEffectCo_ = StartCoroutine(ChilledEffectCo(duration));

        Debug.Log($"[Entity_StatusHandler] 对 {gameObject.name} 应用冰冻效果: 持续{duration}秒, 减速{slowPercentage * 100}%");
    }

    /// <summary>
    /// 应用燃烧效果（改进版，避免叠加）
    /// </summary>
    /// <param name="duration">持续时间</param>
    /// <param name="fireDamage">火焰伤害</param>
    public void ApplyBurnedEffect(float duration, float fireDamage)
    {
        // 检查是否已经有燃烧效果，避免叠加
        if (currentEffect_ == ElementType.Fire)
        {
            Debug.Log($"[Entity_StatusHandler] {gameObject.name} 已有燃烧效果，跳过重复应用");
            return;
        }

        // 停止当前的元素效果协程
        if (currentElementEffectCo_ != null)
        {
            StopCoroutine(currentElementEffectCo_);
        }

        // 应用属性调整
        duration = duration * (1 - stats_.GetMagicEffectDurationMitigation());
        fireDamage = fireDamage * (1 - stats_.GetFireDamage());

        // 启动新的燃烧效果协程
        currentElementEffectCo_ = StartCoroutine(BurnedEffectCo(duration, fireDamage));

        Debug.Log($"[Entity_StatusHandler] 对 {gameObject.name} 应用燃烧效果: 持续{duration}秒, 伤害{fireDamage}");
    }

    private IEnumerator ChilledEffectCo(float duration)
    {
        currentEffect_ = ElementType.Ice;
        entityVFX_.PlayOnStatusVFX(duration, currentEffect_);

        yield return new WaitForSeconds(duration);

        currentEffect_ = ElementType.None;
        currentElementEffectCo_ = null;

        Debug.Log($"[Entity_StatusHandler] {gameObject.name} 的冰冻效果自然结束");
        //entity_.SetEntitySpeed(duration, 1.0f);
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
        currentElementEffectCo_ = null;

        Debug.Log($"[Entity_StatusHandler] {gameObject.name} 的燃烧效果自然结束");
    }

    /// <summary>
    /// 强制移除当前元素效果
    /// </summary>
    public void RemoveCurrentElementEffect()
    {
        if (currentElementEffectCo_ != null)
        {
            StopCoroutine(currentElementEffectCo_);
            currentElementEffectCo_ = null;
        }

        currentEffect_ = ElementType.None;

        Debug.Log($"[Entity_StatusHandler] {gameObject.name} 的元素效果被强制移除");
    }

    /// <summary>
    /// 组件销毁时清理
    /// </summary>
    private void OnDestroy()
    {
        ClearAllStatusEffects();
    }
}
