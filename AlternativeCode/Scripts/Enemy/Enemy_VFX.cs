using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_VFX : Entity_VFX
{
    [Header("Counter Attack Windows")]
    [SerializeField]
    private GameObject attackAlert_;

    public void SetAttackAlert(bool value)
    {
        if (attackAlert_ == null)
            return;
        attackAlert_.SetActive(value);
    }
}
