using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UI_TreeConnectionDetails
{
    public UI_TreeConnectionHandler childNode;
    public NodeDirType direction;

    [Range(100f, 350f)]
    public float length;
}

public class UI_TreeConnectionHandler : MonoBehaviour
{
    private RectTransform rect_;

    [SerializeField]
    private UI_TreeConnectionDetails[] connectionDetails_;

    [SerializeField]
    private UI_TreeConection[] connections_;

    private void OnValidate()
    {
        if (rect_ == null)
            rect_ = GetComponent<RectTransform>();

        if (connectionDetails_.Length != connections_.Length)
        {
            Debug.LogWarning("Connection details length does not match connections length.");
            return;
        }
        UpdateConnections();
    }

    private void UpdateConnections()
    {
        for (int i = 0; i < connections_.Length; i++)
        {
            var detail = connectionDetails_[i];
            var conn = connections_[i];

            conn.DirectConnection(detail.direction, detail.length);
            Vector2 targetConnection = conn.GetConnectionPoint(rect_);
            detail.childNode.SetPosition(targetConnection);
        }
    }

    public void SetPosition(Vector2 position) => rect_.anchoredPosition = position;

    // Start is called before the first frame update
    void Start() { }

    // Update is called once per frame
    void Update() { }
}
