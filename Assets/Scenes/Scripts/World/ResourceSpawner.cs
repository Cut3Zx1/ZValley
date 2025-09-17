using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{
    public static ResourceSpawner I;
    
    [Header("Resource Prefabs")]
    public TreeNode treePrefab;
    public RockNode rockPrefab;
    public ResourceNode berryPrefab; // Existing berry prefab
    
    [Header("Resource Types")]
    public ResourceTypeSO woodType;
    public ResourceTypeSO stoneType;
    public ResourceTypeSO foodType;
    
    [Header("Spawn Settings")]
    public int treeCount = 6;
    public int rockCount = 4;
    public int berryCount = 8;
    
    [Header("Spawn Areas")]
    public Vector2 treeAreaMin = new(-12, -4);
    public Vector2 treeAreaMax = new(12, 4);
    public Vector2 rockAreaMin = new(-15, -8);
    public Vector2 rockAreaMax = new(15, 8);
    public Vector2 berryAreaMin = new(-14, -6);
    public Vector2 berryAreaMax = new(14, 6);
    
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
        // Auto-load prefabs if not assigned
        LoadPrefabsIfNeeded();
        
        // ❌ Disabled auto spawn - resources already placed in scene manually
        // Invoke(nameof(SpawnAllResources), 0.5f);
        
        Debug.Log("[ResourceSpawner] Auto spawn disabled - using manually placed resources");
    }
    
    void LoadPrefabsIfNeeded()
    {
        if (treePrefab == null)
        {
            GameObject treePrefabGO = Resources.Load<GameObject>("Prefabs/TreeNode");
            if (treePrefabGO != null)
            {
                treePrefab = treePrefabGO.GetComponent<TreeNode>();
                if (treePrefab != null)
                    Debug.Log("[ResourceSpawner] Auto-loaded TreeNode prefab");
            }
        }
        
        if (rockPrefab == null)
        {
            GameObject rockPrefabGO = Resources.Load<GameObject>("Prefabs/RockNode");
            if (rockPrefabGO != null)
            {
                rockPrefab = rockPrefabGO.GetComponent<RockNode>();
                if (rockPrefab != null)
                    Debug.Log("[ResourceSpawner] Auto-loaded RockNode prefab");
            }
        }
        
        if (berryPrefab == null)
        {
            GameObject berryPrefabGO = Resources.Load<GameObject>("Prefabs/Berry");
            if (berryPrefabGO != null)
            {
                berryPrefab = berryPrefabGO.GetComponent<ResourceNode>();
                if (berryPrefab != null)
                    Debug.Log("[ResourceSpawner] Auto-loaded Berry prefab");
            }
        }
    }
    
    void SpawnAllResources()
    {
        SpawnTrees();
        SpawnRocks();
        SpawnBerries();
        
        Debug.Log("[ResourceSpawner] All resources spawned!");
    }
    
    void SpawnTrees()
    {
        if (treePrefab == null)
        {
            Debug.LogWarning("[ResourceSpawner] Tree prefab not assigned!");
            return;
        }
        
        for (int i = 0; i < treeCount; i++)
        {
            Vector2 pos = GetRandomPosition(treeAreaMin, treeAreaMax, 2f);
            var tree = Instantiate(treePrefab, pos, Quaternion.identity);
            tree.resourceType = woodType;
            tree.name = $"Tree_{i + 1}";
        }
    }
    
    void SpawnRocks()
    {
        if (rockPrefab == null)
        {
            Debug.LogWarning("[ResourceSpawner] Rock prefab not assigned!");
            return;
        }
        
        for (int i = 0; i < rockCount; i++)
        {
            Vector2 pos = GetRandomPosition(rockAreaMin, rockAreaMax, 3f);
            var rock = Instantiate(rockPrefab, pos, Quaternion.identity);
            rock.resourceType = stoneType;
            rock.name = $"Rock_{i + 1}";
        }
    }
    
    void SpawnBerries()
    {
        if (berryPrefab == null)
        {
            Debug.LogWarning("[ResourceSpawner] Berry prefab not assigned!");
            return;
        }
        
        for (int i = 0; i < berryCount; i++)
        {
            Vector2 pos = GetRandomPosition(berryAreaMin, berryAreaMax, 1f);
            var berry = Instantiate(berryPrefab, pos, Quaternion.identity);
            berry.resourceType = foodType;
            berry.name = $"Berry_{i + 1}";
        }
    }
    
    Vector2 GetRandomPosition(Vector2 areaMin, Vector2 areaMax, float minDistanceFromCenter)
    {
        Vector2 pos;
        int attempts = 0;
        
        do
        {
            pos = new Vector2(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y)
            );
            attempts++;
        }
        while (Vector2.Distance(pos, Vector2.zero) < minDistanceFromCenter && attempts < 20);
        
        return pos;
    }
    
    [ContextMenu("Respawn All Resources")]
    public void RespawnAllResources()
    {
        // Clear existing resources
        ClearExistingResources();
        
        // Spawn new ones
        SpawnAllResources();
    }
    
    void ClearExistingResources()
    {
        ResourceNode[] existing = FindObjectsOfType<ResourceNode>();
        for (int i = 0; i < existing.Length; i++)
        {
            if (Application.isPlaying)
                Destroy(existing[i].gameObject);
            else
                DestroyImmediate(existing[i].gameObject);
        }
    }
}