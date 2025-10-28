using UnityEngine;

public class DestroyOnDamage : MonoBehaviour, IDamagable
{
    // 当这个物体受到伤害时，直接销毁自己
    public bool TakeDamage(float damage, Transform damageDealer)
    {
        Debug.Log($"{gameObject.name} 受到了 {damage} 点伤害，来自：{damageDealer.name}，即将被销毁！");

        // 销毁当前物体（即让这个物体消失）
        Destroy(gameObject);

        // 返回 true 表示伤害已成功处理（可以根据需求返回 false）
        return true;
    }
}

