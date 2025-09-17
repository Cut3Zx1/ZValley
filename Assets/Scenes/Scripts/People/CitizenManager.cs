using UnityEngine;
using System.Collections.Generic;

public class CitizenManager : MonoBehaviour
{
    public static CitizenManager I;
    
    [Header("Citizen Prefabs")]
    public WorkerUnit workerPrefab;
    public DefenderUnit defenderPrefab;
    
    [Header("Spawning")]
    public Transform spawnPoint;
    public float spawnRadius = 2f;
    public bool autoManageRoles = true;
    
    [Header("Role Distribution")]
    [Range(0f, 1f)]
    public float workerRatio = 0.7f; // 70% workers, 30% defenders
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    // State tracking
    private List<CitizenBase> activeCitizens = new();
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
        // Auto-load prefabs if they're not assigned
        LoadPrefabsIfNeeded();
        
        // Find spawn point if not set
        if (spawnPoint == null)
        {
            if (Warehouse.I != null && Warehouse.I.dropPoint != null)
            {
                spawnPoint = Warehouse.I.dropPoint;
            }
            else
            {
                spawnPoint = transform;
            }
        }
        
        // Subscribe to people system events
        if (PeopleSystem.I != null)
        {
            PeopleSystem.I.OnChanged += OnPopulationChanged;
        }
        
