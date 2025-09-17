using UnityEngine;

public class QuickResourceNodeCreator : MonoBehaviour
{
    [Header("Quick Setup")]
    public KeyCode createNodesKey = KeyCode.F6;
    
    void Update()
    {
        if (Input.GetKeyDown(createNodesKey))
        {
            CreateResourceNodesQuickly();
        }
    }
    
    [ContextMenu("Create Resource Nodes Quickly")]
    public void CreateResourceNodesQuickly()
    {
        Debug.Log("[QuickResourceNodeCreator] Creating resource nodes around workers...");
        
        // Load resource types
        ResourceTypeSO food = Resources.Load<ResourceTypeSO>("Food");
        ResourceTypeSO wood = Resources.Load<ResourceTypeSO>("Wood"); 
        ResourceTypeSO stone = Resources.Load<ResourceTypeSO>("Stone");
        
        if (food == null || wood == null || stone == null)
        {
            Debug.LogError("[QuickResourceNodeCreator] Cannot load resource types from Resources folder!");
            return;
        }
        
        // Find workers to place nodes around them
        Worker[] workers = FindObjectsOfType<Worker>();
        if (workers.Length == 0)
        {
            Debug.LogWarning("[QuickResourceNodeCreator] No workers found! Creating nodes at origin.");
            CreateNodeAt(Vector2.zero, food, "Food Node");
            CreateNodeAt(Vector2.right * 3, wood, "Wood Node");
            CreateNodeAt(Vector2.left * 3, stone, "Stone Node");
            return;
        }
        
        // Create nodes around first worker
        Vector2 workerPos = workers[0].transform.position;
        
        // Create 3 nodes of each type in a circle around worker
        float[] distances = {3f, 5f, 7f};
        ResourceTypeSO[] types = {food, wood, stone};
        string[] names = {"Food Node", "Wood Node", "Stone Node"};
        
        for (int typeIndex = 0; typeIndex < types.Length; typeIndex++)
        {
            for (int i = 0; i < 3; i++) // 3 nodes per type
            {
                float angle = (typeIndex * 120f + i * 40f) * Mathf.Deg2Rad; // Spread nodes
                float distance = distances[i];
                
                Vector2 nodePos = workerPos + new Vector2(
                    Mathf.Cos(angle) * distance,
                    Mathf.Sin(angle) * distance
                );
                
                CreateNodeAt(nodePos, types[typeIndex], $"{names[typeIndex]} {i + 1}");
            }
        }
        
        Debug.Log("[QuickResourceNodeCreator] Created 9 resource nodes around workers!");
    }
    
    void CreateNodeAt(Vector2 position, ResourceTypeSO resourceType, string nodeName)
    {
        // Create basic GameObject with ResourceNode
        GameObject nodeObj = new GameObject(nodeName);
        nodeObj.transform.position = position;
        
        // Add ResourceNode component
        ResourceNode node = nodeObj.AddComponent<ResourceNode>();
        node.resourceType = resourceType;
        node.amount = 150; // Good amount of resources
        node.radius = 1.5f; // Decent gathering radius
        
        // Add visual representation
        SpriteRenderer sr = nodeObj.AddComponent<SpriteRenderer>();
        
        // Create a simple colored circle sprite
        Texture2D texture = new Texture2D(64, 64);
        Color nodeColor = GetColorForResourceType(resourceType);
        
        // Draw circle
        Vector2 center = Vector2.one * 32;
        float radius = 30f;
        
        for (int x = 0; x < 64; x++)
        {
            for (int y = 0; y < 64; y++)
            {
                Vector2 pos = new Vector2(x, y);
                float dist = Vector2.Distance(pos, center);
                
                if (dist <= radius)
                {
                    float alpha = Mathf.Lerp(1f, 0.3f, dist / radius);
                    texture.SetPixel(x, y, new Color(nodeColor.r, nodeColor.g, nodeColor.b, alpha));
                }
                else
                {
                    texture.SetPixel(x, y, Color.clear);
                }
            }
        }
        
        texture.Apply();
        
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 64, 64), Vector2.one * 0.5f);
        sr.sprite = sprite;
        
        // Add collider for interaction
        CircleCollider2D collider = nodeObj.AddComponent<CircleCollider2D>();
        collider.radius = node.radius;
        collider.isTrigger = true;
        
        Debug.Log($"[QuickResourceNodeCreator] Created {nodeName} at {position} with {node.amount} {resourceType.id}");
    }
    
    Color GetColorForResourceType(ResourceTypeSO resourceType)
    {
        if (resourceType == null) return Color.white;
        
        string typeName = resourceType.id.ToLower();
        
        if (typeName.Contains("food")) return Color.green;
        if (typeName.Contains("wood")) return new Color(0.6f, 0.3f, 0.1f); // Brown
        if (typeName.Contains("stone")) return Color.gray;
        
        return Color.white;
    }
}