using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    public Health targetHealth;
    public Slider slider;
    public Gradient gradient;
    public Image fill;
    public TMP_Text healthText;

    void OnEnable()
    {
        if (targetHealth == null) return;
        targetHealth.onHealthChanged += OnHealthChanged;
        Refresh();
    }

    void Start() => Refresh();

    void OnDisable()
    {
        if (targetHealth != null)
            targetHealth.onHealthChanged -= OnHealthChanged;
    }

    private void Refresh()
    {
        if (targetHealth != null)
            OnHealthChanged(targetHealth.currentHealth, targetHealth.maxHealth);
    }

    private void OnHealthChanged(int current, int maximum)
    {
        if (slider != null)
        {
            slider.maxValue = maximum;
            slider.value = current;
        }
        if (fill != null && gradient != null && maximum > 0)
            fill.color = gradient.Evaluate((float)current / maximum);
        if (healthText != null)
            healthText.text = $"{current} / {maximum}";
    }
}
