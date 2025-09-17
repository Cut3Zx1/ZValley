using UnityEngine;

public class QuickWorkerSetup : MonoBehaviour
{
    [Header("Worker Settings")]
    public float workerSpeed = 50f;
    public bool enableWorkAtNight = true;
    public int carryCapacity = 15;
    
    [Header("Quick Actions")]
    public KeyCode setupKey = KeyCode.F6;
    public KeyCode forceActiveKey = KeyCode.F7;
    
    void Update()
    {
        if (Input.GetKeyDown(setupKey))
        {
            SetupAllWorkers();
        }
        
        if (Input.GetKeyDown(forceActiveKey))
        {
            ForceAllWorkersActive();
        }
    }

    [ContextMenu("Setup All Workers")]
    public void SetupAllWorkers()
    {
        Debug.Log("🔧 Setting up all workers...");
        
        // Setup Worker objects
        var workers = FindObjectsOfType<Worker>();
        foreach (var worker in workers)
        {
            if (worker != null)
            {
                worker.moveSpeed = workerSpeed;
                worker.workAtNight = enableWorkAtNight;
                worker.carryCap = carryCapacity;
                
                // Make sure worker is active and enabled
                worker.gameObject.SetActive(true);
                worker.enabled = true;
                
                Debug.Log($"✅ Configured worker: {worker.name} - Speed: {workerSpeed}, WorkAtNight: {enableWorkAtNight}");
            }
        }
        
        // Setup WorkerUnit objects
        var workerUnits = FindObjectsOfType<WorkerUnit>();
        foreach (var workerUnit in workerUnits)
        {
            if (workerUnit != null)
            {
                workerUnit.moveSpeed = workerSpeed;
                workerUnit.carryCapacity = carryCapacity;
                
                // Make sure worker unit is active and enabled
                workerUnit.gameObject.SetActive(true);
                workerUnit.enabled = true;
                
                Debug.Log($"✅ Configured worker unit: {workerUnit.name}");
            }
        }
        
        Debug.Log($"🎯 Setup complete! Configured {workers.Length} Workers and {workerUnits.Length} WorkerUnits");
        
        // Force day time so workers start working
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.ForceDay();
            Debug.Log("☀️ Forced day time - workers should start working now!");
        }
    }

    [ContextMenu("Force All Workers Active")]
    public void ForceAllWorkersActive()
    {
        Debug.Log("⚡ Forcing all workers active...");
        
        var workers = FindObjectsOfType<Worker>();
        var workerUnits = FindObjectsOfType<WorkerUnit>();
        
        foreach (var worker in workers)
        {
            if (worker != null)
            {
                // Reset worker completely
                worker.gameObject.SetActive(false);
                worker.gameObject.SetActive(true);
                worker.enabled = true;
                
                Debug.Log($"⚡ Reset worker: {worker.name}");
            }
        }
        
        foreach (var workerUnit in workerUnits)
        {
            if (workerUnit != null)
            {
                // Reset worker unit completely
                workerUnit.gameObject.SetActive(false);
                workerUnit.gameObject.SetActive(true);
                workerUnit.enabled = true;
                
                Debug.Log($"⚡ Reset worker unit: {workerUnit.name}");
            }
        }
        
        Debug.Log($"⚡ Forced {workers.Length + workerUnits.Length} workers active!");
    }

    [ContextMenu("Create Fast Workers")]
    public void CreateFastWorkers()
    {
        if (WorkerSpawner.I != null)
        {
            // Spawn workers first
            WorkerSpawner.I.SpawnWorkersForPopulation(6);
            
            // Wait a frame then configure them
            Invoke(nameof(SetupAllWorkers), 0.1f);
            
            Debug.Log("🚀 Created and will configure fast workers!");
        }
        else
        {
            Debug.LogError("❌ WorkerSpawner not found!");
        }
    }

    void OnGUI()
    {
        // Quick help
        GUI.Label(new Rect(Screen.width - 250, Screen.height - 100, 240, 90), 
            $"QUICK WORKER SETUP:\n" +
            $"{setupKey}: Setup all workers (tốc độ {workerSpeed})\n" +
            $"{forceActiveKey}: Force workers active\n" +
            $"Sẽ set workAtNight = {enableWorkAtNight}");
    }
}