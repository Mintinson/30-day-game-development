using UnityEngine;

public class EnemySound : MonoBehaviour
{
    [Header("走路音效")]
    public AudioClip walkClip;

    [Header("攻击音效")]
    public AudioClip attackClip;


    [Header("受击音效")]
    public AudioClip hitClip;

    private AudioSource audioSource;   // 用于播放音效的 AudioSource 组件

    void Start()
    {
        // 获取或添加一个 AudioSource 组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 设置为 2D 音效，不循环，不自动播放
        audioSource.spatialBlend = 0; // 2D 音频
        audioSource.loop = false;
        audioSource.playOnAwake = false;
    }

    /// <summary>
    /// 播放走路音效
    /// </summary>
    public void PlayWalkSound()
    {
        if (walkClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(walkClip);
        }
    }
    /// <summary>
    /// 播放攻击音效
    /// </summary>
    public void PlayAttackSound()
    {
        if (attackClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackClip);
        }
    }
    /// <summary>
    /// 播放受击音效
    /// </summary>
    public void PlayHitSound()
    {
        if (hitClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitClip);
        }
    }
}