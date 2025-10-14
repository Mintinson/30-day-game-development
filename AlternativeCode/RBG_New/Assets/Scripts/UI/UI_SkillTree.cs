using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_SkillTree : MonoBehaviour
{
    public int skillPoints;

    public bool EnoughSkillPoints(int cost)
    {
        return skillPoints >= cost;
    }

    public void SpendSkillPoints(int cost)
    {
        skillPoints -= cost;
    }
}
