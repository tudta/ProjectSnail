using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityRowUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AbilityUnlockDefinition definition;
    [SerializeField] private AbilityUnlockManager unlockManager;
    [SerializeField] private AbilityController abilityController;
    [SerializeField] private AbilityManagementUI managementUI;

    [Header("UI")]
    [SerializeField] private TMP_Text abilityNameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text actionButtonText;
    [SerializeField] private Button actionButton;

    private void Start()
    {
        RefreshUI();
    }

    public void HandleAction()
    {
        if (definition == null)
            return;

        AbilityDefinition ability = definition.Ability;

        if (!unlockManager.IsUnlocked(definition))
        {
            unlockManager.UnlockAbility(definition);
        }
        else if (abilityController.IsEquipped(ability))
        {
            abilityController.UnequipAbility(ability);
        }
        else
        {
            abilityController.EquipAbility(ability);
        }

        if (managementUI != null)
            managementUI.RefreshUI();
        else
            RefreshUI();
    }

    public void RefreshUI()
    {
        if (definition == null)
            return;

        abilityNameText.text = definition.UnlockName;
        descriptionText.text = definition.Description;

        bool unlocked = unlockManager.IsUnlocked(definition);
        AbilityDefinition ability = definition.Ability;
        bool equipped = unlocked &&
                        abilityController.IsEquipped(ability);

        if (!unlocked)
        {
            string requirement = definition.Prerequisite != null
                ? "\nRequires: " + definition.Prerequisite.SkillName
                : "";

            statusText.text =
                "Locked · Cost: " +
                definition.SkillPointCost +
                " skill points" + requirement;

            actionButtonText.text = "Unlock";
            actionButton.interactable =
                unlockManager.CanUnlock(definition);
        }
        else if (equipped)
        {
            statusText.text = "Unlocked · Equipped";
            actionButtonText.text = "Unequip";
            actionButton.interactable = true;
        }
        else
        {
            statusText.text = "Unlocked · Unequipped";
            actionButtonText.text = "Equip";
            actionButton.interactable =
                abilityController.CanEquip(ability);
        }
    }
}