using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelProgression : MonoBehaviour
{
    [SerializeField, Min(1)]
    private int highestUnlockedLevel = 1;

    private readonly HashSet<int> completedLevels =
        new HashSet<int>();

    public int HighestUnlockedLevel => highestUnlockedLevel;

    public event Action OnProgressChanged;

    public bool IsLevelUnlocked(int levelNumber)
    {
        return levelNumber >= 1 &&
               levelNumber <= highestUnlockedLevel;
    }

    public bool IsLevelCompleted(int levelNumber)
    {
        return completedLevels.Contains(levelNumber);
    }

    public void CompleteLevel(int levelNumber)
    {
        if (levelNumber < 1)
            return;

        bool changed = completedLevels.Add(levelNumber);

        int nextLevel = levelNumber + 1;

        if (nextLevel > highestUnlockedLevel)
        {
            highestUnlockedLevel = nextLevel;
            changed = true;
        }

        if (changed)
            OnProgressChanged?.Invoke();

        Debug.Log(
            "Level " + levelNumber +
            " completed. Highest unlocked level: " +
            highestUnlockedLevel
        );
    }

    public void UnlockLevel(int levelNumber)
    {
        if (levelNumber <= highestUnlockedLevel)
            return;

        highestUnlockedLevel = levelNumber;
        OnProgressChanged?.Invoke();
    }

    public int[] GetCompletedLevels()
    {
        int[] result = new int[completedLevels.Count];
        completedLevels.CopyTo(result);
        return result;
    }

    public void RestoreProgress(
        int savedHighestUnlockedLevel,
        int[] savedCompletedLevels)
    {
        highestUnlockedLevel =
            Mathf.Max(1, savedHighestUnlockedLevel);

        completedLevels.Clear();

        if (savedCompletedLevels != null)
        {
            foreach (int level in savedCompletedLevels)
            {
                if (level > 0)
                    completedLevels.Add(level);
            }
        }

        // A completed level should always be unlocked.
        foreach (int level in completedLevels)
        {
            highestUnlockedLevel = Mathf.Max(
                highestUnlockedLevel,
                level + 1
            );
        }

        OnProgressChanged?.Invoke();
    }
}