using System.Collections.Generic;
using UnityEngine;

public class ResourceSystem : MonoBehaviour
{
    public static ResourceSystem I;

    [Header("Default resource types (kéo SO vào đây)")]
    public ResourceTypeSO foodType;
    public ResourceTypeSO woodType;
    public ResourceTypeSO stoneType;

    [System.Serializable]
    public class Entry { public ResourceTypeSO type; public int amount; }

    // Số dư hiện tại theo từng loại
    public List<Entry> stock = new();

    public System.Action OnChanged;

    void Awake()
    {
        I = this;

        // Seed 3 loại mặc định vào stock nếu chưa có
        EnsureType(foodType);
        EnsureType(woodType);
        EnsureType(stoneType);
    }

    void EnsureType(ResourceTypeSO t)
    {
        if (t == null) return;
        if (stock.FindIndex(e => e.type == t) < 0)
            stock.Add(new Entry { type = t, amount = 0 });
    }

    int Index(ResourceTypeSO t) => stock.FindIndex(e => e.type == t);

    public int Get(ResourceTypeSO t)
    {
        var i = Index(t);
        return i < 0 ? 0 : stock[i].amount;
    }

    public void Add(ResourceTypeSO t, int v)
    {
        if (t == null) return;
        var i = Index(t);
        if (i < 0) stock.Add(new Entry { type = t, amount = v });
        else stock[i].amount += v;
        
        Debug.Log($"[ResourceSystem] Added {v} {t.id}. New total: {stock[i >= 0 ? i : stock.Count - 1].amount}");
        OnChanged?.Invoke();
    }

    public bool TrySpend(ResourceTypeSO t, int v)
    {
        if (t == null) return false;
        var i = Index(t);
        if (i < 0 || stock[i].amount < v) return false;
        stock[i].amount -= v;
        OnChanged?.Invoke();
        return true;
    }

    // Dùng cho hệ thống xây dựng (truyền số lượng theo từng loại mặc định)
    public bool CanPay(int food, int wood, int stone)
    {
        return Get(foodType) >= food
            && Get(woodType) >= wood
            && Get(stoneType) >= stone;
    }

    public bool TrySpend(int food, int wood, int stone)
    {
        if (!CanPay(food, wood, stone)) return false;
        Add(foodType, -food);
        Add(woodType, -wood);
        Add(stoneType, -stone);
        return true;
    }
}
