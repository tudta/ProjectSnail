using UnityEngine;

public enum SkillBonusType
{
    Strength,
    Vitality,
    Dexterity,
    Intelligence,
    Armor
}

[CreateAssetMenu(
    fileName = "NewSkill",
    menuName = "Idle RPG/Skill Definition"
)]
public class SkillDefinition : ScriptableObject
{
    [Header("Skill Information")]
    [SerializeField] private string skillName;
    [TextArea]
    [SerializeField] private string description;

    [Header("Unlock Requirements")]
    [Min(1)]
    [SerializeField] private int skillPointCost = 1;
    [SerializeField] private SkillDefinition prerequisite;

    [Header("Passive Bonus")]
    [SerializeField] private SkillBonusType bonusType;
    [SerializeField] private float bonusAmount = 1f;

    public string SkillName => skillName;
    public string Description => description;
    public int SkillPointCost => skillPointCost;
    public SkillDefinition Prerequisite => prerequisite;
    public SkillBonusType BonusType => bonusType;
    public float BonusAmount => bonusAmount;
}