using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    [Header("Progression")]
    [SerializeField] private int startingLevel = 1;
    [SerializeField] private int startingSkillPoints = 0;

    public int CurrentLevel { get; private set; }
    public int CurrentXP { get; private set; }
    public int TotalXP { get; private set; }
    public int SkillPoints { get; private set; }

    public int XPToNextLevel =>
        100 + ((CurrentLevel - 1) * 50);

    private void Awake()
    {
        CurrentLevel = Mathf.Max(1, startingLevel);
        SkillPoints = Mathf.Max(0, startingSkillPoints);
        CurrentXP = 0;
        TotalXP = 0;
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0)
            return;

        CurrentXP += amount;
        TotalXP += amount;

        Debug.Log($"{name} gained {amount} XP.");

        while (CurrentXP >= XPToNextLevel)
        {
            CurrentXP -= XPToNextLevel;
            LevelUp();
        }

        Debug.Log(
            $"Level {CurrentLevel} | " +
            $"XP: {CurrentXP}/{XPToNextLevel} | " +
            $"Skill Points: {SkillPoints}"
        );
    }

    private void LevelUp()
    {
        CurrentLevel++;
        SkillPoints++;

        Debug.Log(
            $"LEVEL UP! {name} reached level {CurrentLevel}. " +
            $"You earned 1 skill point."
        );
    }

    public bool SpendSkillPoint()
    {
        return SpendSkillPoints(1);
    }

    public bool SpendSkillPoints(int amount)
    {
        if (amount <= 0 || SkillPoints < amount)
            return false;

        SkillPoints -= amount;

        Debug.Log(
            $"Spent {amount} skill point(s). " +
            $"Remaining: {SkillPoints}"
        );

        return true;
    }

    public void RestoreProgress(
        int savedLevel,
        int savedXP,
        int savedTotalXP,
        int savedSkillPoints)
    {
        CurrentLevel = Mathf.Max(1, savedLevel);
        CurrentXP = Mathf.Max(0, savedXP);
        TotalXP = Mathf.Max(0, savedTotalXP);
        SkillPoints = Mathf.Max(0, savedSkillPoints);
    }
}