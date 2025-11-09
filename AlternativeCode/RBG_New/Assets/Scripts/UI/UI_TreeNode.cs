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

    [Header("Boss Unlock Requirements")]
    /// <summary>
    /// 是否需要击败Boss才能解锁
    /// </summary>
    public bool requiresBossDefeat = false;

    /// <summary>
    /// 需要击败的Boss名称
    /// 示例："Boss_Ghost", "Boss_Ice", "Boss_Golem"
    /// </summary>
    public string requiredBossName = "";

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

            // 自动设置Boss解锁条件
            AutoSetBossRequirement();
        }
    }

    /// <summary>
    /// 根据升级类型自动设置Boss解锁条件
    /// </summary>
    private void AutoSetBossRequirement()
    {
        if (skillData?.upgradeData == null)
            return;

        var upgradeType = skillData.upgradeData.upgradeType;

        // 检查是否需要GameProgressManager
        if (GameProgressManager.Instance != null)
        {
            requiredBossName = GameProgressManager.Instance.GetRequiredBossName(upgradeType);
            requiresBossDefeat = !string.IsNullOrEmpty(requiredBossName);
        }
        else
        {
            // 如果没有GameProgressManager，使用硬编码的规则
            switch (upgradeType)
            {
                case SkillUpgradeType.Dash_DashEnable:
                    requiresBossDefeat = true;
                    requiredBossName = "Boss_Ghost";
                    break;
                case SkillUpgradeType.Dash_DecreaseCooldown:
                case SkillUpgradeType.Dash_IncreaseDistance:
                case SkillUpgradeType.Dash_Invincibility:
                    break;

                case SkillUpgradeType.Blade_Ice:
                    requiresBossDefeat = true;
                    requiredBossName = "Boss_Ice";
                    break;

                case SkillUpgradeType.Blade_Fire:
                    requiresBossDefeat = true;
                    requiredBossName = "Boss_Golem";
                    break;

                case SkillUpgradeType.Blade_Sharpness:
                default:
                    requiresBossDefeat = false;
                    requiredBossName = "";
                    break;
            }
        }
    }

    private void Unlock()
    {
        isUnlocked = true;
        UpdateIconColor(Color.white);
        skillTree_.SpendSkillPoints(skillCost_);
        LockConflictNodes();

        // 应用技能升级
        var skill = skillTree_.skillManager.GetSkillByType(skillData.skillType);

        if (skill != null)
        {
            // 检查是否为MultiUpgrade版本的Skill_Blade
            if (skill is Skill_Blade_MultiUpgrade bladeMulti)
            {
                // 使用UnlockUpgrade方法
                bladeMulti.UnlockUpgrade(skillData.upgradeData.upgradeType);
                Debug.Log($"[UI_TreeNode] MultiUpgrade: {skillData.upgradeData.upgradeType} 已解锁");
            }
            else
            {
                // 使用传统的SetSkillUpgrade方法
                skill.SetSkillUpgrade(skillData.upgradeData);
                skill.isUnlocked = true;

                // 如果是Skill_Blade原版，需要手动调用OnStartEffect
                if (skill is Skill_Blade blade)
                {
                    blade.OnStartEffect();
                }
            }
        }
        else
        {
            Debug.LogError($"[UI_TreeNode] 未找到技能: {skillData.skillType}");
        }
    }

    private bool CanBeUnlocked()
    {
        if (isConflict || isUnlocked)
            return false;

        // 检查技能点是否足够
        if (!skillTree_.EnoughSkillPoints(skillCost_))
        {
            return false;
        }

        // 检查前置节点是否已解锁
        foreach (var node in neededNodes)
        {
            if (!node.isUnlocked)
                return false;
        }

        // 检查冲突节点
        foreach (var node in conflictNodes)
        {
            if (node.isUnlocked)
                return false;
        }

        // 检查Boss击败条件
        if (requiresBossDefeat)
        {
            if (GameProgressManager.Instance == null)
            {
                Debug.LogWarning("[UI_TreeNode] GameProgressManager不存在，无法检查Boss条件");
                return false;
            }

            if (!GameProgressManager.Instance.IsBossDefeated(requiredBossName))
            {
                // Boss未击败，无法解锁
                return false;
            }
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
