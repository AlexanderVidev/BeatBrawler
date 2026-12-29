using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Action<int, int> onHealthChanged;
    public Action onDeath;

    void Awake() { currentHealth = maxHealth; }

    public void TAKE(int amount)
    {
        if (currentHealth <= 0 || amount <= 0) return;
        int previous = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        int damage = previous - currentHealth;
        onHealthChanged?.Invoke(currentHealth, maxHealth);
        if (currentHealth == 0) onDeath?.Invoke();

        var match=GameManager.Instance;
        if (DamagePopupManager.instance != null && !(match && match.HasImpactFeedback(GetComponent<Fighter>())))
            DamagePopupManager.instance.ShowDamage(transform, damage);
    }

    public void HealFull()
    {
        currentHealth = maxHealth;
        onHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
