using UnityEngine;

public class GoblinEnemy : BaseEnemy
{
    [Header("Goblin Specific")]
    public bool canStealResources = true;
    public int stolenResourceAmount = 5;

    protected override void Awake()
    {
        // Set goblin stats before calling base
        maxHealth = 30;
        moveSpeed = 2.5f;
        attackRange = 1.2f;
        attackDamage = 15; // Use attackDamage from BaseEnemy
        attackCooldown = 1.5f;
        
        base.Awake();
    }
    
    protected override void PerformAttack()
    {
        if (target == null || !target.IsAlive) return;
        
        // Goblin có thể ăn cắp tài nguyên trước khi tấn công
        if (canStealResources && ResourceSystem.I != null)
        {
            StealRandomResource();
        }
        
        // Call base attack
        base.PerformAttack();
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
                // Create appropriate spending amounts based on resource type
                int foodSpend = 0, woodSpend = 0, stoneSpend = 0;
                if (randomType == ResourceSystem.I.foodType) foodSpend = stealAmount;
                else if (randomType == ResourceSystem.I.woodType) woodSpend = stealAmount;
                else if (randomType == ResourceSystem.I.stoneType) stoneSpend = stealAmount;
                
                if (ResourceSystem.I.TrySpend(foodSpend, woodSpend, stoneSpend))
                {
                    Debug.Log($"[Goblin] Stole {stealAmount} {randomType.id}!");
                }
            }
        }
    }

    public override void Die()
    {
        Debug.Log($"Goblin {gameObject.name} đã chết!");
        base.Die();
    }
}