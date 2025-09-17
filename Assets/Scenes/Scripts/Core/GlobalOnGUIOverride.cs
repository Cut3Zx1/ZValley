using UnityEngine;

/// <summary>
/// Script để override tất cả OnGUI calls và hiển thị UI an toàn
/// </summary>
public class GlobalOnGUIOverride : MonoBehaviour
{
    [Header("Global OnGUI Settings")]
    public bool enableUI = true;
    public KeyCode toggleUIKey = KeyCode.F1;
    public bool showDayNightInfo = true;
    public bool showWorkerInfo = true;
    public bool showNightShelterInfo = true;
    
    // Cache references
    private DayNightCycle dayNightCycle;
    private WorkerSpawner workerSpawner;
    private NightShelter nightShelter;
    private PeopleSystem peopleSystem;
    
    void Start()
    {
        // Cache all references
        dayNightCycle = DayNightCycle.I;
        workerSpawner = WorkerSpawner.I;
        nightShelter = NightShelter.I;
        peopleSystem = PeopleSystem.I;
        
        Debug.Log("[GlobalOnGUI] UI system initialized. Press F1 to toggle UI.");
    }
    
    void Update()
    {
        if (Input.GetKeyDown(toggleUIKey))
        {
            enableUI = !enableUI;
            Debug.Log($"[GlobalOnGUI] UI enabled: {enableUI}");
        }
        
        // Handle hotkeys
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (dayNightCycle != null)
            {
                dayNightCycle.ForceNight();
                Debug.Log("🌙 FORCED NIGHT!");
            }
        }
        
        if (Input.GetKeyDown(KeyCode.G))
        {
            if (dayNightCycle != null)
            {
                dayNightCycle.ForceDay();
                Debug.Log("☀️ FORCED DAY!");
            }
        }
        
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (dayNightCycle != null)
            {
                dayNightCycle.fastTime = !dayNightCycle.fastTime;
                Debug.Log($"⚡ FAST TIME: {(dayNightCycle.fastTime ? "ON" : "OFF")}");
            }
        }
    }
    
    void OnGUI()
    {
        if (!enableUI || !Application.isPlaying)
            return;
            
        try
        {
            // Safe screen bounds
            if (Screen.width <= 0 || Screen.height <= 0 || Camera.main == null)
                return;
                
            // Top panel - Day/Night info
            if (showDayNightInfo && dayNightCycle != null)
            {
                DrawDayNightPanel();
            }
            
            // Bottom left - Worker info
            if (showWorkerInfo)
            {
                DrawWorkerPanel();
            }
            
            // Right panel - Night Shelter info
            if (showNightShelterInfo && nightShelter != null)
            {
                DrawNightShelterPanel();
            }
            
            // Instructions panel
            DrawInstructionsPanel();
            
        }
        catch (System.Exception e)
        {
            // Suppress all GUI errors
            if (Time.frameCount % 300 == 0) // Log once every 5 seconds
            {
                Debug.LogWarning($"[GlobalOnGUI] Error suppressed: {e.Message}");
            }
        }
    }
    
    private void DrawDayNightPanel()
    {
        float panelWidth = 250f;
        float panelHeight = 120f;
        float x = Mathf.Max(10f, Screen.width - panelWidth - 10f);
        float y = 10f;
        
        GUILayout.BeginArea(new Rect(x, y, panelWidth, panelHeight));
        GUILayout.Box("=== DAY/NIGHT CYCLE ===");
        
        GUILayout.Label($"Day: #{dayNightCycle.currentDay}");
        GUILayout.Label($"Phase: {(dayNightCycle.isNight ? "🌙 NIGHT" : "☀️ DAY")}");
        GUILayout.Label($"Progress: {dayNightCycle.timeProgress:P1}");
        GUILayout.Label($"Fast Mode: {(dayNightCycle.fastTime ? "ON" : "OFF")}");
        
        if (GUILayout.Button("Force Night (F)"))
        {
            dayNightCycle.ForceNight();
        }
        if (GUILayout.Button("Force Day (G)"))
        {
            dayNightCycle.ForceDay();
        }
        
        GUILayout.EndArea();
    }
    
    private void DrawWorkerPanel()
    {
        float panelWidth = 300f;
        float panelHeight = 100f;
        float x = 10f;
        float y = Mathf.Max(10f, Screen.height - panelHeight - 10f);
        
        GUILayout.BeginArea(new Rect(x, y, panelWidth, panelHeight));
        GUILayout.Box("=== WORKERS ===");
        
        if (workerSpawner != null)
        {
            GUILayout.Label($"Active Workers: {workerSpawner.GetActiveWorkerCount()}");
            if (GUILayout.Button("Spawn +1 Worker"))
            {
                workerSpawner.SpawnWorkersForPopulation(1);
            }
        }
        else
        {
            GUILayout.Label("WorkerSpawner: Not Found!");
        }
        
        if (peopleSystem != null)
        {
            GUILayout.Label($"Population: {peopleSystem.Population}");
        }
        
        GUILayout.EndArea();
    }
    
    private void DrawNightShelterPanel()
    {
        float panelWidth = 200f;
        float panelHeight = 100f;
        float x = Mathf.Max(10f, Screen.width - panelWidth - 10f);
        float y = 150f;
        
        GUILayout.BeginArea(new Rect(x, y, panelWidth, panelHeight));
        GUILayout.Box("=== NIGHT SHELTER ===");
        
        GUILayout.Label($"Night Time: {(nightShelter.IsNightTime() ? "YES" : "NO")}");
        GUILayout.Label($"Sheltered: {nightShelter.GetShelteredCitizenCount()}");
        
        if (GUILayout.Button("Force Shelter"))
        {
            nightShelter.ForceNightShelter();
        }
        if (GUILayout.Button("Release All"))
        {
            nightShelter.ForceReleaseShelter();
        }
        
        GUILayout.EndArea();
    }
    
    private void DrawInstructionsPanel()
    {
        float panelWidth = 200f;
        float panelHeight = 80f;
        float x = 10f;
        float y = 10f;
        
        GUILayout.BeginArea(new Rect(x, y, panelWidth, panelHeight));
        GUILayout.Box("=== CONTROLS ===");
        
        GUILayout.Label("F: Force Night");
        GUILayout.Label("G: Force Day");
        GUILayout.Label("T: Toggle Fast Time");
        GUILayout.Label($"F1: Toggle UI ({(enableUI ? "ON" : "OFF")})");
        
        GUILayout.EndArea();
    }
}