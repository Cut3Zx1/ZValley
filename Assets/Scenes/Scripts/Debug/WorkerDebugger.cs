using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[DefaultExecutionOrder(100)]
public class WorkerDebugger : MonoBehaviour
{
    [Header("Debug Settings")]
    public bool enableDebugLogs = true;
    public bool showOnGUI = true;
    public KeyCode debugKey = KeyCode.F1;
    
    [Header("Auto Fix Options")]
    public bool autoSpawnWorkersIfNeeded = true;
    public int targetWorkerCount = 4;
    
    private Dictionary<string, string> debugInfo = new Dictionary<string, string>();
    private bool showGUI = false;
    private Vector2 scrollPosition;

    void Start()
    {
        InvokeRepeating(nameof(UpdateDebugInfo), 0f, 2f); // Update every 2 seconds
    }

    void Update()
    {
        if (Input.GetKeyDown(debugKey))
        {
            showGUI = !showGUI;
            if (showGUI)
            {
                UpdateDebugInfo();
            }
        }
    }

    void UpdateDebugInfo()
    {
        debugInfo.Clear();
        
        // === BASIC SCENE INFO ===
        debugInfo["Scene"] = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        debugInfo["Time Scale"] = Time.timeScale.ToString("F2");
        debugInfo["Real Time"] = Time.time.ToString("F1") + "s";
        
        // === PEOPLE SYSTEM ===
        if (PeopleSystem.I != null)
        {
            debugInfo["Population"] = $"{PeopleSystem.I.Population}/{PeopleSystem.I.MaxPopulation}";
            debugInfo["Idle Citizens"] = PeopleSystem.I.Idle.ToString();
            debugInfo["Workers Registered"] = PeopleSystem.I.Workers.ToString();
            debugInfo["Defenders Registered"] = PeopleSystem.I.Defenders.ToString();
        }
        else
        {
            debugInfo["PeopleSystem"] = "❌ NOT FOUND";
        }

        // === WORKER SPAWNER ===
        if (WorkerSpawner.I != null)
        {
            debugInfo["Active Workers (Spawner)"] = WorkerSpawner.I.GetActiveWorkerCount().ToString();
            debugInfo["Worker Prefab"] = WorkerSpawner.I.workerPrefab != null ? "✅" : "❌ NULL";
            debugInfo["Spawn Point"] = WorkerSpawner.I.spawnPoint != null ? "✅" : "❌ NULL";
            debugInfo["Auto Spawn"] = WorkerSpawner.I.autoSpawnOnStart.ToString();
        }
        else
        {
            debugInfo["WorkerSpawner"] = "❌ NOT FOUND";
        }

        // === ACTUAL WORKER OBJECTS ===
        var workers = FindObjectsOfType<Worker>();
        var workerUnits = FindObjectsOfType<WorkerUnit>();
        debugInfo["Worker Objects (Scene)"] = workers.Length.ToString();
        debugInfo["WorkerUnit Objects (Scene)"] = workerUnits.Length.ToString();
        
        if (workers.Length > 0)
        {
            int activeWorkers = workers.Count(w => w != null && w.gameObject.activeInHierarchy && w.enabled);
            int workingWorkers = 0; // We'll need to check their state
            debugInfo["Active Workers"] = activeWorkers.ToString();
            debugInfo["Workers Detail"] = $"{activeWorkers} active / {workers.Length} total";
        }

        // === WAREHOUSE SYSTEM ===
        if (Warehouse.I != null)
        {
            debugInfo["Warehouse"] = "✅ Found";
            debugInfo["Warehouse Drop Point"] = Warehouse.I.dropPoint != null ? "✅" : "❌ NULL";
            if (Warehouse.I.dropPoint != null)
            {
                debugInfo["Drop Point Position"] = Warehouse.I.dropPoint.position.ToString("F1");
            }
        }
        else
        {
            debugInfo["Warehouse"] = "❌ NOT FOUND";
        }

        // === RESOURCE SYSTEM ===
        if (ResourceSystem.I != null)
        {
            debugInfo["ResourceSystem"] = "✅ Found";
            debugInfo["Resource Types"] = ResourceSystem.I.stock.Count.ToString();
            
            if (ResourceSystem.I.stock.Count > 0)
            {
                var stockInfo = string.Join(", ", ResourceSystem.I.stock
                    .Where(s => s.type != null)
                    .Select(s => $"{s.type.id}:{s.amount}"));
                debugInfo["Current Stock"] = stockInfo;
            }
        }
        else
        {
            debugInfo["ResourceSystem"] = "❌ NOT FOUND";
        }

        // === RESOURCE NODES ===
        var resourceNodes = FindObjectsOfType<ResourceNode>();
        var activeNodes = resourceNodes.Where(n => n != null && n.gameObject.activeInHierarchy && !n.Depleted).ToArray();
        debugInfo["Resource Nodes (Total)"] = resourceNodes.Length.ToString();
        debugInfo["Resource Nodes (Active)"] = activeNodes.Length.ToString();
        
        if (activeNodes.Length > 0)
        {
            var nodeInfo = string.Join(", ", activeNodes.Select(n => $"{n.name}({n.amount})"));
            debugInfo["Active Nodes"] = nodeInfo;
        }

        // === DAY/NIGHT CYCLE ===
        if (DayNightCycle.I != null)
        {
            debugInfo["Day/Night Cycle"] = "✅ Found";
            debugInfo["Current Phase"] = DayNightCycle.I.isNight ? "🌙 NIGHT" : "☀️ DAY";
            debugInfo["Current Day"] = DayNightCycle.I.currentDay.ToString();
            debugInfo["Time Progress"] = (DayNightCycle.I.timeProgress * 100).ToString("F0") + "%";
            debugInfo["Cycle Duration"] = $"Day:{DayNightCycle.I.dayDuration}s, Night:{DayNightCycle.I.nightDuration}s";
        }
        else
        {
            debugInfo["Day/Night Cycle"] = "❌ NOT FOUND";
        }

        // === AUTO FIX ===
        if (autoSpawnWorkersIfNeeded && WorkerSpawner.I != null && PeopleSystem.I != null)
        {
            int currentWorkers = WorkerSpawner.I.GetActiveWorkerCount();
            if (currentWorkers < targetWorkerCount && PeopleSystem.I.Idle > 0)
            {
                debugInfo["Auto Fix"] = $"🔄 Need {targetWorkerCount - currentWorkers} more workers";
                
                // Try to spawn more workers
                if (Time.time % 5f < 0.1f) // Every 5 seconds
                {
                    WorkerSpawner.I.SpawnWorkersForPopulation(targetWorkerCount);
                    Debug.Log($"[WorkerDebugger] Auto-spawned workers to reach target: {targetWorkerCount}");
                }
            }
            else
            {
                debugInfo["Auto Fix"] = "✅ Workers OK";
            }
        }

        // Log critical issues
        if (enableDebugLogs)
        {
            LogCriticalIssues();
        }
    }

