using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SkillTreeUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SkillTreeManager skillTreeManager;
    [SerializeField] private PlayerProgression progression;

    [Header("Skill Definitions")]
    [SerializeField] private SkillDefinition powerTraining;
    [SerializeField] private SkillDefinition vitalityTraining;
    [SerializeField] private SkillDefinition combatMastery;

    [Header("UI Elements")]
    [SerializeField] private TMP_Text skillPointsText;

    [SerializeField] private TMP_Text powerStatusText;
    [SerializeField] private TMP_Text vitalityStatusText;
    [SerializeField] private TMP_Text masteryStatusText;

    [SerializeField] private Button powerButton;
    [SerializeField] private Button vitalityButton;
    [SerializeField] private Button masteryButton;

    private void Start()
    {
        RefreshUI();
    }

    public void UnlockPowerTraining()
    {
        skillTreeManager.UnlockSkill(powerTraining);
        RefreshUI();
    }

    public void UnlockVitalityTraining()
    {
        skillTreeManager.UnlockSkill(vitalityTraining);
        RefreshUI();
    }

    public void UnlockCombatMastery()
    {
        skillTreeManager.UnlockSkill(combatMastery);
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (skillTreeManager == null || progression == null)
            return;

        skillPointsText.text =
            "Skill Points: " + progression.SkillPoints;

        UpdateSkill(
            powerTraining,
            powerStatusText,
            powerButton
        );

        UpdateSkill(
            vitalityTraining,
            vitalityStatusText,
            vitalityButton
        );

        UpdateSkill(
            combatMastery,
            masteryStatusText,
            masteryButton
        );
    }

    private void UpdateSkill(
        SkillDefinition skill,
        TMP_Text statusText,
        Button button)
    {
        if (skill == null || statusText == null || button == null)
            return;

        bool unlocked = skillTreeManager.IsUnlocked(skill);
        bool canUnlock = skillTreeManager.CanUnlock(skill);

        if (unlocked)
        {
            statusText.text = "UNLOCKED";
            button.interactable = false;
        }
        else if (canUnlock)
        {
            statusText.text =
                "Available - " + skill.SkillPointCost + " SP";
            button.interactable = true;
        }
        else if (skill.Prerequisite != null &&
                 !skillTreeManager.IsUnlocked(skill.Prerequisite))
        {
            statusText.text =
                "Locked - Requires " + skill.Prerequisite.SkillName;
            button.interactable = false;
        }
        else
        {
            statusText.text =
                "Locked - " + skill.SkillPointCost + " SP required";
            button.interactable = false;
        }
    }
}