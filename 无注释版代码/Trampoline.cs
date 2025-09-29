using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [Header("蹦床设置")]
    [Tooltip("弹跳力度")]
    public float bounceForce = 7f;

    [Tooltip("弹跳音效")]
    public AudioClip bounceSound;

    [Tooltip("蹦床动画")]
    public Animator trampolineAnimator;


    private AudioSource audioSource;

    private void Start()
    {
        // 获取或添加AudioSource组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        trampolineAnimator.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 检测是否是玩家落在蹦床上
        if (collision.gameObject.CompareTag("Player"))
        {
            // 获取玩家的刚体组件
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                // 重置玩家的垂直速度，确保每次弹跳力度一致
                playerRb.velocity = new Vector2(playerRb.velocity.x, 0f);

                // 施加向上的力
                playerRb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);

                // 播放音效
                if (bounceSound != null)
                {
                    audioSource.PlayOneShot(bounceSound);
                }

                // 触发蹦床动画
                if (trampolineAnimator != null)
                {
                    if (trampolineAnimator.enabled == false)
                    {
                        trampolineAnimator.enabled = true;
                    }
                    else
                    {
                        trampolineAnimator.ResetTrigger("Bounce");
                        trampolineAnimator.SetTrigger("Bounce");
                    }
                }
            }
        }
    }
}
