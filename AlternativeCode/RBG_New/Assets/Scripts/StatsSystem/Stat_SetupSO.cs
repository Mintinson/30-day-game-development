using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DefaultStatSetup", menuName = "Entity Setup/Stat setup")]
public class Stat_SetupSO : ScriptableObject
{
    [Header("Resources")]
    public float maxHealth = 10f;
    public float healthReg;

    [Header("Attack")]
    public float attackPower = 1f;
    public float attackSpeedMultiplier = 1f;
    public float criticalChance = 0.0f; // in percentage
    public float criticalDamage = 1.5f; // attacks per second
    public float armorPenetration = 0.0f; // in percentage
    public ElementType elementType = ElementType.None;
    public float fireDamage = 0f;
    public float iceDamage = 0f;

    [Header("Defend")]
    public float armor = 0f;
    public float evasion = 0.0f;
    public float magicResist = 0.0f;
    public float fireResist = 0.0f;
    public float iceResist = 0.0f;

    [Header("Main Stats")]
    public float strength = 0.0f;
    public float agility = 0.0f;
    public float intelligence = 0.0f;
    public float vitality = 0.0f;
}