        // Initial spawn after a short delay
        Invoke(nameof(InitialSpawn), 0.5f);
    }
    
    void OnDestroy()
    {
        if (PeopleSystem.I != null)
        {
            PeopleSystem.I.OnChanged -= OnPopulationChanged;
        }
    }
    
    private void LoadPrefabsIfNeeded()
    {
        // Auto-load WorkerUnit prefab if not assigned
        if (workerPrefab == null)
        {
            GameObject workerPrefabGO = Resources.Load<GameObject>("Prefabs/WorkerUnit");
            if (workerPrefabGO == null)
            {
                // Try alternative path
                workerPrefabGO = Resources.Load<GameObject>("WorkerUnit");
            }
            
            if (workerPrefabGO != null)
            {
                workerPrefab = workerPrefabGO.GetComponent<WorkerUnit>();
                if (workerPrefab != null)
                {
                    Debug.Log("[CitizenManager] Auto-loaded WorkerUnit prefab from Resources");
                }
            }
            else
            {
                Debug.LogWarning("[CitizenManager] WorkerUnit prefab not found in Resources! Please assign manually or place in Resources/Prefabs/");
            }
        }
        
        // Auto-load DefenderUnit prefab if not assigned
        if (defenderPrefab == null)
        {
            GameObject defenderPrefabGO = Resources.Load<GameObject>("Prefabs/DefenderUnit");
            if (defenderPrefabGO == null)
            {
                // Try alternative path
                defenderPrefabGO = Resources.Load<GameObject>("DefenderUnit");
            }
            
            if (defenderPrefabGO != null)
            {
                defenderPrefab = defenderPrefabGO.GetComponent<DefenderUnit>();
                if (defenderPrefab != null)
                {
                    Debug.Log("[CitizenManager] Auto-loaded DefenderUnit prefab from Resources");
                }
            }
            else
            {
                Debug.LogWarning("[CitizenManager] DefenderUnit prefab not found in Resources! Please assign manually or place in Resources/Prefabs/");
            }
        }
    }
    
    void Update()
    {
        // Clean up destroyed citizens
        activeCitizens.RemoveAll(citizen => citizen == null);
        
        // Auto manage roles if enabled
        if (autoManageRoles)
        {
            ManageRoleDistribution();
        }
    }
    
    private void InitialSpawn()
    {
        if (PeopleSystem.I == null)
        {
            Debug.LogWarning("[CitizenManager] PeopleSystem not found! Retrying...");
            Invoke(nameof(InitialSpawn), 1f);
            return;
        }
        
        SyncCitizensWithPopulation();
        lastPopulationCount = PeopleSystem.I.Population;
    }
    
    private void OnPopulationChanged()
    {
        if (PeopleSystem.I == null) return;
        
        int currentPopulation = PeopleSystem.I.Population;
        
        if (currentPopulation > lastPopulationCount)
        {
            // Population increased - spawn new citizens
            int newCitizens = currentPopulation - lastPopulationCount;
            for (int i = 0; i < newCitizens; i++)
            {
                SpawnOptimalCitizen();
            }
        }
        else if (currentPopulation < lastPopulationCount)
        {
            // Population decreased - remove excess citizens
            int excessCitizens = lastPopulationCount - currentPopulation;
            RemoveExcessCitizens(excessCitizens);
        }
        
        lastPopulationCount = currentPopulation;
    }
    
    private void SyncCitizensWithPopulation()
    {
        if (PeopleSystem.I == null) return;
        
        int targetPopulation = PeopleSystem.I.Population;
        int currentCitizens = activeCitizens.Count;
        
        if (currentCitizens < targetPopulation)
        {
            // Need to spawn more citizens
            int toSpawn = targetPopulation - currentCitizens;
            for (int i = 0; i < toSpawn; i++)
            {
                SpawnOptimalCitizen();
            }
        }
        else if (currentCitizens > targetPopulation)
        {
            // Need to remove excess citizens
            RemoveExcessCitizens(currentCitizens - targetPopulation);
        }
    }
    
    private CitizenRole DetermineOptimalRole()
    {
        if (PeopleSystem.I == null) return CitizenRole.Worker;
        
        int totalCitizens = activeCitizens.Count;
        if (totalCitizens == 0) return CitizenRole.Worker; // First citizen is always a worker
        
        int currentWorkers = CountCitizensByRole(CitizenRole.Worker);
        int currentDefenders = CountCitizensByRole(CitizenRole.Defender);
        
        float currentWorkerRatio = (float)currentWorkers / totalCitizens;
        
        // If we have too few workers relative to target ratio, spawn worker
        if (currentWorkerRatio < workerRatio)
        {
            return CitizenRole.Worker;
        }
        else
        {
            return CitizenRole.Defender;
        }
    }
    
    private void SpawnOptimalCitizen()
    {
        CitizenRole optimalRole = DetermineOptimalRole();
        SpawnCitizen(optimalRole);
    }
    
    public CitizenBase SpawnCitizen(CitizenRole role)
    {
        Vector2 spawnPos = GetSpawnPosition();
        CitizenBase newCitizen = null;
        
        switch (role)
        {
            case CitizenRole.Worker:
                if (workerPrefab != null)
                {
                    var workerGO = Instantiate(workerPrefab.gameObject, spawnPos, Quaternion.identity);
                    newCitizen = workerGO.GetComponent<WorkerUnit>();
                }
                break;
                
            case CitizenRole.Defender:
                if (defenderPrefab != null)
                {
                    var defenderGO = Instantiate(defenderPrefab.gameObject, spawnPos, Quaternion.identity);
                    newCitizen = defenderGO.GetComponent<DefenderUnit>();
                }
                break;
        }
        
        if (newCitizen != null)
        {
            newCitizen.name = $"{role}_{activeCitizens.Count + 1}";
            activeCitizens.Add(newCitizen);
            
            Debug.Log($"[CitizenManager] Spawned {role}: {newCitizen.name}");
            return newCitizen;
        }
        else
        {
            Debug.LogError($"[CitizenManager] Failed to spawn {role} - prefab missing?");
            return null;
        }
    }
    
    private void RemoveExcessCitizens(int count)
    {
        for (int i = 0; i < count && activeCitizens.Count > 0; i++)
        {
            // Remove from the end of the list
            CitizenBase citizenToRemove = activeCitizens[activeCitizens.Count - 1];
            activeCitizens.RemoveAt(activeCitizens.Count - 1);
            
            if (citizenToRemove != null)
            {
                Debug.Log($"[CitizenManager] Removing excess citizen: {citizenToRemove.name}");
                Destroy(citizenToRemove.gameObject);
            }
        }
    }
    
    private void ManageRoleDistribution()
    {
        if (activeCitizens.Count == 0) return;
        
        int totalCitizens = activeCitizens.Count;
        int targetWorkers = Mathf.RoundToInt(totalCitizens * workerRatio);
        int targetDefenders = totalCitizens - targetWorkers;
        
        int currentWorkers = CountCitizensByRole(CitizenRole.Worker);
        int currentDefenders = CountCitizensByRole(CitizenRole.Defender);
        
        // If distribution is significantly off, consider role changes
        // (This could be expanded to actually change citizen roles in the future)
        if (showDebugInfo && Time.frameCount % 300 == 0) // Log every 5 seconds
        {
            Debug.Log($"[CitizenManager] Role Distribution - Target: {targetWorkers}W/{targetDefenders}D, Current: {currentWorkers}W/{currentDefenders}D");
        }
    }
    
    private int CountCitizensByRole(CitizenRole role)
    {
        int count = 0;
        foreach (var citizen in activeCitizens)
        {
            if (citizen != null && citizen.role == role)
            {
                count++;
            }
        }
        return count;
    }
    
    private Vector2 GetSpawnPosition()
    {
        Vector2 basePos = spawnPoint != null ? (Vector2)spawnPoint.position : Vector2.zero;
        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
        return basePos + randomOffset;
    }
    
    // Public API
    public int GetActiveCitizenCount() => activeCitizens.Count;
    
    public int GetCitizenCount(CitizenRole role) => CountCitizensByRole(role);
    
    public CitizenBase[] GetAllCitizens() => activeCitizens.ToArray();
    
    public CitizenBase[] GetCitizensByRole(CitizenRole role)
    {
        List<CitizenBase> result = new();
        foreach (var citizen in activeCitizens)
        {
            if (citizen != null && citizen.role == role)
            {
                result.Add(citizen);
            }
        }
        return result.ToArray();
    }
    
    // Context menu for testing
    [ContextMenu("Debug: Check Prefabs")]
    public void DebugCheckPrefabs()
    {
        Debug.Log($"=== CitizenManager Debug ===");
        Debug.Log($"WorkerPrefab: {(workerPrefab != null ? workerPrefab.name : "NULL")}");
        Debug.Log($"DefenderPrefab: {(defenderPrefab != null ? defenderPrefab.name : "NULL")}");
        Debug.Log($"PeopleSystem: {(PeopleSystem.I != null ? "Found" : "NULL")}");
        if (PeopleSystem.I != null)
        {
            Debug.Log($"Population: {PeopleSystem.I.Population}");
        }
        Debug.Log($"Active Citizens: {activeCitizens.Count}");
        Debug.Log($"Spawn Point: {(spawnPoint != null ? spawnPoint.name : "NULL")}");
        
        LoadPrefabsIfNeeded();
    }
    
    [ContextMenu("Spawn Worker")]
    public void ForceSpawnWorker()
    {
        Debug.Log("Force spawning worker...");
        SpawnCitizen(CitizenRole.Worker);
    }
    
    [ContextMenu("Spawn Defender")]
    public void ForceSpawnDefender()
    {
        Debug.Log("Force spawning defender...");
        SpawnCitizen(CitizenRole.Defender);
    }
    
    [ContextMenu("Sync Citizens")]
    public void ForceSyncCitizens()
    {
        Debug.Log("Force syncing citizens...");
        SyncCitizensWithPopulation();
    }
    
    // Debug visualization
    void OnDrawGizmosSelected()
    {
        if (spawnPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(spawnPoint.position, spawnRadius);
        }
    }
    
    void OnGUI()
    {
        // Tạm thời disable để tránh lỗi
        return;
        
        /*
        if (!Application.isPlaying || Camera.main == null) return;
        if (!showDebugInfo) return;
        
        // Hiển thị thông tin citizen management
        GUILayout.BeginArea(new Rect(10, 10, 200, 150));
        GUILayout.Label(\"=== CITIZEN MANAGER ===");
        GUILayout.Label($\"Total Citizens: {GetActiveCitizenCount()}\");
        GUILayout.Label($\"Workers: {GetCitizenCount(CitizenRole.Worker)}\");
        GUILayout.Label($\"Defenders: {GetCitizenCount(CitizenRole.Defender)}\");
        
        if (GUILayout.Button(\"Spawn Worker\"))
        {
            // Tích hợp với WorkerSpawner nếu có
            Debug.Log(\"[CitizenManager] Spawn Worker button clicked\");
        }
        
        if (GUILayout.Button(\"Spawn Defender\"))
        {
            Debug.Log(\"[CitizenManager] Spawn Defender button clicked\");
        }
        GUILayout.EndArea();
        
        GUILayout.BeginArea(new Rect(10, 400, 300, 200));
        GUILayout.Label(\"=== CITIZEN MANAGER ===");
        
        if (PeopleSystem.I != null)
        {
            GUILayout.Label($\"Population: {PeopleSystem.I.Population}\");
            GUILayout.Label($\"Active Citizens: {activeCitizens.Count}\");
            GUILayout.Label($\"Workers: {CountCitizensByRole(CitizenRole.Worker)}\");
            GUILayout.Label($\"Defenders: {CountCitizensByRole(CitizenRole.Defender)}\");
            GUILayout.Label($\"Target Ratio: {workerRatio:P0} Workers\");
        }
        
        if (GUILayout.Button(\"Force Sync\"))
        {
            ForceSyncCitizens();
        }
        
        GUILayout.EndArea();
        */
    }
}