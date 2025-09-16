using System.Collections.Generic;
using UnityEngine;

public static class BuildZoneSet
{
    static readonly List<BuildZone> zones = new();

    public static void Register(BuildZone z)
    {
        if (z && !zones.Contains(z)) zones.Add(z);
    }
    public static void Unregister(BuildZone z)
    {
        if (z) zones.Remove(z);
    }

    // Kiểm tra 1 điểm có nằm trong BẤT KỲ zone hợp lệ không
    public static bool IsInside(Vector2 pos, BuildZone.ZoneType required)
    {
        foreach (var z in zones)
        {
            if (!z) continue;
            if (required == BuildZone.ZoneType.Any || z.type == required)
                if (z.Contains(pos)) return true;
        }
        return false;
    }
}
