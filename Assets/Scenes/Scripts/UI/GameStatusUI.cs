using UnityEngine;

public class GameStatusUI : MonoBehaviour
{
    public bool showUI = true;
    private Rect statusRect;
    private GUIStyle labelStyle;
    private GUIStyle buttonStyle;
    
    void Start()
    {
        // Đặt vị trí ở góc phải trên
        statusRect = new Rect(Screen.width - 300, 10, 290, 400);
    }
    
    void OnGUI()
    {
        if (!showUI) return;
        
        // Tạo style nếu chưa có
        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = 12;
            labelStyle.normal.textColor = Color.white;
        }
        
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 10;
        }
        
        // Tạo window status
        statusRect = GUI.Window(0, statusRect, StatusWindow, "Z-Valley Status");
    }
    
    void StatusWindow(int windowID)
    {
        GUILayout.BeginVertical();
        
        // Thông tin cơ bản
        if (DayNightCycle.I != null)
        {
            GUILayout.Label($"Day: {DayNightCycle.I.currentDay}", labelStyle);
            GUILayout.Label($"Time: {DayNightCycle.I.currentTime:F1}", labelStyle);
            GUILayout.Label($"Phase: {(DayNightCycle.I.isNight ? "NIGHT" : "DAY")}", labelStyle);
            GUILayout.Label($"Fast Time: {DayNightCycle.I.fastTime}", labelStyle);
        }
        
        if (PeopleSystem.I != null)
        {
            GUILayout.Label($"Population: {PeopleSystem.I.Population}", labelStyle);
            GUILayout.Label($"Workers: {PeopleSystem.I.Workers}", labelStyle);
            GUILayout.Label($"Defenders: {PeopleSystem.I.Defenders}", labelStyle);
            GUILayout.Label($"Idle: {PeopleSystem.I.Idle}", labelStyle);
        }
        
        if (ResourceSystem.I != null)
        {
            GUILayout.Label("Resources:", labelStyle);
            foreach (var entry in ResourceSystem.I.stock)
            {
                if (entry.type != null)
                {
                    GUILayout.Label($"  {entry.type.id}: {entry.amount}", labelStyle);
                }
            }
        }
        
        GUILayout.Space(10);
        
        // Các nút điều khiển
        if (GUILayout.Button("Toggle Fast Time", buttonStyle))
        {
            if (DayNightCycle.I != null)
            {
                DayNightCycle.I.fastTime = !DayNightCycle.I.fastTime;
                Debug.Log($"Fast time toggled: {DayNightCycle.I.fastTime}");
            }
        }
        
        if (GUILayout.Button("Spawn Worker", buttonStyle))
        {
            if (WorkerSpawner.I != null)
            {
                // Tăng population trước, rồi WorkerSpawner sẽ tự spawn worker
                if (PeopleSystem.I != null)
                {
                    if (PeopleSystem.I.TryBirthOne())
                    {
                        Debug.Log("Population increased, worker should spawn automatically");
                    }
                    else
                    {
                        Debug.LogWarning("Cannot increase population - at max capacity");
                    }
                }
            }
        }
        
        if (GUILayout.Button("Force Night Shelter", buttonStyle))
        {
            if (NightShelter.I != null)
            {
                NightShelter.I.ForceShelterCitizens();
                Debug.Log("Force night shelter activated");
            }
        }
        
        if (GUILayout.Button("Release Shelter", buttonStyle))
        {
            if (NightShelter.I != null)
            {
                NightShelter.I.ForceReleaseShelter();
                Debug.Log("Citizens released from shelter");
            }
        }
        
        if (GUILayout.Button("Force Active Workers", buttonStyle))
        {
            ForceActiveAllWorkers();
        }
        
        if (GUILayout.Button("Spawn Trees", buttonStyle))
        {
            SpawnTrees();
        }
        
        if (GUILayout.Button("Debug Info", buttonStyle))
        {
            PrintDebugInfo();
        }
        
        GUILayout.EndVertical();
        
        // Cho phép kéo window
        GUI.DragWindow();
    }
    
    void ForceActiveAllWorkers()
    {
        var workers = FindObjectsOfType<Worker>();
        int activated = 0;
        
        foreach (var worker in workers)
        {
            if (worker != null)
            {
                worker.gameObject.SetActive(true);
                worker.enabled = true;
                activated++;
            }
        }
        
        Debug.Log($"Force activated {activated} workers");
    }
    
    void SpawnTrees()
    {
        // Tìm và spawn trees trực tiếp
        GameObject treePrefab = FindTreePrefab();
        if (treePrefab != null)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector2 spawnPos = GetRandomSpawnPosition();
                Instantiate(treePrefab, spawnPos, Quaternion.identity);
            }
            Debug.Log("Spawned 5 trees manually");
        }
        else
        {
            Debug.LogWarning("No tree prefab found in Resources folder");
        }
    }
    
    GameObject FindTreePrefab()
    {
        // Tìm tree prefab trong Resources hoặc scene
        GameObject treePrefab = Resources.Load<GameObject>("TreeNode");
        if (treePrefab == null)
        {
            treePrefab = Resources.Load<GameObject>("Tree");
        }
        if (treePrefab == null)
        {
            // Fallback: tìm tree đã có trong scene và dùng làm prefab
            var existingTree = FindObjectOfType<ResourceNode>();
            if (existingTree != null)
            {
                return existingTree.gameObject;
            }
        }
        return treePrefab;
    }
    
    Vector2 GetRandomSpawnPosition()
    {
        // Spawn xung quanh camera hoặc tâm màn hình
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 center = cam.transform.position;
            return (Vector2)center + Random.insideUnitCircle * 10f;
        }
        return Random.insideUnitCircle * 10f;
    }
    
    void PrintDebugInfo()
    {
        Debug.Log("=== GAME DEBUG INFO ===");
        
        var workers = FindObjectsOfType<Worker>();
        Debug.Log($"Total Workers Found: {workers.Length}");
        
        foreach (var worker in workers)
        {
            if (worker != null)
            {
                Debug.Log($"Worker {worker.name}: Active={worker.gameObject.activeInHierarchy}, Enabled={worker.enabled}");
            }
        }
        
        var nodes = FindObjectsOfType<ResourceNode>();
        Debug.Log($"Total Resource Nodes: {nodes.Length}");
        
        foreach (var node in nodes)
        {
            if (node != null)
            {
                Debug.Log($"Node {node.name}: Active={node.gameObject.activeInHierarchy}, Depleted={node.Depleted}");
            }
        }
        
        Debug.Log("=== END DEBUG INFO ===");
    }
}