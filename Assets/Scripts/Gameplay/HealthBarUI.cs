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

    void Start()
    {
        if (slider && fill && slider.fillRect)
        {
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            var area = slider.fillRect.parent as RectTransform;
            if (area && area != slider.transform)
            {
                area.offsetMin = new Vector2(4, 4);
                area.offsetMax = new Vector2(-4, -4);
            }
            slider.fillRect.sizeDelta = Vector2.zero;
            slider.fillRect.anchoredPosition = Vector2.zero;
            fill.sprite = null;
            fill.type = Image.Type.Simple;
            var bg = slider.transform.Find("Background");
            if (bg && bg.TryGetComponent<Image>(out var image))
            {
                image.sprite = null;
                image.color = new Color32(15, 23, 42, 250);
            }
            if (healthText)
            {
                healthText.fontStyle = FontStyles.Bold;
                healthText.color = Color.white;
                if (healthText.font && healthText.fontSharedMaterial)
                {
                    healthText.outlineColor = new Color32(8, 15, 28, 255);
                    healthText.outlineWidth = .24f;
                }
            }
        }
        Refresh();
    }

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
        if (fill)
        {
            fill.enabled = current > 0 && maximum > 0;
            float fraction = maximum > 0 ? (float)current / maximum : 0;
            fill.color = fraction <= .2f ? new Color32(215, 49, 60, 255) :
                fraction <= .45f ? new Color32(204, 124, 25, 255) : new Color32(10, 146, 112, 255);
        }
        if (healthText != null)
            healthText.text = $"{current} / {maximum}";
    }
}
