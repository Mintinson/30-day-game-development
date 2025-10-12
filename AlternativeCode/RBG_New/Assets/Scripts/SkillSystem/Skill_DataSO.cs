using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillData_", menuName = "Entity Setup/Skill Data")]
public class Skill_DataSO : ScriptableObject
{
    public string skillName = "New Skill";
    [TextArea]
    public string skillDescription = "Skill Description";
    public Sprite skillIcon;
    public int skillPointCost = 1;
    public enum SkillType
    {
        Passive,
        Active,
        Ultimate
    }
    public SkillType skillType = SkillType.Passive;
    public enum TargetType
    {
        Self,
        Ally,
        Enemy,
        Area
    }
    public TargetType targetType = TargetType.Self;
    public float cooldownTime = 0f; // in seconds
    public float manaCost = 0f;
    // Add more fields as needed, such as effects, duration, etc.
}
