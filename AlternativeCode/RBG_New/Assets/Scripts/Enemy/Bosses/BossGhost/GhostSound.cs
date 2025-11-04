using System.Collections;
using UnityEngine;

public class GhostSound : MonoBehaviour
{
    private AudioSource audioSource_;

    [Header("攻击音效")]
    public AudioClip attackClip;

    [Header("冲刺音效")]
    public AudioClip dashClip;

    [Header("爆炸音效")]
    public AudioClip explosionClip;

    [Header("战斗背景音乐")]
    public AudioClip bossBattleMusic;
    private AudioSource BGMSource_;
    Coroutine BGMCoroutine_;

    public float fadeDuration = 2.0f;
    private float originalVolume_;

    void Start()
    {
        // 获取或添加一个 AudioSource 组件

            audioSource_ = gameObject.AddComponent<AudioSource>();

        // 设置为 2D 音效，不循环，不自动播放
        audioSource_.spatialBlend = 0; // 2D 音频
        audioSource_.loop = false;
        audioSource_.playOnAwake = false;

        BGMSource_ = gameObject.AddComponent<AudioSource>();
        BGMSource_.clip = bossBattleMusic;
        BGMSource_.loop = true;
        BGMSource_.volume = 0;
        //originalVolume_ = BGMSource_.volume;

    }

    /// <summary>
    /// 播放冲刺音效
    /// </summary>
    public void PlayDashSound()
    {
        if (dashClip != null && audioSource_ != null)
        {
            audioSource_.PlayOneShot(dashClip);
        }
    }

    /// <summary>
    /// 播放攻击音效
    /// </summary>
    public void PlayAttackSound()
    {
        if (attackClip != null && audioSource_ != null)
        {
            audioSource_.PlayOneShot(attackClip);
        }
    }

    // 进入战斗时调用
    public void EnterCombat()
    {

        if (bossBattleMusic == null || BGMSource_ == null)
        {
            Debug.LogWarning("战斗背景音乐或音频源未设置！");
            return;
        }

        BGMSource_.Play();
        BGMSource_.volume = 1.0f;
        
    }

    // 退出战斗时调用
    public void ExitCombat()
    {
        if (bossBattleMusic == null || BGMSource_ == null)
        {
            Debug.LogWarning("战斗背景音乐或音频源未设置！");
            return;
        }
        if (BGMCoroutine_ != null)
        {
            StopCoroutine(BGMCoroutine_);
        }
        originalVolume_ = BGMSource_.volume;

        BGMCoroutine_ = StartCoroutine(FadeOutBGM());

    }

    // 背景音乐淡出
    private IEnumerator FadeOutBGM()
    {
        float startVolume = BGMSource_.volume;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            BGMSource_.volume = Mathf.Lerp(startVolume, 0, timer / fadeDuration);
            yield return null;
        }

        BGMSource_.volume = 0;
        BGMSource_.Stop();
    }
}
