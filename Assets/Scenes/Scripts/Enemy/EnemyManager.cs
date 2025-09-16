using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager I;
    
    [Header("Enemy Management")]
    public List<BaseEnemy> allEnemies = new List<BaseEnemy>();
    public int totalEnemiesSpawned = 0;
    public int totalEnemiesKilled = 0;
    
    [Header("Debug Info")]
    public bool showDebugInfo = true;
    public KeyCode forceSpawnKey = KeyCode.E;
    public KeyCode killAllEnemiesKey = KeyCode.K;
    
    private EnemySpawner[] spawners;
    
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
        spawners = FindObjectsOfType<EnemySpawner>();
        Debug.Log($"EnemyManager found {spawners.Length} spawners");
    }
    
    void Update()
    {
        // Dọn dẹp danh sách enemies đã chết
        allEnemies.RemoveAll(enemy => enemy == null);
        
        // Debug controls
        if (Input.GetKeyDown(forceSpawnKey))
        {
            ForceSpawnEnemy();
        }
        
        if (Input.GetKeyDown(killAllEnemiesKey))
        {
            KillAllEnemies();
        }
    }
    
    public void RegisterEnemy(BaseEnemy enemy)
    {
        if (!allEnemies.Contains(enemy))
        {
            allEnemies.Add(enemy);
            enemy.OnDeath += OnEnemyDied;
            totalEnemiesSpawned++;
            
            if (showDebugInfo)
                Debug.Log($"Enemy registered: {enemy.name}. Total active: {allEnemies.Count}");
        }
    }
    
    void OnEnemyDied(BaseEnemy enemy)
    {
        if (allEnemies.Contains(enemy))
        {
            allEnemies.Remove(enemy);
            totalEnemiesKilled++;
            
            if (showDebugInfo)
                Debug.Log($"Enemy died: {enemy.name}. Total killed: {totalEnemiesKilled}");
        }
    }
    
    void ForceSpawnEnemy()
    {
        if (spawners.Length > 0)
        {
            EnemySpawner randomSpawner = spawners[Random.Range(0, spawners.Length)];
            randomSpawner.ForceSpawn();
            Debug.Log("Force spawned enemy!");
        }
        else
        {
            Debug.LogWarning("No spawners found!");
        }
    }
    
    void KillAllEnemies()
    {
        int killedCount = 0;
        foreach (BaseEnemy enemy in allEnemies.ToArray())
        {
            if (enemy != null)
            {
                enemy.TakeDamage(999);
                killedCount++;
            }
        }
        Debug.Log($"Killed {killedCount} enemies!");
    }
    
    // API Methods for other systems
    public int GetActiveEnemyCount()
    {
        return allEnemies.Count;
    }
    
    public BaseEnemy GetNearestEnemy(Vector2 position, float maxDistance = float.MaxValue)
    {
        BaseEnemy nearest = null;
        float nearestDistance = maxDistance;
        
        foreach (BaseEnemy enemy in allEnemies)
        {
            if (enemy == null || enemy.IsDead) continue;
            
            float distance = Vector2.Distance(position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearest = enemy;
                nearestDistance = distance;
            }
        }
        
        return nearest;
    }
    
    void OnGUI()
    {
        if (!showDebugInfo) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label("=== ENEMY SYSTEM DEBUG ===");
        GUILayout.Label($"Active Enemies: {allEnemies.Count}");
        GUILayout.Label($"Total Spawned: {totalEnemiesSpawned}");
        GUILayout.Label($"Total Killed: {totalEnemiesKilled}");
        GUILayout.Label($"Spawners: {spawners.Length}");
        GUILayout.Space(10);
        GUILayout.Label($"Press {forceSpawnKey} to force spawn");
        GUILayout.Label($"Press {killAllEnemiesKey} to kill all enemies");
        
        if (GUILayout.Button("Force Spawn Enemy"))
        {
            ForceSpawnEnemy();
        }
        
        if (GUILayout.Button("Kill All Enemies"))
        {
            KillAllEnemies();
        }
        
        GUILayout.EndArea();
    }
}