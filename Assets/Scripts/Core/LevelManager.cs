using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelEntry
{
    public LevelDefinition level;
    public Transform destination;
    public EnemySpawnPoint[] encounterPoints;
}

public class LevelManager : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private IdlePlayerController playerController;

    [Header("Level Sequence")]
    [SerializeField] private LevelEntry[] levels;

    [SerializeField] private LevelProgression levelProgression;

    [Header("Completion UI")]
    [SerializeField] private LevelCompletionUI completionUI;

    private Health playerHealth;
    private PlayerProgression playerProgression;

    private readonly Dictionary<Health, Action> enemyDeathHandlers =
        new Dictionary<Health, Action>();

    private int currentLevelIndex;
    private bool levelCompleted;

    public LevelDefinition CurrentLevel
    {
        get
        {
            if (levels == null ||
                currentLevelIndex >= levels.Length)
                return null;

            return levels[currentLevelIndex].level;
        }
    }

    public bool HasNextLevel =>
        levels != null &&
        currentLevelIndex < levels.Length - 1;

    private void OnEnable()
    {
        if (playerController != null)
        {
            playerController.OnDestinationReached +=
                HandleDestinationReached;
        }
    }

    private void OnDisable()
    {
        if (playerController != null)
        {
            playerController.OnDestinationReached -=
                HandleDestinationReached;
        }

        UnsubscribeFromEnemies();
    }

    private void Start()
    {
        if (playerController == null)
        {
            Debug.LogError(
                "Level Manager is missing its Player reference."
            );
            enabled = false;
            return;
        }

        if (levels == null || levels.Length == 0)
        {
            Debug.LogError("No levels have been assigned.");
            enabled = false;
            return;
        }

        playerHealth =
            playerController.GetComponent<Health>();

        playerProgression =
            playerController.GetComponent<PlayerProgression>();

        if (playerHealth == null ||
            playerProgression == null)
        {
            Debug.LogError(
                "Player is missing Health or PlayerProgression."
            );
            enabled = false;
            return;
        }

        if (levelProgression == null)
            levelProgression = GetComponent<LevelProgression>();

        if (levelProgression == null)
        {
            Debug.LogError(
                "LevelManager is missing LevelProgression."
            );
            enabled = false;
            return;
        }

        if (completionUI != null)
            completionUI.Initialize(this);

        currentLevelIndex = 0;
        BeginCurrentLevel();
    }

    private void BeginCurrentLevel()
    {
        LevelEntry entry = levels[currentLevelIndex];

        if (entry.level == null || entry.destination == null)
        {
            Debug.LogError(
                "Level entry " + currentLevelIndex +
                " is missing its Level Definition or Destination."
            );
            return;
        }

        if (!levelProgression.IsLevelUnlocked(entry.level.LevelNumber))
        {
            Debug.LogWarning(
                "Level " + entry.level.LevelNumber + " is locked."
            );
            return;
        }

        UnsubscribeFromEnemies();

        // Reset all encounter spawn points before spawning again.
        if (entry.encounterPoints != null)
        {
            foreach (EnemySpawnPoint spawnPoint in entry.encounterPoints)
            {
                if (spawnPoint != null)
                    spawnPoint.ResetSpawnPoint();
            }
        }

        levelCompleted = false;

        if (completionUI != null)
            completionUI.Hide();

        Debug.Log(
            "Starting Level " +
            entry.level.LevelNumber + ": " +
            entry.level.LevelName
        );

        if (entry.encounterPoints != null)
        {
            foreach (EnemySpawnPoint spawnPoint
                     in entry.encounterPoints)
            {
                if (spawnPoint == null)
                    continue;

                Health[] spawnedEnemies = spawnPoint.Spawn(
                    playerController.transform,
                    playerHealth,
                    playerProgression
                );

                foreach (Health enemy in spawnedEnemies)
                {
                    if (enemy == null || enemy.IsDead)
                        continue;

                    Action deathHandler = () =>
                        HandleEnemyDefeated(enemy);

                    enemy.OnDeath += deathHandler;

                    enemyDeathHandlers.Add(
                        enemy,
                        deathHandler
                    );
                }
            }
        }

        playerController.SetDestination(entry.destination);
    }

    private void HandleEnemyDefeated(Health enemy)
    {
        if (enemy == null)
            return;

        if (enemyDeathHandlers.TryGetValue(
            enemy, out Action handler))
        {
            enemy.OnDeath -= handler;
            enemyDeathHandlers.Remove(enemy);
        }

        Debug.Log(
            "Enemy defeated. Remaining enemies: " +
            enemyDeathHandlers.Count
        );
    }

    private void HandleDestinationReached()
    {
        if (levelCompleted)
            return;

        Health nearestEnemy = FindNearestLivingEnemy();

        if (nearestEnemy != null)
        {
            Debug.Log(
                "Enemies remain. Moving to the next encounter."
            );

            playerController.SetDestination(
                nearestEnemy.transform
            );

            return;
        }

        CompleteLevel();
    }

    private Health FindNearestLivingEnemy()
    {
        Health nearestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (Health enemy in enemyDeathHandlers.Keys)
        {
            if (enemy == null || enemy.IsDead)
                continue;

            float distance = Vector3.Distance(
                playerController.transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private void CompleteLevel()
    {
        if (levelCompleted)
            return;

        levelCompleted = true;

        levelProgression.CompleteLevel(
            CurrentLevel.LevelNumber
        );

        Debug.Log(
            "Completed: " + CurrentLevel.LevelName
        );

        if (completionUI != null)
            completionUI.Show(CurrentLevel, HasNextLevel);
    }

    public void ContinueToNextLevel()
    {
        if (!levelCompleted || !HasNextLevel)
            return;

        currentLevelIndex++;
        BeginCurrentLevel();
    }

    public void ReturnToTown()
    {
        if (!levelCompleted)
            return;

        Debug.Log(
            "Town transition will be connected in a later step."
        );
    }

    private void UnsubscribeFromEnemies()
    {
        foreach (var pair in enemyDeathHandlers)
        {
            if (pair.Key != null)
                pair.Key.OnDeath -= pair.Value;
        }

        enemyDeathHandlers.Clear();
    }


    public LevelDefinition[] GetAvailableLevels()
    {
        if (levels == null)
            return new LevelDefinition[0];

        LevelDefinition[] definitions =
            new LevelDefinition[levels.Length];

        for (int i = 0; i < levels.Length; i++)
        {
            definitions[i] = levels[i].level;
        }

        return definitions;
    }

    public void StartLevel(int levelNumber)
    {
        if (playerController == null)
            return;

        bool playerCanChangeLevel =
            levelCompleted ||
            playerController.CurrentState == PlayerState.Arrived;

        if (!playerCanChangeLevel)
        {
            Debug.LogWarning(
                "Cannot change levels while the player is active."
            );
            return;
        }

        int targetIndex = Array.FindIndex(
            levels,
            entry => entry.level != null &&
                    entry.level.LevelNumber == levelNumber
        );

        if (targetIndex < 0)
        {
            Debug.LogWarning(
                "Level not found: " + levelNumber
            );
            return;
        }

        if (!levelProgression.IsLevelUnlocked(levelNumber))
        {
            Debug.LogWarning(
                "That level is locked."
            );
            return;
        }

        currentLevelIndex = targetIndex;

        BeginCurrentLevel();
    }
}