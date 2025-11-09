using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    private UI ui_;
    private UI_SkillTree skillTree_;

    [SerializeField]
    private TextMeshProUGUI skillName_;

    [SerializeField]
    private TextMeshProUGUI skillDescription_;

    [SerializeField]
    private TextMeshProUGUI skillRequirement_;

    private readonly string metColor_ = "#28E523";
    private readonly string unmetColor = "#EC571C";
    private readonly string infoColor = "#4472C4";
    private readonly string conflictText =
        "This Skill is conflict with other skills, please lock other skills first.";
    private Coroutine textEffectCo_;

    protected override void Awake()
    {
        base.Awake();
        ui_ = GetComponentInParent<UI>();
        skillTree_ = ui_.GetComponentInChildren<UI_SkillTree>(true);
    }


    public override void ShowToolTip(bool isShow, RectTransform targetRect)
    {
        if (targetRect == null)
            return;
        base.ShowToolTip(isShow, targetRect);
    }

    private string GetColorText(Color color, string text)
    {
        return $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{text}</color>";
    }

    private string GetColorText(string color, string text)
    {
        return $"<color={color}>{text}</color>";
    }

    /// <summary>
    /// 显示技能节点的提示信息
    /// 包含Boss解锁条件
    /// </summary>
    /// <param name="isShow">是否显示</param>
    /// <param name="targetRect">目标矩形</param>
    /// <param name="node">技能节点</param>
    public void ShowToolTip(bool isShow, RectTransform targetRect, UI_TreeNode node)
    {
        base.ShowToolTip(isShow, targetRect);
        if (isShow == false)
            return;

        skillName_.text = node.skillData.skillName;
        skillDescription_.text = node.skillData.skillDescription;

        if (node.isConflict)
        {
            skillRequirement_.text = GetColorText(infoColor, conflictText);
        }
        else
        {
            skillRequirement_.text = GetRequirementTextWithBoss(node);
        }
    }

    /// <summary>
    /// 获取包含Boss条件的需求文本
    /// </summary>
    /// <param name="node">技能节点</param>
    /// <returns>需求文本</returns>
    private string GetRequirementTextWithBoss(UI_TreeNode node)
    {
        StringBuilder builder = new();

        builder.AppendLine("Requirement:");

        // 技能点需求
        string costColor = skillTree_.EnoughSkillPoints(node.skillData.skillPointCost) ? metColor_ : unmetColor;
        builder.AppendLine(GetColorText(costColor, $"- {node.skillData.skillPointCost} skill points"));

        // 前置技能需求
        foreach (var neededNode in node.neededNodes)
        {
            string nodeColor = neededNode.isUnlocked ? metColor_ : unmetColor;
            builder.AppendLine(GetColorText(nodeColor, $"- {neededNode.skillData.skillName}"));
        }

        // Boss击败需求
        if (node.requiresBossDefeat && !string.IsNullOrEmpty(node.requiredBossName))
        {
            bool bossDefeated = false;
            string bossDisplayName = node.requiredBossName;

            if (GameProgressManager.Instance != null)
            {
                bossDefeated = GameProgressManager.Instance.IsBossDefeated(node.requiredBossName);
                bossDisplayName = GameProgressManager.Instance.GetBossDisplayName(node.requiredBossName);
            }

            string bossColor = bossDefeated ? metColor_ : unmetColor;
            builder.AppendLine(GetColorText(bossColor, $"- Defeat {bossDisplayName}"));
        }

        return builder.ToString();
    }

    public void ConflictClickEffect()
    {
        if (textEffectCo_ != null)
            StopCoroutine(textEffectCo_);
        textEffectCo_ = StartCoroutine(TextBlinkEffectCo(skillRequirement_, 0.15f, 3));
    }

    private IEnumerator TextBlinkEffectCo(TextMeshProUGUI text, float blinkInterval, int blinkCount)
    {
        for (int i = 0; i < blinkCount; i++)
        {
            text.text = GetColorText("#ff0000", conflictText);
            yield return new WaitForSeconds(blinkInterval);
            text.text = GetColorText(infoColor, conflictText);

            yield return new WaitForSeconds(blinkInterval);
        }
    }
}
