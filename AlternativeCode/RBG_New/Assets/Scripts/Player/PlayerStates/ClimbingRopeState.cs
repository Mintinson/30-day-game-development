using UnityEngine;

public class ClimbingRopeState : PlayerEntityState
{
    private bool isClimbingActive = true;
    private Transform currentRopeTransform; // 当前绳子
    private float climbSpeed = 20f;         // 爬绳 Y 轴速度
    private float horizontalSpeed = 10f;    // 水平 X 轴移动速度

    // 最大允许偏离绳子中心的 X 距离，超过则掉落
    private float maxOffsetFromRope = 1f;

    public ClimbingRopeState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        isClimbingActive = true;
        player_.rb.gravityScale = 0; // 关闭重力

        //  重置玩家的 Y 轴速度为 0，避免带入跳跃/下落速度
        Vector2 currentVelocity = player_.rb.velocity;
        currentVelocity.y = 0f; // 强制将 Y 轴速度归零
        player_.rb.velocity = currentVelocity;

        Debug.Log("进入爬绳状态");

        // 如果有当前绳子，对齐 X 位置（可选）
        if (currentRopeTransform != null)
        {
            Vector2 newPos = new Vector2(currentRopeTransform.position.x, player_.rb.position.y);
            player_.rb.MovePosition(newPos);
        }
    }

    public override void Exit()
    {
        base.Exit();
        player_.rb.gravityScale = 3.5f; // 恢复重力
        currentRopeTransform = null;
        Debug.Log("退出爬绳状态");
    }

    public override void Update()
    {
        base.Update();

        if (!isClimbingActive)
            return;

        HandleClimbingInput();     // 处理上下左右移动
        CheckRopeFallingCondition(); // 检测是否偏离太远，要下落
        HandleJumpOffInput();   // 处理跳跃键，进入跳跃状态
    }

    private void HandleClimbingInput()
    {
        // 推荐：使用独立的 Float Action，比如 MoveX 或 ClimbHorizontal
        float horizontalInput = player_.inputActions.Player.MoveX.ReadValue<float>(); // 范围 [-1, 1]

        // 或者，如果你不想新建 Action，复用 Movement 的 X 轴（Vector2.x）：
        // Vector2 move = player_.inputActions.Player.Move.ReadValue<Vector2>();
        // float horizontalInput = move.x;

        float verticalInput = player_.inputActions.Player.ClimbAxis.ReadValue<float>(); // W/S 或 ClimbAxis

        Vector2 move = new Vector2(
            horizontalInput * horizontalSpeed * Time.deltaTime,
            verticalInput * climbSpeed * Time.deltaTime
        );

        player_.rb.MovePosition(player_.rb.position + move);
    }

    /// 检测玩家是否偏离绳子中心太远，是则进入 FallState
    private void CheckRopeFallingCondition()
    {
        if (currentRopeTransform == null)
            return;

        float ropeX = currentRopeTransform.position.x;
        float playerX = player_.rb.position.x;

        float offset = Mathf.Abs(playerX - ropeX);

        if (offset > maxOffsetFromRope)
        {
            // 偏离太远，进入下落状态
            if (player_.fallState != null && player_.stateMachine != null)
            {
                player_.stateMachine.ChangeState(player_.fallState);

                Debug.Log($"玩家偏离绳子中心超过 {maxOffsetFromRope}，进入下落状态。偏移量: {offset}");
            }
        }
    }

    /// 可外部调用，设置当前绳子并初始化位置
    public void SetCurrentRope(Transform ropeTransform)
    {
        currentRopeTransform = ropeTransform;

        if (ropeTransform != null)
        {
            // 可选：将玩家 X 对齐到绳子中心
            Vector2 newPos = new Vector2(ropeTransform.position.x, player_.rb.position.y);
            player_.rb.MovePosition(newPos);
        }
    }
    /// <summary>
    /// 检测玩家是否按下跳跃键，如果是，则切换到跳跃状态
    /// </summary>
    private void HandleJumpOffInput()
    {
        // 检测玩家是否按下了跳跃键（比如 Space）
        if (player_.inputActions.Player.Jump.WasPressedThisFrame())
        {
            Vector2 v = player_.rb.velocity;
            v.y = 0f; // 强制将 Y 速度归零
            player_.rb.velocity = v;
            // 切换到跳跃状态
            if (player_.jumpState != null && player_.stateMachine != null)
            {
                player_.stateMachine.ChangeState(player_.jumpState);

                Debug.Log("玩家在绳子上按下了跳跃键，进入跳跃状态");
            }
        }
    }
}