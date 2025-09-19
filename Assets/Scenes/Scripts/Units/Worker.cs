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
    public Pathfinding pathfinder;   // Tham chiếu tới Pathfinding trong scene
    private List<Node> currentPath;  // Đường đi hiện tại
    private int pathIndex = 0;

    [Header("Debug / Compatibility")]
    public bool workAtNight = false; // chỉ để tương thích script debug cũ

    Rigidbody2D rb;
    ResourceNode target;
    int carrying = 0;
    Vector2 goal;
    bool gathering = false;
    ResourceTypeSO carryingType;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void Start()
    {
        if (!pathfinder) pathfinder = FindObjectOfType<Pathfinding>();
        goal = transform.position;
        FindNewTarget();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (rb) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
        gathering = false;
        target = null;
        currentPath = null;
    }

    void OnDestroy() { StopAllCoroutines(); }

    // --- NightShelter gọi ---
    public void StopWorkingAndGoHome()
    {
        StopAllCoroutines();
        gathering = false;
        target = null;
        if (rb) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
        GoHome();
    }

    // --- NightShelter gọi để ép goal về cửa ---
    public void ForceGoTo(Vector2 worldPos)
    {
        StopAllCoroutines();
        gathering = false;
        target = null;
        SetNewGoal(worldPos);
    }

    void FixedUpdate()
    {
        if (!rb) return;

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
                pathIndex++;
            }
        }

        // Đến resource node
        if (!gathering && target != null &&
            Vector2.Distance(rb.position, (Vector2)target.transform.position) <= (target.radius + 0.05f))
        {
            StartCoroutine(GatherRoutine());
        }

        // Đến Warehouse
        if (!gathering && target == null &&
            Warehouse.I != null && Warehouse.I.dropPoint != null &&
            Vector2.Distance(rb.position, (Vector2)Warehouse.I.dropPoint.position) <= 0.2f)
        {
            if (carrying > 0 && carryingType != null && ResourceSystem.I != null)
                ResourceSystem.I.Add(carryingType, carrying);

            carrying = 0;
            carryingType = null;
            FindNewTarget();
        }
    }

    IEnumerator GatherRoutine()
    {
        if (gathering) yield break;
        gathering = true;
        if (rb) rb.linearVelocity = Vector2.zero;

        while (target != null && target.isActiveAndEnabled && !target.Depleted && carrying < carryCap)
        {
            yield return new WaitForSeconds(1f);
            if (target == null || !target.isActiveAndEnabled) break;

            int got = target.GatherOneSecond();
            if (got > 0)
            {
                carrying += got;
                carryingType = target.resourceType;
            }
        }

        target = null;
        gathering = false;
        GoHome();
    }

    void GoHome()
    {
        if (Warehouse.I != null && Warehouse.I.dropPoint != null)
            SetNewGoal(Warehouse.I.dropPoint.position);
        else
            SetNewGoal(transform.position);
    }

    void FindNewTarget()
    {
        if (gathering) return;

        var nodes = GameObject.FindObjectsOfType<ResourceNode>();
        float best = float.MaxValue; ResourceNode pick = null;

        foreach (var n in nodes)
        {
            if (n == null || !n.isActiveAndEnabled || n.Depleted) continue;
            float d = Vector2.Distance(transform.position, n.transform.position);
            if (d < best) { best = d; pick = n; }
        }

        if (pick != null)
        {
            target = pick;
            SetNewGoal(target.transform.position);
        }
        else
        {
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
        }
        else
        {
            currentPath = null;
        }
    }

    public bool IsBusy => gathering || target != null;
    public Vector2 GetGoal() => goal;
    public ResourceNode CurrentTarget => target;
}
