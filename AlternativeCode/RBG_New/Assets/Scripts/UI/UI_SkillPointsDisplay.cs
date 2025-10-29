using UnityEngine;
using TMPro;

public class SkillPointDisplay : MonoBehaviour
{
    [Tooltip("拖入显示技能点的 UI Text（比如 UGUI 的 Text）")]
    public TMPro.TextMeshProUGUI uiText;

    [Tooltip("拖入挂载了 UI_SkillTree 的 GameObject（比如 Canvas 下的管理器）")]
    public UI_SkillTree skillTree; // 引用技能系统

    void Start()
    {
        // 如果没有手动拖入，可以尝试自动查找（备用方案）
        if (skillTree == null)
        {
            skillTree = FindObjectOfType<UI_SkillTree>();
            if (skillTree == null)
            {
                Debug.LogError("未找到 UI_SkillTree！请确保场景中有该组件，并在 Inspector 中正确设置。");
            }
        }
    }

    void Update()
    {
        if (skillTree != null && uiText != null)
        {
            // 获取当前技能点
            int currentPoints = skillTree.GetSkillPoints();

            // 更新 UI 显示，比如：技能点: 5
            uiText.text = "SkillPoints:" + currentPoints;
        }
    }
}