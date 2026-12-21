using UnityEngine;

public class AbilityHotbarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AbilityController abilityController;
    [SerializeField] private AbilitySlotUI[] slots;

    private void Update()
    {
        if (abilityController == null || slots == null)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
                continue;

            AbilityDefinition ability = null;

            if (i < abilityController.EquippedAbilities.Count)
            {
                ability = abilityController.EquippedAbilities[i];
            }

            slots[i].SetAbility(ability);
            slots[i].RefreshCooldown(abilityController);
        }
    }
}