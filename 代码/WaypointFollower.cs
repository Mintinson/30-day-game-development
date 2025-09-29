using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 引擎核心库，提供如 Transform、Vector2、Time 等基础功能

// 定义一个名为 WaypointFollower 的类，继承自 MonoBehaviour
// 该脚本用于控制一个 GameObject（比如敌人、NPC、摄像机、小球等）按照一系列预设的“路径点（Waypoints）”依次移动
// 实现简单的巡逻、巡航、自动循环移动等行为，常见于 2D 或 3D 游戏中的 AI、装饰物、镜头动画等
public class WaypointFollower : MonoBehaviour
{
    // ==================== [序列化字段 / 可配置参数] ====================

    // [SerializeField] 表示该字段可在 Unity Inspector 中手动设置，但变量本身是 private 的
    // 该数组用于存储一系列“路径点”，即 GameObject，每个 GameObject 代表一个目标位置
    [SerializeField] private GameObject[] waypoints;

    // 当前正在前往的目标路径点在数组中的索引
    // 从 0 开始，每到达一个路径点，就移动到下一个，直到最后一个后循环回到第一个
    private int currentWaypointIndex = 0;

    // 移动速度，单位是“单位/秒”，控制物体每秒移动多远
    [SerializeField] private float speed = 2f; // 可在 Inspector 中调节移动快慢


    // ==================== Unity 生命周期函数：Update() ====================
    // 每帧调用一次，用于实现实时移动逻辑，控制物体朝当前目标路径点移动

    void Update()
    {
        // 判断当前物体是否已经“接近”当前目标路径点
        // 使用 Vector2.Distance 计算当前物体位置与目标路径点位置之间的距离
        // 如果距离小于 0.1（可调节阈值，用于判定是否“足够接近”目标，避免抖动或无限接近但不到达）
        if (Vector2.Distance(waypoints[currentWaypointIndex].transform.position, transform.position) < .1f)
        {
            // 如果已经足够接近当前路径点，则切换到下一个路径点
            currentWaypointIndex++;

            // 如果当前路径点索引超出了数组范围（比如已经是最后一个路径点了）
            if (currentWaypointIndex >= waypoints.Length)
            {
                // 则将索引重置为 0，实现循环巡逻（从第一个路径点重新开始）
                currentWaypointIndex = 0;
            }
        }

        // 使用 Vector2.MoveTowards 实现平滑移动：
        // - 第一个参数：当前物体的位置
        // - 第二个参数：当前目标路径点（waypoints[currentWaypointIndex]）的位置
        // - 第三个参数：这一帧允许移动的最大距离，等于 speed * Time.deltaTime
        //   - Time.deltaTime 是上一帧到当前帧的时间间隔（秒），保证移动速度与帧率无关
        // 最终效果：物体以恒定的速度朝当前目标路径点移动，到达后自动切换至下一个点，循环往复
        transform.position = Vector2.MoveTowards(
            transform.position,
            waypoints[currentWaypointIndex].transform.position,
            Time.deltaTime * speed
        );
    }
}