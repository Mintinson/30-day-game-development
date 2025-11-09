using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_SkillManager : MonoBehaviour
{
    // Start is called before the first frame update
    public Skill_Dash dash { get; private set; }
    //public Skill_Blade blade { get; private set; }
    public Skill_Blade_MultiUpgrade blade { get; private set; }

    void Awake()
    {
        dash = GetComponentInChildren<Skill_Dash>();
        blade = GetComponentInChildren<Skill_Blade_MultiUpgrade>();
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
            SkillType.Blade => blade,
            _ => null,
        };
    }
}
