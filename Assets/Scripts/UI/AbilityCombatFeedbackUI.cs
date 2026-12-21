using System.Collections;
using TMPro;
using UnityEngine;

public class AbilityCombatFeedbackUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AbilityController abilityController;
    [SerializeField] private TMP_Text feedbackText;

    [Header("Display")]
    [SerializeField] private float displayDuration = 2f;

    private Coroutine clearRoutine;

    private void OnEnable()
    {
        if (abilityController != null)
            abilityController.OnAbilityUsed += HandleAbilityUsed;
    }

    private void OnDisable()
    {
        if (abilityController != null)
            abilityController.OnAbilityUsed -= HandleAbilityUsed;

        if (clearRoutine != null)
            StopCoroutine(clearRoutine);
    }

    private void HandleAbilityUsed(
        AbilityDefinition ability,
        float damage)
    {
        if (feedbackText == null || ability == null)
            return;

        feedbackText.text =
            $"{ability.AbilityName}!  {damage:F0} damage";

        feedbackText.gameObject.SetActive(true);

        if (clearRoutine != null)
            StopCoroutine(clearRoutine);

        clearRoutine = StartCoroutine(ClearFeedback());
    }

    private IEnumerator ClearFeedback()
    {
        yield return new WaitForSeconds(displayDuration);

        if (feedbackText != null)
            feedbackText.text = "";

        clearRoutine = null;
    }
}