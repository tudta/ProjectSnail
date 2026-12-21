using System;

[Serializable]
public class SaveData
{
    public int saveVersion = 1;

    // Character progression
    public int characterLevel;
    public int currentXP;
    public int totalXP;
    public int skillPoints;

    // Character attributes
    public int strength;
    public int vitality;
    public int dexterity;
    public int intelligence;
    public float armor;

    // Health
    public float currentHealth;

    // Level progression
    public int highestUnlockedLevel;
    public int[] completedLevels;
}