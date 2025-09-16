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

    public System.Action OnChanged;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;

        Population = Mathf.Max(0, startPopulation);
        MaxPopulation = Mathf.Max(Population, startMaxPopulation);
        Idle = Mathf.Clamp(Idle == 0 ? Population : Idle, 0, Population);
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

    // Helper cho Worker
    public bool RegisterWorker() => TryUseIdle(1);
    public void UnregisterWorker(bool died = false)
    {
        if (died) KillOne();
        else ReleaseIdle(1);
    }

    // ---------------- Utils ----------------
    void ClampAll()
    {
        Population = Mathf.Clamp(Population, 0, MaxPopulation);
        Idle = Mathf.Clamp(Idle, 0, Population);
        OnChanged?.Invoke();
    }
}
