using UnityEngine;

public class ItemCollect : MonoBehaviour
{
    [Tooltip("捡起该宝石时给予玩家的技能点数量")]
    public int skillPointsReward = 1;

    [Header("拾取物品音效")]
    public AudioClip ItemCollectClip;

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
            Debug.Log("玩家触发了宝石，准备给予技能点并销毁！");
            GiveSkillPointsAndDestroy(other);
        }
    }

    private void GiveSkillPointsAndDestroy(Collider2D other)
    {
        // 查找 UI_SkillTree 脚本
        UI_SkillTree skillTree = FindObjectOfType<UI_SkillTree>();

        if (skillTree != null)
        {
            // 增加技能点
            skillTree.AddSkillPoints(skillPointsReward);

            int currentPoints = skillTree.GetSkillPoints(); 

            Debug.Log("当前技能点数: " + currentPoints);
        }
        else
        {
            Debug.LogWarning("未找到 UI_SkillTree 组件！请确保场景中有挂载 UI_SkillTree 的 GameObject。");
        }

        if (ItemCollectClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(ItemCollectClip);
            Debug.Log("播放拾取音效！");
        }
        else
        {
            Debug.LogWarning("无法播放音效：ItemCollectClip 为空 或 AudioSource 未初始化！");
        }

        // 销毁宝石
        Debug.Log("宝石即将被销毁！");
        GetComponent<Renderer>().enabled = false; // 禁用显示
        StartCoroutine(DestroyAfterDelay());
    }

    //  新增：一个协程，延时（足够播放短音效）后销毁
    private System.Collections.IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(0.7f);

        Debug.Log("延时后，现在销毁宝石！");
        Destroy(gameObject);
    }
}