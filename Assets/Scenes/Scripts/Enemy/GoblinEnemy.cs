using UnityEngine;

public class GoblinEnemy : BaseEnemy
{
    [Header("Goblin Specific")]
    public bool canStealResources = true;
    public int stolenResourceAmount = 5;

    protected override void Awake()
    {
        base.Awake();
        
        // Goblin stats
        maxHealth = 30;
        moveSpeed = 2.5f;
        detectionRange = 4f;
        attackRange = 1.2f;
        attackDamage = 15;
        attackCooldown = 1.5f;
        patrolRadius = 4f;
        
        currentHealth = maxHealth;
    }

    protected override void PerformAttack()
    {
        if (target == null) return;

        Worker worker = target.GetComponent<Worker>();
        if (worker != null)
        {
            Debug.Log($"Goblin {gameObject.name} tấn công worker {worker.name}!");
            
            // Goblin có thể ăn cắp tài nguyên trước khi giết worker
            if (canStealResources && ResourceSystem.I != null)
            {
                StealRandomResource();
            }
            
            Destroy(worker.gameObject);
        }
    }

    protected virtual void StealRandomResource()
    {
        if (ResourceSystem.I == null) return;

        // Chọn ngẫu nhiên loại tài nguyên để ăn cắp
        ResourceTypeSO[] resourceTypes = { 
            ResourceSystem.I.foodType, 
            ResourceSystem.I.woodType, 
            ResourceSystem.I.stoneType 
        };
        
        ResourceTypeSO randomType = resourceTypes[Random.Range(0, resourceTypes.Length)];
        if (randomType != null)
        {
            int currentAmount = ResourceSystem.I.Get(randomType);
            int stealAmount = Mathf.Min(stolenResourceAmount, currentAmount);
            
            if (stealAmount > 0)
            {
                ResourceSystem.I.TrySpend(randomType, stealAmount);
                Debug.Log($"Goblin ăn cắp {stealAmount} {randomType.id}!");
            }
        }
    }

    protected override void Die()
    {
        Debug.Log($"Goblin {gameObject.name} đã chết!");
        base.Die();
    }
}