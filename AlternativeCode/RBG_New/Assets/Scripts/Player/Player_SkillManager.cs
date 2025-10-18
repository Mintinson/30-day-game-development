using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_SkillManager : MonoBehaviour
{
    // Start is called before the first frame update
    public Skill_Dash dash { get; private set; }

    void Awake()
    {
        dash = GetComponentInChildren<Skill_Dash>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Skill_Base GetSkillByType(SkillType skillType)
    {
        return skillType switch
        {
            SkillType.Dash => dash,
            _ => null,
        };
    }
}
