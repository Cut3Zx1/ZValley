using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings - SPAWN LIÊN TỤC!")]
    public GameObject[] enemyPrefabs;
    public float spawnInterval = 5f;
    public int maxEnemies = 10;
    public float spawnRadius = 6f;

    [Header("NIGHT SPAWNING - CHỈ SPAWN VÀO BAN ĐÊM!")]
    public bool onlySpawnAtNight = true;
    public bool spawnBasedOnResources = false;
    public int minResourcesForSpawn = 0;
    public bool spawnBasedOnWorkers = false;
    public int minWorkersForSpawn = 0;

    [Header("Spawn Areas")]
    public Transform[] spawnPoints;
    public float spawnPointRadius = 2f;

    private List<GameObject> activeEnemies = new List<GameObject>();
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
        int beforeClean = activeEnemies.Count;
        activeEnemies.RemoveAll(enemy => enemy == null);
        int afterClean = activeEnemies.Count;

        if (beforeClean != afterClean)
        {
            Debug.Log($"[EnemySpawner] 💀 Cleaned up {beforeClean - afterClean} dead enemies. Active: {afterClean}");
        }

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
        if (onlySpawnAtNight && DayNightCycle.I != null)
        {
            if (!DayNightCycle.I.isNight)
            {
                Debug.Log($"[EnemySpawner] 🌅 Không spawn: Đang ban ngày!");
                return false;
            }
        }

        if (activeEnemies.Count >= maxEnemies)
        {
            Debug.Log($"[EnemySpawner] ⚠️ Đạt max ({activeEnemies.Count}/{maxEnemies})");
            return false;
        }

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

        Debug.Log($"[EnemySpawner] 🏠 Spawn {enemyPrefab.name} tại {spawnPosition}");

        GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        if (spawnedEnemy != null)
        {
            activeEnemies.Add(spawnedEnemy);
            Debug.Log($"[EnemySpawner] ✅ Spawn thành công {spawnedEnemy.name}. Active: {activeEnemies.Count}");

            // Gán target nếu enemy có script GoblinEnemy
            GoblinEnemy goblin = spawnedEnemy.GetComponent<GoblinEnemy>();
            if (goblin != null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    goblin.SetTarget(player.transform);
                }
            }
        }
    }

    Vector2 GetSpawnPosition()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Transform randomSpawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Vector2 offset = Random.insideUnitCircle * spawnPointRadius;
            return (Vector2)randomSpawnPoint.position + offset;
        }

        Vector2 randomOffset = Random.insideUnitCircle * spawnRadius;
        return (Vector2)transform.position + randomOffset;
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
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }
        activeEnemies.Clear();
    }

    void OnDayStarted()
    {
        Debug.Log($"[EnemySpawner] ☀️ Day started - Clearing all enemies! ({activeEnemies.Count})");

        foreach (GameObject enemy in activeEnemies.ToArray())
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        activeEnemies.Clear();
    }

    void OnNightStarted()
    {
        Debug.Log($"[EnemySpawner] 🌙 Night started - Enemies will spawn!");
        if (enemyPrefabs.Length > 0 && activeEnemies.Count < maxEnemies)
        {
            Invoke("ForceSpawn", 2f);
        }
    }

    void OnDestroy()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart -= OnDayStarted;
            DayNightCycle.I.OnNightStart -= OnNightStarted;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);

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
