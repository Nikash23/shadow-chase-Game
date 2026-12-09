using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy2D : EnemyFSM
{
    [Header("Patrol")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waypointThreshold = 0.5f;

    [Header("Pathfinding")]
    [SerializeField] private AStarPathfinder2D pathfinder;
    [SerializeField] private float repathInterval = 0.3f;

    [Header("Debug")]
    [SerializeField] private bool debugLogs = true;

    private Rigidbody2D rb;
    private int waypointIndex;
    private List<Vector2> path;
    private int pathIndex;
    private float repathTimer;
    private Vector2 pathTarget;
    private bool forceRepath = true;
    private PlayerHealth cachedHealth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (pathfinder == null) pathfinder = FindFirstObjectByType<AStarPathfinder2D>();
    }

    protected override void OnStateEntered(EnemyState newState)
    {
        if (debugLogs) Debug.Log("Enemy state: " + newState);
        forceRepath = true;
        if (newState == EnemyState.Dead) rb.simulated = false;
    }

    protected override void ExecuteState()
    {
        switch (currentState)
        {
            case EnemyState.Patrol: Patrol(); break;
            case EnemyState.Chase:
                if (player != null) MoveTo(player.position, chaseSpeed, true);
                break;
            case EnemyState.Attack:
                if (Time.time >= nextAttackTime)
                {
                    Attack();
                    nextAttackTime = Time.time + attackCooldown;
                }
                break;
            case EnemyState.Return: ReturnToPatrol(); break;
        }
    }

    private void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        Vector2 target = waypoints[waypointIndex].position;
        MoveTo(target, patrolSpeed, false);
        if (Vector2.Distance(rb.position, target) < waypointThreshold)
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
    }

    private void ReturnToPatrol()
    {
        if (waypoints == null || waypoints.Length == 0) { SetState(EnemyState.Patrol); return; }
        Vector2 target = waypoints[waypointIndex].position;
        MoveTo(target, patrolSpeed, false);
        if (Vector2.Distance(rb.position, target) < waypointThreshold)
            SetState(EnemyState.Patrol);
    }

    // Движение по пути A*
    private void MoveTo(Vector2 target, float speed, bool repathOften)
    {
        if (pathfinder == null) return;

        repathTimer -= Time.fixedDeltaTime;
        bool targetChanged = (target - pathTarget).sqrMagnitude > 0.25f;

        if (forceRepath || targetChanged || (repathTimer <= 0f && (repathOften || path == null)))
        {
            forceRepath = false;
            path = pathfinder.FindPath(rb.position, target);
            pathTarget = target;
            pathIndex = 0;
            repathTimer = repathInterval;
        }

        if (path == null || pathIndex >= path.Count) return;

        Vector2 next = path[pathIndex];
        Vector2 newPos = Vector2.MoveTowards(rb.position, next, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
        if (Vector2.Distance(newPos, next) < 0.05f) pathIndex++;
    }

    protected override void Attack()
    {
        if (player == null)
        {
            if (debugLogs) Debug.Log("Attack: player is null");
            return;
        }

        PlayerHealth health = FindPlayerHealth();

        if (debugLogs)
            Debug.Log("Attack! target=" + player.name + ", PlayerHealth found=" + (health != null));

        if (health != null) health.TakeDamage(attackDamage);
    }

    // Ищем PlayerHealth: на объекте, выше по иерархии, ниже, а если нигде нет, то в сцене
    private PlayerHealth FindPlayerHealth()
    {
        if (cachedHealth != null) return cachedHealth;

        cachedHealth = player.GetComponentInParent<PlayerHealth>();
        if (cachedHealth == null) cachedHealth = player.GetComponentInChildren<PlayerHealth>();
        if (cachedHealth == null) cachedHealth = FindFirstObjectByType<PlayerHealth>();

        return cachedHealth;
    }
}