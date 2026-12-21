using UnityEngine;

[CreateAssetMenu(
    fileName = "NewAbilityUnlock",
    menuName = "Idle RPG/Ability Unlock"
)]
public class AbilityUnlockDefinition : ScriptableObject
{
    [Header("Unlock Information")]
    [SerializeField] private string unlockName;

    [TextArea]
    [SerializeField] private string description;

    [Header("Requirements")]
    [Min(1)]
    [SerializeField] private int skillPointCost = 2;

    [SerializeField] private SkillDefinition prerequisite;

    [Header("Ability")]
    [SerializeField] private AbilityDefinition ability;

    public string UnlockName => unlockName;
    public string Description => description;
    public int SkillPointCost => skillPointCost;
    public SkillDefinition Prerequisite => prerequisite;
    public AbilityDefinition Ability => ability;
}