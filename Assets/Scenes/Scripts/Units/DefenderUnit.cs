using UnityEngine;
using System.Collections.Generic;

public class DefenderUnit : CitizenBase
{
    [Header("Defender Settings")]
    public float patrolRadius = 8f;        // How far from base to patrol
    public float enemyDetectionRadius = 5f; // How far to detect enemies
    public float chaseDistance = 10f;      // Max distance to chase enemies
    public Transform defensePost;          // Assigned defense position (wall/gate)
    
    [Header("Combat Settings")]
    public int damage = 15;                // Damage per attack
    public float attackRange = 1.5f;       // Melee attack range
    public float attackCooldown = 1f;      // Time between attacks
    
    // Defender State
    private ICombatTarget currentEnemy;
    private Vector2 patrolCenter;
    private Vector2 patrolTarget;
    private float lastAttackTime;
    private List<ICombatTarget> nearbyEnemies = new List<ICombatTarget>();
    
    protected override void Awake()
    {
        base.Awake();
        role = CitizenRole.Defender;
        
        // Defenders need health and combat components
        if (health == null)
        {
            health = gameObject.AddComponent<Health>();
            health.maxHealth = 80; // Tougher than workers
        }
        
        if (attacker == null)
        {
            attacker = gameObject.AddComponent<MeleeAttacker>();
            attacker.damage = damage;
            attacker.attackRange = attackRange;
            attacker.attackCooldown = attackCooldown;
        }
        
        patrolCenter = transform.position;
    }
    
    protected override void Start()
    {
        base.Start();
        
        // Set defense post if not assigned
        if (defensePost == null)
        {
            defensePost = FindNearestDefensePost();
        }
        
        if (defensePost != null)
        {
            patrolCenter = defensePost.position;
        }
    }
    
    protected override void HandleStateLogic()
    {
        // Always scan for enemies during night
        if (isNightTime && CurrentState != CitizenState.Sleeping)
        {
            ScanForEnemies();
        }
        
        switch (CurrentState)
        {
            case CitizenState.Idle:
                if (isNightTime)
                {
                    // Night time - start defending
                    SetState(CitizenState.Defending);
                    MoveToDefensePosition();
                }
                break;
                
            case CitizenState.Defending:
                if (!isNightTime)
                {
                    // Day started - go to sleep
                    GoToSleep();
                }
                else
                {
                    HandleDefending();
                }
                break;
                
            case CitizenState.MovingToPost:
                // Check if we reached destination
                if (Vector2.Distance(rb.position, targetPosition) < 0.3f)
                {
                    if (!isNightTime)
                    {
                        // Reached sleep position
                        SetState(CitizenState.Sleeping);
                    }
                    else
                    {
                        // Reached defense position
                        SetState(CitizenState.Defending);
                    }
                }
                break;
                
            case CitizenState.Sleeping:
                if (isNightTime)
                {
                    // Night started - wake up and defend
                    SetState(CitizenState.Idle);
                }
                break;
        }
    }
    
    protected override void OnTimeChanged(bool isNight)
    {
        if (isNight)
        {
            // Night started - defenders wake up
            if (CurrentState == CitizenState.Sleeping)
            {
                SetState(CitizenState.Idle);
            }
        }
        else
        {
            // Day started - defenders go to sleep
            if (CurrentState != CitizenState.Sleeping)
            {
                GoToSleep();
            }
        }
    }
    
    private void HandleDefending()
    {
        if (currentEnemy != null && !currentEnemy.IsAlive)
        {
            currentEnemy = null;
        }
        
        // Find new enemy if needed
        if (currentEnemy == null)
        {
            currentEnemy = FindNearestEnemy();
        }
        
        if (currentEnemy != null)
        {
            // Combat with enemy
            float distanceToEnemy = Vector3.Distance(transform.position, currentEnemy.Position);
            
            if (distanceToEnemy > chaseDistance)
            {
                // Enemy too far - return to patrol
                currentEnemy = null;
                SetPatrolTarget();
            }
            else if (distanceToEnemy <= attackRange)
            {
                // In attack range - stop and attack
                rb.linearVelocity = Vector2.zero;
                AttackEnemy();
            }
            else
            {
                // Chase enemy
                targetPosition = currentEnemy.Position;
            }
        }
        else
        {
            // No enemies - patrol around defense post
            Patrol();
        }
    }
    
