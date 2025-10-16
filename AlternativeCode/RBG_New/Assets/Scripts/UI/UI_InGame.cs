using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    private Player player_;

    [SerializeField] private RectTransform healthRect_;
    [SerializeField] private Slider healthSlider_;

    private void Start()
    {
        player_ = FindFirstObjectByType<Player>();
        if (player_ == null)
        {
            Debug.LogError("Player not found in the scene!");
            return;
        }
        player_.health.OnHealthUpdate += UpdateHealthBar;
    }

    protected virtual void UpdateHealthBar()
    {
        //float currentHealth = Mathf.RoundToInt(player_.health.GetCurrentHp());
        //float maxHealth = player_.stats.GetMaxHealth();

        //float sizeDifference = Mathf.Abs(maxHealth - healthRect_.sizeDelta.x);
        //if (sizeDifference > .1f)
        //{
        //    healthRect_.sizeDelta = new Vector2(maxHealth, healthRect_.sizeDelta.y);
        //}
        healthSlider_.value = player_.health.GetHpPercentage();



    }
}
