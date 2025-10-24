using System.Collections;
using UnityEngine;

public class VFX_AutoController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer_;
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

    [Header("Fade Effect")]
    [SerializeField] private bool canFade;
    [SerializeField] private float fadeSpeed = 1.0f;

    private void Awake()
    {
        spriteRenderer_ = GetComponentInChildren<SpriteRenderer>();
    }

    public void Start()
    {
        if (canFade)
        {
            StartCoroutine(FadeCo());
        }
        ApplyRandomOffset();
        ApplyRandomRotation();
        if (isAutoDestroy)
        {
            Debug.Log("Auto Destroy in " + autoDestroyDelay + " seconds.");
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

    private IEnumerator FadeCo()
    {
        Color targetColor = Color.white;

        while (targetColor.a > 0)
        {
            targetColor.a -= (fadeSpeed * Time.deltaTime);
            spriteRenderer_.color = targetColor;
            yield return null;
        }

        spriteRenderer_.color = targetColor;

    }
}
