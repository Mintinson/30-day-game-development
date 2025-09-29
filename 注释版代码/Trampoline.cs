using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 引擎核心库，提供如 Rigidbody2D、Collider2D、Animator、AudioSource 等功能

// 定义一个名为 Trampoline 的类，继承自 MonoBehaviour
// 该脚本通常挂载在游戏中的“蹦床”游戏对象上，实现以下功能：
// 1. 检测玩家是否落到蹦床上（通过触发器）
// 2. 给玩家施加一个向上的弹跳力，让玩家跳跃起来
// 3. 播放蹦床弹跳音效
// 4. 播放蹦床的弹跳动画（比如变形、震动等视觉效果）
public class Trampoline : MonoBehaviour
{
    // ==================== [Header] 与 [Tooltip] 设置区域（用于 Inspector 可视化与提示）====================

    // [Header] 在 Inspector 面板中为下面的字段分组，显示一个标题“蹦床设置”
    [Header("蹦床设置")]

    // [Tooltip] 当鼠标悬停在字段上时，显示提示信息：“弹跳力度”
    // 该字段用于设置蹦床给予玩家的向上弹跳力量大小，数值越大跳得越高
    [Tooltip("弹跳力度")]
    public float bounceForce = 7f; // 弹跳力度，可调节，单位是力的大小（Unity 会基于 Rigidbody2D 的质量计算最终速度）

    // [Tooltip] 当鼠标悬停时显示：“弹跳音效”
    // 该字段用于指定蹦床在玩家踩踏时播放的音效剪辑（AudioClip）
    [Tooltip("弹跳音效")]
    public AudioClip bounceSound; // 弹跳时播放的音效

    // [Tooltip] 当鼠标悬停时显示：“蹦床动画”
    // 该字段用于指定控制蹦床动画的 Animator 组件，比如蹦床压扁然后弹起的动画
    [Tooltip("蹦床动画")]
    public Animator trampolineAnimator; // 控制蹦床视觉动画的 Animator 组件


    // ==================== 私有字段区域 ====================

    // 用于播放音效的 AudioSource 组件
    // 如果当前 GameObject 上没有 AudioSource，脚本会在 Start() 中自动获取或添加一个
    private AudioSource audioSource;


    // ==================== Unity 生命周期函数：Start() ====================
    // 在脚本初始化时调用一次，通常用于初始化组件、设置初始状态等

    private void Start()
    {
        // 尝试获取当前 GameObject 上已经挂载的 AudioSource 组件
        audioSource = GetComponent<AudioSource>();

        // 如果当前对象上没有 AudioSource，则动态添加一个
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 初始状态下，禁用蹦床的 Animator，可能是为了避免不必要的动画播放
        // （稍后在玩家触发时会重新启用并触发动画）
        trampolineAnimator.enabled = false;
    }


    // ==================== Unity 内置回调：OnTriggerEnter2D() ====================
    // 当其他带有 Collider2D 的物体（且该 Collider2D **不是 Trigger**）进入该物体的 **2D 触发器区域** 时调用
    // 注意：要触发此方法，当前物体的 Collider2D 必须勾选了 "Is Trigger"

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 检测进入触发器的物体是否是“玩家”
        // 这里使用的是 Tag 判断：collision.gameObject.CompareTag("Player")
        // 要求你的玩家 GameObject 的 Tag 必须设置为 "Player"（推荐方式，比用 name 更规范）
        if (collision.gameObject.CompareTag("Player"))
        {
            // 尝试获取玩家对象上的 Rigidbody2D 组件，用于施加物理力
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

            // 确保玩家确实有 Rigidbody2D（防止报错，增强代码健壮性）
            if (playerRb != null)
            {
                // 重置玩家的垂直方向速度为 0
                // 目的是确保每次玩家落在蹦床上时，都从相同的初始速度开始弹跳，避免因残余速度导致弹跳高度不一致
                playerRb.velocity = new Vector2(playerRb.velocity.x, 0f);

                // 给玩家施加一个向上的冲击力，实现弹跳效果
                // Vector2.up 表示向上的方向 (0, 1)，乘以 bounceForce 控制弹跳强度
                // ForceMode2D.Impulse 表示瞬间施加一个冲量，适合弹跳、跳跃这类瞬间力
                playerRb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);

                // 播放蹦床弹跳音效（如果设置了音效）
                if (bounceSound != null)
                {
                    // 使用 PlayOneShot 播放一次性的音效，不会打断当前正在播放的音效
                    audioSource.PlayOneShot(bounceSound);
                }

                // 控制并触发蹦床的动画效果（比如蹦床被压下然后弹起）
                if (trampolineAnimator != null)
                {
                    // 如果动画组件当前是禁用状态，则先启用它
                    if (trampolineAnimator.enabled == false)
                    {
                        trampolineAnimator.enabled = true;
                    }
                    else
                    {
                        // 如果动画已经启用，则先重置 "Bounce" 触发器（避免动画状态混乱）
                        // 然后重新触发 "Bounce"，播放蹦床动画
                        trampolineAnimator.ResetTrigger("Bounce");
                        trampolineAnimator.SetTrigger("Bounce");
                    }
                }
            }
        }
    }
}