using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilitySlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Image cooldownOverlay;
    [SerializeField] private TMP_Text cooldownText;
    [SerializeField] private TMP_Text abilityNameText;

    private AbilityDefinition currentAbility;

    public void SetAbility(AbilityDefinition ability)
    {
        if (currentAbility == ability)
            return;

        currentAbility = ability;

        bool hasAbility = currentAbility != null;

        if (iconImage != null)
        {
            iconImage.sprite = hasAbility ? currentAbility.Icon : null;
            iconImage.enabled =
                hasAbility && currentAbility.Icon != null;
        }

        if (abilityNameText != null)
        {
            abilityNameText.text =
                hasAbility ? currentAbility.AbilityName : "";
        }

        if (cooldownOverlay != null)
            cooldownOverlay.enabled = hasAbility;

        if (cooldownText != null)
            cooldownText.text = "";
    }

    public void RefreshCooldown(AbilityController controller)
    {
        if (currentAbility == null || controller == null)
            return;

        float remaining =
            controller.GetCooldownRemaining(currentAbility);

        float totalCooldown = currentAbility.Cooldown;

        if (cooldownOverlay != null)
        {
            cooldownOverlay.enabled = remaining > 0f;
            cooldownOverlay.fillAmount =
                totalCooldown > 0f
                    ? remaining / totalCooldown
                    : 0f;
        }

        if (cooldownText != null)
        {
            cooldownText.text = remaining > 0f
                ? Mathf.CeilToInt(remaining).ToString()
                : "";
        }
    }
}