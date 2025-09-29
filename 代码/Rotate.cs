using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 引擎核心库，提供如 Transform、Time 等基础功能

// 定义一个名为 Rotate 的类，继承自 MonoBehaviour
// 该脚本的作用是：让挂载该脚本的 GameObject（游戏对象）围绕 Z 轴持续旋转
// 通常用于实现旋转的装饰物、风车、魔法阵、UI元素、背景等视觉效果
public class Rotate : MonoBehaviour
{
    // 序列化字段，允许在 Unity 编辑器的 Inspector 面板中手动调整旋转速度
    // 单位可以理解为：每秒旋转多少圈（或度数），具体效果由公式决定
    [SerializeField] private float speed = 2f;

    // Unity 生命周期函数：每帧调用一次，用于实现实时旋转逻辑
    void Update()
    {
        // 让当前物体的 Transform 组件以 Z 轴为中心进行旋转
        // 参数含义：(x旋转角度, y旋转角度, z旋转角度)
        // 这里只对 Z 轴进行旋转，x 和 y 保持为 0，即只在平面内旋转（通常是 2D 效果）

        // 360 * speed * Time.deltaTime 的含义：
        // - 360：表示一圈是 360 度
        // - speed：用户可调节的旋转速度倍数，比如 2 表示两倍速
        // - Time.deltaTime：当前帧与上一帧的时间间隔（单位：秒），用于保证旋转速度与帧率无关，实现平滑、一致的旋转效果

        // 最终实现的效果是：物体以当前设定的 speed 倍数的速率，每秒围绕 Z 轴旋转相应度数
        transform.Rotate(0, 0, 360 * speed * Time.deltaTime);
    }
}