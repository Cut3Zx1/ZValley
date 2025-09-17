using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class WallBuilder : MonoBehaviour
{
    public static WallBuilder I;
    
    [Header("Wall Building Settings")]
    public WallSegment wallPrefab;
    public DefensePost defensePostPrefab;
    public LayerMask buildableLayer = 1; // What layers can we build on
    
    [Header("Building Costs")]
    public int wallWoodCost = 5;
    public int wallStoneCost = 3;
    public int wallFoodCost = 0;
    
    [Header("Grid Settings")]
    public float gridSize = 1f;
    public bool snapToGrid = true;
    
    [Header("Auto Defense Posts")]
    public bool autoCreateDefensePosts = true;
    public float defensePostSpacing = 3f; // Distance between defense posts
    
    // Build state
    private bool isBuildMode = false;
    private Vector2 buildStartPos;
    private Vector2 currentBuildPos;
    private List<WallSegment> builtWalls = new();
    private List<DefensePost> createdDefensePosts = new();
    
    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }
    
    void Update()
    {
        HandleBuildInput();
        if (isBuildMode)
        {
            UpdateBuildPreview();
        }
    }
    
    private void HandleBuildInput()
    {
        // Toggle build mode with B key
        if (Input.GetKeyDown(KeyCode.B))
        {
            ToggleBuildMode();
        }
        
        if (!isBuildMode) return;
        
        // Start building with mouse click
        if (Input.GetMouseButtonDown(0))
        {
            StartBuilding();
        }
        
        // Continue building while dragging
        if (Input.GetMouseButton(0))
        {
            ContinueBuilding();
        }
        
        // Finish building on mouse release
        if (Input.GetMouseButtonUp(0))
        {
            FinishBuilding();
        }
        
        // Cancel building with right click or Escape
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            CancelBuilding();
        }
    }
    
    public void ToggleBuildMode()
    {
        isBuildMode = !isBuildMode;
        Debug.Log($"[WallBuilder] Build mode: {(isBuildMode ? "ON" : "OFF")}");
        
        if (!isBuildMode)
        {
            CancelBuilding();
        }
    }
    
    private void StartBuilding()
    {
        buildStartPos = GetWorldMousePosition();
        if (snapToGrid)
        {
            buildStartPos = SnapToGrid(buildStartPos);
        }
        
        currentBuildPos = buildStartPos;
    }
    
    private void ContinueBuilding()
    {
        Vector2 mousePos = GetWorldMousePosition();
        if (snapToGrid)
        {
            mousePos = SnapToGrid(mousePos);
        }
        
        currentBuildPos = mousePos;
    }
    
    private void FinishBuilding()
    {
        Vector2 endPos = GetWorldMousePosition();
        if (snapToGrid)
        {
            endPos = SnapToGrid(endPos);
        }
        
        BuildWallLine(buildStartPos, endPos);
        
        // Reset build state
        buildStartPos = Vector2.zero;
        currentBuildPos = Vector2.zero;
    }
    
    private void CancelBuilding()
    {
        buildStartPos = Vector2.zero;
        currentBuildPos = Vector2.zero;
        isBuildMode = false;
    }
    
    private void UpdateBuildPreview()
    {
        // This would show a preview of the wall being built
        // For now, we'll just update the current build position
        if (Input.GetMouseButton(0))
        {
            Vector2 mousePos = GetWorldMousePosition();
            if (snapToGrid)
            {
                mousePos = SnapToGrid(mousePos);
            }
            currentBuildPos = mousePos;
        }
    }
    
    private void BuildWallLine(Vector2 start, Vector2 end)
    {
        float distance = Vector2.Distance(start, end);
        if (distance < 0.5f) return; // Too short to build
        
        Vector2 direction = (end - start).normalized;
        int wallCount = Mathf.RoundToInt(distance / gridSize);
        int totalCost = wallCount;
        
        // Check if we can afford it
        if (!CanAffordWalls(totalCost))
        {
            Debug.LogWarning("[WallBuilder] Not enough resources to build walls!");
            return;
        }
        
        // Pay the cost
        if (!PayForWalls(totalCost))
        {
            return;
        }
        
        // Build the walls
        List<WallSegment> newWalls = new();
        for (int i = 0; i < wallCount; i++)
        {
            Vector2 wallPos = start + direction * (i * gridSize);
            
            if (CanBuildAt(wallPos))
            {
                WallSegment wall = CreateWall(wallPos);
                if (wall != null)
                {
                    newWalls.Add(wall);
                    builtWalls.Add(wall);
                }
            }
        }
        
        // Create defense posts along the wall line
        if (autoCreateDefensePosts && newWalls.Count > 0)
        {
            CreateDefensePostsForWalls(newWalls);
        }
        
        Debug.Log($"[WallBuilder] Built {newWalls.Count} wall segments");
    }
    
    private WallSegment CreateWall(Vector2 position)
    {
        if (wallPrefab == null)
        {
            Debug.LogError("[WallBuilder] Wall prefab is null!");
            return null;
        }
        
        GameObject wallGO = Instantiate(wallPrefab.gameObject, position, Quaternion.identity);
        WallSegment wall = wallGO.GetComponent<WallSegment>();
        
        if (wall != null)
        {
            wall.name = $"Wall_{builtWalls.Count + 1}";
            
            // Subscribe to wall events
            wall.OnDestroyed += OnWallDestroyed;
            wall.OnDamaged += OnWallDamaged;
        }
        
        return wall;
    }
    
    private void CreateDefensePostsForWalls(List<WallSegment> walls)
    {
        if (defensePostPrefab == null) return;
        
        for (int i = 0; i < walls.Count; i += Mathf.RoundToInt(defensePostSpacing))
        {
            WallSegment wall = walls[i];
            Vector3 postPosition = wall.transform.position + Vector3.back * 0.5f; // Behind the wall
            
            GameObject postGO = Instantiate(defensePostPrefab.gameObject, postPosition, Quaternion.identity);
            DefensePost post = postGO.GetComponent<DefensePost>();
            
            if (post != null)
            {
                post.name = $"DefensePost_{wall.name}";
                post.SetWallSegment(wall);
                
                // Add to wall's defense posts
                if (wall.defensePosts == null || wall.defensePosts.Length == 0)
                {
                    wall.defensePosts = new DefensePost[] { post };
                }
                else
                {
                    var newPosts = new DefensePost[wall.defensePosts.Length + 1];
                    wall.defensePosts.CopyTo(newPosts, 0);
                    newPosts[wall.defensePosts.Length] = post;
                    wall.defensePosts = newPosts;
                }
                
                createdDefensePosts.Add(post);
            }
        }
    }
    
    private bool CanBuildAt(Vector2 position)
    {
        // Check if there's already a wall here
        Collider2D existing = Physics2D.OverlapCircle(position, 0.3f);
        if (existing != null && existing.GetComponent<WallSegment>() != null)
        {
            return false;
        }
        
        // Add more checks as needed (terrain, buildings, etc.)
        return true;
    }
    
    private bool CanAffordWalls(int wallCount)
    {
        int totalWoodCost = wallWoodCost * wallCount;
        int totalStoneCost = wallStoneCost * wallCount;
        int totalFoodCost = wallFoodCost * wallCount;
        
        return ResourceSystem.I != null && 
               ResourceSystem.I.CanPay(totalFoodCost, totalWoodCost, totalStoneCost);
    }
    
    private bool PayForWalls(int wallCount)
    {
        int totalWoodCost = wallWoodCost * wallCount;
        int totalStoneCost = wallStoneCost * wallCount;
        int totalFoodCost = wallFoodCost * wallCount;
        
        if (ResourceSystem.I != null)
        {
            return ResourceSystem.I.TrySpend(totalFoodCost, totalWoodCost, totalStoneCost);
        }
        
        return false;
    }
    
    private Vector2 GetWorldMousePosition()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        return new Vector2(worldPos.x, worldPos.y);
    }
    
    private Vector2 SnapToGrid(Vector2 position)
    {
        float snappedX = Mathf.Round(position.x / gridSize) * gridSize;
        float snappedY = Mathf.Round(position.y / gridSize) * gridSize;
        return new Vector2(snappedX, snappedY);
    }
    
    // Event handlers
    private void OnWallDestroyed(WallSegment wall)
    {
        Debug.Log($"[WallBuilder] Wall {wall.name} was destroyed!");
        builtWalls.Remove(wall);
    }
    
    private void OnWallDamaged(WallSegment wall, int damage)
    {
        Debug.Log($"[WallBuilder] Wall {wall.name} took {damage} damage!");
    }
    
    // Public API
    public int GetTotalWallCount()
    {
        builtWalls.RemoveAll(w => w == null);
        return builtWalls.Count;
    }
    
    public int GetHealthyWallCount()
    {
        builtWalls.RemoveAll(w => w == null);
        return builtWalls.Count(w => w.IsAlive);
    }
    
    public WallSegment[] GetAllWalls()
    {
        builtWalls.RemoveAll(w => w == null);
        return builtWalls.ToArray();
    }
    
    public DefensePost[] GetAllDefensePosts()
    {
        createdDefensePosts.RemoveAll(p => p == null);
        return createdDefensePosts.ToArray();
    }
    
    // Context menu for testing
    [ContextMenu("Repair All Walls")]
    public void RepairAllWalls()
    {
        foreach (var wall in GetAllWalls())
        {
            if (wall != null && wall.IsAlive)
            {
                wall.TryRepairWithResources();
            }
        }
    }
    
    // Debug visualization
    void OnDrawGizmos()
    {
        if (!isBuildMode) return;
        
        // Show build preview
        if (Input.GetMouseButton(0) && buildStartPos != Vector2.zero)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(buildStartPos, currentBuildPos);
            
            // Show grid snap points
            if (snapToGrid)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(SnapToGrid(currentBuildPos), 0.2f);
            }
        }
        
        // Show grid
        if (snapToGrid)
        {
            Gizmos.color = new Color(1f, 1f, 1f, 0.1f);
            Vector3 center = transform.position;
            for (float x = -20; x <= 20; x += gridSize)
            {
                Gizmos.DrawLine(new Vector3(x, -20, 0) + center, new Vector3(x, 20, 0) + center);
            }
            for (float y = -20; y <= 20; y += gridSize)
            {
                Gizmos.DrawLine(new Vector3(-20, y, 0) + center, new Vector3(20, y, 0) + center);
            }
        }
    }
    
    void OnGUI()
    {
        if (!isBuildMode) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 100));
        GUILayout.Label("=== WALL BUILD MODE ===");
        GUILayout.Label("Left Click + Drag: Build walls");
        GUILayout.Label("Right Click / ESC: Cancel");
        GUILayout.Label("B: Toggle build mode");
        GUILayout.Label($"Cost per wall: {wallWoodCost} Wood, {wallStoneCost} Stone");
        GUILayout.EndArea();
    }
}