using UnityEngine;
using TMPro;
public class GainDashAbility : MonoBehaviour
{
    [Header("拾取物品音效")]
    public AudioClip ItemCollectClip;

    public TextMeshProUGUI activationTextMeshPro;
    private AudioSource audioSource;   // 用于播放音效的 AudioSource 组件

    private void Start()
    {
        // 获取或添加 AudioSource 组件
        audioSource = GetComponent<AudioSource>();

        // 如果当前 GameObject 上没有 AudioSource，就添加一个
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // （可选）设置 AudioSource 属性，比如是否循环等
        audioSource.spatialBlend = 0; // 2D 音频
        audioSource.playOnAwake = false; // 不要在唤醒时自动播放
        audioSource.loop = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查是不是玩家触碰了这个宝石
        if (other.CompareTag("Player"))
        {
            GiveSkillPointsAndDestroy(other);
        }
    }

    private void GiveSkillPointsAndDestroy(Collider2D other)
    {        
        if (ItemCollectClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(ItemCollectClip);
            Debug.Log("播放拾取音效！");
        }
        else
        {
            Debug.LogWarning("无法播放音效：ItemCollectClip 为空 或 AudioSource 未初始化！");
        }

        Player_SkillManager playerSkillManager = other.GetComponent<Player_SkillManager>();
        if (playerSkillManager != null)
        {
            Skill_Dash dashSkill = playerSkillManager.dash;

            if (dashSkill != null)
            {
                //解锁冲刺技能
                dashSkill.isUnlocked = true;
                Debug.Log("玩家获得了冲刺技能！(Skill_Dash.IsUnlocked = true)");
            }
            else
            {
                Debug.LogWarning("玩家有 Player_SkillManager，但未找到 Skill_Dash 组件！");
            }
        }
        else
        {
            Debug.LogWarning("未找到 Player_SkillManager 组件！请确保玩家 GameObject 上挂载了它。");
        }

        // 显示 TMP 文本提示（Inspector 拖入的那个）
        if (activationTextMeshPro != null)
        {
            activationTextMeshPro.gameObject.SetActive(true);      // 显示

            // 1 秒后隐藏
            Invoke(nameof(HideActivationText), 1f);
        }


        // 销毁宝石
        Debug.Log("宝石即将被销毁！");
        GetComponent<Renderer>().enabled = false; // 禁用显示
        StartCoroutine(DestroyAfterDelay());
    }
    void HideActivationText()
    {
        if (activationTextMeshPro != null)
        {
            activationTextMeshPro.gameObject.SetActive(false);
        }
    }
    //  新增：一个协程，延时（足够播放短音效）后销毁
    private System.Collections.IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        Debug.Log("延时后，现在销毁宝石！");
        Destroy(gameObject);
    }
}