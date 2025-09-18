using UnityEngine;
using System.Collections;

public class NightShelter : MonoBehaviour
{
    public static NightShelter I;

    [Header("Main Shelter (all workers share)")]
    public Transform mainHouse;                 // Kéo Warehouse.DropPoint

    [Header("Settings")]
    public float arriveDistance = 0.35f;
    public float maxReturnTimePerWorker = 4f;
    public float startDespawnDelay = 0.15f;

    [Header("Debug")]
    public bool showDebugInfo = true;
    public bool forceShelterMode = false;

    bool isNight;
    Coroutine nightRoutine;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    void Start()
    {
        if (mainHouse == null && Warehouse.I && Warehouse.I.dropPoint)
            mainHouse = Warehouse.I.dropPoint;

        if (DayNightCycle.I != null)
        {
            isNight = DayNightCycle.I.isNight;
            DayNightCycle.I.OnNightStart += OnNight;
            DayNightCycle.I.OnDayStart += OnDay;
        }
    }

    void OnDestroy()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnNightStart -= OnNight;
            DayNightCycle.I.OnDayStart -= OnDay;
        }
    }

    // =============== Night / Day ===============

    void OnNight()
    {
        isNight = true;
        if (nightRoutine != null) StopCoroutine(nightRoutine);
        nightRoutine = StartCoroutine(ReturnThenDespawnAll());

        if (showDebugInfo) Debug.Log("[NightShelter] 🌙 Night start → workers run to house then despawn.");
    }

    void OnDay()
    {
        if (nightRoutine != null) { StopCoroutine(nightRoutine); nightRoutine = null; }

        isNight = false;
        if (showDebugInfo) Debug.Log("[NightShelter] 🌅 Day start → respawn workers.");

        int target = PeopleSystem.I ? PeopleSystem.I.Population : 0;
        if (target <= 0 || WorkerSpawner.I == null) return;

        // Chọn điểm spawn
        Transform point = WorkerSpawner.I.spawnPoint != null
            ? WorkerSpawner.I.spawnPoint
            : (mainHouse != null ? mainHouse : transform);

        // Vì SpawnBatch bản hiện tại không có tham số exact,
        // ta tạm set spawnRadius = 0 để spawn đúng tại DropPoint
        float oldRadius = WorkerSpawner.I.spawnRadius;
        WorkerSpawner.I.spawnRadius = 0f;
        WorkerSpawner.I.SpawnBatch(target, point);
        WorkerSpawner.I.spawnRadius = oldRadius;
    }

    IEnumerator ReturnThenDespawnAll()
    {
        if (mainHouse == null)
        {
            if (Warehouse.I && Warehouse.I.dropPoint) mainHouse = Warehouse.I.dropPoint;
            if (mainHouse == null) mainHouse = transform;
        }

        var workers = FindObjectsOfType<Worker>();
        if (workers.Length == 0) yield break;

        // Ra lệnh từng worker chạy về cửa
        foreach (var w in workers)
        {
            if (w == null) continue;
            w.StopWorkingAndGoHome();
            w.ForceGoTo(mainHouse.position);
        }

        // Chờ tất cả tới cửa (hoặc timeout)
        float deadline = Time.time + maxReturnTimePerWorker;
        while (Time.time < deadline)
        {
            bool allArrived = true;
            foreach (var w in workers)
            {
                if (w == null) continue;
                if (Vector2.Distance(w.transform.position, mainHouse.position) > arriveDistance)
                {
                    allArrived = false;
                    break;
                }
            }
            if (allArrived) break;
            yield return null;
        }

        yield return new WaitForSeconds(startDespawnDelay);

        // Chỉ despawn khi vẫn là đêm
        if (isNight && WorkerSpawner.I != null)
            WorkerSpawner.I.DespawnAllWorkersNow();

        nightRoutine = null;
    }

    // =============== Public API (UI/Debug) ===============

    public bool IsNightTime() => isNight || forceShelterMode;

    public int GetShelteredCitizenCount()
    {
        return PeopleSystem.I ? PeopleSystem.I.Population : 0;
    }

    [ContextMenu("Force Night Shelter")]
    public void ForceNightShelter()
    {
        forceShelterMode = true;
        OnNight();
    }

    [ContextMenu("Release from Shelter")]
    public void ForceReleaseShelter()
    {
        forceShelterMode = false;
        OnDay();
    }

    public void ForceShelterCitizens() => ForceNightShelter();
    public void ForceReleaseCitizens() => ForceReleaseShelter();
}
