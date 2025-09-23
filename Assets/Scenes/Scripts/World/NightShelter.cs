using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NightShelter : MonoBehaviour
{
    public static NightShelter I;

    [Header("Main Shelter (all workers share)")]
    public Transform mainHouse;   // DropPoint

    [Header("Settings")]
    public float arriveDistance = 0.35f;
    public float maxReturnTimePerWorker = 4f;
    public float startDespawnDelay = 0.15f;

    [Header("Defense")]
    public Defender defenderPrefab;
    public Pathfinding pathfinding;
    public List<Transform> defenseSpots = new List<Transform>();
    private List<Defender> activeDefenders = new List<Defender>();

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

    // ================= NIGHT =================
    void OnNight()
    {
        isNight = true;

        if (nightRoutine != null) StopCoroutine(nightRoutine);
        nightRoutine = StartCoroutine(NightRoutine());

        if (showDebugInfo) Debug.Log("[NightShelter] 🌙 Night start!");
    }

    IEnumerator NightRoutine()
    {
        // 1. Gọi tất cả worker về nhà
        var workers = FindObjectsOfType<Worker>();
        foreach (var w in workers)
        {
            if (w != null)
            {
                w.StopWorkingAndGoHome();
                w.ForceGoTo(mainHouse.position);
            }
        }

        // 2. Chờ tất cả tới DropPoint hoặc timeout
        float deadline = Time.time + maxReturnTimePerWorker;
        while (Time.time < deadline)
        {
            bool allArrived = true;
            foreach (var w in workers)
            {
                if (w != null && !w.HasReachedHome)
                {
                    allArrived = false;
                    break;
                }
            }
            if (allArrived) break;
            yield return null;
        }

        yield return new WaitForSeconds(startDespawnDelay);

        // 3. Ẩn workers khi đã về nhà
        foreach (var w in workers)
        {
            if (w != null && w.HasReachedHome)
                w.gameObject.SetActive(false);
        }

        // 4. Spawn defenders từ nhà, chạy ra defenseSpot
        activeDefenders.Clear();
        int count = Mathf.Min(defenseSpots.Count, 4);
        for (int i = 0; i < count; i++)
        {
            var def = Instantiate(defenderPrefab, mainHouse.position, Quaternion.identity);
            def.Init(defenseSpots[i], pathfinding, mainHouse);
            activeDefenders.Add(def);

            yield return new WaitForSeconds(0.2f); // delay nhỏ cho từng con chạy ra
        }

        nightRoutine = null;
    }

    // ================= DAY =================
    void OnDay()
    {
        isNight = false;

        if (nightRoutine != null) { StopCoroutine(nightRoutine); nightRoutine = null; }

        if (showDebugInfo) Debug.Log("[NightShelter] 🌅 Day start → despawn defenders + respawn workers.");

        StartCoroutine(ReturnThenDespawnDefenders());

        // Respawn workers từ nhà
        var workers = FindObjectsOfType<Worker>(true); // include inactive
        foreach (var w in workers)
        {
            if (w != null)
            {
                w.transform.position = mainHouse.position; // xuất hiện lại ở nhà
                w.gameObject.SetActive(true);
                w.ReleaseFromHome();  // reset flag
            }
        }
    }

    IEnumerator ReturnThenDespawnDefenders()
    {
        foreach (var def in activeDefenders)
        {
            if (def != null) def.GoHome();
        }

        float deadline = Time.time + maxReturnTimePerWorker;
        while (Time.time < deadline)
        {
            bool allArrived = true;
            foreach (var def in activeDefenders)
            {
                if (def != null && !def.HasReachedHome())
                {
                    allArrived = false;
                    break;
                }
            }
            if (allArrived) break;
            yield return null;
        }

        yield return new WaitForSeconds(startDespawnDelay);

        foreach (var def in activeDefenders)
        {
            if (def != null) Destroy(def.gameObject);
        }
        activeDefenders.Clear();
    }

    // ================= Public API =================
    public bool IsNightTime() => isNight || forceShelterMode;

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
}
