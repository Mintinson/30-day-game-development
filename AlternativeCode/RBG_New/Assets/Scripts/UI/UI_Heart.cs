using UnityEngine;
using UnityEngine.UI;

public class UI_Heart : MonoBehaviour
{
    // 在 Inspector 中指定三种状态的图片
    [SerializeField] private Sprite fullHeartSprite_;
    [SerializeField] private Sprite halfHeartSprite_;
    [SerializeField] private Sprite emptyHeartSprite_;

    private Image heartImage;

    // 定义爱心的三种状态
    public enum HeartStatus { Empty, Half, Full }

    private void Awake()
    {
        // 获取自身的 Image 组件
        heartImage = GetComponent<Image>();
    }

    /// <summary>
    /// 设置爱心的显示状态
    /// </summary>
    /// <param name="status">目标状态</param>
    public void SetHeartImage(HeartStatus status)
    {
        switch (status)
        {
            case HeartStatus.Full:
                heartImage.sprite = fullHeartSprite_;
                break;
            case HeartStatus.Half:
                heartImage.sprite = halfHeartSprite_;
                break;
            case HeartStatus.Empty:
                heartImage.sprite = emptyHeartSprite_;
                break;
        }
    }
}