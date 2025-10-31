using TMPro;
using UnityEngine;

public class Switch : MonoBehaviour
{
    // 是否已激活
    private bool isActivated = false;
    public Animator anim;
    // 要控制的 Target（门或其他机关），可以拖拽赋值，或通过标签/查找
    public GameObject target; // 比如门

    [Header("开关音效")]
    public AudioClip switchClip;
    private AudioSource audioSource;   // 用于播放音效的 AudioSource 组件

    public TextMeshProUGUI activationTextMeshPro; // 拖入你 Canvas 下创建好的 TMP 文本
    private void Start()
    {
        anim = GetComponent<Animator>();
        // 获取或添加一个 AudioSource 组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 设置为 2D 音效，不循环，不自动播放
        audioSource.spatialBlend = 0; // 2D 音频
        audioSource.loop = false;
        audioSource.playOnAwake = false;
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
        if (switchClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(switchClip);
        }
        // 激活目标
        if (target != null)
        {
            Destroy(target.gameObject);
        }

        // 显示 TMP 文本提示（Inspector 拖入的那个）
        if (activationTextMeshPro != null)
        {
            activationTextMeshPro.gameObject.SetActive(true);      // 显示

            // 2 秒后隐藏
            Invoke(nameof(HideActivationText), 2f);
        }
    }

    // 2 秒后隐藏文字
    void HideActivationText()
    {
        if (activationTextMeshPro != null)
        {
            activationTextMeshPro.gameObject.SetActive(false);
        }
    }
}