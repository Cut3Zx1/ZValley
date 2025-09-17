using UnityEngine;
using System.Collections.Generic;

public class NightShelter : MonoBehaviour
{
    public static NightShelter I;

    [Header("Main Shelter (all workers share this)")]
    public Transform mainHouse; // Gán trong Inspector

    [Header("Debug")]
    public bool showDebugInfo = true;
    public bool forceShelterMode = false; // ép test ban đêm

    private List<Worker> allWorkers = new List<Worker>();
    private Dictionary<Worker, Transform> citizenShelters = new Dictionary<Worker, Transform>();
    private bool isNightTime = false;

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
        SubscribeToDayNightCycle();
        RefreshCitizenList();
    }

    void OnDestroy()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart -= OnDayStarted;
            DayNightCycle.I.OnNightStart -= OnNightStarted;
        }
    }

    void Update()
    {
        if (Time.time % 5f < Time.deltaTime)
        {
            RefreshCitizenList();
        }

        if (isNightTime || forceShelterMode)
        {
            HandleNightShelter();
        }
    }

    private void SubscribeToDayNightCycle()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart += OnDayStarted;
            DayNightCycle.I.OnNightStart += OnNightStarted;
            isNightTime = DayNightCycle.I.isNight;
        }
    }

    private void OnDayStarted()
    {
        isNightTime = false;
        Debug.Log("[NightShelter] 🌅 Day started - Workers leave house");
        ReleaseCitizensFromShelter();
    }

    private void OnNightStarted()
    {
        isNightTime = true;
        Debug.Log("[NightShelter] 🌙 Night started - Workers go to shelter");
        ForceCitizensToShelter();
    }

    private void RefreshCitizenList()
    {
        Worker[] workers = FindObjectsOfType<Worker>();
        allWorkers.Clear();
        allWorkers.AddRange(workers);

        if (showDebugInfo)
            Debug.Log($"[NightShelter] Found {allWorkers.Count} workers");
    }

    private void ForceCitizensToShelter()
    {
        if (mainHouse == null)
        {
            Debug.LogError("[NightShelter] Main house not assigned!");
            return;
        }

        foreach (var worker in allWorkers)
        {
            if (worker == null) continue;

            citizenShelters[worker] = mainHouse;

            worker.transform.position = mainHouse.position;
            worker.gameObject.SetActive(false);

            if (showDebugInfo)
                Debug.Log($"[NightShelter] {worker.name} sheltered in {mainHouse.name}");
        }
    }

    private void ReleaseCitizensFromShelter()
    {
        if (mainHouse == null) return;

        foreach (var kvp in citizenShelters)
        {
            Worker worker = kvp.Key;
            if (worker == null) continue;

            worker.transform.position = mainHouse.position + Vector3.up * 0.5f;
            worker.gameObject.SetActive(true);

            if (showDebugInfo)
                Debug.Log($"[NightShelter] {worker.name} released at {worker.transform.position}");
        }

        citizenShelters.Clear();
    }

    private void HandleNightShelter()
    {
        // do worker đã SetActive(false) nên không cần ép về
    }

    // === PUBLIC API (giữ nguyên để các script khác gọi được) ===
    public void ForceNightShelter()
    {
        forceShelterMode = true;
        ForceCitizensToShelter();
    }

    public void ForceReleaseShelter()
    {
        forceShelterMode = false;
        ReleaseCitizensFromShelter();
    }

    public void ForceShelterCitizens()
    {
        ForceNightShelter();
    }

    public bool IsNightTime()
    {
        return isNightTime || forceShelterMode;
    }

    public int GetShelteredCitizenCount()
    {
        return citizenShelters.Count;
    }

    public Transform GetCitizenShelter(Worker worker)
    {
        return citizenShelters.ContainsKey(worker) ? citizenShelters[worker] : null;
    }
    private void HideWorker(Worker worker)
    {
        if (worker == null) return;

        // Disable script
        worker.enabled = false;

        // Disable sprite renderer để biến mất
        var sr = worker.GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        // Disable collider để không va chạm
        var col = worker.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }

    private void ShowWorker(Worker worker, Transform doorPoint)
    {
        if (worker == null) return;

        // Bật script lại
        worker.enabled = true;

        // Bật sprite renderer
        var sr = worker.GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = true;

        // Bật collider
        var col = worker.GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        // Spawn lại ngay cửa nhà
        if (doorPoint != null)
            worker.transform.position = doorPoint.position;
    }

}
