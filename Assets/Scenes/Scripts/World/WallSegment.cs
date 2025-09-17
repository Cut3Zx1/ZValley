using UnityEngine;

public class WallSegment : MonoBehaviour, ICombatTarget
{
    [Header("Wall Settings")]
    public int maxHealth = 200;
    public int currentHealth;
    public float repairCostMultiplier = 0.5f; // Cost to repair as fraction of build cost
    
    [Header("Visual")]
    public SpriteRenderer wallRenderer;
    public Color healthyColor = Color.white;
    public Color damagedColor = Color.red;
    public Color destroyedColor = Color.gray;
    
    [Header("Defense")]
    public DefensePost[] defensePosts; // Positions where defenders can stand
    public float defenseBonus = 1.2f;  // Damage multiplier for defenders near walls
    
    // Health thresholds for visual states
    private const float DAMAGED_THRESHOLD = 0.5f;
    private const float CRITICAL_THRESHOLD = 0.25f;
    
    // Combat Target Interface
    public bool IsAlive => currentHealth > 0;
    public bool IsDead => currentHealth <= 0;
    public Vector3 Position => transform.position;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    
    // Events
    public System.Action<WallSegment> OnDestroyed;
    public System.Action<WallSegment> OnRepaired;
    public System.Action<WallSegment, int> OnDamaged;
    
    void Start()
    {
        if (currentHealth <= 0) 
        {
            currentHealth = maxHealth;
        }
        
        if (wallRenderer == null)
        {
            wallRenderer = GetComponent<SpriteRenderer>();
        }
        
        UpdateVisualState();
        
        // Initialize defense posts
        InitializeDefensePosts();
    }
    
    private void InitializeDefensePosts()
    {
        if (defensePosts == null) return;
        
        foreach (var post in defensePosts)
        {
            if (post != null)
            {
                post.SetWallSegment(this);
            }
        }
    }
    
    public void TakeDamage(int damage, ICombatTarget attacker = null)
    {
        if (!IsAlive) return;
        
        int actualDamage = Mathf.Min(damage, currentHealth);
        currentHealth -= actualDamage;
        
        Debug.Log($"[Wall] {name} took {actualDamage} damage. Health: {currentHealth}/{maxHealth}");
        
        UpdateVisualState();
        OnDamaged?.Invoke(this, actualDamage);
        
        if (!IsAlive)
        {
            Die();
        }
    }
    
    public void Die()
    {
        if (currentHealth > 0) return;
        
        Debug.Log($"[Wall] {name} has been destroyed!");
        
        // Release any defenders from defense posts
        if (defensePosts != null)
        {
            foreach (var post in defensePosts)
            {
                if (post != null)
                {
                    post.ReleaseDefender();
                }
            }
        }
        
        UpdateVisualState();
        OnDestroyed?.Invoke(this);
        
        // Don't destroy the GameObject - keep it for potential repair
        // gameObject.SetActive(false);
    }
    
    public bool TryRepair(int healAmount)
    {
        if (currentHealth >= maxHealth) return false;
        
        int actualHeal = Mathf.Min(healAmount, maxHealth - currentHealth);
        currentHealth += actualHeal;
        
        Debug.Log($"[Wall] {name} repaired for {actualHeal}. Health: {currentHealth}/{maxHealth}");
        
        UpdateVisualState();
        OnRepaired?.Invoke(this);
        
        return true;
    }
    
    public bool TryRepairWithResources()
    {
        if (currentHealth >= maxHealth) return false;
        
        int missingHealth = maxHealth - currentHealth;
        int repairCost = Mathf.CeilToInt(missingHealth * repairCostMultiplier);
        
        // Calculate resource costs (you can customize this based on your economy)
        int woodCost = repairCost / 2;
        int stoneCost = repairCost / 3;
        
        if (ResourceSystem.I != null && ResourceSystem.I.CanPay(0, woodCost, stoneCost))
        {
            if (ResourceSystem.I.TrySpend(0, woodCost, stoneCost))
            {
                TryRepair(missingHealth);
                return true;
            }
        }
        
        return false;
    }
    
    private void UpdateVisualState()
    {
        if (wallRenderer == null) return;
        
        float healthPercent = (float)currentHealth / maxHealth;
        
        if (!IsAlive)
        {
            wallRenderer.color = destroyedColor;
        }
        else if (healthPercent <= CRITICAL_THRESHOLD)
        {
            wallRenderer.color = Color.Lerp(destroyedColor, damagedColor, healthPercent / CRITICAL_THRESHOLD);
        }
        else if (healthPercent <= DAMAGED_THRESHOLD)
        {
            wallRenderer.color = Color.Lerp(damagedColor, healthyColor, (healthPercent - CRITICAL_THRESHOLD) / (DAMAGED_THRESHOLD - CRITICAL_THRESHOLD));
        }
        else
        {
            wallRenderer.color = healthyColor;
        }
    }
    
    public float GetHealthPercent()
    {
        return (float)currentHealth / maxHealth;
    }
    
    public string GetHealthString()
    {
        return $"{currentHealth}/{maxHealth}";
    }
    
    public DefensePost GetAvailableDefensePost()
    {
        if (defensePosts == null) return null;
        
        foreach (var post in defensePosts)
        {
            if (post != null && !post.IsOccupied())
            {
                return post;
            }
        }
        
        return null;
    }
    
    public void AssignDefender(DefenderUnit defender)
    {
        DefensePost availablePost = GetAvailableDefensePost();
        if (availablePost != null)
        {
            availablePost.AssignDefender(defender);
        }
    }
    
    // Context menu for testing
    [ContextMenu("Take 50 Damage")]
    void TestDamage()
    {
        TakeDamage(50);
    }
    
    [ContextMenu("Repair to Full")]
    void TestRepair()
    {
        TryRepair(maxHealth);
    }
    
    [ContextMenu("Destroy Wall")]
    void TestDestroy()
    {
        TakeDamage(currentHealth);
    }
    
    // Debug Gizmos
    void OnDrawGizmosSelected()
    {
        // Health bar above wall
        Vector3 healthBarPos = transform.position + Vector3.up * 2f;
        float healthPercent = IsAlive ? (float)currentHealth / maxHealth : 0f;
        
        // Background
        Gizmos.color = Color.black;
        Gizmos.DrawCube(healthBarPos, new Vector3(2f, 0.2f, 0));
        
        // Health bar
        Gizmos.color = Color.Lerp(Color.red, Color.green, healthPercent);
        Vector3 healthBarSize = new Vector3(2f * healthPercent, 0.15f, 0);
        Vector3 healthBarOffset = new Vector3(-1f + (1f * healthPercent), 0, 0);
        Gizmos.DrawCube(healthBarPos + healthBarOffset, healthBarSize);
        
        // Defense posts
        if (defensePosts != null)
        {
            foreach (var post in defensePosts)
            {
                if (post != null)
                {
                    Gizmos.color = post.IsOccupied() ? Color.red : Color.green;
                    Gizmos.DrawWireSphere(post.transform.position, 0.5f);
                    Gizmos.DrawLine(transform.position, post.transform.position);
                }
            }
        }
    }
    
    void OnGUI()
    {
        if (!Application.isPlaying) return;
        
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.5f);
        if (screenPos.z > 0)
        {
            string healthInfo = $"{currentHealth}/{maxHealth}";
            if (!IsAlive) healthInfo += " DESTROYED";
            
            GUI.Label(new Rect(screenPos.x - 50, Screen.height - screenPos.y, 100, 20), healthInfo);
        }
    }
}