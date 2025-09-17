using UnityEngine;
using System.Collections.Generic;

public class ResourceNodeSpawner : MonoBehaviour
{
    [Header("Resource Node Prefab")]
    public ResourceNode resourceNodePrefab;
    
    [Header("Resource Types")]
    public ResourceTypeSO foodType;
    public ResourceTypeSO woodType;
    public ResourceTypeSO stoneType;
    
    [Header("Spawn Settings")]
    public int nodesPerType = 3;
    public float spawnRadius = 10f;
    public Vector2 spawnCenter = Vector2.zero;
    public bool avoidOverlap = true;
    public float minDistanceBetweenNodes = 2f;
    
    [Header("Node Settings")]
    public int initialAmount = 100;
    public float nodeRadius = 1f;
    
    [Header("Debug")]
    public bool autoSpawnOnStart = true;
    public KeyCode respawnKey = KeyCode.F5;
    
    private List<GameObject> spawnedNodes = new List<GameObject>();
    
    void Start()
    {
        // Tự động load resource types nếu chưa assign
        LoadResourceTypes();
        
        if (autoSpawnOnStart)
        {
            SpawnAllNodes();
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(respawnKey))
        {
            Debug.Log("[ResourceNodeSpawner] Respawning all resource nodes!");
            ClearAllNodes();
            SpawnAllNodes();
        }
    }
    
    void LoadResourceTypes()
    {
        if (foodType == null)
        {
            foodType = Resources.Load<ResourceTypeSO>("Food");
            if (foodType != null) Debug.Log("[ResourceNodeSpawner] Auto-loaded Food resource type");
        }
        
        if (woodType == null)
        {
            woodType = Resources.Load<ResourceTypeSO>("Wood");
            if (woodType != null) Debug.Log("[ResourceNodeSpawner] Auto-loaded Wood resource type");
        }
        
        if (stoneType == null)
        {
            stoneType = Resources.Load<ResourceTypeSO>("Stone");
            if (stoneType != null) Debug.Log("[ResourceNodeSpawner] Auto-loaded Stone resource type");
        }
    }
    
    [ContextMenu("Spawn All Resource Nodes")]
    public void SpawnAllNodes()
    {
        if (resourceNodePrefab == null)
        {
            Debug.LogError("[ResourceNodeSpawner] No resource node prefab assigned!");
            return;
        }
        
        Debug.Log($"[ResourceNodeSpawner] Spawning {nodesPerType} nodes for each resource type...");
        
        // Spawn food nodes
        if (foodType != null)
        {
            SpawnNodesOfType(foodType, "Food Node", Color.green);
        }
        
        // Spawn wood nodes
        if (woodType != null)
        {
            SpawnNodesOfType(woodType, "Wood Node", Color.brown);
        }
        
        // Spawn stone nodes
        if (stoneType != null)
        {
            SpawnNodesOfType(stoneType, "Stone Node", Color.gray);
        }
        
        Debug.Log($"[ResourceNodeSpawner] Spawned total {spawnedNodes.Count} resource nodes");
    }
    
    void SpawnNodesOfType(ResourceTypeSO resourceType, string nodeName, Color nodeColor)
    {
        for (int i = 0; i < nodesPerType; i++)
        {
            Vector2 spawnPos = GetValidSpawnPosition();
            
            GameObject nodeObj = Instantiate(resourceNodePrefab.gameObject, spawnPos, Quaternion.identity);
            ResourceNode node = nodeObj.GetComponent<ResourceNode>();
            
            if (node != null)
            {
                // Configure the resource node
                node.resourceType = resourceType;
                node.amount = initialAmount;
                node.radius = nodeRadius;
                
                // Set name and visual
                nodeObj.name = $"{nodeName} {i + 1}";
                
                // Try to set color if SpriteRenderer exists
                SpriteRenderer sr = nodeObj.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.color = nodeColor;
                }
                
                spawnedNodes.Add(nodeObj);
                
                Debug.Log($"[ResourceNodeSpawner] Spawned {nodeObj.name} at {spawnPos} with {initialAmount} {resourceType.id}");
            }
            else
            {
                Debug.LogError($"[ResourceNodeSpawner] ResourceNode component not found on prefab!");
                DestroyImmediate(nodeObj);
            }
        }
    }
    
    Vector2 GetValidSpawnPosition()
    {
        Vector2 position;
        int attempts = 0;
        int maxAttempts = 50;
        
        do
        {
            // Generate random position within spawn radius
            Vector2 randomDir = Random.insideUnitCircle * spawnRadius;
            position = spawnCenter + randomDir;
            attempts++;
            
            if (!avoidOverlap || attempts >= maxAttempts)
                break;
                
        } while (IsPositionTooClose(position));
        
        return position;
    }
    
    bool IsPositionTooClose(Vector2 position)
    {
        foreach (GameObject node in spawnedNodes)
        {
            if (node != null && Vector2.Distance(position, node.transform.position) < minDistanceBetweenNodes)
            {
                return true;
            }
        }
        return false;
    }
    
    [ContextMenu("Clear All Nodes")]
    public void ClearAllNodes()
    {
        Debug.Log($"[ResourceNodeSpawner] Clearing {spawnedNodes.Count} spawned nodes...");
        
        foreach (GameObject node in spawnedNodes)
        {
            if (node != null)
            {
                if (Application.isPlaying)
                    Destroy(node);
                else
                    DestroyImmediate(node);
            }
        }
        
        spawnedNodes.Clear();
        Debug.Log("[ResourceNodeSpawner] All nodes cleared!");
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw spawn area as wire sphere
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(spawnCenter, spawnRadius);
        
        // Draw spawn center
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(spawnCenter, Vector3.one * 0.5f);
        
        // Draw existing nodes
        if (spawnedNodes != null)
        {
            Gizmos.color = Color.green;
            foreach (GameObject node in spawnedNodes)
            {
                if (node != null)
                {
                    Gizmos.DrawWireSphere(node.transform.position, nodeRadius);
                }
            }
        }
    }
}