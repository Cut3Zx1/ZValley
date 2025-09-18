using System.Collections.Generic;
using UnityEngine;

public class WorkerSpawner : MonoBehaviour
{
    public static WorkerSpawner I;

    [Header("Prefab & Spawn")]
    [Tooltip("Kéo prefab Worker dạng GameObject vào đây (ưu tiên).")]
    public GameObject workerPrefabGO;

    [Tooltip("Hoặc kéo trực tiếp component Worker từ prefab (tuỳ bạn).")]
    public Worker workerPrefab; // optional, để tương thích

    [Tooltip("Điểm spawn chính (gợi ý: Warehouse/DropPoint). Nếu bỏ trống sẽ dùng transform của Spawner.")]
    public Transform spawnPoint;

    [Tooltip("Bán kính random quanh điểm spawn.")]
    public float spawnRadius = 0.6f;

    [Header("Khởi tạo (tuỳ chọn)")]
    public bool autoSpawnOnStart = false;
    public int startCount = 4;

    [Header("Debug")]
    public bool showDebugInfo = true;

    // runtime
    private readonly List<Worker> activeWorkers = new List<Worker>();
    private bool subscribed;

    // ======================= Unity lifecycle =======================
    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    void Start()
    {
        // chọn spawnPoint mặc định
        if (spawnPoint == null)
        {
            if (Warehouse.I != null && Warehouse.I.dropPoint != null)
            {
                spawnPoint = Warehouse.I.dropPoint;
                if (showDebugInfo) Debug.Log("[WorkerSpawner] spawnPoint = Warehouse.DropPoint");
            }
            else
            {
                spawnPoint = transform;
                if (showDebugInfo) Debug.Log("[WorkerSpawner] spawnPoint = Spawner.transform");
            }
        }

        // (Tuỳ) nghe sự kiện ngày mới – không spawn tự động ở đây để tránh double-spawn.
        if (DayNightCycle.I != null && !subscribed)
        {
            DayNightCycle.I.OnNewDay += OnNewDay_LogOnly;
            subscribed = true;
        }

        if (autoSpawnOnStart)
        {
            int target = (PeopleSystem.I != null) ? PeopleSystem.I.Population : startCount;
            SpawnBatch(target, spawnPoint);
        }
    }

    void OnDestroy()
    {
        if (DayNightCycle.I != null && subscribed)
            DayNightCycle.I.OnNewDay -= OnNewDay_LogOnly;
    }

    private void OnNewDay_LogOnly(int day)
    {
        if (showDebugInfo) Debug.Log($"[WorkerSpawner] (OnNewDay) Day={day}, active={GetActiveWorkerCount()} (NightShelter sẽ chủ động spawn).");
    }

    // ======================= Core helpers =======================
    private GameObject ResolveWorkerPrefabGO()
    {
        if (workerPrefabGO != null) return workerPrefabGO;
        if (workerPrefab != null) return workerPrefab.gameObject;
        return null;
    }

    private Vector2 GetSpawnPos(Transform at)
    {
        Vector2 basePos = (at != null) ? (Vector2)at.position : (Vector2)transform.position;
        return basePos + Random.insideUnitCircle * spawnRadius;
    }

    // ======================= Public API (mới) =======================
    /// <summary>Huỷ toàn bộ worker trong danh sách và trong scene (phòng sót).</summary>
    public void DespawnAllWorkersNow()
    {
        // huỷ những worker có track
        for (int i = activeWorkers.Count - 1; i >= 0; i--)
        {
            var w = activeWorkers[i];
            if (w != null) Destroy(w.gameObject);
        }
        activeWorkers.Clear();

        // phòng trường hợp có worker không nằm trong list (do load scene/bug khác)
        var leftovers = FindObjectsOfType<Worker>();
        foreach (var w in leftovers)
            if (w != null) Destroy(w.gameObject);

        if (showDebugInfo) Debug.Log("[WorkerSpawner] DespawnAllWorkersNow → tất cả worker đã bị huỷ.");
    }

    /// <summary>Spawn 1 worker tại điểm chỉ định.</summary>
    public Worker SpawnOne(Transform at = null)
    {
        var prefabGO = ResolveWorkerPrefabGO();
        if (prefabGO == null)
        {
            Debug.LogError("[WorkerSpawner] ❌ Chưa gán Worker Prefab! Kéo prefab vào 'workerPrefabGO' (khuyến nghị) hoặc 'workerPrefab'.");
            return null;
        }

        Vector2 pos = GetSpawnPos(at);
        var go = Instantiate(prefabGO, pos, Quaternion.identity);
        var w = go.GetComponent<Worker>();
        if (w != null)
        {
            activeWorkers.Add(w);
            if (showDebugInfo) Debug.Log($"[WorkerSpawner] +1 worker @ {pos} (tổng: {activeWorkers.Count})");
        }
        else
        {
            Debug.LogError("[WorkerSpawner] Prefab không có component Worker!");
            Destroy(go);
        }
        return w;
    }

    /// <summary>Spawn nhiều worker.</summary>
    public void SpawnBatch(int count, Transform at = null)
    {
        if (count <= 0) return;
        for (int i = 0; i < count; i++) SpawnOne(at);
        if (showDebugInfo) Debug.Log($"[WorkerSpawner] SpawnBatch x{count} tại {(at ? at.name : "Spawner")}");
    }

    /// <summary>Đảm bảo list luôn dọn rác (null) trước khi đếm.</summary>
    public int GetActiveWorkerCount()
    {
        activeWorkers.RemoveAll(w => w == null);
        return activeWorkers.Count;
    }

    /// <summary>Thêm lại worker bị “lạc list” (gọi từ nơi khác nếu cần).</summary>
    public void ValidateWorker(Worker w)
    {
        if (w != null && !activeWorkers.Contains(w)) activeWorkers.Add(w);
    }

    // ======================= Public API (tương thích cũ) =======================
    /// <summary>
    /// (COMPAT) API cũ: spawn đúng bằng targetCount.
    /// Xoá sạch trước để tránh double.
    /// </summary>
    public void SpawnWorkersForPopulation(int targetCount)
    {
        DespawnAllWorkersNow();
        Transform point = (spawnPoint != null) ? spawnPoint : transform;
        SpawnMorningBatch(targetCount, point);
    }

    /// <summary>
    /// (COMPAT) API cũ: spawn “buổi sáng” – thực chất gọi SpawnBatch.
    /// </summary>
    public void SpawnMorningBatch(int count, Transform at)
    {
        SpawnBatch(count, at);
    }

    // ======================= Gizmos =======================
    void OnDrawGizmosSelected()
    {
        var p = spawnPoint != null ? spawnPoint.position : transform.position;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(p, spawnRadius);
    }
}
