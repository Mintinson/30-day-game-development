using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 引擎基础库
using UnityEngine.SceneManagement; // 引入场景管理模块，用于场景加载和控制

// 定义一个名为 EndMenu 的类，继承自 MonoBehaviour
// 从命名推测，该脚本可能用于游戏结束界面（End Menu）相关的功能，比如重新加载游戏等
public class EndMenu : MonoBehaviour
{
    // 定义一个公开的、无返回值的方法 ReloadGame，该方法可能被 UI 按钮（如“重新开始”按钮）调用
    public void ReloadGame()
    {
        // 通过 SceneManager 加载当前活跃场景的 buildIndex 减去 3 后对应的场景
        // buildIndex 是在 Build Settings 中每个场景所分配的索引号（从 0 开始）
        // 这里减 3 的逻辑可能是为了返回到某个特定的关卡或主菜单，但具体含义需根据项目实际情况决定
        // 注意：如果减 3 后的索引小于 0 或超出范围，会导致运行时错误（加载不到场景）
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 3);
    }
}