using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 引擎核心库
using UnityEngine.UI; // 引入 UI 模块，用于操作如 Text 组件
using static AllControl; // 使用静态导入，可以直接访问 AllControl 命名空间下的静态成员，此处主要是为了访问 GameManager

// 定义一个名为 ItemCollect 的类，继承自 MonoBehaviour
// 该脚本通常挂载在某个游戏对象上（比如玩家角色或一个收集区域）
// 作用是：检测玩家是否触碰到樱桃（Cherry）物品，实现收集逻辑：播放音效、销毁樱桃、增加分数、更新 UI
public class ItemCollect : MonoBehaviour
{
    // 定义一个私有整型变量 cherries，用于记录当前收集到的樱桃数量（或分数）
    // 注意：这里初始化时使用了 GameManager.Instance.score 的值，但该值只在 Start 或初始化时读取一次，之后不会自动同步
    private int cherries = GameManager.Instance.score;

    // 序列化字段，允许在 Unity 编辑器中拖拽赋值，用于显示当前樱桃/分数数量的 UI Text 组件
    [SerializeField] private Text cherriesText;

    // 序列化字段，允许在编辑器中指定一个 AudioSource 组件，用于播放收集樱桃时的音效
    [SerializeField] private AudioSource collectSoundEffect;
   
    // 用于检测玩家是否碰到了一个标签为 "Cherry" 的物体（比如樱桃道具）
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 判断碰撞到的物体是否带有 "Cherry" 标签
        if(collision.gameObject.CompareTag("Cherry"))
        {
            // 播放收集音效
            collectSoundEffect.Play();

            // 销毁被碰撞的樱桃对象，从场景中移除
            Destroy(collision.gameObject);

            // 让收集到的樱桃数量 +1
            cherries++;

            // 更新 UI 上的文本显示，格式为 "Score:数字"（比如 Score:5）
            cherriesText.text = "Score:" + cherries;

            // 将当前收集到的樱桃数量同步回 GameManager 的静态 score 字段，以便其他脚本也能访问到最新分数
            GameManager.Instance.score = cherries;
        }
    }
}