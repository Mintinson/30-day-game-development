// DeathZone.cs
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查进入的对象是否是玩家（根据 Tag，比如 "Player"）
        if (other.CompareTag("Player"))
        {
            Debug.Log("玩家进入了死亡区域: " + gameObject.name);
            Player player = other.GetComponent<Player>();
            player.Die();
        }
    }
}