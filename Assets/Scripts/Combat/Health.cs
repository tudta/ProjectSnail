using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool destroyOnDeath;
    [SerializeField] private float deathDestroyDelay = 1.5f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    public event System.Action<float> OnDamageTaken;
    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void SetMaxHealth(float newMaxHealth)
    {
        if (newMaxHealth <= 0f)
            return;

        float healthPercentage =
            maxHealth > 0f ? CurrentHealth / maxHealth : 1f;

        maxHealth = newMaxHealth;
        CurrentHealth = Mathf.Clamp(
            healthPercentage * maxHealth,
            0f,
            maxHealth
        );

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f)
            return;

        float previousHealth = CurrentHealth;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);
        float actualDamage = previousHealth - CurrentHealth;

        if (actualDamage > 0f)
            OnDamageTaken?.Invoke(actualDamage);

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        Debug.Log($"{name} received {damage:F1} damage. HP: {CurrentHealth:F1}");

        if (CurrentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;
        Debug.Log($"{name} has died!");

        OnDeath?.Invoke();

        if (destroyOnDeath)
            Destroy(gameObject, deathDestroyDelay);
    }


    public void RestoreHealth(float savedHealth)
    {
        CurrentHealth = Mathf.Clamp(
            savedHealth,
            0f,
            MaxHealth
        );

        OnHealthChanged?.Invoke(
            CurrentHealth,
            MaxHealth
        );
    }
}