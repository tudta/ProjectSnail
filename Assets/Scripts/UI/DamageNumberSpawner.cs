using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageNumberSpawner : MonoBehaviour
{
    [Header("Damage Number")]
    [SerializeField] private FloatingDamageNumber damageNumberPrefab;
    [SerializeField] private Vector3 spawnOffset =
        new Vector3(0f, 2f, 0f);

    [SerializeField] private float randomHorizontalOffset = 0.3f;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health == null)
            health = GetComponent<Health>();

        health.OnDamageTaken += HandleDamageTaken;
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnDamageTaken -= HandleDamageTaken;
    }

    private void HandleDamageTaken(float damage)
    {
        if (damageNumberPrefab == null)
            return;

        Vector3 randomOffset = new Vector3(
            Random.Range(-randomHorizontalOffset,
                         randomHorizontalOffset),
            0f,
            Random.Range(-randomHorizontalOffset,
                         randomHorizontalOffset)
        );

        Vector3 spawnPosition =
            transform.position + spawnOffset + randomOffset;

        FloatingDamageNumber number = Instantiate(
            damageNumberPrefab,
            spawnPosition,
            Quaternion.identity
        );

        number.Initialize(damage);
    }
}