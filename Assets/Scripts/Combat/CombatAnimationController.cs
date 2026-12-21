using UnityEngine;

[RequireComponent(typeof(Health))]
public class CombatAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem deathEffectPrefab;

    [Header("Animator Trigger Names")]
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private string deathTrigger = "Die";

    private Health health;

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private static readonly int HitHash =
        Animator.StringToHash("Hit");

    private static readonly int DeathHash =
        Animator.StringToHash("Die");

    private void Awake()
    {
        health = GetComponent<Health>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        if (health == null)
            health = GetComponent<Health>();

        health.OnDamageTaken += HandleDamageTaken;
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (health == null)
            return;

        health.OnDamageTaken -= HandleDamageTaken;
        health.OnDeath -= HandleDeath;
    }

    public void PlayAttack()
    {
        if (animator == null || health.IsDead)
            return;

        animator.SetTrigger(attackTrigger);
    }

    private void HandleDamageTaken(float damage)
    {
        if (animator == null || health.IsDead)
            return;

        animator.SetTrigger(hitTrigger);
    }

    private void HandleDeath()
    {
        if (animator != null)
            animator.SetTrigger(deathTrigger);

        if (deathEffectPrefab != null)
        {
            Instantiate(
                deathEffectPrefab,
                transform.position,
                Quaternion.identity
            );
        }
    }
}