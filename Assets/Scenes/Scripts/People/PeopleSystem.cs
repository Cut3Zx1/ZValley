using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PeopleSystem : MonoBehaviour
{
    public static PeopleSystem I;

    [Header("Start Values")]
    public int startPopulation = 4;
    public int startMaxPopulation = 6;

    [Header("Runtime (read-only)")]
    public int Population { get; private set; }
    public int MaxPopulation { get; private set; }
    public int Idle { get; private set; }

    [Header("Citizen Roles")]
    public int Workers { get; private set; }
    public int Defenders { get; private set; }

    public System.Action OnChanged;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;

        Population = Mathf.Max(0, startPopulation);
        MaxPopulation = Mathf.Max(Population, startMaxPopulation);
        Idle = Mathf.Clamp(Idle == 0 ? Population : Idle, 0, Population);

        Debug.Log($"[PeopleSystem] Initialized - Population: {Population}, MaxPopulation: {MaxPopulation}, Idle: {Idle}");
        OnChanged?.Invoke();
    }

    // ---------------- Housing ----------------
    public void AddHousing(int slots)
    {
        MaxPopulation += Mathf.Max(0, slots);
        ClampAll();
    }

    public void RemoveHousing(int slots)
    {
        MaxPopulation = Mathf.Max(0, MaxPopulation - Mathf.Max(0, slots));
        ClampAll();
    }

    // ---------------- Birth / Death ----------------
    public bool TryBirthOne()
    {
        if (Population >= MaxPopulation) return false;
        Population += 1;
        Idle += 1;
        ClampAll();
        return true;
    }

    public int TryAddPopulation(int v)
    {
        int added = 0;
        for (int i = 0; i < v; i++)
            if (TryBirthOne()) added++;
        return added;
    }

    public void KillOne()
    {
        if (Population <= 0) return;
        Population -= 1;
        Idle = Mathf.Min(Idle, Population);
        ClampAll();
    }

    // ---------------- Idle consume/release ----------------
    public bool TryUseIdle(int count = 1)
    {
        if (Idle < count) return false;
        Idle -= count;
        ClampAll();
        return true;
    }

    public void ReleaseIdle(int count = 1)
    {
        Idle = Mathf.Min(Idle + count, Population);
        ClampAll();
    }

    // Worker (legacy support)
    public bool RegisterWorker() => TryUseIdle(1);
    public void UnregisterWorker(bool died = false)
    {
        if (died) KillOne();
        else ReleaseIdle(1);
    }

    // ============= SIMPLE ROLE SYSTEM (no CitizenRole enum) =============

    public bool AddWorker()
    {
        if (!TryUseIdle(1)) return false;
        Workers++;
        ClampAll();
        return true;
    }

    public void RemoveWorker(bool died = false)
    {
        Workers = Mathf.Max(0, Workers - 1);
        if (died) KillOne();
        else ReleaseIdle(1);
        ClampAll();
    }

    public bool AddDefender()
    {
        if (!TryUseIdle(1)) return false;
        Defenders++;
        ClampAll();
        return true;
    }

    public void RemoveDefender(bool died = false)
    {
        Defenders = Mathf.Max(0, Defenders - 1);
        if (died) KillOne();
        else ReleaseIdle(1);
        ClampAll();
    }

    public int GetWorkers() => Workers;
    public int GetDefenders() => Defenders;

    public float GetWorkersPercentage()
    {
        if (Population <= 0) return 0f;
        return (float)Workers / Population;
    }

    public float GetDefendersPercentage()
    {
        if (Population <= 0) return 0f;
        return (float)Defenders / Population;
    }

    public (int workers, int defenders) GetOptimalDistribution()
    {
        int totalAssigned = Workers + Defenders;
        int optimalWorkers = Mathf.RoundToInt(totalAssigned * 0.7f);
        int optimalDefenders = totalAssigned - optimalWorkers;
        return (optimalWorkers, optimalDefenders);
    }

    // ---------------- Utils ----------------
    void ClampAll()
    {
        Population = Mathf.Clamp(Population, 0, MaxPopulation);

        int assignedRoles = Workers + Defenders;
        if (assignedRoles > Population)
        {
            float scale = (float)Population / assignedRoles;
            Workers = Mathf.FloorToInt(Workers * scale);
            Defenders = Mathf.FloorToInt(Defenders * scale);
        }

        Idle = Mathf.Max(0, Population - Workers - Defenders);

        OnChanged?.Invoke();
    }
}
