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
    public System.Action<CitizenRole> OnRoleChanged;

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
    /// <summary>Thử tăng 1 dân (nếu còn chỗ). Trả về true nếu tăng được.</summary>
    public bool TryBirthOne()
    {
        if (Population >= MaxPopulation) return false;
        Population += 1;
        Idle += 1;
        ClampAll();
        return true;
    }

    /// <summary>API tương thích cũ: tăng thêm v người (đến khi full).</summary>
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

    // Helper cho Worker (legacy support)
    public bool RegisterWorker() => TryUseIdle(1);
    public void UnregisterWorker(bool died = false)
    {
        if (died) KillOne();
        else ReleaseIdle(1);
    }
    
    // ============= NEW CITIZEN ROLE SYSTEM =============
    
    /// <summary>Register a new citizen with specific role</summary>
    public bool RegisterCitizen(CitizenRole role)
    {
        if (!TryUseIdle(1)) return false;
        
        switch (role)
        {
            case CitizenRole.Worker:
                Workers++;
                break;
            case CitizenRole.Defender:
                Defenders++;
                break;
        }
        
        OnRoleChanged?.Invoke(role);
        ClampAll();
        return true;
    }
    
    /// <summary>Unregister a citizen with specific role</summary>
    public void UnregisterCitizen(CitizenRole role, bool died = false)
    {
        switch (role)
        {
            case CitizenRole.Worker:
                Workers = Mathf.Max(0, Workers - 1);
                break;
            case CitizenRole.Defender:
                Defenders = Mathf.Max(0, Defenders - 1);
                break;
        }
        
        if (died) KillOne();
        else ReleaseIdle(1);
        
        OnRoleChanged?.Invoke(role);
        ClampAll();
    }
    
    /// <summary>Change a citizen's role from one to another</summary>
    public bool ChangeRole(CitizenRole from, CitizenRole to)
    {
        if (from == to) return true;
        
        // Check if we have anyone in the 'from' role
        int fromCount = GetRoleCount(from);
        if (fromCount <= 0) return false;
        
        // Update counts
        switch (from)
        {
            case CitizenRole.Worker: Workers--; break;
            case CitizenRole.Defender: Defenders--; break;
        }
        
        switch (to)
        {
            case CitizenRole.Worker: Workers++; break;
            case CitizenRole.Defender: Defenders++; break;
        }
        
        OnRoleChanged?.Invoke(from);
        OnRoleChanged?.Invoke(to);
        ClampAll();
        return true;
    }
    
    /// <summary>Get count of citizens in a specific role</summary>
    public int GetRoleCount(CitizenRole role)
    {
        return role switch
        {
            CitizenRole.Worker => Workers,
            CitizenRole.Defender => Defenders,
            _ => 0
        };
    }
    
    /// <summary>Get percentage of population in a specific role</summary>
    public float GetRolePercentage(CitizenRole role)
    {
        if (Population <= 0) return 0f;
        return (float)GetRoleCount(role) / Population;
    }
    
    /// <summary>Check if we can afford to assign more citizens to a role</summary>
    public bool CanAssignToRole(CitizenRole role)
    {
        return Idle > 0;
    }
    
    /// <summary>Get optimal role distribution for current population</summary>
    public (int workers, int defenders) GetOptimalDistribution()
    {
        // Simple algorithm: 70% workers, 30% defenders
        int totalAssigned = Workers + Defenders;
        int optimalWorkers = Mathf.RoundToInt(totalAssigned * 0.7f);
        int optimalDefenders = totalAssigned - optimalWorkers;
        
        return (optimalWorkers, optimalDefenders);
    }

    // ---------------- Utils ----------------
    void ClampAll()
    {
        Population = Mathf.Clamp(Population, 0, MaxPopulation);
        
        // Ensure role counts don't exceed population
        int assignedRoles = Workers + Defenders;
        if (assignedRoles > Population)
        {
            // Reduce roles proportionally
            float scale = (float)Population / assignedRoles;
            Workers = Mathf.FloorToInt(Workers * scale);
            Defenders = Mathf.FloorToInt(Defenders * scale);
        }
        
        // Idle = Population - assigned roles
        Idle = Mathf.Max(0, Population - Workers - Defenders);
        
        OnChanged?.Invoke();
    }
}
