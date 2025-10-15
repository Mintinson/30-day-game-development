using UnityEngine;

public class Switch : MonoBehaviour
{
    // 是否已激活
    private bool isActivated = false;
    public Animator anim;
    // 要控制的 Target（门或其他机关），可以拖拽赋值，或通过标签/查找
    public GameObject target; // 比如门

    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    // 受攻击时调用（比如玩家碰到、发射子弹击中）
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActivated && other.CompareTag("Player"))
        {
            ActivateSwitch();
        }
    }


    void ActivateSwitch()
    {
        isActivated = true;

        // 开关被激活的视觉反馈（可选）
        Debug.Log("开关已激活！");
        anim.SetTrigger("Activated");
        // 例如：播放动画、变色、销毁自身等
        // GetComponent<SpriteRenderer>().color = Color.red;

        // 激活目标
        if (target != null)
        {
            Destroy(target.gameObject);
        }
    }
}