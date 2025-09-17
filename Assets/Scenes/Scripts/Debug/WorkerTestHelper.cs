using UnityEngine;

public class WorkerTestHelper : MonoBehaviour
{
    [Header("Test Controls")]
    public KeyCode testKey = KeyCode.F5;
    
    void Update()
    {
        if (Input.GetKeyDown(testKey))
        {
            RunQuickTest();
        }
    }

    [ContextMenu("Run Quick Test")]
    public void RunQuickTest()
    {
        Debug.Log("=== WORKER SYSTEM QUICK TEST ===");
        
        // Test 1: Check for required systems
        Debug.Log($"PeopleSystem: {(PeopleSystem.I != null ? "✅" : "❌")}");
        Debug.Log($"WorkerSpawner: {(WorkerSpawner.I != null ? "✅" : "❌")}");
        Debug.Log($"Warehouse: {(Warehouse.I != null ? "✅" : "❌")}");
        Debug.Log($"ResourceSystem: {(ResourceSystem.I != null ? "✅" : "❌")}");
        Debug.Log($"DayNightCycle: {(DayNightCycle.I != null ? "✅" : "❌")}");
        
        // Test 2: Check workers
        var workers = FindObjectsOfType<Worker>();
        var workerUnits = FindObjectsOfType<WorkerUnit>();
        Debug.Log($"Worker objects: {workers.Length}");
        Debug.Log($"WorkerUnit objects: {workerUnits.Length}");
        
        // Test 3: Check resource nodes
        var resourceNodes = FindObjectsOfType<ResourceNode>();
        var activeNodes = 0;
        foreach (var node in resourceNodes)
        {
            if (node != null && node.gameObject.activeInHierarchy && !node.Depleted)
                activeNodes++;
        }
        Debug.Log($"Resource nodes: {resourceNodes.Length} total, {activeNodes} active");
        
        // Test 4: Check debug components
        var debugger = FindObjectOfType<WorkerDebugger>();
        var fixer = FindObjectOfType<WorkerFixer>();
        var validator = FindObjectOfType<ResourceNodeValidator>();
        
        Debug.Log($"WorkerDebugger: {(debugger != null ? "✅" : "❌")}");
        Debug.Log($"WorkerFixer: {(fixer != null ? "✅" : "❌")}");
        Debug.Log($"ResourceNodeValidator: {(validator != null ? "✅" : "❌")}");
        
        Debug.Log("=== TEST COMPLETE ===");
        Debug.Log("Nhấn F1 để mở debug GUI chi tiết");
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, Screen.height - 40, 300, 30), 
            $"Nhấn {testKey} để chạy quick test");
    }
}