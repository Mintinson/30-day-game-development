using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillData_", menuName = "Entity Setup/Skill Data")]
public class Skill_DataSO : ScriptableObject
{
    public string skillName = "New Skill";
    [TextArea]
    public string skillDescription = "Skill Description";
    public Sprite skillIcon;
    public int skillPointCost = 1;

    public SkillType skillType;
    public UpgradeData upgradeData;
    // Add more fields as needed, such as effects, duration, etc.
}

[Serializable]
public class UpgradeData
{
    public SkillUpgradeType upgradeType;
    public float coolDown;
}