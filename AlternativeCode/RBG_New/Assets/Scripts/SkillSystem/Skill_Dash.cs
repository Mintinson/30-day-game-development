using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill_Dash : Skill_Base
{
    public void OnStartEffect()
    {
        if (Unlocked(SkillUpgradeType.Dash_DecreaseCooldown)) { }
        if (Unlocked(SkillUpgradeType.Dash_IncreaseDistance)) { }
        if (Unlocked(SkillUpgradeType.Dash_Invincibility)) { }
    }
}
