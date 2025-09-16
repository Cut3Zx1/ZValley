using System.Collections.Generic;
using UnityEngine;

public class BuildingPlacer : MonoBehaviour
{
    [Header("Refs")]
    public Camera cam;
    public BuildingTypeSO buildType;      // Kéo Wall (hoặc loại muốn build)
    public Transform parentForBuilds;

    [Header("Placement")]
    public KeyCode toggleKey = KeyCode.B;
    public LayerMask blockingMask;        // CHỈ tick Buildings (và Obstacle nếu có)
    public float gridSize = 1f;
    public Color okColor = new(0, 1, 0, 0.5f);
    public Color badColor = new(1, 0, 0, 0.5f);

    Transform ghost;
    SpriteRenderer ghostSR;
    Vector2 ghostSize = Vector2.one;
    bool active;

    // line-build state
    bool dragging = false;
    Vector3 dragStartCell;   // world pos đã snap lưới

    // debug
    bool inside, blocked, canPay;

    // NEW: lưu danh sách BuildZone
    BuildZone[] allZones;

    void Start()
    {
        if (!cam) cam = Camera.main;
        CreateGhost();
        SetActive(false);

        allZones = FindObjectsOfType<BuildZone>();
    }

    void CreateGhost()
    {
        ghost = new GameObject("BuildGhost").transform;
        ghost.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
        ghostSR = ghost.gameObject.AddComponent<SpriteRenderer>();

        var sr = buildType.prefab.GetComponent<SpriteRenderer>();
        if (sr) ghostSR.sprite = sr.sprite;
        ghostSR.sortingOrder = 999;
        ghostSR.color = okColor;

        var bx = buildType.prefab.GetComponent<BoxCollider2D>();
        if (bx) ghostSize = bx.size;
        else if (sr) ghostSize = sr.bounds.size;
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey)) SetActive(!active);
        if (!active) return;

        Vector3 m = cam.ScreenToWorldPoint(Input.mousePosition);
        m.z = 0;
        m = Snap(m);
        ghost.position = m;

        // NEW: tìm zone chứa vị trí này
        BuildZone zone = FindZoneAt(m);

        inside = (zone != null);
        blocked = Physics2D.OverlapBox(m, ghostSize * 0.98f, 0f, blockingMask) != null;
        canPay = ResourceSystem.I.CanPay(buildType.foodCost, buildType.woodCost, buildType.stoneCost);

        bool canPlace = inside && !blocked && canPay;
        ghostSR.color = canPlace ? okColor : badColor;

        // bắt đầu kéo
        if (Input.GetMouseButtonDown(0))
        {
            dragging = true;
            dragStartCell = m;
        }

        // thả -> xây cả đoạn
        if (Input.GetMouseButtonUp(0) && dragging)
        {
            dragging = false;
            var endCell = m;
            PlaceLine(dragStartCell, endCell);
        }

        // click phải thoát
        if (Input.GetMouseButtonDown(1))
        {
            SetActive(false);
        }
    }

    void PlaceLine(Vector3 a, Vector3 b)
    {
        var cells = GetLineCells(a, b);

        foreach (var cell in cells)
        {
            BuildZone zone = FindZoneAt(cell);
            bool okInside = (zone != null);
            bool okBlocked = Physics2D.OverlapBox(cell, ghostSize * 0.98f, 0f, blockingMask) == null;
            bool okPay = ResourceSystem.I.CanPay(buildType.foodCost, buildType.woodCost, buildType.stoneCost);

            if (!(okInside && okBlocked && okPay)) continue;

            // trừ tài nguyên mỗi ô
            ResourceSystem.I.TrySpend(buildType.foodCost, buildType.woodCost, buildType.stoneCost);

            // đặt
            var obj = Instantiate(buildType.prefab, zone.GetBuildPosition(), Quaternion.identity,
                                  parentForBuilds ? parentForBuilds : null);
            obj.layer = LayerMask.NameToLayer("Buildings");

            // NEW: đánh dấu zone đã chiếm
            zone.isOccupied = true;
        }
    }

    BuildZone FindZoneAt(Vector2 pos)
    {
        foreach (var z in allZones)
        {
            if (z != null && !z.isOccupied && z.Contains(pos))
                return z;
        }
        return null;
    }

    // Bresenham line trên lưới
    List<Vector3> GetLineCells(Vector3 a, Vector3 b)
    {
        var res = new List<Vector3>();
        Vector2Int A = new(Mathf.RoundToInt(a.x / gridSize), Mathf.RoundToInt(a.y / gridSize));
        Vector2Int B = new(Mathf.RoundToInt(b.x / gridSize), Mathf.RoundToInt(b.y / gridSize));

        int x0 = A.x, y0 = A.y;
        int x1 = B.x, y1 = B.y;

        int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
        int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
        int err = dx + dy;

        while (true)
        {
            res.Add(new Vector3(x0 * gridSize, y0 * gridSize, 0));
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
        return res;
    }

    Vector3 Snap(Vector3 w)
    {
        w.x = Mathf.Round(w.x / gridSize) * gridSize;
        w.y = Mathf.Round(w.y / gridSize) * gridSize;
        return w;
    }

    void SetActive(bool v)
    {
        active = v;
        if (ghost) ghost.gameObject.SetActive(v);
        enabled = true;
    }

    void OnGUI()
    {
        if (!active) return;
        GUI.Label(new Rect(10, 20, 800, 22), $"Inside:{inside}  Blocked:{blocked}  CanPay:{canPay}  Size:{ghostSize}");
    }
}
