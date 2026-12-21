using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;
    [SerializeField] private Health playerHealth;
    private CombatAnimationController combatAnimation;

    [Header("Combat")]
    [SerializeField] private float aggroRange = 8f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 5f;
    [SerializeField] private float attackCooldown = 2f;

    private NavMeshAgent agent;
    private Health enemyHealth;

    private float attackTimer;

    public EnemyState CurrentState { get; private set; }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyHealth = GetComponent<Health>();
        combatAnimation = GetComponent<CombatAnimationController>();
    }

    private void Start()
    {
        enemyHealth.OnDeath += HandleDeath;

        CurrentState = EnemyState.Idle;
        agent.isStopped = true;
    }

    private void Update()
    {
        if (CurrentState == EnemyState.Dead)
            return;

        if (player == null ||
            playerHealth == null ||
            playerHealth.IsDead)
        {
            agent.isStopped = true;
            ChangeState(EnemyState.Idle);
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance > aggroRange)
        {
            agent.isStopped = true;
            ChangeState(EnemyState.Idle);
            return;
        }

        if (distance > attackRange)
        {
            ChasePlayer();
        }
        else
        {
            AttackPlayer();
        }
    }


    public void InitializeTarget(Transform targetTransform, Health targetHealth)
    {
        player = targetTransform;
        playerHealth = targetHealth;
    }


    private void ChasePlayer()
    {
        ChangeState(EnemyState.Chasing);

        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        agent.isStopped = true;

        ChangeState(EnemyState.Attacking);

        FacePlayer();

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            CharacterAttributes playerAttributes =
                player.GetComponent<CharacterAttributes>();

            float damageReduction = playerAttributes != null
                ? playerAttributes.DamageReduction
                : 0f;

            float finalDamage = attackDamage * (1f - damageReduction);

            combatAnimation?.PlayAttack();
            playerHealth.TakeDamage(finalDamage);
            attackTimer = attackCooldown;
        }
    }

    private void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion rotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            rotation,
            agent.angularSpeed * Time.deltaTime
        );
    }

    private void HandleDeath()
    {
        agent.isStopped = true;
        agent.ResetPath();

        ChangeState(EnemyState.Dead);
    }

    private void ChangeState(EnemyState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;

        Debug.Log(name + " State: " + CurrentState);
    }

    private void OnDestroy()
    {
        if (enemyHealth != null)
            enemyHealth.OnDeath -= HandleDeath;
    }
}