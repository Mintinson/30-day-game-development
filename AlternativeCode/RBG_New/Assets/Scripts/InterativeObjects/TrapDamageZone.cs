using UnityEngine;

public class FlameDamageZone2D : MonoBehaviour
{
    [Header("火焰伤害设置")]
    [Tooltip("每次伤害的数值")]
    public float damagePerTick = 10f;

    [Tooltip("伤害间隔时间（秒），设为 0 表示只在进入时伤害一次")]
    public float damageInterval = 1f;

    [Tooltip("是否为持续伤害（基于间隔）")]
    public bool isContinuousDamage = true;

    private float timer = 0f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 如果不是持续伤害模式，只在进入时造成一次伤害
        if (!isContinuousDamage)
        {
            TryApplyFlameDamage(other);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // 持续伤害模式下，按间隔造成多次伤害
        if (isContinuousDamage)
        {
            timer += Time.deltaTime;

            if (timer >= damageInterval)
            {
                TryApplyFlameDamage(other);
                timer = 0f; // 重置计时器
            }
        }
    }

    private void TryApplyFlameDamage(Collider2D other)
    {
        // 检查对方是否有 Entity_Health 组件
        Entity_Health health = other.GetComponent<Entity_Health>();

        if (health != null)
        {
            // 传递火焰区域的 Transform 作为伤害来源，用于计算击退方向
            health.TakeDamage(damagePerTick, transform);
        }
    }
}