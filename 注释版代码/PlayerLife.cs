using System.Collections;
using System.Collections.Generic;
using UnityEngine; // 引入 Unity 引擎核心功能
using UnityEngine.SceneManagement; // 引入场景管理模块，用于重新加载当前游戏场景

// 定义一个名为 PlayerLife 的类，继承自 MonoBehaviour
// 该脚本通常挂载在玩家角色（Player）游戏对象上，用于处理玩家的“死亡”逻辑
// 比如：碰到陷阱死亡、播放死亡动画、停止移动、重启关卡等
public class PlayerLife : MonoBehaviour
{
    // 声明一个私有的 Rigidbody2D 变量，用于控制玩家的物理运动（如重力、速度、碰撞等）
    private Rigidbody2D rb;

    // 声明一个私有的 Animator 变量，用于控制玩家的动画状态（比如走路、跳跃、死亡等）
    private Animator anim;

    // 序列化字段，允许在 Unity 编辑器中拖拽赋值
    // 该 AudioSource 组件用于播放玩家死亡时播放的音效（比如惨叫、撞击声等）
    [SerializeField] private AudioSource deathSoundEffect;

    // Unity 生命周期函数：在脚本所在的对象被启用时调用一次，通常用于初始化组件引用
    void Start()
    {
        // 获取当前 GameObject（玩家）上的 Rigidbody2D 组件，并赋值给 rb，用于后续物理控制
        rb = GetComponent<Rigidbody2D>();

        // 获取当前 GameObject（玩家）上的 Animator 组件，并赋值给 anim，用于后续控制动画
        anim = GetComponent<Animator>();
    }

    // Unity 内置回调函数：当该物体与其他带有 Collider2D 的物体发生 **物理碰撞（非触发器）** 时调用
    // 仅当至少其中一个 Collider2D 没有被设置为 Is Trigger 时才会触发
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 判断碰撞到的对象是否带有 "Trap" 标签（比如陷阱、尖刺、危险区域等）
        if(collision.gameObject.CompareTag("Trap"))
        {
            // 如果是陷阱，则播放死亡音效
            deathSoundEffect.Play();

            // 调用 Die() 方法，处理玩家死亡后的逻辑
            Die();
        }
    }

    // 自定义方法：处理玩家死亡的具体表现
    private void Die()
    {
        // 将玩家的 Rigidbody2D 设置为 Static（静态），这意味着：
        // - 物体将不再受物理影响（比如重力、碰撞反弹等）
        // - 物体将不再移动或响应物理引擎
        // 目的是让角色“卡住”或“倒地不动”，模拟死亡状态
        rb.bodyType = RigidbodyType2D.Static;

        // 通过 Animator 触发名为 "death" 的动画触发器
        // 通常你需要在 Animator Controller 中定义一个 Trigger 参数叫 "death"，并关联一个死亡动画
        anim.SetTrigger("death");
    }

    // 自定义方法：用于重新加载当前游戏关卡（场景）
    // 目前该方法在脚本中定义了但未被任何地方调用，意味着“重启关卡”功能尚未激活
    private void Restartlevel()
    {
        // 获取当前正在运行的场景的名称，然后重新加载该场景
        // 这是实现“死亡后重新开始当前关卡”的常见方式
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}


