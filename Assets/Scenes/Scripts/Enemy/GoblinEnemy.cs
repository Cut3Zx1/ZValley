using UnityEngine;

public class GoblinEnemy : MonoBehaviour
{
    [Header("Goblin Stats")]
    public float maxHealth = 50f;
    public float currentHealth;
    public bool canStealResources = true;
    public int stolenResourceAmount = 5;

    private Transform target;  // <-- thêm lại target

    void Awake()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        // Nếu có target thì có thể dùng cho AI riêng (nếu cần)
        if (target != null)
        {
            // debug thử
            Debug.DrawLine(transform.position, target.position, Color.green);
        }
    }

    public void TakeDamage(int dmg)
    {
        currentHealth -= dmg;
        Debug.Log($"[Goblin] {name} bị đánh -{dmg} máu → {currentHealth}/{maxHealth}");
        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        Debug.Log($"[Goblin] {name} 💀 chết");
        Destroy(gameObject);
    }

    // ✅ thêm lại để EnemySpawner gọi
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public Transform GetTarget()
    {
        return target;
    }
}
