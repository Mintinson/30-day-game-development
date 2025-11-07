using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 一个数据驱动的通用音效管理器。
/// 它可以被附加到任何需要播放多种音效的实体上（玩家、敌人、Boss等）。
/// 声音在 Inspector 中通过 "Sound Bank" 列表进行配置。
/// 原解决方案中，音效是通过硬编码的 AudioSource 组件播放的，这种方式缺乏灵活性且难以维护。
/// 而且有大量重复代码。
/// 当然，这种方式使用字符串来标识声音，可能会有拼写错误的问题，以及难以追踪引用。
/// </summary>
public class EntitySoundManager : MonoBehaviour
{
    [System.Serializable]
    public class SoundEntry
    {
        public string soundName;  // 用于代码调用的名称 (例如 "Walk", "Jump", "SkillCharge")
        public AudioClip audioClip;
        [Range(0f, 1f)]
        public float volume = 1.0f;
    }

    [Header("声音库")]
    [Tooltip("在此处配置该实体能发出的所有声音")]
    public List<SoundEntry> soundBank; // 在 Inspector 中配置

    private AudioSource audioSource_;
    private Dictionary<string, SoundEntry> soundDictionary_; // 用于快速查找

    private void Awake()
    {
        audioSource_ = GetComponent<AudioSource>();
        if (audioSource_ == null)
        {
            audioSource_ = gameObject.AddComponent<AudioSource>();
        }

        audioSource_.spatialBlend = 0; // 2D 音频
        audioSource_.loop = false;
        audioSource_.playOnAwake = false;

        soundDictionary_ = new Dictionary<string, SoundEntry>();
        foreach (var entry in soundBank)
        {
            if (!soundDictionary_.ContainsKey(entry.soundName))
            {
                soundDictionary_[entry.soundName] = entry;
            }
            else
            {
                Debug.LogWarning($"[EntitySoundManager] 在 {gameObject.name} 上重复的声音名称: {entry.soundName}");
            }
        }
    }

    /// <summary>
    /// 播放指定名称的声音。
    /// </summary>
    /// <param name="soundName">在 Inspector 的 "Sound Bank" 中配置的名称</param>
    public void PlaySoundOnce(string soundName)
    {
        if (soundDictionary_.TryGetValue(soundName, out SoundEntry entry))
        {
            if (entry.audioClip != null && audioSource_ != null)
            {
                // 播放声音，并使用配置的音量
                audioSource_.PlayOneShot(entry.audioClip, entry.volume);
            }
        }
        else
        {
            // TODO: 也许不需要？
            Debug.LogWarning($"[EntitySoundManager] 在 {gameObject.name} 上找不到名为 '{soundName}' 的声音");
        }
    }

    // 如果需要，可以保留一些“快捷方式”方法
    public void PlayAttackSoundOnce() => PlaySoundOnce("Attack");
}
