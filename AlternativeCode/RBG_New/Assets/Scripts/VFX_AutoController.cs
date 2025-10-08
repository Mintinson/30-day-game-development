using System;
using UnityEngine;

public class VFX_AutoController : MonoBehaviour
{
    [SerializeField] private bool isAutoDestroy = true;

    [SerializeField] private float autoDestroyDelay = 1.0f;

    [Header("RandomPosition")]
    [SerializeField] private bool isRandomPosition = false;
    [SerializeField] private float xMinOffset = -.3f;
    [SerializeField] private float xMaxOffset = .3f;

    [Space]
    [SerializeField] private float yMinOffset = -.3f;
    [SerializeField] private float yMaxOffset = .3f;

    [Space]
    [SerializeField] private bool isRandomRotation = false;
    [SerializeField] private float minRotation = 0f;
    [SerializeField] private float maxRotation = 360f;

    public void Start()
    {
        ApplyRandomOffset();
        ApplyRandomRotation();
        if (isAutoDestroy)
        {
            Destroy(gameObject, autoDestroyDelay);
        }
    }
    private void ApplyRandomOffset()
    {
        if (isRandomPosition)
        {
            float xOffset = UnityEngine.Random.Range(xMinOffset, xMaxOffset);
            float yOffset = UnityEngine.Random.Range(yMinOffset, yMaxOffset);
            transform.position += new Vector3(xOffset, yOffset, 0);
        }
    }

    private void ApplyRandomRotation()
    {
        if (isRandomRotation)
        {
            float rotation = UnityEngine.Random.Range(minRotation, maxRotation);
            transform.Rotate(0, 0, rotation);
        }
    }
}
