using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Quản lý tất cả tường và cổng trong game
/// </summary>
public class WallManager : MonoBehaviour
{
    public static WallManager I;
    
    [Header("Danh sách tường và cổng")]
    public List<WallBoundary> allWalls = new List<WallBoundary>();
    
    [Header("Thống kê")]
    public int totalWalls = 0;
    public int totalGates = 0;
    public int healthyWalls = 0;
    public int damagedWalls = 0;
    public int destroyedWalls = 0;
    
    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }
    
    void Start()
    {
        // Tìm tất cả tường và cổng trong scene
        RefreshWallList();
        
        // Cập nhật thống kê
        UpdateStatistics();
        
        Debug.Log($"[WallManager] Đã tìm thấy {allWalls.Count} tường/cổng");
    }
    
    /// <summary>
    /// Tìm lại tất cả tường và cổng trong scene
    /// </summary>
    public void RefreshWallList()
    {
        // Hủy đăng ký events cũ
        foreach (var wall in allWalls)
        {
            if (wall != null)
            {
                wall.OnWallDestroyed -= OnWallDestroyed;
            }
        }
        
        // Tìm lại
        allWalls.Clear();
        WallBoundary[] foundWalls = FindObjectsOfType<WallBoundary>();
        
        foreach (var wall in foundWalls)
        {
            allWalls.Add(wall);
            wall.OnWallDestroyed += OnWallDestroyed;
        }
        
        Debug.Log($"[WallManager] Đã refresh: {allWalls.Count} tường/cổng");
    }
    
    /// <summary>
    /// Đăng ký một tường mới
    /// </summary>
    public void RegisterWall(WallBoundary wall)
    {
        if (!allWalls.Contains(wall))
        {
            allWalls.Add(wall);
            wall.OnWallDestroyed += OnWallDestroyed;
            UpdateStatistics();
            Debug.Log($"[WallManager] Đã đăng ký {wall.name}");
        }
    }
    
    /// <summary>
    /// Hủy đăng ký một tường
    /// </summary>
    public void UnregisterWall(WallBoundary wall)
    {
        if (allWalls.Contains(wall))
        {
            allWalls.Remove(wall);
            wall.OnWallDestroyed -= OnWallDestroyed;
            UpdateStatistics();
            Debug.Log($"[WallManager] Đã hủy đăng ký {wall.name}");
        }
    }
    
    private void OnWallDestroyed(WallBoundary wall)
    {
        Debug.Log($"[WallManager] {wall.name} đã bị phá hủy!");
        UpdateStatistics();
    }
    
    /// <summary>
    /// Cập nhật thống kê tường
    /// </summary>
    public void UpdateStatistics()
    {
        totalWalls = 0;
        totalGates = 0;
        healthyWalls = 0;
        damagedWalls = 0;
        destroyedWalls = 0;
        
        // Xóa các tường null
        allWalls.RemoveAll(w => w == null);
        
        foreach (var wall in allWalls)
        {
            if (wall.isGate)
            {
                totalGates++;
            }
            else
            {
                totalWalls++;
            }
            
            if (wall.IsDestroyed())
            {
                destroyedWalls++;
            }
            else
            {
                float healthPercent = (float)wall.currentHealth / wall.maxHealth;
                if (healthPercent > 0.7f)
                {
                    healthyWalls++;
                }
                else
                {
                    damagedWalls++;
                }
            }
        }
    }
    
    /// <summary>
    /// Sửa chữa tất cả tường bị hư hỏng
    /// </summary>
    public void RepairAllWalls()
    {
        int repairedCount = 0;
        
        foreach (var wall in allWalls)
        {
            if (wall != null && wall.hasHealth && wall.currentHealth < wall.maxHealth)
            {
                int healAmount = wall.maxHealth - wall.currentHealth;
                wall.RepairWall(healAmount);
                repairedCount++;
            }
        }
        
        Debug.Log($"[WallManager] Đã sửa chữa {repairedCount} tường");
        UpdateStatistics();
    }
    
    /// <summary>
    /// Kiểm tra xem có tường nào chặn đường không
    /// </summary>
    public bool IsPathBlocked(Vector2 from, Vector2 to)
    {
        foreach (var wall in allWalls)
        {
            if (wall == null || wall.IsDestroyed()) continue;
            
            // Kiểm tra xem đường đi có đi qua tường không
            if (LineIntersectsWall(from, to, wall))
            {
                if (wall.isGate)
                {
                    // Nếu là cổng, kiểm tra xem có mở không
                    if (!wall.IsGateOpen())
                    {
                        return true; // Cổng đóng
                    }
                }
                else
                {
                    return true; // Tường chặn
                }
            }
        }
        
        return false; // Đường thông
    }
    
    private bool LineIntersectsWall(Vector2 from, Vector2 to, WallBoundary wall)
    {
        // Kiểm tra đơn giản - có thể cải tiến sau
        Collider2D wallCollider = wall.GetComponent<Collider2D>();
        if (wallCollider == null) return false;
        
        // Kiểm tra xem điểm giữa đường đi có nằm trong collider không
        Vector2 midPoint = (from + to) * 0.5f;
        return wallCollider.OverlapPoint(midPoint);
    }
    
    /// <summary>
    /// Tìm cổng gần nhất với vị trí
    /// </summary>
    public WallBoundary FindNearestGate(Vector2 position)
    {
        WallBoundary nearestGate = null;
        float nearestDistance = float.MaxValue;
        
        foreach (var wall in allWalls)
        {
            if (wall == null || !wall.isGate) continue;
            
            float distance = Vector2.Distance(position, wall.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestGate = wall;
            }
        }
        
        return nearestGate;
    }
    
    /// <summary>
    /// Đóng tất cả cổng (thường dùng ban đêm)
    /// </summary>
    public void CloseAllGates()
    {
        foreach (var wall in allWalls)
        {
            if (wall != null && wall.isGate && !wall.IsDestroyed())
            {
                // Cổng sẽ tự động đóng theo chu kỳ ngày đêm
                Debug.Log($"[WallManager] Cổng {wall.name} sẽ đóng");
            }
        }
    }
    
    /// <summary>
    /// Mở tất cả cổng (thường dùng ban ngày)
    /// </summary>
    public void OpenAllGates()
    {
        foreach (var wall in allWalls)
        {
            if (wall != null && wall.isGate && !wall.IsDestroyed())
            {
                Debug.Log($"[WallManager] Cổng {wall.name} sẽ mở");
            }
        }
    }
    
    /// <summary>
    /// Lấy danh sách tất cả tường bị hư hỏng
    /// </summary>
    public List<WallBoundary> GetDamagedWalls()
    {
        List<WallBoundary> damagedList = new List<WallBoundary>();
        
        foreach (var wall in allWalls)
        {
            if (wall != null && wall.hasHealth && wall.currentHealth < wall.maxHealth && wall.currentHealth > 0)
            {
                damagedList.Add(wall);
            }
        }
        
        return damagedList;
    }
    
    /// <summary>
    /// Lấy danh sách tất cả tường bị phá hủy
    /// </summary>
    public List<WallBoundary> GetDestroyedWalls()
    {
        List<WallBoundary> destroyedList = new List<WallBoundary>();
        
        foreach (var wall in allWalls)
        {
            if (wall != null && wall.IsDestroyed())
            {
                destroyedList.Add(wall);
            }
        }
        
        return destroyedList;
    }
    
    // Context menu để test
    [ContextMenu("Refresh Wall List")]
    public void ContextRefreshWallList()
    {
        RefreshWallList();
        UpdateStatistics();
    }
    
    [ContextMenu("Repair All Walls")]
    public void ContextRepairAllWalls()
    {
        RepairAllWalls();
    }
    
    [ContextMenu("Damage Random Wall")]
    public void ContextDamageRandomWall()
    {
        if (allWalls.Count > 0)
        {
            WallBoundary randomWall = allWalls[Random.Range(0, allWalls.Count)];
            if (randomWall != null)
            {
                randomWall.TakeDamage(25);
            }
        }
    }
    
    void Update()
    {
        // Cập nhật thống kê mỗi 5 giây
        if (Time.time % 5f < Time.deltaTime)
        {
            UpdateStatistics();
        }
    }
    
    void OnGUI()
    {
        // Hiển thị thống kê
        GUILayout.BeginArea(new Rect(10, Screen.height - 150, 300, 140));
        GUILayout.Label("=== WALL STATISTICS ===");
        GUILayout.Label($"Tường: {totalWalls} | Cổng: {totalGates}");
        GUILayout.Label($"Khỏe mạnh: {healthyWalls}");
        GUILayout.Label($"Bị hư hỏng: {damagedWalls}");
        GUILayout.Label($"Bị phá hủy: {destroyedWalls}");
        GUILayout.Label($"Tổng cộng: {allWalls.Count}");
        
        if (GUILayout.Button("Sửa chữa tất cả"))
        {
            RepairAllWalls();
        }
        
        GUILayout.EndArea();
    }
}