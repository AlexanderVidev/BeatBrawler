using NUnit.Framework;
using UnityEngine;

public class HealthTests
{
    [Test]
    public void LethalDamageNotifiesOnceAndFullHealMakesAnotherKoPossible()
    {
        var fighter = new GameObject("Health fixture");
        try
        {
            var health = fighter.AddComponent<Health>();
            health.HealFull();
            int deaths = 0;
            health.onDeath += () => deaths++;

            health.TAKE(health.maxHealth + 1);
            health.TAKE(1);
            Assert.That(health.currentHealth, Is.Zero);
            Assert.That(deaths, Is.EqualTo(1));

            health.HealFull();
            Assert.That(health.currentHealth, Is.EqualTo(health.maxHealth));
            health.TAKE(health.maxHealth);
            Assert.That(deaths, Is.EqualTo(2));
        }
        finally
        {
            Object.DestroyImmediate(fighter);
        }
    }
}