    void LogCriticalIssues()
    {
        List<string> issues = new List<string>();

        if (PeopleSystem.I == null) issues.Add("PeopleSystem missing");
        if (WorkerSpawner.I == null) issues.Add("WorkerSpawner missing");
        if (Warehouse.I == null) issues.Add("Warehouse missing");
        if (ResourceSystem.I == null) issues.Add("ResourceSystem missing");
        if (DayNightCycle.I == null) issues.Add("DayNightCycle missing");
        
        if (WorkerSpawner.I != null && WorkerSpawner.I.workerPrefab == null) 
            issues.Add("WorkerSpawner missing prefab");
        
        if (Warehouse.I != null && Warehouse.I.dropPoint == null) 
            issues.Add("Warehouse missing drop point");

        var workers = FindObjectsOfType<Worker>();
        if (workers.Length == 0) issues.Add("No Worker objects in scene");

        var resourceNodes = FindObjectsOfType<ResourceNode>();
        var activeNodes = resourceNodes.Where(n => n != null && n.gameObject.activeInHierarchy && !n.Depleted).ToArray();
        if (activeNodes.Length == 0) issues.Add("No active ResourceNodes");

        if (issues.Count > 0)
        {
            Debug.LogError($"[WorkerDebugger] 🚨 CRITICAL ISSUES DETECTED: {string.Join(", ", issues)}");
        }
        else
        {
            Debug.Log("[WorkerDebugger] ✅ All systems appear to be working correctly");
        }
    }

