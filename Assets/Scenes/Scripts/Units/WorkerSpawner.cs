using UnityEngine;
using System.Collections.Generic;

public class WorkerSpawner : MonoBehaviour
{
    public static WorkerSpawner I;
    
    [Header("Worker Spawning")]
    public GameObject workerPrefab;
    public Transform spawnPoint; // Vị trí spawn workers (có thể là warehouse)
    public float spawnRadius = 2f;
    public bool autoSpawnOnStart = false; // Disabled - use CitizenManager instead
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    private List<Worker> activeWorkers = new List<Worker>();
    private int lastPopulationCount = 0;
    
    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }
    
    void Start()
    {
        // Tìm spawn point nếu chưa set (warehouse hoặc center map)
        if (spawnPoint == null)
        {
            if (Warehouse.I != null && Warehouse.I.dropPoint != null)
            {
                spawnPoint = Warehouse.I.dropPoint;
                Debug.Log("[WorkerSpawner] Using Warehouse as spawn point");
            }
            else
            {
                spawnPoint = transform; // Dùng vị trí của spawner
                Debug.Log("[WorkerSpawner] Using spawner position as spawn point");
            }
        }
        
        // Lắng nghe sự kiện day change để track workers
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnNewDay += OnNewDay;
        }
        
        if (autoSpawnOnStart)
        {
            // Đợi 1 frame để PeopleSystem khởi tạo xong
            Invoke("SpawnInitialWorkers", 0.1f);
        }
        
        Debug.Log("[WorkerSpawner] WorkerSpawner initialized");
    }
    
    void OnDestroy()
    {
        // Hủy đăng ký sự kiện
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnNewDay -= OnNewDay;
        }
    }
    
    void OnNewDay(int dayNumber)
    {
        Debug.Log($"[WorkerSpawner] 🌅 NEW DAY {dayNumber} - Current workers: {activeWorkers.Count}");
        
        // Kiểm tra tất cả workers còn hoạt động không
        int activeCount = 0;
        for (int i = activeWorkers.Count - 1; i >= 0; i--)
        {
            var worker = activeWorkers[i];
            if (worker == null || worker.gameObject == null)
            {
                Debug.LogWarning($"[WorkerSpawner] ❌ Worker {i} is NULL or destroyed on day {dayNumber}");
                activeWorkers.RemoveAt(i);
            }
            else if (!worker.gameObject.activeInHierarchy)
            {
                Debug.LogWarning($"[WorkerSpawner] ⚠️ Worker {worker.name} is inactive on day {dayNumber}");
            }
            else
            {
                activeCount++;
            }
        }
        
        Debug.Log($"[WorkerSpawner] Day {dayNumber} worker status: {activeCount} active, {activeWorkers.Count} total");
    }
    
    void Update()
    {
        // Clean up destroyed workers
        int destroyedWorkers = activeWorkers.RemoveAll(worker => worker == null);
        if (destroyedWorkers > 0)
        {
            Debug.LogWarning($"[WorkerSpawner] ⚠️ {destroyedWorkers} workers were destroyed! Remaining: {activeWorkers.Count}");
        }
        
        // Check if population changed
        CheckPopulationChanges();
        
        // Auto-respawn workers if we lost them
        AutoMaintainWorkers();
    }
    
    void SpawnInitialWorkers()
    {
        if (PeopleSystem.I == null)
        {
            Debug.LogWarning("[WorkerSpawner] PeopleSystem not found! Retrying...");
            Invoke("SpawnInitialWorkers", 1f);
            return;
        }
        
        // Kiểm tra prefab trước khi spawn
        if (workerPrefab == null)
        {
            Debug.LogError("[WorkerSpawner] ❌ Worker Prefab is NULL! Please assign Worker prefab in Inspector.");
            Debug.LogError("[WorkerSpawner] 📋 Steps to fix: 1) Find Worker in Hierarchy 2) Drag to Project to create prefab 3) Assign to WorkerSpawner");
            
            // Skip spawning if no prefab
            return;
        }
        
        int targetWorkers = PeopleSystem.I.Population;
        Debug.Log($"[WorkerSpawner] Initial spawn: Population={targetWorkers}, Current Workers={activeWorkers.Count}");
        
        // Spawn workers theo population hiện tại
        for (int i = activeWorkers.Count; i < targetWorkers; i++)
        {
            SpawnWorker();
        }
        
        lastPopulationCount = PeopleSystem.I.Population;
    }
    
    void CheckPopulationChanges()
    {
        if (PeopleSystem.I == null) return;
        
        int currentPop = PeopleSystem.I.Population;
        
        // Population tăng -> spawn thêm workers
        if (currentPop > lastPopulationCount)
        {
            int workersToSpawn = currentPop - lastPopulationCount;
            Debug.Log($"[WorkerSpawner] Population increased! Spawning {workersToSpawn} more workers");
            
            for (int i = 0; i < workersToSpawn; i++)
            {
                SpawnWorker();
            }
        }
        // Population giảm -> remove excess workers  
        else if (currentPop < lastPopulationCount)
        {
            int workersToRemove = lastPopulationCount - currentPop;
            Debug.Log($"[WorkerSpawner] Population decreased! Removing {workersToRemove} workers");
            
            for (int i = 0; i < workersToRemove && activeWorkers.Count > 0; i++)
            {
                RemoveWorker();
            }
        }
        
        lastPopulationCount = currentPop;
    }
    
    void AutoMaintainWorkers()
    {
        if (PeopleSystem.I == null) return;
        
        int targetWorkers = PeopleSystem.I.Population;
        int currentWorkers = activeWorkers.Count;
        
        // Nếu thiếu workers so với population, spawn thêm
        if (currentWorkers < targetWorkers)
        {
            int workersToSpawn = targetWorkers - currentWorkers;
            if (workersToSpawn > 0 && Time.time % 5f < Time.deltaTime) // Mỗi 5s check 1 lần
            {
                Debug.Log($"[WorkerSpawner] 🔄 Auto-maintaining workers: {currentWorkers}/{targetWorkers} - spawning {workersToSpawn}");
                
                for (int i = 0; i < workersToSpawn; i++)
                {
                    SpawnWorker();
                }
            }
        }
    }
    
    void SpawnWorker()
    {
        if (workerPrefab == null)
        {
            Debug.LogError("[WorkerSpawner] Worker prefab is null!");
            return;
        }
        
        // Tính toán vị trí spawn
        Vector2 spawnPos = GetSpawnPosition();
        
        // Spawn worker
        GameObject workerGO = Instantiate(workerPrefab, spawnPos, Quaternion.identity);
        Worker worker = workerGO.GetComponent<Worker>();
        
        if (worker != null)
        {
            activeWorkers.Add(worker);
            
            // Sửa Worker script để không tự tăng population
            FixWorkerPopulationLogic(worker);
            
            Debug.Log($"[WorkerSpawner] ✅ Spawned worker at {spawnPos}. Total workers: {activeWorkers.Count}");
        }
        else
        {
            Debug.LogError("[WorkerSpawner] Spawned object doesn't have Worker component!");
            Destroy(workerGO);
        }
    }
    
    void RemoveWorker()
    {
        if (activeWorkers.Count > 0)
        {
            Worker workerToRemove = activeWorkers[activeWorkers.Count - 1];
            activeWorkers.RemoveAt(activeWorkers.Count - 1);
            
            if (workerToRemove != null)
            {
                Debug.Log($"[WorkerSpawner] ❌ Removed worker. Remaining: {activeWorkers.Count}");
                Destroy(workerToRemove.gameObject);
            }
        }
    }
    
    Vector2 GetSpawnPosition()
    {
        Vector2 basePos = spawnPoint != null ? (Vector2)spawnPoint.position : (Vector2)transform.position;
        
        // Random offset để workers không spawn cùng 1 chỗ
        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
        return basePos + randomOffset;
    }
    
    void FixWorkerPopulationLogic(Worker worker)
    {
        // Tạm thời disable population logic trong Worker
        // Vì WorkerSpawner sẽ quản lý population
        
        // NOTE: Cần sửa Worker.cs để không tự tăng population
        // Hoặc có thể override bằng reflection nếu cần
    }
    
    // Public API
    public void SpawnWorkersForPopulation(int targetCount)
    {
        while (activeWorkers.Count < targetCount)
        {
            SpawnWorker();
        }
        
        while (activeWorkers.Count > targetCount)
        {
            RemoveWorker();
        }
    }
    
    public int GetActiveWorkerCount()
    {
        activeWorkers.RemoveAll(worker => worker == null);
        return activeWorkers.Count;
    }
    
    public void ValidateWorker(Worker worker)
    {
        if (worker == null) return;
        
        // Kiểm tra worker có trong danh sách không
        if (!activeWorkers.Contains(worker))
        {
            activeWorkers.Add(worker);
            Debug.Log($"[WorkerSpawner] ✅ Re-added lost worker {worker.name} to active list. Total: {activeWorkers.Count}");
        }
    }
    
    // Debug - Temporarily disable OnGUI to prevent screen errors
    void OnGUI()
    {
        // Tạm thời disable toàn bộ OnGUI để tránh lỗi screen position
        return;
    }
    
    void OnDrawGizmosSelected()
    {
        // Hiển thị spawn radius
        if (spawnPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(spawnPoint.position, spawnRadius);
        }
        else
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, spawnRadius);
        }
    }
}