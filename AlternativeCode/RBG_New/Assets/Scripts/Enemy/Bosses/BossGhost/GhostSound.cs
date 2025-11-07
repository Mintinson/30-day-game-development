using UnityEngine;

public class GhostSound : MonoBehaviour
{
    [Header("走路音效")]
    public AudioClip walkClip;

    [Header("跳跃音效")]
    public AudioClip jumpClip;

    [Header("冲刺音效")]
    public AudioClip dashClip;

    [Header("攻击音效")]
    public AudioClip attackClip;

    [Header("落地音效")]
    public AudioClip landClip;

    [Header("受击音效")]
    public AudioClip hitClip;

    [Header("技能蓄力")]
    public AudioClip skillChargeClip;
    [Header("技能冲刺")]
    public AudioClip skillDashClip;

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
    /// 播放跳跃音效
    /// </summary>
    public void PlayJumpSound()
    {
        if (jumpClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(jumpClip);
        }
    }

    /// <summary>
    /// 播放冲刺音效
    /// </summary>
    public void PlayDashSound()
    {
        if (dashClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(dashClip);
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
    /// 播放落地音效
    /// </summary>
    public void PlayLandSound()
    {
        if (landClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(landClip);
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

    public void PlayChargeSound()
    {
        if (skillChargeClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(skillChargeClip, 0.5f);
        }
    }

    public void PlaySkillDashSound()
    {
        if (skillDashClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(skillDashClip, 0.5f);
        }
    }


}
