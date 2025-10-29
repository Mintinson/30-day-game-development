using UnityEngine;

public class ItemCollect : MonoBehaviour
{
    [Tooltip("捡起该宝石时给予玩家的技能点数量")]
    public int skillPointsReward = 1;

    // 可选：用于播放音效或特效的引用
    // public AudioClip pickUpSound;
    // public ParticleSystem pickUpEffect;
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查是不是玩家触碰了这个宝石
        if (other.CompareTag("Player"))
        {
            Debug.Log("玩家触发了宝石，准备给予技能点并销毁！");
            GiveSkillPointsAndDestroy();
        }
    }

    private void GiveSkillPointsAndDestroy()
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

        // 销毁宝石
        Debug.Log("宝石即将被销毁！");
        Destroy(gameObject);
    }
}