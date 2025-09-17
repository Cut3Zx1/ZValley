using UnityEngine;

/// <summary>
/// Debug helper script để kiểm tra tình trạng game
/// </summary>
public class GameDebugger : MonoBehaviour
{
    [Header("Debug Settings")]
    public bool showDebugInfo = true;
    public KeyCode debugKey = KeyCode.F12;
    
    void Update()
    {
        if (Input.GetKeyDown(debugKey))
        {
            RunDebugCheck();
        }
    }
    
    [ContextMenu("Run Debug Check")]
    public void RunDebugCheck()
    {
        Debug.Log("=== GAME DEBUGGER ===");
        
        // Kiểm tra Workers
        Worker[] workers = FindObjectsOfType<Worker>();
        Debug.Log($"🔍 Found {workers.Length} Worker objects:");
        for (int i = 0; i < workers.Length; i++)
        {
            var worker = workers[i];
            Debug.Log($"  Worker {i}: {worker.name} at {worker.transform.position} - Active: {worker.gameObject.activeInHierarchy} - Enabled: {worker.enabled}");
        }
        
        // Kiểm tra WorkerSpawner
        WorkerSpawner[] spawners = FindObjectsOfType<WorkerSpawner>();
        Debug.Log($"🔍 Found {spawners.Length} WorkerSpawner objects:");
        for (int i = 0; i < spawners.Length; i++)
        {
            var spawner = spawners[i];
            Debug.Log($"  Spawner {i}: {spawner.name} - Active Workers: {spawner.GetActiveWorkerCount()}");
        }
        
        // Kiểm tra PeopleSystem
        if (PeopleSystem.I != null)
        {
            Debug.Log($"🔍 PeopleSystem - Population: {PeopleSystem.I.Population}");
        }
        else
        {
            Debug.LogWarning("🔍 PeopleSystem not found!");
        }
        
        // Kiểm tra CitizenManager
        CitizenManager[] managers = FindObjectsOfType<CitizenManager>();
        Debug.Log($"🔍 Found {managers.Length} CitizenManager objects:");
        for (int i = 0; i < managers.Length; i++)
        {
            var manager = managers[i];
            Debug.Log($"  Manager {i}: {manager.name} - Active Citizens: {manager.GetActiveCitizenCount()}");
        }
        
        // Kiểm tra DayNightCycle
        if (DayNightCycle.I != null)
        {
            Debug.Log($"🔍 DayNightCycle - Day: {DayNightCycle.I.currentDay}, IsNight: {DayNightCycle.I.isNight}, Time: {DayNightCycle.I.currentTime}");
        }
        else
        {
            Debug.LogWarning("🔍 DayNightCycle not found!");
        }
        
        // Kiểm tra NightShelter
        if (NightShelter.I != null)
        {
            Debug.Log($"🔍 NightShelter - Sheltered: {NightShelter.I.GetShelteredCitizenCount()}");
        }
        else
        {
            Debug.LogWarning("🔍 NightShelter not found!");
        }
        
        // Kiểm tra Buildings (houses)
        HousingBuilding[] houses = FindObjectsOfType<HousingBuilding>();
        Debug.Log($"🔍 Found {houses.Length} HousingBuilding objects:");
        for (int i = 0; i < houses.Length; i++)
        {
            var house = houses[i];
            Debug.Log($"  House {i}: {house.name} at {house.transform.position}");
        }
        
        // Kiểm tra Warehouse
        if (Warehouse.I != null)
        {
            Debug.Log($"🔍 Warehouse found at {Warehouse.I.transform.position}");
        }
        else
        {
            Debug.LogWarning("🔍 Warehouse not found!");
        }
        
        Debug.Log("=== DEBUG CHECK COMPLETE ===");
    }
    
    [ContextMenu("Force Spawn Worker")]
    public void ForceSpawnWorker()
    {
        WorkerSpawner spawner = FindObjectOfType<WorkerSpawner>();
        if (spawner != null)
        {
            spawner.SpawnWorkersForPopulation(1);
            Debug.Log("🔧 Force spawned worker via WorkerSpawner");
        }
        else
        {
            Debug.LogError("🔧 No WorkerSpawner found!");
        }
    }
    
    [ContextMenu("Force Night")]
    public void ForceNight()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.ForceNight();
            Debug.Log("🔧 Forced night via DayNightCycle");
        }
        else
        {
            Debug.LogError("🔧 No DayNightCycle found!");
        }
        
        if (NightShelter.I != null)
        {
            NightShelter.I.ForceNightShelter();
            Debug.Log("🔧 Forced night shelter");
        }
    }
    
    [ContextMenu("Force Day")]
    public void ForceDay()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.ForceDay();
            Debug.Log("🔧 Forced day via DayNightCycle");
        }
        else
        {
            Debug.LogError("🔧 No DayNightCycle found!");
        }
        
        if (NightShelter.I != null)
        {
            NightShelter.I.ForceReleaseShelter();
            Debug.Log("🔧 Released from shelter");
        }
    }
}