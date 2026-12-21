using UnityEngine;

[RequireComponent(typeof(CharacterAttributes))]
[RequireComponent(typeof(PlayerProgression))]
[RequireComponent(typeof(Health))]
public class CharacterUpgradeSystem : MonoBehaviour
{
    private CharacterAttributes attributes;
    private PlayerProgression progression;
    private Health health;

    private void Awake()
    {
        attributes = GetComponent<CharacterAttributes>();
        progression = GetComponent<PlayerProgression>();
        health = GetComponent<Health>();
    }

    public bool UpgradeStrength()
    {
        if (!CanUpgrade())
            return false;

        progression.SpendSkillPoint();
        attributes.AddStrength(1);

        Debug.Log("Strength increased to " + attributes.Strength);
        return true;
    }

    public bool UpgradeVitality()
    {
        if (!CanUpgrade())
            return false;

        progression.SpendSkillPoint();
        attributes.AddVitality(1);

        health.SetMaxHealth(attributes.MaxHealth);

        Debug.Log("Vitality increased to " + attributes.Vitality);
        return true;
    }

    public bool UpgradeDexterity()
    {
        if (!CanUpgrade())
            return false;

        progression.SpendSkillPoint();
        attributes.AddDexterity(1);

        Debug.Log("Dexterity increased to " + attributes.Dexterity);
        return true;
    }

    public bool UpgradeIntelligence()
    {
        if (!CanUpgrade())
            return false;

        progression.SpendSkillPoint();
        attributes.AddIntelligence(1);

        Debug.Log("Intelligence increased to " + attributes.Intelligence);
        return true;
    }

    private bool CanUpgrade()
    {
        if (progression.SkillPoints <= 0)
        {
            Debug.Log("Not enough skill points!");
            return false;
        }

        return true;
    }
}