using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class Worker : MonoBehaviour
{
    [Header("Movement / Carry")]
    public float moveSpeed = 4f;
    public int carryCap = 10;

    [Header("Pathfinding")]
    public Pathfinding pathfinder;
    private List<Node> currentPath;
    private int pathIndex = 0;

    [Header("Debug / Compatibility")]
    public bool workAtNight = false;

    Rigidbody2D rb;
    ResourceNode target;
    int carrying = 0;
    Vector2 goal;
    bool gathering = false;
    ResourceTypeSO carryingType;

    // 🔥 static để toàn bộ Worker chia sẻ -> tránh nhiều Worker chọn cùng 1 node
    private static HashSet<ResourceNode> reservedTargets = new HashSet<ResourceNode>();

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void Start()
    {
        if (!pathfinder) pathfinder = FindObjectOfType<Pathfinding>();
        goal = transform.position;
        Debug.Log("[Worker] Start() gọi FindNewTarget()");
        FindNewTarget();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (rb) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
        gathering = false;

        if (target != null) reservedTargets.Remove(target); // trả lại node
        target = null;
        currentPath = null;
    }

    void OnDestroy()
    {
        StopAllCoroutines();
        if (target != null) reservedTargets.Remove(target);
    }

    public void StopWorkingAndGoHome()
    {
        Debug.Log("[Worker] StopWorkingAndGoHome()");
        StopAllCoroutines();
        gathering = false;

        if (target != null) reservedTargets.Remove(target);
        target = null;

        if (rb) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
        GoHome();
    }

    public void ForceGoTo(Vector2 worldPos)
    {
        Debug.Log("[Worker] ForceGoTo " + worldPos);
        StopAllCoroutines();
        gathering = false;

        if (target != null) reservedTargets.Remove(target);
        target = null;

        SetNewGoal(worldPos);
    }

    void FixedUpdate()
    {
        if (!rb) return;

        // ---- di chuyển theo path ----
        if (!gathering && currentPath != null && pathIndex < currentPath.Count)
        {
            Vector2 pos = rb.position;
            Vector2 targetPos = currentPath[pathIndex].position;
            float arriveDist = 0.05f;

            if (Vector2.Distance(pos, targetPos) > arriveDist)
            {
                Vector2 dir = (targetPos - pos).normalized;
                rb.MovePosition(pos + dir * moveSpeed * Time.fixedDeltaTime);
            }
            else
            {
                Debug.Log("[Worker] Reached node " + pathIndex);
                pathIndex++;
            }
        }

        // ---- tới resource node ----
        if (!gathering && target != null && currentPath != null && pathIndex >= currentPath.Count)
        {
            float dist = Vector2.Distance(rb.position, (Vector2)target.transform.position);
            if (dist <= (target.radius + 0.8f))
            {
                Debug.Log("[Worker] Đã tới resource " + target.name);
                StartCoroutine(GatherRoutine());
            }
        }

        // ---- tới Warehouse ----
        if (!gathering && target == null && Warehouse.I != null && Warehouse.I.dropPoint != null)
        {
            bool pathDone = (currentPath != null && pathIndex >= currentPath.Count);
            float dist = Vector2.Distance(rb.position, (Vector2)Warehouse.I.dropPoint.position);

            if (pathDone || dist <= 1f) // ✅ nới khoảng cách + check hết path
            {
                Debug.Log("[Worker] Đã tới Warehouse (dist=" + dist + ")");

                if (carrying > 0 && carryingType != null && ResourceSystem.I != null)
                {
                    Debug.Log("[Worker] Nộp " + carrying + " " + carryingType.name);
                    ResourceSystem.I.Add(carryingType, carrying);
                }
                else
                {
                    Debug.LogWarning("[Worker] Không có gì để nộp hoặc ResourceSystem null!");
                }

                carrying = 0;
                carryingType = null;
                FindNewTarget();
            }
        }
    }

    IEnumerator GatherRoutine()
    {
        if (gathering) yield break;
        gathering = true;
        if (rb) rb.linearVelocity = Vector2.zero;

        if (target != null)
            Debug.Log("[Worker] Bắt đầu gather tại " + target.name);

        while (target != null && target.isActiveAndEnabled && !target.Depleted && carrying < carryCap)
        {
            yield return new WaitForSeconds(1f);

            if (target == null || !target.isActiveAndEnabled) break;

            int got = target.GatherOneSecond();
            if (got > 0)
            {
                carrying += got;
                carryingType = target.resourceType;

                string typeName = carryingType != null ? carryingType.name : "UNKNOWN";
                Debug.Log($"[Worker] Thu được {got} {typeName} (Tổng: {carrying})");
            }
        }

        Debug.Log("[Worker] Dừng gather, quay về Warehouse");

        if (target != null) reservedTargets.Remove(target);
        target = null;

        gathering = false;
        GoHome();
    }

    void GoHome()
    {
        if (Warehouse.I != null && Warehouse.I.dropPoint != null)
        {
            Debug.Log("[Worker] GoHome() -> dropPoint");
            SetNewGoal(Warehouse.I.dropPoint.position); // ✅ luôn set chính xác vào dropPoint
        }
        else
        {
            Debug.LogWarning("[Worker] GoHome() nhưng không có Warehouse/dropPoint!");
            SetNewGoal(transform.position);
        }
    }

    void FindNewTarget()
    {
        if (gathering) return;

        var nodes = GameObject.FindObjectsOfType<ResourceNode>();
        float best = float.MaxValue;
        ResourceNode pick = null;

        foreach (var n in nodes)
        {
            if (n == null || !n.isActiveAndEnabled || n.Depleted) continue;
            if (reservedTargets.Contains(n)) continue; // ❌ node đã có worker khác chiếm

            float d = Vector2.Distance(transform.position, n.transform.position);
            if (d < best) { best = d; pick = n; }
        }

        if (pick != null)
        {
            Debug.Log("[Worker] Chọn resource mới: " + pick.name);
            target = pick;
            reservedTargets.Add(pick); // ✅ chiếm node
            SetNewGoal(target.transform.position);
        }
        else
        {
            Debug.Log("[Worker] Không tìm thấy resource nào, về nhà");
            GoHome();
        }
    }

    void SetNewGoal(Vector2 newGoal)
    {
        goal = newGoal;
        if (pathfinder != null)
        {
            currentPath = pathfinder.FindPath(transform.position, goal);
            pathIndex = 0;
            Debug.Log("[Worker] SetNewGoal " + newGoal + " | Path length = " + (currentPath != null ? currentPath.Count : 0));
        }
        else
        {
            Debug.LogWarning("[Worker] SetNewGoal nhưng pathfinder null!");
            currentPath = null;
        }
    }

    public bool IsBusy => gathering || target != null;
    public Vector2 GetGoal() => goal;
    public ResourceNode CurrentTarget => target;
}
