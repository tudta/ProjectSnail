using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LevelProgression progression;
    [SerializeField] private LevelManager levelManager;

    [Header("UI")]
    [SerializeField] private Transform levelButtonContainer;
    [SerializeField] private Button levelButtonPrefab;

    private readonly List<Button> generatedButtons =
        new List<Button>();

    private void OnEnable()
    {
        if (progression != null)
            progression.OnProgressChanged += RefreshUI;

        RefreshUI();
    }

    private void OnDisable()
    {
        if (progression != null)
            progression.OnProgressChanged -= RefreshUI;
    }

    public void RefreshUI()
    {
        if (progression == null ||
            levelManager == null ||
            levelButtonContainer == null ||
            levelButtonPrefab == null)
            return;

        ClearButtons();

        foreach (LevelDefinition level in levelManager.GetAvailableLevels())
        {
            if (level == null)
                continue;

            Button button = Instantiate(
                levelButtonPrefab,
                levelButtonContainer
            );

            generatedButtons.Add(button);

            bool unlocked =
                progression.IsLevelUnlocked(level.LevelNumber);

            bool completed =
                progression.IsLevelCompleted(level.LevelNumber);

            TMP_Text buttonText =
                button.GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
            {
                string status = completed
                    ? " - Completed"
                    : unlocked
                        ? " - Unlocked"
                        : " - Locked";

                buttonText.text =
                    "Level " + level.LevelNumber +
                    ": " + level.LevelName + status;
            }

            button.interactable = unlocked;

            int levelNumber = level.LevelNumber;

            button.onClick.AddListener(
                () => levelManager.StartLevel(levelNumber)
            );
        }
    }

    private void ClearButtons()
    {
        foreach (Button button in generatedButtons)
        {
            if (button != null)
                Destroy(button.gameObject);
        }

        generatedButtons.Clear();
    }
}