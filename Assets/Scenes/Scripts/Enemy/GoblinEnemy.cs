using UnityEngine;

public class GoblinEnemy : MonoBehaviour
{
    [Header("Goblin Stats")]
    public float maxHealth = 30f;
    public float moveSpeed = 2.5f;
    public float attackRange = 1.2f;
    public int attackDamage = 15;
    public float attackCooldown = 1.5f;

    private float currentHealth;
    private float lastAttackTime;
    private Transform target;

    [Header("Goblin Specific")]
    public bool canStealResources = true;
    public int stolenResourceAmount = 5;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (target == null) return;

        float distance = Vector2.Distance(transform.position, target.position);

        // Move toward target
        if (distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                target.position,
                moveSpeed * Time.deltaTime
            );
        }
        else
        {
            // Attack if cooldown passed
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                PerformAttack();
                lastAttackTime = Time.time;
            }
        }
    }

    protected virtual void PerformAttack()
    {
        if (target == null) return;

        // Goblin có thể ăn cắp tài nguyên trước khi tấn công
        if (canStealResources && ResourceSystem.I != null)
        {
            StealRandomResource();
        }

        Debug.Log("[Goblin] Attacked target!");
        // Ở đây bạn có thể gọi hàm damage Player/Building
    }

    protected virtual void StealRandomResource()
    {
        if (ResourceSystem.I == null) return;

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

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Debug.Log($"Goblin {gameObject.name} đã chết!");
        Destroy(gameObject);
    }

    // Gọi từ EnemySpawner để set target
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
