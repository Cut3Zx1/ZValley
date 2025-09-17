using UnityEngine;
using System.Collections.Generic;

public class MeleeAttacker : MonoBehaviour
{
    [Header("Attack Settings")]
    public int attackDamage = 10;
    public float attackRange = 1.2f;
    public float attackCooldown = 1f;
    public LayerMask targetLayers = -1; // All layers by default
    
    // Public properties for compatibility
    public int damage
    {
        get => attackDamage;
        set => attackDamage = value;
    }
    
    [Header("Target Types")]
    public bool canAttackEnemies = true;
    public bool canAttackWorkers = false;
    public bool canAttackDefenders = false;
    public bool canAttackWalls = false;
    
    [Header("Visual")]
    public bool showAttackRange = true;
    
    private float lastAttackTime;
    private ICombatTarget selfCombatTarget;
    
    // Events
    public System.Action<ICombatTarget> OnAttackTarget;
    public System.Action OnAttackMiss;
    
    void Awake()
    {
        selfCombatTarget = GetComponent<ICombatTarget>();
    }
    
    public bool CanAttack()
    {
        return Time.time >= lastAttackTime + attackCooldown;
    }
    
    public bool TryAttack(ICombatTarget target)
    {
        if (!CanAttack() || target == null || target.IsDead)
            return false;
            
        float distance = Vector3.Distance(transform.position, target.Position);
        if (distance > attackRange)
            return false;
            
        PerformAttack(target);
        return true;
    }
    
    public ICombatTarget FindNearestTarget()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, attackRange, targetLayers);
        
        ICombatTarget nearestTarget = null;
        float nearestDistance = float.MaxValue;
        
        foreach (var collider in colliders)
        {
            if (collider.gameObject == gameObject) continue;
            
            ICombatTarget target = collider.GetComponent<ICombatTarget>();
            if (target == null || target.IsDead) continue;
            
            // Check if we can attack this target type
            if (!CanAttackTargetType(collider.gameObject)) continue;
            
            float distance = Vector3.Distance(transform.position, target.Position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestTarget = target;
            }
        }
        
        return nearestTarget;
    }
    
    public bool AttackNearestTarget()
    {
        ICombatTarget target = FindNearestTarget();
        return TryAttack(target);
    }
    
    public bool AttackTarget(ICombatTarget target)
    {
        return TryAttack(target);
    }
    
    private bool CanAttackTargetType(GameObject targetObject)
    {
        if (targetObject.GetComponent<BaseEnemy>()) return canAttackEnemies;
        if (targetObject.GetComponent<WorkerUnit>()) return canAttackWorkers;  
        if (targetObject.GetComponent<DefenderUnit>()) return canAttackDefenders;
        // if (targetObject.GetComponent<WallSegment>()) return canAttackWalls; // Comment WallSegment
        
        // Default: can attack if has ICombatTarget
        return targetObject.GetComponent<ICombatTarget>() != null;
    }
    
    private void PerformAttack(ICombatTarget target)
    {
        lastAttackTime = Time.time;
        
        target.TakeDamage(attackDamage, selfCombatTarget);
        OnAttackTarget?.Invoke(target);
        
        Debug.Log($"[MeleeAttacker] {gameObject.name} attacked {target.GetType().Name} for {attackDamage} damage");
        
        // Visual feedback could go here (particles, animation, etc.)
    }
    
    public float GetAttackCooldownRemaining()
    {
        float remaining = (lastAttackTime + attackCooldown) - Time.time;
        return Mathf.Max(0, remaining);
    }
    
    public List<ICombatTarget> GetTargetsInRange()
    {
        List<ICombatTarget> targets = new List<ICombatTarget>();
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, attackRange, targetLayers);
        
        foreach (var collider in colliders)
        {
            if (collider.gameObject == gameObject) continue;
            
            ICombatTarget target = collider.GetComponent<ICombatTarget>();
            if (target != null && !target.IsDead && CanAttackTargetType(collider.gameObject))
            {
                targets.Add(target);
            }
        }
        
        return targets;
    }
    
    void OnDrawGizmosSelected()
    {
        if (showAttackRange)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}