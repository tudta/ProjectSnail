using TMPro;
using UnityEngine;

public class AbilityManagementUI : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerProgression progression;
    [SerializeField] private AbilityController abilityController;

    [Header("UI References")]
    [SerializeField] private TMP_Text skillPointsText;
    [SerializeField] private TMP_Text equippedSlotsText;
    [SerializeField] private AbilityRowUI[] abilityRows;

    private void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (progression != null)
        {
            skillPointsText.text =
                "Skill Points: " + progression.SkillPoints;
        }

        if (abilityController != null)
        {
            equippedSlotsText.text =
                "Equipped Abilities: " +
                abilityController.EquippedCount +
                " / " +
                abilityController.MaxEquippedAbilities;
        }

        if (abilityRows == null)
            return;

        foreach (AbilityRowUI row in abilityRows)
        {
            if (row != null)
                row.RefreshUI();
        }
    }
}