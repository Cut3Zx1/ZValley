using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings - SPAWN LIÊN TỤC!")]
    public GameObject[] enemyPrefabs;
    public float spawnInterval = 5f; // 5 giây spawn 1 con!
    public int maxEnemies = 10; // Tăng lên 10 enemies
    public float spawnRadius = 6f;
    
    [Header("NIGHT SPAWNING - CHỈ SPAWN VÀO BAN ĐÊM!")]
    public bool onlySpawnAtNight = true; // CHỈ spawn ban đêm
    public bool spawnBasedOnResources = false; // Tắt hoàn toàn
    public int minResourcesForSpawn = 0; // Set = 0
    public bool spawnBasedOnWorkers = false; // Tắt hoàn toàn
    public int minWorkersForSpawn = 0; // Set = 0

    [Header("Spawn Areas")]
    public Transform[] spawnPoints;
    public float spawnPointRadius = 2f;

    private List<BaseEnemy> activeEnemies = new List<BaseEnemy>();
    private float lastSpawnTime;

    void Start()
    {
        lastSpawnTime = Time.time;
        Debug.Log("[EnemySpawner] 🚀 NIGHT SPAWNER STARTED - Chỉ spawn vào ban đêm!");
        
        // Đăng ký events ngày/đêm
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart += OnDayStarted;
            DayNightCycle.I.OnNightStart += OnNightStarted;
            Debug.Log("[EnemySpawner] Subscribed to day/night events");
        }
        
        StartCoroutine(SpawnLoop());
    }

    void Update()
    {
        // Debug trước khi cleanup
        int beforeClean = activeEnemies.Count;
        
        // Dọn dẹp danh sách enemies đã chết
        activeEnemies.RemoveAll(enemy => enemy == null);
        
        // Debug sau cleanup
        int afterClean = activeEnemies.Count;
        if (beforeClean != afterClean)
        {
            Debug.Log($"[EnemySpawner] 💀 Cleaned up {beforeClean - afterClean} dead enemies. Active: {afterClean}");
        }
        
        // Debug keys
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("[EnemySpawner] Player force spawn (E key)!");
            ForceSpawn();
        }
        
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("[EnemySpawner] Player kill all enemies (K key)!");
            ClearAllEnemies();
        }
        
        // Debug info mỗi 3 giây
        if (Time.time % 3f < Time.deltaTime)
        {
            Debug.Log($"[EnemySpawner] 📊 Status: {activeEnemies.Count}/{maxEnemies} enemies active");
        }
    }

    IEnumerator SpawnLoop()
    {
        Debug.Log($"[EnemySpawner] Started spawn loop. Interval: {spawnInterval}s");
        
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            
            Debug.Log($"[EnemySpawner] 🔄 Spawn check... Active: {activeEnemies.Count}/{maxEnemies}");
            
            if (ShouldSpawn())
            {
                SpawnEnemy();
            }
        }
    }

    bool ShouldSpawn()
    {
        // KIỂM TRA NGÀY/ĐÊM TRƯỜC TIÊN!
        if (onlySpawnAtNight && DayNightCycle.I != null)
        {
            if (!DayNightCycle.I.isNight)
            {
                Debug.Log($"[EnemySpawner] 🌅 Không spawn: Đang ban ngày! Enemies chỉ xuất hiện ban đêm.");
                return false;
            }
        }
        
        // KIỂM TRA MAX ENEMIES
        if (activeEnemies.Count >= maxEnemies)
        {
            Debug.Log($"[EnemySpawner] ⚠️ Chỉ dừng vì đã đạt max ({activeEnemies.Count}/{maxEnemies})");
            return false;
        }

        // TẤT CẢ ĐIỀU KIỆN OK - SPAWN!
        Debug.Log($"[EnemySpawner] ✅ 🌙 NIGHT SPAWN! Active: {activeEnemies.Count}/{maxEnemies}");
        return true;
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("[EnemySpawner] Không có enemy prefabs để spawn!");
            return;
        }

        Vector2 spawnPosition = GetSpawnPosition();
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        
        Debug.Log($"[EnemySpawner] 🏠 Đang spawn {enemyPrefab.name} tại {spawnPosition}. Current active: {activeEnemies.Count}/{maxEnemies}");
        
        GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        
        // Kiểm tra các components
        BaseEnemy enemy = spawnedEnemy.GetComponent<BaseEnemy>();
        Rigidbody2D rb = spawnedEnemy.GetComponent<Rigidbody2D>();
        Collider2D col = spawnedEnemy.GetComponent<Collider2D>();
        
        Debug.Log($"[EnemySpawner] 🔍 Components check: BaseEnemy={enemy != null}, Rigidbody2D={rb != null}, Collider2D={col != null}");
        
        if (enemy != null)
        {
            activeEnemies.Add(enemy);
            enemy.OnDeath += OnEnemyDied;
            
            Debug.Log($"[EnemySpawner] ✅ Successfully spawned {enemy.name}! Total active: {activeEnemies.Count}");
            Debug.Log($"[EnemySpawner] 📍 Enemy position: {spawnedEnemy.transform.position}");
        }
        else
        {
            Debug.LogError($"[EnemySpawner] ❌ CRITICAL: Prefab {enemyPrefab.name} không có BaseEnemy component! Hủy prefab.");
            Destroy(spawnedEnemy);
        }
    }

    Vector2 GetSpawnPosition()
    {
        // Nếu có spawn points được định trước
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Transform randomSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Vector2 offset = Random.insideUnitCircle * spawnPointRadius;
            return (Vector2)randomSpawnPoint.position + offset;
        }

        // Ngược lại spawn quanh spawner
        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
        return (Vector2)transform.position + randomOffset;
    }

    void OnEnemyDied(BaseEnemy enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
            Debug.Log($"Enemy {enemy.name} đã chết. Còn lại: {activeEnemies.Count}");
        }
    }

    // Các methods để control spawner từ code khác
    public void SetSpawnRate(float newInterval)
    {
        spawnInterval = newInterval;
    }

    public void SetMaxEnemies(int max)
    {
        maxEnemies = max;
    }

    public void ForceSpawn()
    {
        if (enemyPrefabs.Length > 0)
        {
            SpawnEnemy();
        }
    }

    public void ClearAllEnemies()
    {
        foreach (BaseEnemy enemy in activeEnemies)
        {
            if (enemy != null)
                Destroy(enemy.gameObject);
        }
        activeEnemies.Clear();
    }

    // Day/Night Event Handlers
    void OnDayStarted()
    {
        Debug.Log($"[EnemySpawner] ☀️ Day started - Clearing all enemies! ({activeEnemies.Count} enemies)");
        
        // Tùy chọn: Kill all enemies khi sang ngày
        foreach (BaseEnemy enemy in activeEnemies.ToArray())
        {
            if (enemy != null)
            {
                enemy.TakeDamage(999); // Kill enemy
            }
        }
    }
    
    void OnNightStarted()
    {
        Debug.Log($"[EnemySpawner] 🌙 Night started - Enemies will spawn!");
        
        // Spawn ngay 1 enemy để bắt đầu đêm
        if (enemyPrefabs.Length > 0 && activeEnemies.Count < maxEnemies)
        {
            Invoke("ForceSpawn", 2f);
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe events
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart -= OnDayStarted;
            DayNightCycle.I.OnNightStart -= OnNightStarted;
        }
    }

    void OnDrawGizmosSelected()
    {
        // Hiển thị spawn radius
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);

        // Hiển thị spawn points
        if (spawnPoints != null)
        {
            Gizmos.color = Color.green;
            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireSphere(point.position, spawnPointRadius);
                }
            }
        }
    }
}