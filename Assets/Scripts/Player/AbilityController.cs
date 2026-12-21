using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterAttributes))]
public class AbilityController : MonoBehaviour
{
    [Header("Equipped Abilities")]
    [SerializeField] private List<AbilityDefinition> equippedAbilities =
        new List<AbilityDefinition>();

    [Header("Ability Slots")]
    [SerializeField, Min(1)] private int maxEquippedAbilities = 3;

    private CharacterAttributes attributes;
    private CombatAnimationController combatAnimation;

    private readonly Dictionary<AbilityDefinition, float> cooldowns =
        new Dictionary<AbilityDefinition, float>();

    public IReadOnlyList<AbilityDefinition> EquippedAbilities =>
        equippedAbilities;

    public int MaxEquippedAbilities => maxEquippedAbilities;
    public int EquippedCount => equippedAbilities.Count;

    public event Action<AbilityDefinition, float> OnAbilityUsed;

    private void Awake()
    {
        attributes = GetComponent<CharacterAttributes>();
        combatAnimation = GetComponent<CombatAnimationController>();

        for (int i = equippedAbilities.Count - 1; i >= 0; i--)
        {
            AbilityDefinition ability = equippedAbilities[i];

            if (ability == null ||
                equippedAbilities.IndexOf(ability) != i)
            {
                equippedAbilities.RemoveAt(i);
                continue;
            }

            cooldowns[ability] = 0f;
        }

        if (equippedAbilities.Count > maxEquippedAbilities)
        {
            equippedAbilities.RemoveRange(
                maxEquippedAbilities,
                equippedAbilities.Count - maxEquippedAbilities
            );
        }
    }

    private void Update()
    {
        List<AbilityDefinition> abilities =
            new List<AbilityDefinition>(cooldowns.Keys);

        foreach (AbilityDefinition ability in abilities)
        {
            cooldowns[ability] = Mathf.Max(
                0f,
                cooldowns[ability] - Time.deltaTime
            );
        }
    }

    public bool IsEquipped(AbilityDefinition ability)
    {
        return ability != null && equippedAbilities.Contains(ability);
    }

    public bool CanEquip(AbilityDefinition ability)
    {
        return ability != null &&
               !IsEquipped(ability) &&
               equippedAbilities.Count < maxEquippedAbilities;
    }

    public bool EquipAbility(AbilityDefinition ability)
    {
        if (!CanEquip(ability))
            return false;

        equippedAbilities.Add(ability);

        if (!cooldowns.ContainsKey(ability))
            cooldowns.Add(ability, 0f);

        Debug.Log("Equipped ability: " + ability.AbilityName);
        return true;
    }

    public void UnequipAbility(AbilityDefinition ability)
    {
        if (ability == null)
            return;

        equippedAbilities.Remove(ability);
        Debug.Log("Unequipped ability: " + ability.AbilityName);
    }

    public bool TryUseAvailableAbility(Health target)
    {
        if (target == null || target.IsDead)
            return false;

        foreach (AbilityDefinition ability in equippedAbilities)
        {
            if (ability == null)
                continue;

            if (!cooldowns.ContainsKey(ability))
                cooldowns.Add(ability, 0f);

            if (cooldowns[ability] > 0f)
                continue;

            UseAbility(ability, target);
            return true;
        }

        return false;
    }

    private void UseAbility(
        AbilityDefinition ability,
        Health target)
    {
        float baseDamage = attributes.AttackDamage;

        float intelligenceBonus =
            attributes.SkillPower * ability.IntelligenceScaling;

        float finalDamage =
            (baseDamage * ability.DamageMultiplier) +
            intelligenceBonus;

        combatAnimation?.PlayAttack();
        target.TakeDamage(finalDamage);
        cooldowns[ability] = ability.Cooldown;

        Debug.Log(
            $"{ability.AbilityName} used! " +
            $"Dealt {finalDamage:F1} damage."
        );

        OnAbilityUsed?.Invoke(ability, finalDamage);
    }

    public float GetCooldownRemaining(AbilityDefinition ability)
    {
        if (ability == null || !cooldowns.ContainsKey(ability))
            return 0f;

        return cooldowns[ability];
    }
}