using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterAttributes))]
[RequireComponent(typeof(PlayerProgression))]
[RequireComponent(typeof(Health))]
public class SkillTreeManager : MonoBehaviour
{
    private CharacterAttributes attributes;
    private PlayerProgression progression;
    private Health health;

    private readonly HashSet<SkillDefinition> unlockedSkills =
        new HashSet<SkillDefinition>();

    private void Awake()
    {
        attributes = GetComponent<CharacterAttributes>();
        progression = GetComponent<PlayerProgression>();
        health = GetComponent<Health>();
    }

    public bool IsUnlocked(SkillDefinition skill)
    {
        return skill != null && unlockedSkills.Contains(skill);
    }

    public bool CanUnlock(SkillDefinition skill)
    {
        if (skill == null || IsUnlocked(skill))
            return false;

        if (progression.SkillPoints < skill.SkillPointCost)
            return false;

        if (skill.Prerequisite != null &&
            !IsUnlocked(skill.Prerequisite))
            return false;

        return true;
    }

    public bool UnlockSkill(SkillDefinition skill)
    {
        if (!CanUnlock(skill))
        {
            Debug.Log("Cannot unlock skill: " +
                (skill != null ? skill.SkillName : "Missing skill"));
            return false;
        }

        if (!progression.SpendSkillPoints(skill.SkillPointCost))
            return false;

        ApplyBonus(skill);
        unlockedSkills.Add(skill);

        Debug.Log("Unlocked skill: " + skill.SkillName);

        return true;
    }

    private void ApplyBonus(SkillDefinition skill)
    {
        int wholeNumberBonus =
            Mathf.RoundToInt(skill.BonusAmount);

        switch (skill.BonusType)
        {
            case SkillBonusType.Strength:
                attributes.AddStrength(wholeNumberBonus);
                break;

            case SkillBonusType.Vitality:
                attributes.AddVitality(wholeNumberBonus);
                health.SetMaxHealth(attributes.MaxHealth);
                break;

            case SkillBonusType.Dexterity:
                attributes.AddDexterity(wholeNumberBonus);
                break;

            case SkillBonusType.Intelligence:
                attributes.AddIntelligence(wholeNumberBonus);
                break;

            case SkillBonusType.Armor:
                attributes.AddArmor(skill.BonusAmount);
                break;
        }
    }
}