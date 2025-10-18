using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_VFX : Entity_VFX
{
    [Header("Image Dash VFX")]
    [Range(0.1f, 0.5f)]
    [SerializeField]
    private float imageDashVFXInterval_ = 0.15f;

    [SerializeField]
    private GameObject imageDashPrefab_;

    private Coroutine imageDashCo;


    public void DoImageEchoEffect(float duration)
    {
        if (imageDashCo != null)
        {
            StopCoroutine(imageDashCo);
        }
        imageDashCo = StartCoroutine(ImageDashCo(duration));
    }
    private IEnumerator ImageDashCo(float duration)
    {
        float timeTracker = 0;

        while (timeTracker < duration)
        {
            CreateImageShadow();
            yield return new WaitForSeconds(imageDashVFXInterval_);
            timeTracker += imageDashVFXInterval_;
        }
    }

    private void CreateImageShadow()
    {
        GameObject imageShadow = Instantiate(
            imageDashPrefab_,
            transform.position,
            transform.rotation
        );
        imageShadow.GetComponentInChildren<SpriteRenderer>().sprite = spriteRenderer_.sprite;
    }
}
