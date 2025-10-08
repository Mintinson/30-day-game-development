using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    public Stat maxHealth;
    public Stats_MainGroup mainStats;
    public Stat_DefendGroup defendStats;
    public Stat_AttackGroup attackStats;

    public float GetPhysicalDamage()
    {
        float baseDamage = GetBaseDamage();
        if (UnityEngine.Random.Range(0f, 100f) < GetCritcalChance())
        {
            return baseDamage * (1 + (GetCritcalRatio()));
        }
        return baseDamage;
    }

    public float GetFireDamage()
    {
        return attackStats.fireDamage.GetValue();
    }

    public float GetArmorMitigation(float penetration)
    {
        float totalArmor = defendStats.armor.GetValue();

        totalArmor = totalArmor * Mathf.Clamp01(1 - penetration);

        float mitigation = totalArmor / (totalArmor + 100);

        // 如果需要的话，可以在这里添加对减伤比例的限制
        //mitigation  = Mathf.Clamp(mitigation, 0, 0.9f); // 限制减伤比例在0到90%之间

        return mitigation;
    }

    public float GetArmorPenetration()
    {
        return attackStats.armorPenetration.GetValue() / 100;
    }

    public float GetBaseDamage()
    {
        return attackStats.attackPower.GetValue() + mainStats.strength.GetValue() * 1;
    }

    public float GetMaxHealth()
    {
        return maxHealth.GetValue() + mainStats.vitality.GetValue() * 1;
    }

    public float GetEvasion()
    {
        return defendStats.evasion.GetValue() + mainStats.agiity.GetValue() * 0.2f;
    }

    public float GetCritcalChance()
    {
        return attackStats.criticalChance.GetValue() + mainStats.intelligence.GetValue() * 0.1f;
    }

    // return with range [0, +inf)

    public float GetCritcalRatio()
    {
        return attackStats.criticalDamage.GetValue() / 100;
    }
}
