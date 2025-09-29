using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 引擎核心库，提供如 Transform、Collider2D 等基础功能

// 定义一个名为 StickyPlatform 的类，继承自 MonoBehaviour
// 该脚本通常挂载在游戏中的某个“粘性平台”或“抓取平台”物体上（比如黏黏的地板、移动平台、电梯等）
// 作用是：当玩家接触到该平台时，将玩家设为该平台的子物体，实现“跟随移动”；
// 当玩家离开平台时，解除父子关系，使玩家不再跟随平台移动
public class StickyPlatform : MonoBehaviour
{
    // Unity 内置回调函数：当其他带有 Collider2D 的物体（且未设置为 Trigger）进入该物体的 2D 触发器区域时调用
    // 仅对设置了 "Is Trigger" 的 Collider2D 生效
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 判断进入触发器的物体是否是名为 "Player" 的游戏对象
        // 注意：这里是通过物体的名称（name）来判断的，要求你的玩家 GameObject 的名称必须正好是 "Player"
        if(collision.gameObject.name == "Player")
        {
            // 如果是玩家，则将玩家的 Transform 设置为当前平台（this.gameObject）的子物体
            // 作用：让玩家的坐标变成相对于平台的局部坐标，从而实现当平台移动时，玩家也会跟随移动
            collision.gameObject.transform.SetParent(transform);
        }
    }

    // Unity 内置回调函数：当其他带有 Collider2D 的物体离开该物体的 2D 触发器区域时调用
    private void OnTriggerExit2D(Collider2D collision)
    {
        // 判断离开触发器的物体是否是名为 "Player" 的游戏对象
        if(collision.gameObject.name == "Player")
        {
            // 如果是玩家，则将玩家的 Transform 的父级设为 null
            // 作用：解除玩家与平台之间的父子关系，使玩家不再跟随平台移动，恢复独立控制
            collision.gameObject.transform.SetParent(null);
        }
    }
}
