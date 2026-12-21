using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompletionUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject completionPanel;

    [Header("Text")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Buttons")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button townButton;

    private LevelManager levelManager;

    public void Initialize(LevelManager manager)
    {
        levelManager = manager;
    }

    private void Start()
    {
        //Hide();

        if (continueButton != null)
            continueButton.onClick.AddListener(HandleContinue);

        if (townButton != null)
            townButton.onClick.AddListener(HandleTown);
    }

    public void Show(LevelDefinition level, bool hasNextLevel)
    {
        if (completionPanel != null)
            completionPanel.SetActive(true);

        if (titleText != null)
            titleText.text = "Level Complete!";

        if (descriptionText != null)
        {
            descriptionText.text =
                level.LevelName + "\n" + level.Description;
        }

        if (continueButton != null)
            continueButton.interactable = hasNextLevel;
    }

    public void Hide()
    {
        if (completionPanel != null)
            completionPanel.SetActive(false);
    }

    private void HandleContinue()
    {
        if (levelManager != null)
            levelManager.ContinueToNextLevel();
    }

    private void HandleTown()
    {
        if (levelManager != null)
            levelManager.ReturnToTown();
    }

    private void OnDestroy()
    {
        if (continueButton != null)
            continueButton.onClick.RemoveListener(HandleContinue);

        if (townButton != null)
            townButton.onClick.RemoveListener(HandleTown);
    }
}