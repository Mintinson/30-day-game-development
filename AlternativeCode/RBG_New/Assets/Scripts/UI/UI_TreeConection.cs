using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class UI_TreeConection : MonoBehaviour
{

    [SerializeField] private RectTransform connectionPoint_;
    [SerializeField] private RectTransform connectionLength_;
    [SerializeField] private RectTransform childNodeConnectionPoint_;
    internal void DirectConnection(NodeDirType direction, float length)
    {
        bool shouldBeActive = direction != NodeDirType.None;
        float finalLength = shouldBeActive ? length : 0f;
        float angle = GetDirectionAngle(direction);

        connectionPoint_.localRotation = Quaternion.Euler(0f, 0f, angle);
        connectionLength_.sizeDelta = new Vector2(finalLength, connectionLength_.sizeDelta.y);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    internal Vector2 GetConnectionPoint(RectTransform rect_)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect_.parent as RectTransform,
            childNodeConnectionPoint_.position,
            null,
            out Vector2 localPoint);
        return localPoint;
    }

    private float GetDirectionAngle(NodeDirType direction)
    {
        return direction switch
        {
            NodeDirType.Up => 90f,
            NodeDirType.Down => 270f,
            NodeDirType.Left => 180f,
            NodeDirType.Right => 0f,
            NodeDirType.UpLeft => 135f,
            NodeDirType.UpRight => 45f,
            NodeDirType.DownLeft => 225f,
            NodeDirType.DownRight => 315f,
            _ => 0f,
        };
    }


}

public enum NodeDirType
{
    None,
    Up,
    Down,
    Left,
    Right,
    UpLeft,
    UpRight,
    DownLeft,
    DownRight
}