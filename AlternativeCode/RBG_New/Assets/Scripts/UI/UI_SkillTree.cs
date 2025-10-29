using UnityEngine;

public class UI_SkillTree : MonoBehaviour
{
    [SerializeField]
    private int skillPoints;

    [SerializeField]
    private UI_TreeConnectionHandler[] parentNodes;

    public Player_SkillManager skillManager { get; private set; }

    private void Awake()
    {
        skillManager = FindObjectOfType<Player_SkillManager>();
    }

    private void Start()
    {
        UpdateAllConnections();
    }

    public bool EnoughSkillPoints(int cost)
    {
        return skillPoints >= cost;
    }

    public void SpendSkillPoints(int cost)
    {
        skillPoints -= cost;
    }
    [ContextMenu("Reset Skill Tree")]
    public void RefundAllSkills()
    {
        UI_TreeNode[] skillNode = GetComponentsInChildren<UI_TreeNode>();
        foreach (var node in skillNode)
        {
            node.Refund();
        }
    }

    public void AddSkillPoints(int amount)
    {
        skillPoints += amount;
    }

    [ContextMenu("Update All Connections")]
    public void UpdateAllConnections()
    {
        foreach (var node in parentNodes)
        {
            node.UpdateAllConnections();
        }
    }

    // 新增：提供一个公共方法，返回当前技能点数
    public int GetSkillPoints()
    {
        return skillPoints;
    }
}
