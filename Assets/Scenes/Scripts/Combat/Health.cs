using UnityEngine;

public class Health : MonoBehaviour, ICombatTarget
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public bool invulnerable = false;
    
    [Header("Death Settings")]
    public bool destroyOnDeath = true;
    public float deathDelay = 0.5f;
    
    public int currentHealth;
    
    // ICombatTarget properties
    public bool IsAlive => currentHealth > 0;
    public bool IsDead => currentHealth <= 0;
    public Vector3 Position => transform.position;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    
    // Events
    public System.Action<int, int> OnHealthChanged; // (current, max)
    public System.Action<ICombatTarget> OnDeath;
    public System.Action<int, ICombatTarget> OnDamageTaken; // (damage, attacker)
    
    void Awake()
    {
        currentHealth = maxHealth;
    }
    
    void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    public void TakeDamage(int damage, ICombatTarget attacker = null)
    {
        if (IsDead || invulnerable || damage <= 0) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        Debug.Log($"[Health] {gameObject.name} took {damage} damage. HP: {currentHealth}/{maxHealth}");
        
        OnDamageTaken?.Invoke(damage, attacker);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) return;
        
        currentHealth += amount;
        currentHealth = Mathf.Min(maxHealth, currentHealth);
        
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        
        Debug.Log($"[Health] {gameObject.name} healed {amount}. HP: {currentHealth}/{maxHealth}");
    }
    
    public void Die()
    {
        if (IsDead) return;
        
        currentHealth = 0;
        OnDeath?.Invoke(this);
        
        Debug.Log($"[Health] {gameObject.name} died!");
        
        if (destroyOnDeath)
        {
            if (deathDelay > 0)
            {
                Destroy(gameObject, deathDelay);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
    
    public void SetMaxHealth(int newMaxHealth)
    {
        maxHealth = newMaxHealth;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    public float GetHealthPercentage()
    {
        return maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
    }
}