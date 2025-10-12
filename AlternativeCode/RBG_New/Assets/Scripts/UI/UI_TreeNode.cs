using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TreeNode
    : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler
{

    private UI ui;
    private RectTransform rect_;

    [SerializeField]
    private Skill_DataSO skillData_;

    [SerializeField]
    private string skillName_;

    [SerializeField]
    private Image skillIcon_;

    private readonly string skillLockedColor_ = "#6A6A6A";

    public bool isUnlocked; // Whether the skill is learned
    public bool isConflict; // whether it conflicts with other skills


    private Color lastColor_;

    private void Awake()
    {
        isUnlocked = false;
        isConflict = false;
        ui = GetComponentInParent<UI>();
        rect_ = GetComponent<RectTransform>();
        UpdateIconColor(HexToColor(skillLockedColor_));
    }

    private void OnValidate()
    {
        if (skillData_ != null)
        {
            skillName_ = skillData_.skillName;
            if (skillIcon_ != null)
                skillIcon_.sprite = skillData_.skillIcon;
            gameObject.name = "UI_TreeNode_" + skillName_;
        }
    }

    private void Unlock()
    {
        isUnlocked = true;
        UpdateIconColor(Color.white);
    }

    private bool CanBeUnlocked()
    {
        if (isConflict || isUnlocked)
            return false;
        return true;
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
        ui.skillToolTip.ShowToolTip(true, rect_, skillData_);
        if (!isUnlocked)
        {
            UpdateIconColor(Color.white * 0.8f);

        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //Debug.Log("Pointer Exited from " + gameObject.name);
        //UpdateIconColor(isUnlocked ? Color.white : skillLockedColor_);
        ui.skillToolTip.ShowToolTip(false, rect_, skillData_);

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
