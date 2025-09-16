using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class BaseEnemy : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 50;
    public float moveSpeed = 2f;
    public float detectionRange = 5f;
    public float attackRange = 1.5f;
    public int attackDamage = 10;
    public float attackCooldown = 2f;

    [Header("AI")]
    public float patrolRadius = 3f;
    public float idleTime = 2f;

    protected int currentHealth;
    public int CurrentHealth => currentHealth;
    protected Rigidbody2D rb;
    protected Transform target;
    protected Vector2 spawnPoint;
    protected Vector2 patrolTarget;
    protected float lastAttackTime;
    protected EnemyState currentState;

    public enum EnemyState
    {
        Idle,
        Patrol,
        Chasing,
        Attacking,
        Dead
    }

    public bool IsDead => currentState == EnemyState.Dead;
    public System.Action<BaseEnemy> OnDeath;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        spawnPoint = transform.position;
        currentState = EnemyState.Idle;
    }

    protected virtual void Start()
    {
        Debug.Log($"[BaseEnemy] 🚀 {gameObject.name} started! HP: {currentHealth}/{maxHealth}");
        
        // Register với EnemyManager nếu có
        if (EnemyManager.I != null)
        {
            EnemyManager.I.RegisterEnemy(this);
            Debug.Log($"[BaseEnemy] Registered {gameObject.name} with EnemyManager");
        }
        else
        {
            Debug.LogWarning($"[BaseEnemy] No EnemyManager found for {gameObject.name}");
        }
        
        Debug.Log($"[BaseEnemy] Starting AI for {gameObject.name}");
        StartCoroutine(AILoop());
    }

    protected virtual IEnumerator AILoop()
    {
        while (currentState != EnemyState.Dead)
        {
            switch (currentState)
            {
                case EnemyState.Idle:
                    yield return StartCoroutine(IdleBehavior());
                    break;
                case EnemyState.Patrol:
                    yield return StartCoroutine(PatrolBehavior());
                    break;
                case EnemyState.Chasing:
                    yield return StartCoroutine(ChaseBehavior());
                    break;
                case EnemyState.Attacking:
                    yield return StartCoroutine(AttackBehavior());
                    break;
            }
            yield return null;
        }
    }

    protected virtual IEnumerator IdleBehavior()
    {
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(idleTime);
        
        FindTarget();
        if (target != null)
        {
            currentState = EnemyState.Chasing;
        }
        else
        {
            SetNewPatrolTarget();
            currentState = EnemyState.Patrol;
        }
    }

    protected virtual IEnumerator PatrolBehavior()
    {
        float patrolTime = 0f;
        while (patrolTime < 4f)
        {
            FindTarget();
            if (target != null)
            {
                currentState = EnemyState.Chasing;
                yield break;
            }

            MoveTowards(patrolTarget);

            if (Vector2.Distance(transform.position, patrolTarget) < 0.3f)
            {
                currentState = EnemyState.Idle;
                yield break;
            }

            patrolTime += Time.deltaTime;
            yield return null;
        }

        currentState = EnemyState.Idle;
    }

    protected virtual IEnumerator ChaseBehavior()
    {
        while (target != null)
        {
            float distance = Vector2.Distance(transform.position, target.position);

            if (distance > detectionRange * 1.5f)
            {
                target = null;
                currentState = EnemyState.Idle;
                yield break;
            }

            if (distance <= attackRange)
            {
                currentState = EnemyState.Attacking;
                yield break;
            }

            MoveTowards(target.position);
            yield return null;
        }

        currentState = EnemyState.Idle;
    }

    protected virtual IEnumerator AttackBehavior()
    {
        rb.linearVelocity = Vector2.zero;

        while (target != null)
        {
            float distance = Vector2.Distance(transform.position, target.position);

            if (distance > attackRange * 1.2f)
            {
                currentState = EnemyState.Chasing;
                yield break;
            }

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                PerformAttack();
                lastAttackTime = Time.time;
            }

            yield return null;
        }

        currentState = EnemyState.Idle;
    }

    protected virtual void FindTarget()
    {
        Transform closest = null;
        float closestDistance = float.MaxValue;

        // Tìm workers
        Worker[] workers = FindObjectsOfType<Worker>();
        foreach (Worker worker in workers)
        {
            float dist = Vector2.Distance(transform.position, worker.transform.position);
            if (dist <= detectionRange && dist < closestDistance)
            {
                closest = worker.transform;
                closestDistance = dist;
            }
        }

        target = closest;
    }

    protected virtual void MoveTowards(Vector2 targetPos)
    {
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    protected virtual void SetNewPatrolTarget()
    {
        Vector2 randomOffset = Random.insideUnitCircle * patrolRadius;
        patrolTarget = spawnPoint + randomOffset;
    }

    protected virtual void PerformAttack()
    {
        if (target == null) return;

        Worker worker = target.GetComponent<Worker>();
        if (worker != null)
        {
            Debug.Log($"{gameObject.name} tấn công {worker.name}!");
            Destroy(worker.gameObject);
        }
    }

    public virtual void TakeDamage(int damage)
    {
        if (currentState == EnemyState.Dead) return;

        currentHealth -= damage;
        Debug.Log($"{gameObject.name} nhận {damage} damage. HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"[BaseEnemy] 💀 {gameObject.name} is dying!");
        
        currentState = EnemyState.Dead;
        rb.linearVelocity = Vector2.zero;
        
        // Trigger OnDeath event
        OnDeath?.Invoke(this);
        Debug.Log($"[BaseEnemy] OnDeath event triggered for {gameObject.name}");
        
        if (GetComponent<Collider2D>())
            GetComponent<Collider2D>().enabled = false;

        StartCoroutine(DeathEffect());
    }

    protected virtual IEnumerator DeathEffect()
    {
        Debug.Log($"[BaseEnemy] Death effect started for {gameObject.name}");
        yield return new WaitForSeconds(0.5f);
        Debug.Log($"[BaseEnemy] Destroying {gameObject.name} now!");
        Destroy(gameObject);
    }
    
    void OnDestroy()
    {
        Debug.Log($"[BaseEnemy] ☠️ {gameObject.name} destroyed!");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        Vector3 spawn = Application.isPlaying ? (Vector3)spawnPoint : transform.position;
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(spawn, patrolRadius);
    }
}