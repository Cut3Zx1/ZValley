using UnityEngine;
using System.Collections.Generic;

public class WorkerFixer : MonoBehaviour
{
    [Header("Auto Fix Settings")]
    public bool enableAutoFix = true;
    public float fixInterval = 10f;
    
    [Header("Worker Management")]
    public int minimumWorkers = 2;
    public int maximumWorkers = 6;
    
    [Header("Manual Fix Buttons")]
    public KeyCode forceSpawnKey = KeyCode.F2;
    public KeyCode resetWorkersKey = KeyCode.F3;
    public KeyCode forceDayKey = KeyCode.F4;

    private float lastFixTime = 0f;

    void Update()
    {
        // Auto-fix timer
        if (enableAutoFix && Time.time - lastFixTime > fixInterval)
        {
            PerformAutoFixes();
            lastFixTime = Time.time;
        }

        // Manual fix hotkeys
        if (Input.GetKeyDown(forceSpawnKey))
        {
            ForceSpawnWorkers();
        }
        
        if (Input.GetKeyDown(resetWorkersKey))
        {
            ResetAllWorkers();
        }
        
        if (Input.GetKeyDown(forceDayKey))
        {
            ForceDayTime();
        }
    }

    void PerformAutoFixes()
    {
        Debug.Log("[WorkerFixer] Running auto-fixes...");

        // Fix 1: Ensure minimum workers are spawned
        EnsureMinimumWorkers();

        // Fix 2: Reset stuck workers
        ResetStuckWorkers();

        // Fix 3: Validate warehouse setup
        ValidateWarehouse();

        // Fix 4: Clean up null references
        CleanupNullReferences();
    }

    void EnsureMinimumWorkers()
    {
        if (WorkerSpawner.I == null || PeopleSystem.I == null) return;

        int currentWorkers = WorkerSpawner.I.GetActiveWorkerCount();
        
        if (currentWorkers < minimumWorkers && PeopleSystem.I.Idle > 0)
        {
            int workersToSpawn = minimumWorkers - currentWorkers;
            Debug.Log($"[WorkerFixer] Spawning {workersToSpawn} workers to meet minimum requirement");
            
            WorkerSpawner.I.SpawnWorkersForPopulation(minimumWorkers);
        }
    }

    void ResetStuckWorkers()
    {
        var workers = FindObjectsOfType<Worker>();
        
        foreach (var worker in workers)
        {
            if (worker == null || !worker.gameObject.activeInHierarchy) continue;

            // Check if worker hasn't moved in a while (simple stuck detection)
            // This is a basic implementation - you might want to enhance this
            if (!worker.enabled)
            {
                Debug.Log($"[WorkerFixer] Re-enabling stuck worker: {worker.name}");
                worker.enabled = true;
            }
        }
    }

    void ValidateWarehouse()
    {
        if (Warehouse.I == null)
        {
            Debug.LogError("[WorkerFixer] Warehouse singleton is missing! Looking for warehouse in scene...");
            
            var warehouseObj = GameObject.FindObjectOfType<Warehouse>();
            if (warehouseObj != null)
            {
                Debug.Log($"[WorkerFixer] Found warehouse object: {warehouseObj.name}");
            }
            else
            {
                Debug.LogError("[WorkerFixer] No warehouse found in scene!");
            }
        }
        else if (Warehouse.I.dropPoint == null)
        {
            Debug.LogWarning("[WorkerFixer] Warehouse dropPoint is null! Trying to set to warehouse position...");
            
            // Try to set dropPoint to the warehouse's own transform
            Warehouse.I.dropPoint = Warehouse.I.transform;
            Debug.Log($"[WorkerFixer] Set dropPoint to warehouse transform at {Warehouse.I.transform.position}");
        }
    }

    void CleanupNullReferences()
    {
        if (WorkerSpawner.I != null)
        {
            // Force cleanup of destroyed workers from spawner's list
            int cleanedCount = WorkerSpawner.I.GetActiveWorkerCount(); // This method already cleans nulls
            
            if (cleanedCount < WorkerSpawner.I.GetActiveWorkerCount())
            {
                Debug.Log($"[WorkerFixer] Cleaned up null worker references");
            }
        }
    }

    // Manual fix methods
    public void ForceSpawnWorkers()
    {
        Debug.Log($"[WorkerFixer] Force spawning {maximumWorkers} workers");
        
        if (WorkerSpawner.I != null)
        {
            WorkerSpawner.I.SpawnWorkersForPopulation(maximumWorkers);
        }
        else
        {
            Debug.LogError("[WorkerFixer] WorkerSpawner not found!");
        }
    }

    public void ResetAllWorkers()
    {
        Debug.Log("[WorkerFixer] Resetting all workers...");
        
        var workers = FindObjectsOfType<Worker>();
        
        foreach (var worker in workers)
        {
            if (worker != null)
            {
                // Reset worker position and state
                worker.enabled = false;
                worker.enabled = true;
                
                // Force OnEnable to trigger
                worker.gameObject.SetActive(false);
                worker.gameObject.SetActive(true);
                
                Debug.Log($"[WorkerFixer] Reset worker: {worker.name}");
            }
        }
        
        // Also try to reset WorkerUnit objects
        var workerUnits = FindObjectsOfType<WorkerUnit>();
        foreach (var workerUnit in workerUnits)
        {
            if (workerUnit != null)
            {
                workerUnit.enabled = false;
                workerUnit.enabled = true;
                
                Debug.Log($"[WorkerFixer] Reset worker unit: {workerUnit.name}");
            }
        }
    }

    public void ForceDayTime()
    {
        Debug.Log("[WorkerFixer] Forcing day time to activate workers");
        
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.ForceDay();
            Debug.Log("[WorkerFixer] Set to day time - workers should now be active");
        }
        else
        {
            Debug.LogError("[WorkerFixer] DayNightCycle not found!");
        }
    }

    void OnGUI()
    {
        // Simple help text
        GUI.Label(new Rect(10, Screen.height - 120, 300, 100), 
            $"Worker Fixer Controls:\n" +
            $"{forceSpawnKey}: Force Spawn Workers\n" +
            $"{resetWorkersKey}: Reset All Workers\n" +
            $"{forceDayKey}: Force Day Time");
    }

    // Called by buttons or other scripts
    public void FixWorkerIssues()
    {
        Debug.Log("[WorkerFixer] Manual fix requested");
        PerformAutoFixes();
        ForceSpawnWorkers();
        ForceDayTime();
    }
}