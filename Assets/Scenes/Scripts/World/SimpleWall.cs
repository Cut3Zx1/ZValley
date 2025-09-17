using UnityEngine;

/// <summary>
/// Script tường đơn giản - chỉ chặn không cho đi xuyên qua
/// </summary>
public class SimpleWall : MonoBehaviour
{
    [Header("Tường")]
    public bool blockMovement = true;
    
    [Header("Health System (Tùy chọn)")]
    public bool hasHealth = false;
    public int maxHealth = 100;
    public int currentHealth = 100;
    
    [Header("Visual")]
    public SpriteRenderer wallRenderer;
    public Color healthyColor = Color.white;
    public Color damagedColor = Color.red;
    public Color destroyedColor = Color.gray;
    
    private BoxCollider2D wallCollider;
    
    void Start()
    {
        // Tạo hoặc lấy collider
        wallCollider = GetComponent<BoxCollider2D>();
        if (wallCollider == null)
        {
            wallCollider = gameObject.AddComponent<BoxCollider2D>();
        }
        
        // Đảm bảo collider là SOLID (không phải trigger)
        wallCollider.isTrigger = false;
        
        // Lấy renderer
        if (wallRenderer == null)
        {
            wallRenderer = GetComponent<SpriteRenderer>();
        }
        
        // Khởi tạo health
        if (hasHealth && currentHealth <= 0)
        {
            currentHealth = maxHealth;
        }
        
        UpdateWallState();
        UpdateVisual();
        
        Debug.Log($"[SimpleWall] {name} initialized - Blocking: {blockMovement}, Health: {currentHealth}/{maxHealth}");
    }
    
    private void UpdateWallState()
    {
        if (wallCollider == null) return;
        
        bool shouldBlock = blockMovement;
        
        // Nếu có health và bị phá hủy thì không chặn
        if (hasHealth && currentHealth <= 0)
        {
            shouldBlock = false;
        }
        
        // Chặn = Solid collider, không chặn = Trigger
        wallCollider.isTrigger = !shouldBlock;
        
        Debug.Log($"[SimpleWall] {name} state: {(shouldBlock ? "BLOCKING" : "PASSABLE")}");
    }
    
    private void UpdateVisual()
    {
        if (wallRenderer == null || !hasHealth) return;
        
        float healthPercent = (float)currentHealth / maxHealth;
        
        if (currentHealth <= 0)
        {
            wallRenderer.color = destroyedColor;
        }
        else if (healthPercent <= 0.5f)
        {
            wallRenderer.color = Color.Lerp(destroyedColor, damagedColor, healthPercent / 0.5f);
        }
        else
        {
            wallRenderer.color = Color.Lerp(damagedColor, healthyColor, (healthPercent - 0.5f) / 0.5f);
        }
    }
    
    // Health system
    public void TakeDamage(int damage)
    {
        if (!hasHealth) return;
        
        int actualDamage = Mathf.Min(damage, currentHealth);
        currentHealth -= actualDamage;
        
        Debug.Log($"[SimpleWall] {name} took {actualDamage} damage. Health: {currentHealth}/{maxHealth}");
        
        UpdateVisual();
        UpdateWallState();
        
        if (currentHealth <= 0)
        {
            Debug.Log($"[SimpleWall] {name} destroyed!");
        }
    }
    
    public void RepairWall(int healAmount)
    {
        if (!hasHealth) return;
        
        int actualHeal = Mathf.Min(healAmount, maxHealth - currentHealth);
        currentHealth += actualHeal;
        
        Debug.Log($"[SimpleWall] {name} repaired for {actualHeal}. Health: {currentHealth}/{maxHealth}");
        
        UpdateVisual();
        UpdateWallState();
    }
    
    public bool IsDestroyed()
    {
        return hasHealth && currentHealth <= 0;
    }
    
    // Collision detection để debug
    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"[SimpleWall] {collision.gameObject.name} đụng vào tường {name}");
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ được gọi khi tường bị phá (isTrigger = true)
        Debug.Log($"[SimpleWall] {other.name} đi qua tường bị phá {name}");
    }
    
    // Context menu để test
    [ContextMenu("Take 50 Damage")]
    void TestDamage()
    {
        TakeDamage(50);
    }
    
    [ContextMenu("Repair Full")]
    void TestRepair()
    {
        RepairWall(maxHealth);
    }
    
    [ContextMenu("Destroy Wall")]
    void TestDestroy()
    {
        TakeDamage(currentHealth);
    }
    
    void OnDrawGizmosSelected()
    {
        // Vẽ collider
        if (wallCollider != null)
        {
            Gizmos.color = wallCollider.isTrigger ? Color.green : Color.red;
            Vector3 center = transform.position + (Vector3)wallCollider.offset;
            Gizmos.DrawWireCube(center, wallCollider.size);
        }
        
        // Thanh health nếu có
        if (hasHealth)
        {
            Vector3 healthBarPos = transform.position + Vector3.up * 1.5f;
            float healthPercent = (float)currentHealth / maxHealth;
            
            // Background
            Gizmos.color = Color.black;
            Gizmos.DrawCube(healthBarPos, new Vector3(1.5f, 0.15f, 0));
            
            // Health bar
            Gizmos.color = Color.Lerp(Color.red, Color.green, healthPercent);
            Vector3 healthSize = new Vector3(1.5f * healthPercent, 0.1f, 0);
            Vector3 healthOffset = new Vector3(-0.75f + (0.75f * healthPercent), 0, 0);
            Gizmos.DrawCube(healthBarPos + healthOffset, healthSize);
        }
        
        // Chỉ báo trạng thái
        Gizmos.color = blockMovement && !IsDestroyed() ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.3f);
    }
    
    void OnGUI()
    {
        if (!Application.isPlaying) return;
        
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f);
        if (screenPos.z > 0)
        {
            string wallInfo = "WALL";
            if (hasHealth)
            {
                wallInfo = $"{currentHealth}/{maxHealth}";
                if (IsDestroyed()) wallInfo += " DESTROYED";
            }
            
            GUI.Label(new Rect(screenPos.x - 30, Screen.height - screenPos.y, 60, 20), wallInfo);
        }
    }
}