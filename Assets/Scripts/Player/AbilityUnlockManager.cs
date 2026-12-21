using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerProgression))]
[RequireComponent(typeof(SkillTreeManager))]
[RequireComponent(typeof(AbilityController))]
public class AbilityUnlockManager : MonoBehaviour
{
    private PlayerProgression progression;
    private SkillTreeManager skillTree;

    private readonly HashSet<AbilityUnlockDefinition> unlockedAbilities =
        new HashSet<AbilityUnlockDefinition>();

    private void Awake()
    {
        progression = GetComponent<PlayerProgression>();
        skillTree = GetComponent<SkillTreeManager>();
    }

    public bool IsUnlocked(AbilityUnlockDefinition unlock)
    {
        return unlock != null && unlockedAbilities.Contains(unlock);
    }

    public bool CanUnlock(AbilityUnlockDefinition unlock)
    {
        if (unlock == null || IsUnlocked(unlock))
            return false;

        if (unlock.Ability == null)
            return false;

        if (progression.SkillPoints < unlock.SkillPointCost)
            return false;

        if (unlock.Prerequisite != null &&
            !skillTree.IsUnlocked(unlock.Prerequisite))
            return false;

        return true;
    }

    public bool UnlockAbility(AbilityUnlockDefinition unlock)
    {
        if (!CanUnlock(unlock))
        {
            Debug.Log("Cannot unlock ability: " +
                (unlock != null ? unlock.UnlockName : "Missing unlock"));

            return false;
        }

        if (!progression.SpendSkillPoints(unlock.SkillPointCost))
            return false;

        unlockedAbilities.Add(unlock);

        Debug.Log("Unlocked ability: " + unlock.Ability.AbilityName);

        return true;
    }
}