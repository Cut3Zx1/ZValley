using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class BaseEnemy : MonoBehaviour, ICombatTarget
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
    
    [Header("Target Priority (0 = highest priority)")]
    public int wallPriority = 0;
    public int defenderPriority = 1;
    public int workerPriority = 2;
    
    [Header("Night Behavior")]
    public bool onlyActiveAtNight = true;
    public float nightAggression = 1.5f; // Multiplier for stats during night
    
    protected int currentHealth;
    protected Rigidbody2D rb;
    protected ICombatTarget target;  // Changed to ICombatTarget
    protected Vector2 spawnPoint;
    protected Vector2 patrolTarget;
    protected float lastAttackTime;
    protected EnemyState currentState;
    protected bool isNightTime = false;
    
    // ICombatTarget implementation
    public bool IsAlive => currentState != EnemyState.Dead && currentHealth > 0;
    public bool IsDead => currentState == EnemyState.Dead || currentHealth <= 0;
    public Vector3 Position => transform.position;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    public enum EnemyState
    {
        Idle,
        Patrol,
        Chasing,
        Attacking,
        Dead
    }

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
        
        // Subscribe to day/night events
        SubscribeToDayNightEvents();
        
        // Check initial time state
        if (DayNightCycle.I != null)
        {
            isNightTime = DayNightCycle.I.isNight;
        }
        
        // Only start AI if it's appropriate time or enemy is always active
        if (!onlyActiveAtNight || isNightTime)
        {
            Debug.Log($"[BaseEnemy] Starting AI for {gameObject.name}");
            StartCoroutine(AILoop());
        }
        else
        {
            // Deactivate during day if night-only enemy
            currentState = EnemyState.Idle;
            rb.linearVelocity = Vector2.zero;
            gameObject.SetActive(false);
        }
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
        while (target != null && target.IsAlive)
        {
            float distance = Vector3.Distance(Position, target.Position);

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

            MoveTowards(target.Position);
            yield return null;
        }

        target = null;
        currentState = EnemyState.Idle;
    }

    protected virtual IEnumerator AttackBehavior()
    {
        rb.linearVelocity = Vector2.zero;

        while (target != null && target.IsAlive)
        {
            float distance = Vector3.Distance(Position, target.Position);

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

        target = null;
        currentState = EnemyState.Idle;
    }

    protected virtual void FindTarget()
    {
        ICombatTarget bestTarget = null;
        float bestScore = float.MinValue;
        
        // Find all possible targets with priority system
        System.Collections.Generic.List<System.Tuple<ICombatTarget, int, float>> candidates = new();
        
        // Find walls
        WallSegment[] walls = FindObjectsOfType<WallSegment>();
        foreach (var wall in walls)
        {
            if (wall != null && wall.IsAlive)
            {
                float dist = Vector3.Distance(Position, wall.Position);
                if (dist <= detectionRange)
                {
                    candidates.Add(new System.Tuple<ICombatTarget, int, float>(wall, wallPriority, dist));
                }
            }
        }
        
        // Find defenders
        DefenderUnit[] defenders = FindObjectsOfType<DefenderUnit>();
        foreach (var defender in defenders)
        {
            if (defender != null && defender.IsAlive)
            {
                float dist = Vector3.Distance(Position, defender.Position);
                if (dist <= detectionRange)
                {
                    candidates.Add(new System.Tuple<ICombatTarget, int, float>(defender, defenderPriority, dist));
                }
            }
        }
        
        // Find workers
        WorkerUnit[] workers = FindObjectsOfType<WorkerUnit>();
        foreach (var worker in workers)
        {
            if (worker != null && worker.IsAlive)
            {
                float dist = Vector3.Distance(Position, worker.Position);
                if (dist <= detectionRange)
                {
                    candidates.Add(new System.Tuple<ICombatTarget, int, float>(worker, workerPriority, dist));
                }
            }
        }
        
        // Fallback to old Worker class if new system not available
        Worker[] oldWorkers = FindObjectsOfType<Worker>();
        foreach (var worker in oldWorkers)
        {
            if (worker != null)
            {
                float dist = Vector2.Distance(transform.position, worker.transform.position);
                if (dist <= detectionRange)
                {
                    // Create a simple adapter
                    candidates.Add(new System.Tuple<ICombatTarget, int, float>(new WorkerAdapter(worker), workerPriority, dist));
                }
            }
        }
        
        // Select best target based on priority and distance
        foreach (var candidate in candidates)
        {
            ICombatTarget candidateTarget = candidate.Item1;
            int priority = candidate.Item2;
            float distance = candidate.Item3;
            
            // Score = priority weight (lower is better) + distance penalty
            float score = -priority * 100f - distance;
            
            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = candidateTarget;
            }
        }
        
        target = bestTarget;
    }

    protected virtual void MoveTowards(Vector2 targetPos)
    {
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;
        float currentSpeed = isNightTime ? moveSpeed * nightAggression : moveSpeed;
        rb.linearVelocity = direction * currentSpeed;
    }

    protected virtual void SetNewPatrolTarget()
    {
        Vector2 randomOffset = Random.insideUnitCircle * patrolRadius;
        patrolTarget = spawnPoint + randomOffset;
    }

    protected virtual void PerformAttack()
    {
        if (target == null || !target.IsAlive) return;

        int damage = isNightTime ? Mathf.RoundToInt(attackDamage * nightAggression) : attackDamage;
        
        Debug.Log($"[Enemy] {gameObject.name} attacks {target} for {damage} damage!");
        target.TakeDamage(damage, this);
    }

    public virtual void TakeDamage(int damage, ICombatTarget attacker = null)
    {
        if (currentState == EnemyState.Dead) return;

        currentHealth -= damage;
        Debug.Log($"[Enemy] {gameObject.name} takes {damage} damage from {attacker}. HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public virtual void Die()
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
        UnsubscribeFromDayNightEvents();
    }
    
    // Day/Night Event Handling
    protected virtual void SubscribeToDayNightEvents()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart += OnDayStarted;
            DayNightCycle.I.OnNightStart += OnNightStarted;
        }
    }
    
    protected virtual void UnsubscribeFromDayNightEvents()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart -= OnDayStarted;
            DayNightCycle.I.OnNightStart -= OnNightStarted;
        }
    }
    
    protected virtual void OnDayStarted()
    {
        isNightTime = false;
        
        if (onlyActiveAtNight)
        {
            // Deactivate during day
            currentState = EnemyState.Idle;
            rb.linearVelocity = Vector2.zero;
            target = null;
            gameObject.SetActive(false);
            Debug.Log($"[Enemy] {name} sleeping during day");
        }
    }
    
    protected virtual void OnNightStarted()
    {
        isNightTime = true;
        
        if (onlyActiveAtNight && !gameObject.activeInHierarchy)
        {
            // Activate during night
            gameObject.SetActive(true);
            currentState = EnemyState.Idle;
            Debug.Log($"[Enemy] {name} waking up for night attack!");
            
            // Restart AI if needed
            if (currentState != EnemyState.Dead)
            {
                StartCoroutine(AILoop());
            }
        }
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

// Simple adapter to make old Worker class work with ICombatTarget
public class WorkerAdapter : ICombatTarget
{
    private Worker worker;
    
    public WorkerAdapter(Worker worker)
    {
        this.worker = worker;
    }
    
    public bool IsAlive => worker != null && worker.gameObject != null;
    public bool IsDead => worker == null || worker.gameObject == null;
    public Vector3 Position => worker != null ? worker.transform.position : Vector3.zero;
    public int MaxHealth => 100; // Default health for old workers
    public int CurrentHealth => IsAlive ? 100 : 0;
    
    public void TakeDamage(int damage, ICombatTarget attacker = null)
    {
        if (worker != null)
        {
            // Old worker doesn't have health system, so just destroy
            Debug.Log($"[WorkerAdapter] {worker.name} takes {damage} damage and dies!");
            if (worker.gameObject != null)
            {
                UnityEngine.Object.Destroy(worker.gameObject);
            }
        }
    }
    
    public void Die()
    {
        if (worker != null && worker.gameObject != null)
        {
            UnityEngine.Object.Destroy(worker.gameObject);
        }
    }
}
