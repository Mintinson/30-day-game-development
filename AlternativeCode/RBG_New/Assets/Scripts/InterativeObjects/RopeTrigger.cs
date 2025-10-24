using UnityEngine;

/// <summary>
/// 挂在绳子对象上，检测玩家进入绳子区域
/// 但仅在玩家按住 W 或 S 键（ClimbAxis != 0）时，才切换到爬绳状态
/// </summary>
public class RopeTrigger : MonoBehaviour
{
    [Header("调试")]
    public bool debugLogs = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检测是否是玩家
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            if (player != null)
            {
                // 读取玩家当前的 ClimbAxis 输入值（比如 W/S 或自定义轴）
                float climbInput = player.inputActions.Player.ClimbAxis.ReadValue<float>();
                bool isPressingClimbKey = climbInput != 0f; // 是否按住 W/S

                if (isPressingClimbKey)
                {
                    // 玩家按住了 W/S，允许进入爬绳状态
                    if (player.climbingRopeState != null && player.stateMachine != null)
                    {
                        // ? 切换到爬绳状态
                        player.stateMachine.ChangeState(player.climbingRopeState);

                        // ? 重要！设置当前绳子，传入当前 Trigger（绳子）的 Transform
                        player.climbingRopeState.SetCurrentRope(transform);

                        if (debugLogs)
                            Debug.Log($"? 玩家按住 W/S，进入绳子并切换到爬绳状态。绳子：{gameObject.name}");
                    }
                    else
                    {
                        if (debugLogs)
                            Debug.LogWarning("?? Player 缺少 climbingRopeState 或 stateMachine！");
                    }
                }
                else
                {
                    // 玩家进入了绳子区域，但没按 W/S，不进入爬绳状态
                    if (debugLogs)
                        Debug.Log($"?? 玩家进入了绳子区域，但未按下 W/S，不进入爬绳状态。绳子：{gameObject.name}");
                }
            }
        }
    }
}