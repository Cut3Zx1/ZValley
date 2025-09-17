using UnityEngine;

public class DefensePost : MonoBehaviour
{
    [Header("Defense Post Settings")]
    public float defenseRadius = 2f;        // Area of defense coverage
    public float damageBonus = 1.2f;        // Damage multiplier for defenders at this post
    public bool isGatePost = false;         // Special gate defense post
    
    [Header("Visual")]
    public SpriteRenderer postRenderer;
    public Color availableColor = Color.green;
    public Color occupiedColor = Color.red;
    public Color inactiveColor = Color.gray;
    
    // State
    private DefenderUnit assignedDefender;
    private WallSegment parentWall;
    private bool isActive = true;
    
    // Properties
    public bool IsOccupied() => assignedDefender != null && assignedDefender.IsAlive;
    public bool IsActive => isActive && (parentWall == null || parentWall.IsAlive);
    public DefenderUnit AssignedDefender => assignedDefender;
    public Vector3 Position => transform.position;
    
    void Start()
    {
        if (postRenderer == null)
        {
            postRenderer = GetComponent<SpriteRenderer>();
        }
        
        UpdateVisualState();
    }
    
    void Update()
    {
        // Check if assigned defender is still alive and nearby
        if (IsOccupied())
        {
            float distance = Vector3.Distance(transform.position, assignedDefender.Position);
            if (!assignedDefender.IsAlive || distance > defenseRadius * 2f)
            {
                // Defender died or moved too far away
                ReleaseDefender();
            }
        }
        
        UpdateVisualState();
    }
    
    public void SetWallSegment(WallSegment wall)
    {
        parentWall = wall;
        UpdateVisualState();
    }
    
    public bool AssignDefender(DefenderUnit defender)
    {
        if (!IsActive || IsOccupied() || defender == null) return false;
        
        assignedDefender = defender;
        
        // Update defender's defense post and position
        defender.defensePost = transform;
        
        Debug.Log($"[DefensePost] {name} assigned to {defender.name}");
        UpdateVisualState();
        return true;
    }
    
    public void ReleaseDefender()
    {
        if (assignedDefender != null)
        {
            Debug.Log($"[DefensePost] {name} released {assignedDefender.name}");
            
            // Clear defender's defense post reference
            if (assignedDefender.defensePost == transform)
            {
                assignedDefender.defensePost = null;
            }
        }
        
        assignedDefender = null;
        UpdateVisualState();
    }
    
    public void SetActive(bool active)
    {
        isActive = active;
        if (!isActive && IsOccupied())
        {
            ReleaseDefender();
        }
        UpdateVisualState();
    }
    
    public float GetDefenseEffectiveness()
    {
        if (!IsActive || !IsOccupied()) return 0f;
        
        float baseEffectiveness = damageBonus;
        
        // Bonus for gate posts (critical defense points)
        if (isGatePost) baseEffectiveness *= 1.3f;
        
        // Bonus if wall is healthy
        if (parentWall != null && parentWall.IsAlive)
        {
            baseEffectiveness *= (0.8f + parentWall.GetHealthPercent() * 0.4f);
        }
        
        return baseEffectiveness;
    }
    
    private void UpdateVisualState()
    {
        if (postRenderer == null) return;
        
        if (!IsActive)
        {
            postRenderer.color = inactiveColor;
        }
        else if (IsOccupied())
        {
            postRenderer.color = occupiedColor;
        }
        else
        {
            postRenderer.color = availableColor;
        }
        
        // Fade if parent wall is destroyed
        if (parentWall != null && !parentWall.IsAlive)
        {
            Color currentColor = postRenderer.color;
            currentColor.a = 0.5f;
            postRenderer.color = currentColor;
        }
    }
    
    // Check if a position is within defense range of this post
    public bool IsInDefenseRange(Vector3 position)
    {
        return Vector3.Distance(transform.position, position) <= defenseRadius;
    }
    
    // Get all enemies within defense range
    public BaseEnemy[] GetEnemiesInRange()
    {
        BaseEnemy[] allEnemies = FindObjectsOfType<BaseEnemy>();
        System.Collections.Generic.List<BaseEnemy> enemiesInRange = new();
        
        foreach (var enemy in allEnemies)
        {
            if (enemy != null && enemy.IsAlive && IsInDefenseRange(enemy.Position))
            {
                enemiesInRange.Add(enemy);
            }
        }
        
        return enemiesInRange.ToArray();
    }
    
    // Context menu for testing
    [ContextMenu("Toggle Active")]
    void ToggleActive()
    {
        SetActive(!isActive);
    }
    
    [ContextMenu("Release Defender")]
    void ForceReleaseDefender()
    {
        ReleaseDefender();
    }
    
    // Debug and visualization
    void OnDrawGizmosSelected()
    {
        // Defense radius
        Gizmos.color = IsActive ? Color.green : Color.gray;
        if (IsOccupied()) Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, defenseRadius);
        
        // Connection to parent wall
        if (parentWall != null)
        {
            Gizmos.color = parentWall.IsAlive ? Color.blue : Color.gray;
            Gizmos.DrawLine(transform.position, parentWall.Position);
        }
        
        // Connection to assigned defender
        if (IsOccupied())
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, assignedDefender.Position);
        }
        
        // Gate post indicator
        if (isGatePost)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.8f, Vector3.one * 0.3f);
        }
    }
    
    void OnGUI()
    {
        if (!Application.isPlaying) return;
        
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.5f);
        if (screenPos.z > 0)
        {
            string info = IsActive ? (IsOccupied() ? "OCCUPIED" : "AVAILABLE") : "INACTIVE";
            if (isGatePost) info += " (GATE)";
            
            GUI.Label(new Rect(screenPos.x - 50, Screen.height - screenPos.y, 100, 20), info);
        }
    }
}