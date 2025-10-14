using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{
    private RectTransform rect_;

    [SerializeField]
    private Vector2 offset_;

    protected virtual void Awake()
    {
        rect_ = GetComponent<RectTransform>();
    }

    // Start is called before the first frame update
    void Start() { }

    // Update is called once per frame
    void Update() { }

    public virtual void ShowToolTip(bool isShow, RectTransform targetRect)
    {
        if (isShow)
        {
            UpdatePosition(targetRect);
        }
        else
        {
            rect_.position = new Vector2(10000, 10000); // Move it out of screen
        }
    }

    private void UpdatePosition(RectTransform targetRect)
    {
        float screenCenter = Screen.width / 2f;
        float screenHeight = Screen.height;
        float screenBottom = 0;

        Vector2 targetPosition = targetRect.position;

        // if the target is on the left side of the screen, show tooltip with offset to the right
        // else show it with offset to the left
        targetPosition.x =
            targetPosition.x > screenCenter
                ? targetPosition.x - offset_.x
                : targetPosition.x + offset_.x;

        float rectHeightHalf = rect_.sizeDelta.y / 2.0f;

        float topY = targetPosition.y + rectHeightHalf;
        float bottomY = targetPosition.y - rectHeightHalf;

        if (topY > screenHeight)
        {
            targetPosition.y = screenHeight - rectHeightHalf + offset_.y;
        }
        else if (bottomY < screenBottom)
        {
            targetPosition.y = screenBottom + rectHeightHalf - offset_.y;
        }


        rect_.position = targetPosition;
    }
}