    void OnGUI()
    {
        if (!showOnGUI || !showGUI) return;

        GUI.backgroundColor = new Color(0, 0, 0, 0.8f);
        
        GUILayout.BeginArea(new Rect(10, 10, 400, Screen.height - 20));
        GUILayout.BeginVertical("box");
        
        GUILayout.Label("🔧 WORKER DEBUGGER", CreateWhiteLabel());
        GUILayout.Label($"Press {debugKey} to toggle | Time: {Time.time:F1}s", CreateSmallLabel());
        GUILayout.Space(10);

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);
        
        foreach (var kvp in debugInfo)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label($"{kvp.Key}:", GUILayout.Width(180));
            
            // Color code based on value
            Color color = Color.white;
            if (kvp.Value.Contains("❌")) color = Color.red;
            else if (kvp.Value.Contains("✅")) color = Color.green;
            else if (kvp.Value.Contains("🔄")) color = Color.yellow;
            
            GUI.color = color;
            GUILayout.Label(kvp.Value);
            GUI.color = Color.white;
            
            GUILayout.EndHorizontal();
        }
        
        GUILayout.EndScrollView();
        
        GUILayout.Space(10);
        
        // Quick fix buttons
        GUILayout.Label("Quick Fixes:", CreateBoldLabel());
        
        if (GUILayout.Button("🔄 Force Spawn Workers"))
        {
            if (WorkerSpawner.I != null)
            {
                WorkerSpawner.I.SpawnWorkersForPopulation(targetWorkerCount);
                Debug.Log($"[WorkerDebugger] Manually spawned {targetWorkerCount} workers");
            }
        }
        
        if (GUILayout.Button("☀️ Force Day"))
        {
            if (DayNightCycle.I != null)
            {
                DayNightCycle.I.ForceDay();
                Debug.Log("[WorkerDebugger] Forced to day time");
            }
        }
        
        if (GUILayout.Button("🌙 Force Night"))
        {
            if (DayNightCycle.I != null)
            {
                DayNightCycle.I.ForceNight();
                Debug.Log("[WorkerDebugger] Forced to night time");
            }
        }
        
        if (GUILayout.Button("📊 Log Full Report"))
        {
            LogFullReport();
        }
        
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    void LogFullReport()
    {
        Debug.Log("=== WORKER DEBUGGER FULL REPORT ===");
        foreach (var kvp in debugInfo)
        {
            Debug.Log($"{kvp.Key}: {kvp.Value}");
        }
        
        // Additional detailed info
        var workers = FindObjectsOfType<Worker>();
        for (int i = 0; i < workers.Length; i++)
        {
            var w = workers[i];
            if (w != null)
            {
                Debug.Log($"Worker {i}: {w.name} - Active: {w.gameObject.activeInHierarchy} - Enabled: {w.enabled} - Position: {w.transform.position}");
            }
        }
        
        var resourceNodes = FindObjectsOfType<ResourceNode>();
        for (int i = 0; i < resourceNodes.Length; i++)
        {
            var n = resourceNodes[i];
            if (n != null)
            {
        Debug.Log($"ResourceNode {i}: {n.name} - Type: {n.resourceType?.id} - Amount: {n.amount} - Active: {n.gameObject.activeInHierarchy} - Depleted: {n.Depleted}");
            }
        }
    }
    
    // Helper methods for GUI styles
    private GUIStyle CreateWhiteLabel()
    {
        var style = new GUIStyle(GUI.skin.label);
        style.normal.textColor = Color.white;
        style.fontSize = 14;
        style.fontStyle = FontStyle.Bold;
        return style;
    }
    
    private GUIStyle CreateSmallLabel()
    {
        var style = new GUIStyle(GUI.skin.label);
        style.normal.textColor = Color.gray;
        style.fontSize = 10;
        return style;
    }
    
    private GUIStyle CreateBoldLabel()
    {
        var style = new GUIStyle(GUI.skin.label);
        style.normal.textColor = Color.white;
        style.fontStyle = FontStyle.Bold;
        return style;
    }
}
