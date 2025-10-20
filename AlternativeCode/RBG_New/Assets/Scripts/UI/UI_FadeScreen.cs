using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_FadeScreen : MonoBehaviour
{
    private Image fadeImage_;
    public Coroutine fadeEffectCo { get; private set; }

    private void Awake()
    {
        fadeImage_ = GetComponent<Image>();
        fadeImage_.color = new Color(0, 0, 0, 0);

    }

    private void FadeEffect(float targetAlpha, float duration)
    {
        if (fadeEffectCo != null)
        {
            StopCoroutine(fadeEffectCo);
        }
        fadeEffectCo = StartCoroutine(FadeEffectCo(targetAlpha, duration));
    }

    public void FadeIn(float duration = 1)
    {
        fadeImage_.color = new Color(0, 0, 0, 1);

        FadeEffect(0f, duration);
    }

    public void FadeOut(float duration = 1)
    {
        fadeImage_.color = new Color(0, 0, 0, 0);
        FadeEffect(1f, duration);
    }


    private IEnumerator FadeEffectCo(float targetAlpha, float duration)
    {
        float startAlpha = fadeImage_.color.a;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            var color = fadeImage_.color;

            color.a = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);

            fadeImage_.color = color;
            yield return null;
        }
        fadeImage_.color = new Color(fadeImage_.color.r, fadeImage_.color.g, fadeImage_.color.b, targetAlpha);
    }
}

