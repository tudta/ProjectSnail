using UnityEngine;
using TMPro;

public class CharacterUpgradeUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerProgression progression;
    [SerializeField] private CharacterAttributes attributes;
    [SerializeField] private CharacterUpgradeSystem upgradeSystem;

    [Header("UI")]
    [SerializeField] private TMP_Text skillPointsText;
    [SerializeField] private TMP_Text strengthText;
    [SerializeField] private TMP_Text vitalityText;
    [SerializeField] private TMP_Text dexterityText;
    [SerializeField] private TMP_Text intelligenceText;

    private void Start()
    {
        RefreshUI();
    }

    public void UpgradeStrength()
    {
        upgradeSystem.UpgradeStrength();
        RefreshUI();
    }

    public void UpgradeVitality()
    {
        upgradeSystem.UpgradeVitality();
        RefreshUI();
    }

    public void UpgradeDexterity()
    {
        upgradeSystem.UpgradeDexterity();
        RefreshUI();
    }

    public void UpgradeIntelligence()
    {
        upgradeSystem.UpgradeIntelligence();
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (progression == null || attributes == null ||
            upgradeSystem == null)
            return;

        skillPointsText.text =
            "Skill Points: " + progression.SkillPoints;

        strengthText.text =
            "Strength: " + attributes.Strength;

        vitalityText.text =
            "Vitality: " + attributes.Vitality;

        dexterityText.text =
            "Dexterity: " + attributes.Dexterity;

        intelligenceText.text =
            "Intelligence: " + attributes.Intelligence;
    }
}