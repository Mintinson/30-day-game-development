using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TreeNode
    : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler
{
    private UI ui_;
    private UI_SkillTree skillTree_;

    //private UI_TreeConnectionHandler connectionHandler_;
    private RectTransform rect_;

    [Header("Unlock details")]
    public UI_TreeNode[] neededNodes; // Nodes that need to be unlocked first
    public UI_TreeNode[] conflictNodes; // Nodes that cannot be unlocked if this node is unlocked
    public bool isUnlocked; // Whether the skill is learned
    public bool isConflict; // whether it conflicts with other skills

    [Header("Skill details")]
    public Skill_DataSO skillData;

    [SerializeField]
    private string skillName_;

    [SerializeField]
    private int skillCost_;

    [SerializeField]
    private Image skillIcon_;

    private readonly string skillLockedColor_ = "#6A6A6A";

    private Color lastColor_;

    private void Awake()
    {
        isUnlocked = false;
        isConflict = false;
        ui_ = GetComponentInParent<UI>();
        rect_ = GetComponent<RectTransform>();
        skillTree_ = GetComponentInParent<UI_SkillTree>();
        UpdateIconColor(HexToColor(skillLockedColor_));
    }

    private void OnValidate()
    {
        if (skillData != null)
        {
            skillName_ = skillData.skillName;
            skillCost_ = skillData.skillPointCost;
            if (skillIcon_ != null)
                skillIcon_.sprite = skillData.skillIcon;
            gameObject.name = "UI_TreeNode_" + skillName_;
        }
    }

    private void Unlock()
    {
        isUnlocked = true;
        UpdateIconColor(Color.white);
        skillTree_.SpendSkillPoints(skillCost_);
        LockConflictNodes();

        skillTree_
            .skillManager.GetSkillByType(skillData.skillType)
            .SetSkillUpgrade(skillData.upgradeData);
    }

    private bool CanBeUnlocked()
    {
        if (isConflict || isUnlocked)
            return false;
        if (!skillTree_.EnoughSkillPoints(skillCost_))
        {
            return false;
        }
        foreach (var node in neededNodes)
        {
            if (!node.isUnlocked)
                return false;
        }
        foreach (var node in conflictNodes)
        {
            if (node.isUnlocked)
                return false;
        }

        return true;
    }

    private void LockConflictNodes()
    {
        foreach (var node in conflictNodes)
        {
            node.isConflict = true;
            //node.UpdateIconColor(HexToColor(skillLockedColor_));
        }
    }

    private void UpdateIconColor(Color color)
    {
        if (skillIcon_ == null)
            return;
        lastColor_ = skillIcon_.color;
        skillIcon_.color = color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
        //Debug.Log("Pointer Entered on " + gameObject.name);
        ui_.skillToolTip.ShowToolTip(true, rect_, this);
        if (!isUnlocked)
        {
            UpdateIconColor(Color.white * 0.8f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //Debug.Log("Pointer Exited from " + gameObject.name);
        //UpdateIconColor(isUnlocked ? Color.white : skillLockedColor_);
        ui_.skillToolTip.ShowToolTip(false, rect_, this);

        if (!isUnlocked)
            UpdateIconColor(lastColor_);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (CanBeUnlocked())
        {
            Unlock();
            Debug.Log("Skill Unlocked: " + gameObject.name);
        }
        else
        {
            Debug.Log("Cannot unlock skill: " + gameObject.name);
        }
        if (isConflict)
        {
            ui_.skillToolTip.ConflictClickEffect();
        }
    }

    public void Refund()
    {
        isConflict = false;
        isUnlocked = false;

        UpdateIconColor(HexToColor(skillLockedColor_));

        skillTree_.AddSkillPoints(skillCost_);
        //connectionHandler_.
    }

    private Color HexToColor(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            return color;
        }
        Debug.LogWarning("Invalid hex color string: " + hex);
        return Color.white; // Default to white if parsing fails
    }
}
