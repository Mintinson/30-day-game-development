using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices; // 本脚本中未实际用到，可以移除
using UnityEngine; // 引入 Unity 引擎核心功能

// 定义一个名为 PlayerMovement 的类，继承自 MonoBehaviour
// 该脚本用于控制玩家角色的基本移动、跳跃、动画状态切换等功能
// 通常挂载在玩家角色（如主角）的 GameObject 上
public class PlayerMovement : MonoBehaviour
{
    // 私有组件引用，用于控制玩家的物理运动
    private Rigidbody2D rb;

    // 私有组件引用，用于检测玩家是否站在地面（比如通过 BoxCast 检测）
    private BoxCollider2D coll;

    // 私有组件引用，用于控制角色精灵的朝向（比如左右翻转）
    private SpriteRenderer sprite;

    // 私有组件引用，用于控制角色动画状态的切换（如idle、running、jumping等）
    private Animator anim;

    // 序列化字段：定义一个 LayerMask，用于指定哪些层属于“可跳跃的地面”
    // 你可以在 Unity 编辑器的 Inspector 中设置该 LayerMask，比如只检测“Ground”层
    [SerializeField] private LayerMask jumpableGround;

    // 控制角色水平移动方向的变量，由键盘输入决定（-1左，0不动，1右）
    private float dirX = 0f;

    // 序列化字段：玩家移动速度，可在 Inspector 中调节
    [SerializeField] private float moveSpeed = 7f;

    // 序列化字段：玩家跳跃力度，可在 Inspector 中调节
    [SerializeField] private float jumpForce = 7f;

    // 枚举：定义了玩家可能的运动状态，便于管理和切换动画
    private enum MovementState { idle, running, jumping, falling }

    // 序列化字段：用于播放跳跃音效的 AudioSource 组件
    [SerializeField] private AudioSource jumpSoundEffect;

    // Unity 生命周期函数：在脚本初始化时调用一次，用于获取和缓存组件引用
    private void Start()
    {
        // 获取当前 GameObject 上的 Rigidbody2D 组件，用于物理运动控制
        rb = GetComponent<Rigidbody2D>();

        // 获取当前 GameObject 上的 BoxCollider2D 组件，用于碰撞和地面检测
        coll = GetComponent<BoxCollider2D>();

        // 获取当前 GameObject 上的 SpriteRenderer 组件，用于控制角色朝向（左右翻转）
        sprite = GetComponent<SpriteRenderer>();

        // 获取当前 GameObject 上的 Animator 组件，用于播放不同动作的动画
        anim = GetComponent<Animator>();
    }

    // Unity 生命周期函数：每帧调用一次，用于处理输入、移动、跳跃等实时逻辑
    private void Update()
    {
        // 获取玩家在水平方向上的输入（来自键盘的 A/D、左右箭头 或 Joystick）
        // Input.GetAxisRaw("Horizontal") 返回值为 -1（左）、0（不动）、1（右）
        dirX = Input.GetAxisRaw("Horizontal");

        // 根据输入的水平方向和移动速度，更新角色的 X 方向速度，Y 速度保持不变
        rb.velocity = new Vector2(dirX * moveSpeed, rb.velocity.y);

        // 检测玩家是否按下跳跃键（默认是空格键），并且当前是否在地面上
        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            // 播放跳跃音效
            jumpSoundEffect.Play();

            // 给角色一个向上的瞬时速度，实现跳跃
            // 注意：这里直接覆盖了 Y 轴速度，可能会覆盖其他影响（比如重力叠加，但常见于简单平台游戏）
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // 调用方法，根据当前状态更新角色的动画
        UpdateAnimationState();
    }

    // 自定义方法：根据角色的移动方向、是否跳跃或下落，更新 Animator 中的动画状态
    private void UpdateAnimationState()
    {
        // 定义一个临时的 MovementState 变量，用于存储当前应该播放的动画状态
        MovementState state;

        // 判断水平移动方向，决定是向左、向右跑，还是静止
        if (dirX > 0f)
        {
            // 向右移动，设置为 running 状态，角色不翻转（sprite.flipX = false）
            state = MovementState.running;
            sprite.flipX = false;
        }
        else if (dirX < 0f)
        {
            // 向左移动，设置为 running 状态，角色翻转（sprite.flipX = true）
            state = MovementState.running;
            sprite.flipX = true;
        }
        else
        {
            // 没有水平移动，设置为 idle（静止）状态
            state = MovementState.idle;
        }

        // 判断是否在跳跃（Y 速度 > 0.1），如果是则更新状态为 jumping
        if (rb.velocity.y > .1f)
        {
            state = MovementState.jumping;
        }
        // 判断是否在下落（Y 速度 < -0.1），如果是则更新状态为 falling
        else if (rb.velocity.y < -.1f)
        {
            state = MovementState.falling;
        }

        // 将当前状态转换为整数（枚举底层是整数），并设置到 Animator 的 "state" 参数中
        // 你需要在 Animator Controller 中定义一个 Integer 类型的参数，名字为 "state"
        // 并为每个状态（idle, running, jumping, falling）配置对应的动画过渡
        anim.SetInteger("state", (int)state);
    }

    // 自定义方法：检测角色是否站在“可跳跃的地面”上
    // 使用 Physics2D.BoxCast 检测角色底部的一个矩形区域是否与指定 LayerMask（地面层）相交
    private bool IsGrounded()
    {
        // 在角色碰撞体的中心点下方，发射一个向下（Vector2.down）的盒子检测
        // 检测的盒子大小为角色碰撞体的大小（coll.bounds.size），不旋转（0f）
        // 检测距离为 0.1f（可微调，用于判断是否足够接近地面）
        // 只检测 jumpableGround 所指定的层（比如只检测地面层，不检测敌人、道具等）
        return Physics2D.BoxCast(
            coll.bounds.center,     // 检测盒子的中心点（角色中心下方）
            coll.bounds.size,       // 检测盒子的大小（与角色碰撞体一样大）
            0f,                     // 旋转角度（无旋转）
            Vector2.down,           // 检测方向：向下
            .1f,                    // 检测距离：稍微在地面之下一点儿
            jumpableGround          // 只检测指定的层，比如“Ground”
        );
    }
}
