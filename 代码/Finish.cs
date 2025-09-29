using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 核心库
using UnityEngine.SceneManagement; // 引入场景管理模块，用于场景切换

// 定义一个名为 Finish 的类，继承自 MonoBehaviour
// 通常这个脚本会挂载在游戏关卡中的某个“终点区域”或“目标点”上（比如终点线、旗帜、门等）
// 当玩家到达该区域时，会触发一系列逻辑：播放音效、标记完成、延时后进入下一关
public class Finish : MonoBehaviour
{
    // 声明一个私有的 AudioSource 组件变量，用于播放完成关卡时的音效
    private AudioSource finishSound;

    // 布尔变量，用于标记当前关卡是否已经完成，防止重复触发
    private bool levelCompleted = false;

    // Unity 生命周期函数：在脚本所在的游戏对象被启用时调用一次，通常用于初始化
    void Start()
    {
        // 获取当前 GameObject 上挂载的 AudioSource 组件，并赋值给 finishSound
        // 通常这个 AudioSource 会关联一段“过关”或“胜利”的音效
        finishSound = GetComponent<AudioSource>();
    }

    // Unity 生命周期函数：当其他带有 Collider2D 的物体进入该物体的 2D 触发器区域时调用
    // 仅当该物体的 Collider2D 设置为 Is Trigger 时才有效
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 判断进入触发器的对象是否是名为 "Player" 的游戏对象，并且当前关卡还未完成
        if(collision.gameObject.name == "Player" && !levelCompleted)
        {
            // 播放完成关卡的音效
            finishSound.Play();

            // 将关卡完成标志设为 true，防止玩家多次触发或重复播放音效和加载
            levelCompleted = true;

            // 使用 Invoke 方法，在 2 秒后调用 CompleteLevel() 方法
            // 2f 表示 2 秒的延迟，f 表示浮点数
            Invoke("CompleteLevel", 2f);
        }
    }

    // 私有方法，用于完成关卡后的逻辑：加载下一关
    private void CompleteLevel()
    {
        // 获取当前正在运行的场景的 buildIndex（在 Build Settings 中的索引号，从 0 开始）
        // 然后加载下一个场景，即当前场景索引 + 1
        // 这是一种常见的关卡流程控制方式：0=第一关，1=第二关，依此类推
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
    private void CompleteLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
