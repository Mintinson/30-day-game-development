using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 定义一个名为 Camera 的类，继承自 MonoBehaviour，用于控制摄像机跟随玩家移动
// 注意：类名 "Camera" 与 Unity 内置类型 "UnityEngine.Camera" 同名，可能造成混淆，建议改名如 "PlayerCamera" 或 "FollowCamera"
public class Camera : MonoBehaviour
{
    // 序列化字段，允许在 Unity 编辑器中手动拖拽赋值，私有字段，用于引用要跟随的目标对象（通常是玩家）的 Transform 组件
    [SerializeField] private Transform player;

    // Start 方法在脚本首次启用时调用，通常用于初始化，但此脚本中未使用
    void Start()
    {
        
    }

    // Update 方法在每一帧渲染前调用，用于实现每帧更新逻辑
    void Update()
    {
        // 将当前摄像机（this.transform）的位置设置为：
        // X 和 Y 坐标与玩家的位置保持一致，实现水平与垂直跟随
        // Z 坐标保持摄像机原有的 Z 值不变，防止摄像机在前后方向上也跟随玩家导致视角异常
        transform.position = new Vector3(player.position.x, player.position.y, transform.position.z);
    }
}
