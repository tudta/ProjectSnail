using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyExperienceReward : MonoBehaviour
{
    [SerializeField] private int experienceReward = 25;

    private Health health;
    private PlayerProgression playerProgression;
    private bool isSubscribed;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        SubscribeToDeath();
    }

    public void Initialize(PlayerProgression progression)
    {
        playerProgression = progression;

        if (isActiveAndEnabled)
        {
            SubscribeToDeath();
        }
    }

    private void SubscribeToDeath()
    {
        if (health == null || playerProgression == null || isSubscribed)
            return;

        health.OnDeath += HandleDeath;
        isSubscribed = true;
    }

    private void HandleDeath()
    {
        if (playerProgression == null)
            return;

        playerProgression.AddExperience(experienceReward);

        Debug.Log(
            "Enemy defeated! Awarded " +
            experienceReward + " XP."
        );
    }

    private void OnDisable()
    {
        if (health != null && isSubscribed)
        {
            health.OnDeath -= HandleDeath;
            isSubscribed = false;
        }
    }
}