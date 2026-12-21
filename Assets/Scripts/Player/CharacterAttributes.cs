using UnityEngine;

public class CharacterAttributes : MonoBehaviour
{
    [Header("Core Attributes")]
    [SerializeField] private int strength = 0;
    [SerializeField] private int vitality = 0;
    [SerializeField] private int dexterity = 0;
    [SerializeField] private int intelligence = 0;

    [Header("Defensive Attributes")]
    [SerializeField] private float armor = 0f;

    public int Strength => strength;
    public int Vitality => vitality;
    public int Dexterity => dexterity;
    public int Intelligence => intelligence;
    public float Armor => armor;

    public float MaxHealth => 100f + vitality * 10f;
    public float AttackDamage => 10f + strength * 2f;

    public float AttackCooldown =>
        Mathf.Max(0.25f, 1f - dexterity * 0.02f);

    public float SkillPower => intelligence * 2f;

    public float DamageReduction =>
        armor <= 0f ? 0f : armor / (armor + 100f);

    public void AddStrength(int amount)
    {
        strength = Mathf.Max(0, strength + amount);
    }

    public void AddVitality(int amount)
    {
        vitality = Mathf.Max(0, vitality + amount);
    }

    public void AddDexterity(int amount)
    {
        dexterity = Mathf.Max(0, dexterity + amount);
    }

    public void AddIntelligence(int amount)
    {
        intelligence = Mathf.Max(0, intelligence + amount);
    }

    public void AddArmor(float amount)
    {
        armor = Mathf.Max(0f, armor + amount);
    }

    public void RestoreAttributes(
        int savedStrength,
        int savedVitality,
        int savedDexterity,
        int savedIntelligence,
        float savedArmor)
    {
        strength = Mathf.Max(0, savedStrength);
        vitality = Mathf.Max(0, savedVitality);
        dexterity = Mathf.Max(0, savedDexterity);
        intelligence = Mathf.Max(0, savedIntelligence);
        armor = Mathf.Max(0f, savedArmor);
    }
}