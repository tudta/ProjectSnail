using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Health targetHealth;
    [SerializeField] private Slider healthSlider;

    private void Start()
    {
        if (targetHealth == null || healthSlider == null)
        {
            Debug.LogError("HealthBarUI references are missing!");
            enabled = false;
            return;
        }

        targetHealth.OnHealthChanged += UpdateHealthBar;

        UpdateHealthBar(
            targetHealth.CurrentHealth,
            targetHealth.MaxHealth
        );
    }

    private void OnDestroy()
    {
        if (targetHealth != null)
        {
            targetHealth.OnHealthChanged -= UpdateHealthBar;
        }
    }

    private void UpdateHealthBar(float current, float max)
    {
        healthSlider.value = max > 0f ? current / max : 0f;
    }
}