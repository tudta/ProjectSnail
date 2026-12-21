using System.IO;
using UnityEngine;

[DefaultExecutionOrder(1000)]
public class SaveManager : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private CharacterAttributes attributes;
    [SerializeField] private PlayerProgression progression;
    [SerializeField] private Health health;
    [SerializeField] private LevelProgression levelProgression;

    private string SavePath =>
        Path.Combine(
            Application.persistentDataPath,
            "idle_rpg_save.json"
        );

    private void Awake()
    {
        if (attributes == null)
            attributes = GetComponent<CharacterAttributes>();

        if (progression == null)
            progression = GetComponent<PlayerProgression>();

        if (health == null)
            health = GetComponent<Health>();

        if (levelProgression == null)
            levelProgression = GetComponent<LevelProgression>();
    }

    private void Start()
    {
        if (!ValidateReferences())
            return;

        LoadGame();
    }

    public void SaveGame()
    {
        if (!ValidateReferences())
            return;

        SaveData data = new SaveData
        {
            characterLevel = progression.CurrentLevel,
            currentXP = progression.CurrentXP,
            totalXP = progression.TotalXP,
            skillPoints = progression.SkillPoints,

            strength = attributes.Strength,
            vitality = attributes.Vitality,
            dexterity = attributes.Dexterity,
            intelligence = attributes.Intelligence,
            armor = attributes.Armor,

            currentHealth = health.CurrentHealth,

            highestUnlockedLevel =
                levelProgression.HighestUnlockedLevel,

            completedLevels =
                levelProgression.GetCompletedLevels()
        };

        string json = JsonUtility.ToJson(data, true);

        try
        {
            File.WriteAllText(SavePath, json);
            Debug.Log("Game saved: " + SavePath);
        }
        catch (System.Exception exception)
        {
            Debug.LogError(
                "Could not save game: " + exception.Message
            );
        }
    }

    public void LoadGame()
    {
        if (!ValidateReferences())
            return;

        if (!File.Exists(SavePath))
        {
            Debug.Log("No save file found. Starting a new game.");
            return;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data == null || data.saveVersion != 1)
            {
                Debug.LogWarning(
                    "Save file is invalid or uses an unsupported version."
                );
                return;
            }

            attributes.RestoreAttributes(
                data.strength,
                data.vitality,
                data.dexterity,
                data.intelligence,
                data.armor
            );

            progression.RestoreProgress(
                data.characterLevel,
                data.currentXP,
                data.totalXP,
                data.skillPoints
            );

            health.SetMaxHealth(attributes.MaxHealth);
            health.RestoreHealth(data.currentHealth);

            levelProgression.RestoreProgress(
                data.highestUnlockedLevel,
                data.completedLevels
            );

            Debug.Log("Game loaded successfully.");
        }
        catch (System.Exception exception)
        {
            Debug.LogError(
                "Could not load game: " + exception.Message
            );
        }
    }

    private bool ValidateReferences()
    {
        if (attributes == null ||
            progression == null ||
            health == null ||
            levelProgression == null)
        {
            Debug.LogError(
                "SaveManager is missing one or more player references."
            );

            return false;
        }

        return true;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveGame();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }
}