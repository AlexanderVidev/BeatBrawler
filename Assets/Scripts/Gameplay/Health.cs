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
        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        onHealthChanged?.Invoke(currentHealth, maxHealth);

        // Show floating damage numbers above this character
        if (DamagePopupManager.instance != null)
            DamagePopupManager.instance.ShowDamage(transform, amount);

        if (currentHealth <= 0) onDeath?.Invoke();
    }

    public void HealFull()
    {
        currentHealth = maxHealth;
        onHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
