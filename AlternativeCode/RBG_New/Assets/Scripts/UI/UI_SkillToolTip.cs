using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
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

    protected override void Awake()
    {
        base.Awake();

        skillTree_ = GetComponentInParent<UI_SkillTree>();
    }

    public override void ShowToolTip(bool isShow, RectTransform targetRect)
    {
        base.ShowToolTip(isShow, targetRect);
    }

    public void ShowToolTip(bool isShow, RectTransform targetRect, UI_TreeNode node)
    {
        base.ShowToolTip(isShow, targetRect);
        if (isShow == false)
            return;
        skillName_.text = node.skillData.skillName;
        skillDescription_.text = node.skillData.skillDescription;
        //skillRequirement_.text = "Requirement:\n" + "Skill Point Needed: " + node.skillData.skillPointCost;
        skillRequirement_.text = node.isConflict
            ? $"<color={infoColor}>- {conflictText}</color>"
            : GetRequirementText(node.skillData.skillPointCost, node.neededNodes);
    }

    private string GetRequirementText(int skillCost, UI_TreeNode[] neededNodes)
    {
        StringBuilder builder = new();

        builder.AppendLine("Requirement:");

        string costColor = skillTree_.EnoughSkillPoints(skillCost) ? metColor_ : unmetColor;

        builder.AppendLine($"<color={costColor}>- {skillCost} skill points </color>");

        foreach (var node in neededNodes)
        {
            string nodeColor = node.isUnlocked ? metColor_ : unmetColor;
            builder.AppendLine($"<color={nodeColor}>- {node.skillData.name} </color>");
        }
        return builder.ToString();
    }
}
