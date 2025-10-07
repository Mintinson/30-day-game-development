using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Combat : Entity_Coombat
{
    [Header("Counter Attack Details")]
    [SerializeField] private float counterAttackWindow = 0.2f;

    public bool HandleCounterAttack()
    {
        bool hasCounter = false;

        foreach (Collider2D collider in GetDetectedColliders())
        {
            // 尝试获取可以反击的组件
            ICounterable target = collider.GetComponent<ICounterable>();

            if (target != null)
            {
                if (target.CanBeCountered)  // 这样如果格挡不成功，玩家不会播放格挡动画
                {
                    target.HandleCounter();
                    hasCounter = true;

                }
            }
        }
        return hasCounter;
    }

    public float GetCounterAttackWindow() => counterAttackWindow;
}
