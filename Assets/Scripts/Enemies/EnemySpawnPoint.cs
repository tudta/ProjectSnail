using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawnPoint : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;

    [Min(1)]
    [SerializeField] private int enemyCount = 1;

    [Min(0f)]
    [SerializeField] private float spawnRadius = 2f;

    [SerializeField] private float navMeshSearchRadius = 3f;

    private bool hasSpawned;

    private readonly List<GameObject> spawnedEnemies =
        new List<GameObject>();

    public Health[] Spawn(
        Transform playerTransform,
        Health playerHealth,
        PlayerProgression progression)
    {
        if (hasSpawned)
            return new Health[0];

        if (enemyPrefab == null)
        {
            Debug.LogError(
                name + " has no enemy prefab assigned."
            );
            return new Health[0];
        }

        if (playerTransform == null ||
            playerHealth == null ||
            progression == null)
        {
            Debug.LogError(
                name + " received incomplete player references."
            );
            return new Health[0];
        }

        List<Health> spawnedHealth =
            new List<Health>();

        for (int i = 0; i < enemyCount; i++)
        {
            Vector2 offset =
                Random.insideUnitCircle * spawnRadius;

            Vector3 desiredPosition =
                transform.position +
                new Vector3(offset.x, 0f, offset.y);

            if (!NavMesh.SamplePosition(
                desiredPosition,
                out NavMeshHit hit,
                navMeshSearchRadius,
                NavMesh.AllAreas))
            {
                Debug.LogWarning(
                    "No NavMesh position found near " + name
                );
                continue;
            }

            GameObject enemy = Instantiate(
                enemyPrefab,
                hit.position,
                transform.rotation
            );

            spawnedEnemies.Add(enemy);

            EnemyAI enemyAI =
                enemy.GetComponent<EnemyAI>();

            if (enemyAI != null)
            {
                enemyAI.InitializeTarget(
                    playerTransform,
                    playerHealth
                );
            }

            EnemyExperienceReward reward =
                enemy.GetComponent<EnemyExperienceReward>();

            if (reward != null)
                reward.Initialize(progression);

            Health enemyHealth =
                enemy.GetComponent<Health>();

            if (enemyHealth != null)
                spawnedHealth.Add(enemyHealth);
        }

        hasSpawned = true;

        Debug.Log(
            name + " spawned " +
            spawnedHealth.Count + " enemies."
        );

        return spawnedHealth.ToArray();
    }

    public void ResetSpawnPoint()
    {
        foreach (GameObject enemy in spawnedEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }

        spawnedEnemies.Clear();
        hasSpawned = false;

        Debug.Log(name + " reset.");
    }
}