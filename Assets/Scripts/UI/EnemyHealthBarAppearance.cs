using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Health))]
public class EnemyHealthBarAppearance : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Colors")]
    [SerializeField] private Color healthyColor =
        new Color(0.2f, 0.85f, 0.3f);

    [SerializeField] private Color injuredColor =
        new Color(1f, 0.75f, 0.15f);

    [SerializeField] private Color criticalColor =
        new Color(0.9f, 0.15f, 0.15f);

    [Header("Visibility")]
    [SerializeField] private bool hideWhenFull = true;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void Update()
    {
        if (health == null || health.MaxHealth <= 0f)
            return;

        float healthPercent = Mathf.Clamp01(
            health.CurrentHealth / health.MaxHealth
        );

        if (fillImage != null)
        {
            if (healthPercent > 0.5f)
            {
                fillImage.color = Color.Lerp(
                    injuredColor,
                    healthyColor,
                    (healthPercent - 0.5f) * 2f
                );
            }
            else
            {
                fillImage.color = Color.Lerp(
                    criticalColor,
                    injuredColor,
                    healthPercent * 2f
                );
            }
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha =
                hideWhenFull && healthPercent >= 0.999f
                    ? 0f
                    : 1f;
        }
    }
}