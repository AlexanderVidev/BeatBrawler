using UnityEngine;
using UnityEngine.UI;
using TMPro; // for TextMeshPro (optional)

public class HealthBarUI : MonoBehaviour
{
    public Health targetHealth;
    public Slider slider;
    public Gradient gradient; // optional
    public Image fill;        // optional
    public TMP_Text healthText; // assign a TextMeshProUGUI or Text component

    void Start()
    {
        if (targetHealth != null)
        {
            slider.maxValue = targetHealth.maxHealth;
            slider.value = targetHealth.currentHealth;
            targetHealth.onHealthChanged += OnHealthChanged;
            UpdateFill();
            UpdateText();
        }
    }

    void OnDestroy()
    {
        if (targetHealth != null)
            targetHealth.onHealthChanged -= OnHealthChanged;
    }

    void OnHealthChanged(int cur, int max)
    {
        slider.maxValue = max;
        slider.value = cur;
        UpdateFill();
        UpdateText();
    }

    void UpdateFill()
    {
        if (fill != null && gradient != null && slider.maxValue > 0)
        {
            float t = slider.value / slider.maxValue;
            fill.color = gradient.Evaluate(t);
        }
    }

    void UpdateText()
    {
        if (healthText != null)
            healthText.text = $"{targetHealth.currentHealth} / {targetHealth.maxHealth}";
    }
}
