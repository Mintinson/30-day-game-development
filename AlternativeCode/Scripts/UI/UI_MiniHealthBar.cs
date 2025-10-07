using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_MiniHealthBar : MonoBehaviour
{
    private Entity entity_;

    private void Awake()
    {
        entity_ = GetComponentInParent<Entity   >();
    }

    private void OnEnable()
    {
        entity_.OnFlipped += HandleFlip;
    }

    private void OnDisable()
    {
        entity_.OnFlipped -= HandleFlip;
    }

    private void HandleFlip() => transform.rotation = Quaternion.identity;
}
