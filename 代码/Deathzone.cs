using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement; // 引入场景管理模块，用于重新加载场景
using UnityEngine;

// 定义一个名为 Deathzone 的类，继承自 MonoBehaviour
// 通常用于表示游戏中的一个“死亡区域”或“危险区域”，当玩家进入后会被杀死并重启当前关卡
public class Deathzone : MonoBehaviour
{
    // 当有其他带有 Collider2D 的物体进入该物体的触发器区域时调用此方法
    // 仅对设置为 Trigger 的 Collider2D 生效
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查进入触发器的对象是否带有 "Player" 标签
        // 一般游戏中会为玩家角色设置一个名为 "Player" 的标签，用于识别
        if (other.CompareTag("Player"))
        {
            // 如果是玩家，则调用 KillPlayer 方法，并传入玩家的 GameObject 对象
            KillPlayer(other.gameObject);
        }
    }

    // 定义一个方法，用于处理“杀死玩家”的逻辑
    // 在这个简单的实现中，杀死玩家的方式是重新加载当前场景，实现“复活”或“重新开始”的效果
    void KillPlayer(GameObject player)
    {
        // 获取当前正在运行的场景的名称，然后重新加载该场景
        // 这样就实现了玩家死亡后回到关卡起始点的效果
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}  
