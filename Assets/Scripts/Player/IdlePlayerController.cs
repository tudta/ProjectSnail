using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(CharacterAttributes))]
[RequireComponent(typeof(AbilityController))]
public class IdlePlayerController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private Transform destination;
    [SerializeField] private float arrivalDistance = 1.5f;

    [Header("Combat")]
    [SerializeField] private float aggroRange = 6f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private LayerMask enemyLayer;

    private NavMeshAgent agent;
    private Health health;
    private CharacterAttributes attributes;
    private Health target;
    private AbilityController abilityController;
    private CombatAnimationController combatAnimation;

    private float attackTimer;

    public event System.Action OnDestinationReached;

    public PlayerState CurrentState { get; private set; }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
        attributes = GetComponent<CharacterAttributes>();
        abilityController = GetComponent<AbilityController>();
        combatAnimation = GetComponent<CombatAnimationController>();
    }

    private void Start()
    {
        health.OnDeath += HandleDeath;
        health.SetMaxHealth(attributes.MaxHealth);

        if (destination != null && agent.isOnNavMesh)
        {
            MoveToDestination();
        }
    }

    private void Update()
    {
        if (CurrentState == PlayerState.Dead ||
            CurrentState == PlayerState.Arrived)
            return;

        switch (CurrentState)
        {
            case PlayerState.Moving:
                UpdateMoving();
                break;

            case PlayerState.Targeting:
                UpdateTargeting();
                break;

            case PlayerState.Attacking:
                UpdateAttacking();
                break;
        }
    }

    private void UpdateMoving()
    {
        if (FindTarget())
        {
            ChangeState(PlayerState.Targeting);
            return;
        }

        if (!agent.pathPending &&
            agent.remainingDistance <= arrivalDistance)
        {
            agent.isStopped = true;
            ChangeState(PlayerState.Arrived);

            Debug.Log("Level destination reached!");

            OnDestinationReached?.Invoke();
        }
    }

    private void UpdateTargeting()
    {
        if (target == null || target.IsDead)
        {
            ResumeNavigation();
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            target.transform.position
        );

        if (distance <= attackRange)
        {
            agent.isStopped = true;
            attackTimer = 0f;
            ChangeState(PlayerState.Attacking);
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(target.transform.position);
        }
    }

    private void UpdateAttacking()
    {
        if (target == null || target.IsDead)
        {
            ResumeNavigation();
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            target.transform.position
        );

        if (distance > attackRange * 1.2f)
        {
            ChangeState(PlayerState.Targeting);
            return;
        }

        FaceTarget();

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            bool abilityUsed =
                abilityController.TryUseAvailableAbility(target);

            if (!abilityUsed)
            {
                combatAnimation?.PlayAttack();
                target.TakeDamage(attributes.AttackDamage);
            }

            attackTimer = attributes.AttackCooldown;
        }
    }

    private bool FindTarget()
    {
        Collider[] enemies = Physics.OverlapSphere(
            transform.position,
            aggroRange,
            enemyLayer
        );

        float closestDistance = float.MaxValue;
        Health closestTarget = null;

        foreach (Collider col in enemies)
        {
            Health enemy = col.GetComponentInParent<Health>();

            if (enemy == null || enemy.IsDead)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = enemy;
            }
        }

        target = closestTarget;
        return target != null;
    }

    public void SetDestination(Transform newDestination)
    {
        if (newDestination == null)
        {
            Debug.LogError("Cannot set a null level destination.");
            return;
        }

        if (CurrentState == PlayerState.Dead)
            return;

        destination = newDestination;
        target = null;

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("Player is not positioned on a NavMesh.");
            return;
        }

        agent.isStopped = false;
        agent.ResetPath();
        MoveToDestination();
    }

    private void ResumeNavigation()
    {
        target = null;
        MoveToDestination();
    }

    private void MoveToDestination()
    {
        if (destination == null)
            return;

        agent.isStopped = false;
        agent.SetDestination(destination.position);
        ChangeState(PlayerState.Moving);
    }

    private void FaceTarget()
    {
        Vector3 direction =
            target.transform.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion desiredRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            desiredRotation,
            agent.angularSpeed * Time.deltaTime
        );
    }

    private void ChangeState(PlayerState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;
        Debug.Log("Player State: " + CurrentState);
    }

    private void HandleDeath()
    {
        agent.isStopped = true;
        agent.ResetPath();
        target = null;
        ChangeState(PlayerState.Dead);
    }

    private void OnDestroy()
    {
        if (health != null)
            health.OnDeath -= HandleDeath;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}