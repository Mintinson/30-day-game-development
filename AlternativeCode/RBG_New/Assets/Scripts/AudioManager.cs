using UnityEngine;
using System.Collections;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource backgroundMusicSource;

    public AudioClip defaultBGM;
    public AudioClip bossBGM;

    public float fadeDuration = 2.0f;

    private Coroutine fadeCoroutine_;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (backgroundMusicSource == null)
            backgroundMusicSource = GetComponent<AudioSource>();

        InitializeBGM();
    }
    void InitializeBGM()
    {
        // 初始播放一般BGM
        if (defaultBGM == null)
            return;
        backgroundMusicSource.clip = defaultBGM;
        backgroundMusicSource.volume = 1f;
        backgroundMusicSource.loop = true;
        backgroundMusicSource.Play();

        //currentState = BGMState.Normal;
    }
    public void PlayBGM(AudioClip clip)
    {
        if (backgroundMusicSource != null && clip != null)
        {
            backgroundMusicSource.clip = clip;
            backgroundMusicSource.loop = true;
            backgroundMusicSource.Play();
        }
    }

    // 可以添加 StopBGM()、FadeOutBGM() 等高级功能

    public void PlayBossBGM()
    {
        if (backgroundMusicSource != null && bossBGM != null)
        {
            backgroundMusicSource.clip = bossBGM;
            backgroundMusicSource.loop = true;
            backgroundMusicSource.Play();
        }
    }
    public void FadeOutBossBGM()
    {
        if (backgroundMusicSource != null && bossBGM != null)
        {
            if (fadeCoroutine_ != null)
            {
                StopCoroutine(fadeCoroutine_);
            }
            fadeCoroutine_ = StartCoroutine(FadeOutToNextCo(backgroundMusicSource,defaultBGM, fadeDuration));
        }
    }

    private IEnumerator FadeOutCo(AudioSource audioSource, float fadeDuration)
    {
        float startVolume = audioSource.volume;

        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
    }

    private IEnumerator FadeInCo(AudioSource audioSource, float fadeDuration)
    {
        audioSource.volume = 0f;
        audioSource.Play();

        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }

        audioSource.volume = 1f;
    }

    private IEnumerator FadeOutToNextCo(AudioSource audioSource, AudioClip nextClip, float fadeDuration)
    {
        float startVolume = audioSource.volume;

        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }
        audioSource.volume = 0f;
        audioSource.Stop();

        audioSource.clip = nextClip;
        audioSource.loop = true;
        audioSource.volume = 1f;
        audioSource.Play();
    }
}