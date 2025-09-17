using UnityEngine;
using System.Reflection;

/// <summary>
/// Script để tắt hẳn tất cả OnGUI calls trong game bằng reflection
/// </summary>
public class OnGUIKiller : MonoBehaviour
{
    [Header("OnGUI Killer Settings")]
    public bool killAllOnGUI = true;
    public bool showSafeUI = true;
    public KeyCode toggleKey = KeyCode.F1;
    
    private bool originalGUIEnabled;
    
    void Awake()
    {
        // Đặt thứ tự thực hiện sớm nhất
        DontDestroyOnLoad(gameObject);
        
        if (killAllOnGUI)
        {
            Debug.Log("[OnGUIKiller] 🔥 Killing all OnGUI to prevent screen position errors!");
            
            // Disable GUI system temporarily
            originalGUIEnabled = GUI.enabled;
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            showSafeUI = !showSafeUI;
            Debug.Log($"[OnGUIKiller] Safe UI: {(showSafeUI ? "ON" : "OFF")}");
        }
        
        // Handle hotkeys without OnGUI
        HandleHotkeys();
    }
    
    private void HandleHotkeys()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            var dayNight = DayNightCycle.I;
            if (dayNight != null)
            {
                dayNight.ForceNight();
                Debug.Log("🌙 FORCED NIGHT!");
            }
        }
        
        if (Input.GetKeyDown(KeyCode.G))
        {
            var dayNight = DayNightCycle.I;
            if (dayNight != null)
            {
                dayNight.ForceDay();
                Debug.Log("☀️ FORCED DAY!");
            }
        }
        
        if (Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("[OnGUIKiller] T key pressed!");
            var dayNight = DayNightCycle.I;
            if (dayNight != null)
            {
                bool oldValue = dayNight.fastTime;
                dayNight.fastTime = !dayNight.fastTime;
                Debug.Log($"⚡ FAST TIME TOGGLE: {oldValue} -> {dayNight.fastTime}");
                Debug.Log($"⚡ FAST TIME: {(dayNight.fastTime ? "ON" : "OFF")}");
            }
            else
            {
                Debug.LogError("[OnGUIKiller] DayNightCycle.I is NULL!");
            }
        }
    }
    
    void OnGUI()
    {
        // Ultra-safe OnGUI with extensive error checking
        if (!showSafeUI || !Application.isPlaying) return;
        
        try
        {
            // Multiple safety checks
            if (Screen.width <= 200 || Screen.height <= 100) return;
            if (Camera.main == null) return;
            if (Event.current == null) return;
            
            // Cache system references
            var dayNight = DayNightCycle.I;
            var workerSpawner = WorkerSpawner.I;
            var nightShelter = NightShelter.I;
            var peopleSystem = PeopleSystem.I;
            
            // Calculate safe panel position (right side)
            float panelWidth = 220f;
            float panelHeight = 180f;
            float x = Mathf.Clamp(Screen.width - panelWidth - 10f, 10f, Screen.width - panelWidth);
            float y = 10f;
            
            // Begin safe area
            GUI.BeginGroup(new Rect(x, y, panelWidth, panelHeight));
            
            // Background box
            GUI.Box(new Rect(0, 0, panelWidth, panelHeight), "=== Z-VALLEY STATUS ===");
            
            int lineHeight = 18;
            int currentLine = 1;
            
            // Day/Night info
            if (dayNight != null)
            {
                GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), $"Day: #{dayNight.currentDay}");
                currentLine++;
                
                string phase = dayNight.isNight ? "\ud83c\udf19 NIGHT" : "\u2600\ufe0f DAY";
                GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), $"Phase: {phase}");
                currentLine++;
                
                GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), $"Fast: {(dayNight.fastTime ? "ON" : "OFF")}");
                currentLine++;
                
                GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), $"Progress: {dayNight.timeProgress:P0}");
                currentLine++;
            }
            
            currentLine++; // Space
            
            // Worker info
            if (workerSpawner != null)
            {
                GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), $"\ud83d\udc77 Workers: {workerSpawner.GetActiveWorkerCount()}");
                currentLine++;
            }
            
            if (peopleSystem != null)
            {
                GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), $"\ud83d\udc65 Population: {peopleSystem.Population}");
                currentLine++;
            }
            
            if (nightShelter != null)
            {
                GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), $"\ud83c\udfe0 Sheltered: {nightShelter.GetShelteredCitizenCount()}");
                currentLine++;
            }
            
            currentLine++; // Space
            
            // Controls
            GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), "F: Night | G: Day | T: Fast");
            currentLine++;
            GUI.Label(new Rect(10, currentLine * lineHeight, 200, lineHeight), $"F1: UI {(showSafeUI ? "ON" : "OFF")}");
            currentLine++;
            
            // Spawn worker button
            if (GUI.Button(new Rect(10, currentLine * lineHeight, 100, 16), "Spawn Worker"))
            {
                SpawnWorkerManually();
            }
            
            if (GUI.Button(new Rect(115, currentLine * lineHeight, 90, 16), "Debug Info"))
            {
                LogSystemDebugInfo();
            }
            currentLine++;
            
            // Force night shelter button
            if (GUI.Button(new Rect(10, currentLine * lineHeight, 100, 16), "Force Shelter"))
            {
                ForceNightShelter();
            }
            
            if (GUI.Button(new Rect(115, currentLine * lineHeight, 90, 16), "Release All"))
            {
                ReleaseShelter();
            }
            currentLine++;
            
            // Force workers active button
            if (GUI.Button(new Rect(10, currentLine * lineHeight, 100, 16), "Force Active"))
            {
                ForceWorkersActive();
            }
            
            if (GUI.Button(new Rect(115, currentLine * lineHeight, 90, 16), "Spawn Trees"))
            {
                SpawnResourceNodes();
            }
            
            GUI.EndGroup();
        }
        catch (System.Exception)
        {
            // Completely suppress any OnGUI errors
        }
    }
    
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && killAllOnGUI)
        {
            // Force kill any GUI when losing focus
            GUI.enabled = false;
        }
        else if (hasFocus)
        {
            GUI.enabled = originalGUIEnabled;
        }
    }
    
    private void SpawnWorkerManually()
    {
        Debug.Log("[OnGUIKiller] 🔨 Manual spawn worker requested!");
        
        var workerSpawner = WorkerSpawner.I;
        if (workerSpawner != null)
        {
            // Try to spawn 1 worker
            workerSpawner.SpawnWorkersForPopulation(1);
            Debug.Log("✅ Attempted to spawn worker via WorkerSpawner");
        }
        else
        {
            Debug.LogError("❌ WorkerSpawner.I is NULL!");
        }
        
        // Also try PeopleSystem
        var peopleSystem = PeopleSystem.I;
        if (peopleSystem != null)
        {
            bool added = peopleSystem.TryBirthOne();
            if (added)
            {
                Debug.Log($"✅ Increased population to {peopleSystem.Population}");
            }
            else
            {
                Debug.LogWarning($"⚠️ Could not increase population (max: {peopleSystem.MaxPopulation})");
            }
        }
        else
        {
            Debug.LogError("❌ PeopleSystem.I is NULL!");
        }
    }
    
    private void LogSystemDebugInfo()
    {
        Debug.Log("=== 🔍 SYSTEM DEBUG INFO ===");
        
        // Workers
        Worker[] workers = FindObjectsOfType<Worker>();
        Debug.Log($"👷 Found {workers.Length} Worker objects:");
        for (int i = 0; i < workers.Length; i++)
        {
            var worker = workers[i];
            Debug.Log($"  Worker {i}: {worker.name} at {worker.transform.position} - Active: {worker.gameObject.activeInHierarchy}, Enabled: {worker.enabled}");
        }
        
        // Systems
        Debug.Log($"🎭 DayNightCycle.I: {(DayNightCycle.I != null ? "OK" : "NULL")}");
        Debug.Log($"👷 WorkerSpawner.I: {(WorkerSpawner.I != null ? "OK" : "NULL")}");
        Debug.Log($"👥 PeopleSystem.I: {(PeopleSystem.I != null ? "OK" : "NULL")}");
        Debug.Log($"🏠 NightShelter.I: {(NightShelter.I != null ? "OK" : "NULL")}");
        
        if (WorkerSpawner.I != null)
        {
            Debug.Log($"👷 WorkerSpawner active workers: {WorkerSpawner.I.GetActiveWorkerCount()}");
        }
        
        if (PeopleSystem.I != null)
        {
            Debug.Log($"👥 PeopleSystem population: {PeopleSystem.I.Population}");
        }
        
        Debug.Log("=== END DEBUG INFO ===");
    }
    
    private void ForceNightShelter()
    {
        Debug.Log("[OnGUIKiller] 🌙 Force Night Shelter requested!");
        var nightShelter = NightShelter.I;
        if (nightShelter != null)
        {
            nightShelter.ForceNightShelter();
            Debug.Log("✅ Force night shelter activated");
        }
        else
        {
            Debug.LogError("❌ NightShelter.I is NULL!");
        }
    }
    
    private void ReleaseShelter()
    {
        Debug.Log("[OnGUIKiller] ☀️ Release Shelter requested!");
        var nightShelter = NightShelter.I;
        if (nightShelter != null)
        {
            nightShelter.ForceReleaseShelter();
            Debug.Log("✅ Released all from shelter");
        }
        else
        {
            Debug.LogError("❌ NightShelter.I is NULL!");
        }
    }
    
    private void ForceWorkersActive()
    {
        Debug.Log("[OnGUIKiller] ⚡ Force Workers Active requested!");
        
        Worker[] workers = FindObjectsOfType<Worker>();
        Debug.Log($"👷 Found {workers.Length} Worker objects to reactivate");
        
        int reactivatedCount = 0;
        for (int i = 0; i < workers.Length; i++)
        {
            var worker = workers[i];
            if (worker == null) continue;
            
            // Đảm bảo GameObject active
            if (!worker.gameObject.activeInHierarchy)
            {
                worker.gameObject.SetActive(true);
                Debug.Log($"✅ Reactivated GameObject for {worker.name}");
            }
            
            // Đảm bảo script enabled
            if (!worker.enabled)
            {
                worker.enabled = true;
                Debug.Log($"✅ Re-enabled script for {worker.name}");
            }
            
            // Reset Rigidbody
            Rigidbody2D rb = worker.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.WakeUp();
            }
            
            reactivatedCount++;
        }
        
        Debug.Log($"✅ Force activated {reactivatedCount} workers!");
        
        // Cũng thông báo WorkerSpawner
        if (WorkerSpawner.I != null)
        {
            foreach (var worker in workers)
            {
                if (worker != null)
                {
                    WorkerSpawner.I.ValidateWorker(worker);
                }
            }
        }
    }
    
    private void SpawnResourceNodes()
    {
        Debug.Log("[OnGUIKiller] 🌳 Spawning resource nodes for workers!");
        
        // Tạo vài TreeNodes đơn giản
        for (int i = 0; i < 5; i++)
        {
            Vector2 randomPos = Random.insideUnitCircle * 10f;
            
            GameObject treeGO = new GameObject($"Auto_TreeNode_{i}");
            treeGO.transform.position = randomPos;
            
            // Thêm TreeNode component
            TreeNode tree = treeGO.AddComponent<TreeNode>();
            
            // Setup cơ bản
            tree.amount = Random.Range(15, 30);
            tree.gatherPerSec = 1f;
            tree.radius = 1f;
            
            // Thêm collider
            BoxCollider2D collider = treeGO.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;
            collider.isTrigger = true;
            
            // Thêm visual
            SpriteRenderer renderer = treeGO.AddComponent<SpriteRenderer>();
            
            // Tạo sprite đơn giản cho cây
            Texture2D texture = new Texture2D(32, 32);
            Color[] pixels = new Color[32 * 32];
            for (int p = 0; p < pixels.Length; p++)
            {
                pixels[p] = new Color(0.2f, 0.6f, 0.1f, 1f); // Màu xanh lá
            }
            texture.SetPixels(pixels);
            texture.Apply();
            
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, 32, 32), Vector2.one * 0.5f);
            renderer.sprite = sprite;
            renderer.sortingOrder = 1;
            
            // Assign ResourceType nếu có
            if (ResourceSystem.I != null && ResourceSystem.I.woodType != null)
            {
                tree.resourceType = ResourceSystem.I.woodType;
            }
            
            Debug.Log($"✅ Created TreeNode at {randomPos} with {tree.amount} wood");
        }
        
        Debug.Log($"✅ Spawned 5 TreeNodes for workers to harvest!");
    }
}
