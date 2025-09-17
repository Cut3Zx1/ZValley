using UnityEngine;

public class ResourceNodeValidator : MonoBehaviour
{
    [Header("Validation Settings")]
    public bool validateOnStart = true;
    public bool autoFixNodes = true;
    
    [Header("Default Resource Types")]
    public ResourceTypeSO foodType;
    public ResourceTypeSO woodType;
    public ResourceTypeSO stoneType;

    void Start()
    {
        if (validateOnStart)
        {
            ValidateAllResourceNodes();
        }
    }

    [ContextMenu("Validate All Resource Nodes")]
    public void ValidateAllResourceNodes()
    {
        var resourceNodes = FindObjectsOfType<ResourceNode>();
        
        Debug.Log($"[ResourceNodeValidator] Found {resourceNodes.Length} resource nodes to validate");
        
        int validNodes = 0;
        int fixedNodes = 0;
        
        foreach (var node in resourceNodes)
        {
            if (node == null) continue;
            
            bool wasValid = ValidateResourceNode(node);
            if (wasValid)
            {
                validNodes++;
            }
            else if (autoFixNodes && TryFixResourceNode(node))
            {
                fixedNodes++;
                validNodes++;
            }
        }
        
        Debug.Log($"[ResourceNodeValidator] Validation complete: {validNodes} valid, {fixedNodes} fixed, {resourceNodes.Length - validNodes} invalid");
    }

    bool ValidateResourceNode(ResourceNode node)
    {
        bool isValid = true;
        
        // Check if resource type is assigned
        if (node.resourceType == null)
        {
            Debug.LogWarning($"[ResourceNodeValidator] {node.name} has no ResourceType assigned!", node);
            isValid = false;
        }
        
        // Check if amount is reasonable
        if (node.amount <= 0)
        {
            Debug.LogWarning($"[ResourceNodeValidator] {node.name} has invalid amount: {node.amount}", node);
            isValid = false;
        }
        
        // Check if gather rate is reasonable
        if (node.gatherPerSec <= 0)
        {
            Debug.LogWarning($"[ResourceNodeValidator] {node.name} has invalid gather rate: {node.gatherPerSec}", node);
            isValid = false;
        }
        
        // Check if radius is reasonable
        if (node.radius <= 0)
        {
            Debug.LogWarning($"[ResourceNodeValidator] {node.name} has invalid radius: {node.radius}", node);
            isValid = false;
        }
        
        // Check if object is active
        if (!node.gameObject.activeInHierarchy)
        {
            Debug.LogWarning($"[ResourceNodeValidator] {node.name} is not active in hierarchy!", node);
            isValid = false;
        }
        
        if (isValid)
        {
            Debug.Log($"[ResourceNodeValidator] ✅ {node.name} - Type: {node.resourceType?.id}, Amount: {node.amount}, Rate: {node.gatherPerSec}/s, Radius: {node.radius}");
        }
        
        return isValid;
    }

    bool TryFixResourceNode(ResourceNode node)
    {
        bool wasFixed = false;
        
        // Fix missing resource type
        if (node.resourceType == null)
        {
            // Try to assign based on name
            string nodeName = node.name.ToLower();
            
            if (nodeName.Contains("food") || nodeName.Contains("berry") || nodeName.Contains("fruit"))
            {
                node.resourceType = foodType;
                Debug.Log($"[ResourceNodeValidator] 🔧 Fixed {node.name}: assigned Food type");
                wasFixed = true;
            }
            else if (nodeName.Contains("wood") || nodeName.Contains("tree") || nodeName.Contains("log"))
            {
                node.resourceType = woodType;
                Debug.Log($"[ResourceNodeValidator] 🔧 Fixed {node.name}: assigned Wood type");
                wasFixed = true;
            }
            else if (nodeName.Contains("stone") || nodeName.Contains("rock") || nodeName.Contains("ore"))
            {
                node.resourceType = stoneType;
                Debug.Log($"[ResourceNodeValidator] 🔧 Fixed {node.name}: assigned Stone type");
                wasFixed = true;
            }
            else
            {
                // Default to wood
                node.resourceType = woodType;
                Debug.Log($"[ResourceNodeValidator] 🔧 Fixed {node.name}: assigned default Wood type");
                wasFixed = true;
            }
        }
        
        // Fix invalid amount
        if (node.amount <= 0)
        {
            node.amount = 50; // Default amount
            Debug.Log($"[ResourceNodeValidator] 🔧 Fixed {node.name}: set amount to {node.amount}");
            wasFixed = true;
        }
        
        // Fix invalid gather rate
        if (node.gatherPerSec <= 0)
        {
            node.gatherPerSec = 1f; // Default rate
            Debug.Log($"[ResourceNodeValidator] 🔧 Fixed {node.name}: set gather rate to {node.gatherPerSec}");
            wasFixed = true;
        }
        
        // Fix invalid radius
        if (node.radius <= 0)
        {
            node.radius = 1f; // Default radius
            Debug.Log($"[ResourceNodeValidator] 🔧 Fixed {node.name}: set radius to {node.radius}");
            wasFixed = true;
        }
        
        // Activate if inactive
        if (!node.gameObject.activeInHierarchy)
        {
            node.gameObject.SetActive(true);
            Debug.Log($"[ResourceNodeValidator] 🔧 Fixed {node.name}: activated object");
            wasFixed = true;
        }
        
        return wasFixed;
    }

    [ContextMenu("Create Test Resource Nodes")]
    public void CreateTestResourceNodes()
    {
        Vector3 centerPos = transform.position;
        
        // Create food node
        CreateTestNode("Berry Bush", centerPos + Vector3.right * 3f, foodType, 30, Color.red);
        
        // Create wood node
        CreateTestNode("Oak Tree", centerPos + Vector3.left * 3f, woodType, 50, Color.brown);
        
        // Create stone node
        CreateTestNode("Stone Deposit", centerPos + Vector3.up * 3f, stoneType, 40, Color.gray);
        
        Debug.Log("[ResourceNodeValidator] Created 3 test resource nodes");
    }

    void CreateTestNode(string nodeName, Vector3 position, ResourceTypeSO resourceType, int amount, Color spriteColor)
    {
        GameObject nodeObj = new GameObject(nodeName);
        nodeObj.transform.position = position;
        
        // Add ResourceNode component
        ResourceNode node = nodeObj.AddComponent<ResourceNode>();
        node.resourceType = resourceType;
        node.amount = amount;
        node.gatherPerSec = 1f;
        node.radius = 1f;
        
        // Add visual representation (simple sprite)
        SpriteRenderer sr = nodeObj.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSimpleSprite();
        sr.color = spriteColor;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 1;
        
        Debug.Log($"[ResourceNodeValidator] Created test node: {nodeName} at {position}");
    }

    Sprite CreateSimpleSprite()
    {
        // Create a simple square sprite for testing
        Texture2D texture = new Texture2D(32, 32);
        Color[] colors = new Color[32 * 32];
        
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.white;
        }
        
        texture.SetPixels(colors);
        texture.Apply();
        
        return Sprite.Create(texture, new Rect(0, 0, 32, 32), Vector2.one * 0.5f, 32f);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(Screen.width - 200, 10, 190, 60), 
            "Resource Node Validator:\n" +
            "- Validates node setup\n" +
            "- Auto-fixes common issues");
    }
}