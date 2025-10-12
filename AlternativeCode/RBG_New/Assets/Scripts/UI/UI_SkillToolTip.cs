using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    [SerializeField]
    private TextMeshProUGUI skillName_;

    [SerializeField]
    private TextMeshProUGUI skillDescription_;

    [SerializeField]
    private TextMeshProUGUI skillRequirement_;

    public override void ShowToolTip(bool isShow, RectTransform targetRect)
    {
        base.ShowToolTip(isShow, targetRect);
    }

    public void ShowToolTip(bool isShow, RectTransform targetRect, Skill_DataSO skillData)
    {
        base.ShowToolTip(isShow, targetRect);
        if (isShow == false)
            return;
        skillName_.text = skillData.skillName;
        skillDescription_.text = skillData.skillDescription;
        skillRequirement_.text = "Requirement:\n" + "Skill Point Needed: " + skillData.skillPointCost;
    }
}
