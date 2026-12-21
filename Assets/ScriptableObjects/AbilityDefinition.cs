using UnityEngine;

[CreateAssetMenu(
    fileName = "NewAbility",
    menuName = "Idle RPG/Ability Definition"
)]
public class AbilityDefinition : ScriptableObject
{
    [Header("Ability Information")]
    [SerializeField] private string abilityName;

    [TextArea]
    [SerializeField] private string description;

    [SerializeField] private Sprite icon;

    [Header("Combat")]
    [Min(1f)]
    [SerializeField] private float damageMultiplier = 2f;

    [Min(0.1f)]
    [SerializeField] private float cooldown = 5f;

    [Header("Scaling")]
    [SerializeField] private float intelligenceScaling = 0.5f;

    public string AbilityName => abilityName;
    public string Description => description;
    public Sprite Icon => icon;
    public float DamageMultiplier => damageMultiplier;
    public float Cooldown => cooldown;
    public float IntelligenceScaling => intelligenceScaling;
}