    private void ScanForEnemies()
    {
        nearbyEnemies.Clear();
        
        // Find all enemies in the scene
        BaseEnemy[] enemies = FindObjectsOfType<BaseEnemy>();
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.IsAlive)
            {
                float distance = Vector3.Distance(transform.position, enemy.Position);
                if (distance <= enemyDetectionRadius)
                {
                    nearbyEnemies.Add(enemy);
                }
            }
        }
    }
    
    private ICombatTarget FindNearestEnemy()
    {
        ICombatTarget nearest = null;
        float nearestDistance = float.MaxValue;
        
        foreach (var enemy in nearbyEnemies)
        {
            if (enemy == null || !enemy.IsAlive) continue;
            
            float distance = Vector3.Distance(transform.position, enemy.Position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }
        
        return nearest;
    }
    
    private void AttackEnemy()
    {
        if (currentEnemy == null || !currentEnemy.IsAlive) return;
        
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            if (attacker != null)
            {
                attacker.AttackTarget(currentEnemy);
            }
            else
            {
                // Fallback direct damage
                currentEnemy.TakeDamage(damage, this);
            }
            
            lastAttackTime = Time.time;
            
            if (showDebugInfo)
            {
                Debug.Log($"[Defender] {name} attacks enemy for {damage} damage!");
            }
        }
    }
    
    private void Patrol()
    {
        // Simple patrol around defense post
        float distanceToPatrolTarget = Vector2.Distance(rb.position, patrolTarget);
        
        if (distanceToPatrolTarget < 0.5f)
        {
            SetPatrolTarget();
        }
        
        targetPosition = patrolTarget;
    }
    
    private void SetPatrolTarget()
    {
        // Pick a random point around patrol center
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        float randomRadius = Random.Range(patrolRadius * 0.3f, patrolRadius);
        patrolTarget = patrolCenter + randomDirection * randomRadius;
    }
    
    private void MoveToDefensePosition()
    {
        SetState(CitizenState.MovingToPost);
        if (defensePost != null)
        {
            targetPosition = defensePost.position;
            patrolCenter = defensePost.position;
        }
        else
        {
            // No defense post - defend from current position
            patrolCenter = transform.position;
            SetState(CitizenState.Defending);
        }
        
        SetPatrolTarget();
    }
    
    private void GoToSleep()
    {
        currentEnemy = null;
        SetState(CitizenState.MovingToPost);
        if (sleepPosition != null)
        {
            targetPosition = sleepPosition.position;
        }
        else
        {
            targetPosition = transform.position; // Sleep in place
        }
    }
    
    private Transform FindNearestDefensePost()
    {
        // Look for walls or designated defense posts
        // For now, return warehouse or center as fallback
        if (Warehouse.I != null)
        {
            return Warehouse.I.transform;
        }
        
        return transform; // Use current position
    }
    
    // Debug and Info
    public override string ToString()
    {
        string enemyInfo = currentEnemy != null ? $" (fighting {currentEnemy})" : "";
        return $"{name} [{role}] - {CurrentState}{enemyInfo}";
    }
    
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Show defense post
        if (defensePost != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, defensePost.position);
            Gizmos.DrawWireSphere(defensePost.position, 0.5f);
        }
        
        // Show patrol area
        Gizmos.color = new Color(1f, 0.5f, 0.5f, 0.3f);
        Gizmos.DrawSphere(patrolCenter, patrolRadius);
        
        // Show detection radius
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, enemyDetectionRadius);
        
        // Show attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        // Show current enemy
        if (Application.isPlaying && currentEnemy != null && currentEnemy.IsAlive)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, currentEnemy.Position);
        }
        
        // Show patrol target
        if (Application.isPlaying)
        {
            Gizmos.color = Color.orange;
            Gizmos.DrawWireSphere(patrolTarget, 0.3f);
        }
    }
    
    void OnGUI()
    {
        // Disable to prevent WorldToScreenPoint errors
        return;
    }
}