using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 引擎核心库
using UnityEngine.SceneManagement; // 引入场景管理模块，用于加载和切换游戏场景

// 定义一个名为 StartMenu 的类，继承自 MonoBehaviour
// 该脚本通常挂载在游戏“开始菜单”界面上的某个 UI 按钮（比如“开始游戏”按钮）所在的 GameObject 上
// 主要功能是：当玩家点击“开始游戏”按钮时，加载下一个场景（通常是游戏的第一个正式关卡）
public class StartMenu : MonoBehaviour
{
    // 定义一个公开的、无返回值的方法 StartGame，该方法通常绑定到 UI 按钮的点击事件上
    public void StartGame()
    {
        // 通过 SceneManager 加载当前“活动场景（Active Scene）”的 buildIndex 加 1 后对应的场景
        // buildIndex 是每个场景在 Unity Build Settings 面板中所分配的索引号，从 0 开始
        // 也就是说：假设当前是 StartMenu 场景（索引 0），那么加载的就是索引 1 的场景（比如游戏第一关）

        // 注意事项：
        // 1. 该逻辑假设 StartMenu 场景是 Build Settings 中的第一个场景（索引 0），
        //    而下一个场景（索引 1）是你游戏的主关卡或第一个正式游戏场景
        // 2. 如果场景顺序被调整，或者你希望加载的不是“当前索引+1”的场景，建议使用固定索引或场景名称来提高稳定性

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}