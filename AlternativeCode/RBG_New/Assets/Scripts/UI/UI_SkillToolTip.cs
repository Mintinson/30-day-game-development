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

    public void ShowToolTip(bool isShow, RectTransform targetRect, UI_TreeNode node)
    {
        base.ShowToolTip(isShow, targetRect);
        if (isShow == false)
            return;
        skillName_.text = node.skillData.skillName;
        skillDescription_.text = node.skillData.skillDescription;
        //skillRequirement_.text = "Requirement:\n" + "Skill Point Needed: " + node.skillData.skillPointCost;
        skillRequirement_.text = node.isConflict
            //? $"<color={infoColor}>- {conflictText}</color>"
            ? GetColorText(infoColor, conflictText)
            : GetRequirementText(node.skillData.skillPointCost, node.neededNodes);
    }

    private string GetRequirementText(int skillCost, UI_TreeNode[] neededNodes)
    {
        StringBuilder builder = new();

        builder.AppendLine("Requirement:");

        string costColor = skillTree_.EnoughSkillPoints(skillCost) ? metColor_ : unmetColor;

        //builder.AppendLine($"<color={costColor}>- {skillCost} skill points </color>");
        builder.AppendLine(GetColorText(costColor, skillCost.ToString()));

        foreach (var node in neededNodes)
        {
            string nodeColor = node.isUnlocked ? metColor_ : unmetColor;
            //builder.AppendLine($"<color={nodeColor}>- {node.skillData.name} </color>");
            builder.AppendLine(GetColorText(nodeColor, node.skillData.name));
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

    private string GetColorText(Color color, string text)
    {
        return $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{text}</color>";
    }

    private string GetColorText(string color, string text)
    {
        return $"<color={color}>{text}</color>";
    }
}
