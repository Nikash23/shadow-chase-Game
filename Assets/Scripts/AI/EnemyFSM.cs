using UnityEngine;

public enum EnemyState { Idle, Patrol, Chase, Attack, Return, Dead }

public abstract class EnemyFSM : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] protected float detectionRange = 5f;
    [SerializeField] protected float attackRange = 1f;          // до КРАЯ коллайдера игрока
    [SerializeField] protected float attackExitBuffer = 0.2f;   // запас, чтобы не дёргался Attack/Chase
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected LayerMask obstacleMask;

    [Header("Movement")]
    [SerializeField] protected float patrolSpeed = 1.5f;
    [SerializeField] protected float chaseSpeed = 3f;

    [Header("Attack")]
    [SerializeField] protected int attackDamage = 10;
    [SerializeField] protected float attackCooldown = 1.2f;

    protected EnemyState currentState = EnemyState.Patrol;
    protected Transform player;
    protected Collider2D playerCollider;
    protected float nextAttackTime;

    protected virtual void Update()
    {
        if (currentState == EnemyState.Dead) return;
        DetectPlayer();
        UpdateState();
    }

    protected virtual void FixedUpdate()
    {
        if (currentState == EnemyState.Dead) return;
        ExecuteState();
    }

    // Ищем игрока в радиусе и проверяем, что между нами нет стены (Line of Sight)
    protected virtual void DetectPlayer()
    {
        player = null;
        playerCollider = null;

        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);
        if (hit == null) return;

        Vector2 toPlayer = hit.transform.position - transform.position;
        RaycastHit2D wall = Physics2D.Raycast(transform.position, toPlayer.normalized,
                                              toPlayer.magnitude, obstacleMask);
        if (wall.collider == null)
        {
            player = hit.transform;
            playerCollider = hit;
        }
    }

    // Расстояние от центра врага до ближайшей точки коллайдера игрока
    protected float DistanceToPlayer()
    {
        if (player == null) return Mathf.Infinity;

        if (playerCollider != null)
        {
            Vector2 closest = playerCollider.ClosestPoint(transform.position);
            return Vector2.Distance(transform.position, closest);
        }
        return Vector2.Distance(transform.position, player.position);
    }

    protected virtual void UpdateState()
    {
        float distance = DistanceToPlayer();

        switch (currentState)
        {
            case EnemyState.Patrol:
                if (player != null) SetState(EnemyState.Chase);
                break;
            case EnemyState.Chase:
                if (player == null) SetState(EnemyState.Return);
                else if (distance <= attackRange) SetState(EnemyState.Attack);
                break;
            case EnemyState.Attack:
                if (player == null) SetState(EnemyState.Return);
                else if (distance > attackRange + attackExitBuffer) SetState(EnemyState.Chase);
                break;
            case EnemyState.Return:
                if (player != null) SetState(EnemyState.Chase);
                break;
        }
    }

    protected void SetState(EnemyState newState)
    {
        if (newState == currentState) return;

        bool wasAlert = IsAlert(currentState);
        bool isAlert = IsAlert(newState);
        currentState = newState;

        if (AlertUI.Instance != null)
        {
            if (!wasAlert && isAlert) AlertUI.Instance.AddChaser();
            else if (wasAlert && !isAlert) AlertUI.Instance.RemoveChaser();
        }
        OnStateEntered(newState);
    }

    private static bool IsAlert(EnemyState s) => s == EnemyState.Chase || s == EnemyState.Attack;

    protected virtual void OnStateEntered(EnemyState newState) { }

    public void Die() => SetState(EnemyState.Dead);

    protected abstract void ExecuteState();
    protected abstract void Attack();

    protected void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}