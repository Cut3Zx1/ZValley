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

    private static HashSet<ResourceNode> reservedTargets = new HashSet<ResourceNode>();

    private bool isGoingHome = false;

    // 🚩 flag để NightShelter kiểm tra
    private bool reachedHome = false;
    public bool HasReachedHome => reachedHome;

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
        isGoingHome = false;
        reachedHome = false;

        if (target != null) reservedTargets.Remove(target);
        target = null;
        currentPath = null;
    }

    public void StopWorkingAndGoHome()
    {
        StopAllCoroutines();
        gathering = false;
        isGoingHome = true;
        reachedHome = false;

        if (target != null) reservedTargets.Remove(target);
        target = null;

        if (rb) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
        GoHome();
    }

    public void ForceGoTo(Vector2 worldPos)
    {
        StopAllCoroutines();
        gathering = false;
        isGoingHome = true;
        reachedHome = false;

        if (target != null) reservedTargets.Remove(target);
        target = null;

        SetNewGoal(worldPos);
    }

    void FixedUpdate()
    {
        if (!rb) return;

        // ban đêm -> ép về nhà
        if (!isGoingHome && NightShelter.I && NightShelter.I.IsNightTime() && !workAtNight)
        {
            ForceGoTo(NightShelter.I.mainHouse.position);
        }

        // di chuyển theo path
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

        // tới resource node
        if (!isGoingHome && !gathering && target != null && currentPath != null && pathIndex >= currentPath.Count)
        {
            float dist = Vector2.Distance(rb.position, (Vector2)target.transform.position);
            if (dist <= (target.radius + 0.8f))
            {
                StartCoroutine(GatherRoutine());
            }
        }

        // tới Warehouse
        if (!gathering && target == null && Warehouse.I != null && Warehouse.I.dropPoint != null)
        {
            bool pathDone = (currentPath != null && pathIndex >= currentPath.Count);
            float dist = Vector2.Distance(rb.position, (Vector2)Warehouse.I.dropPoint.position);

            if (pathDone || dist <= 1f)
            {
                if (isGoingHome)
                {
                    // 🚩 Worker đã về nhà
                    reachedHome = true;
                    rb.linearVelocity = Vector2.zero;
                    rb.angularVelocity = 0f;
                    return;
                }

                if (carrying > 0 && carryingType != null && ResourceSystem.I != null)
                {
                    ResourceSystem.I.Add(carryingType, carrying);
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

        if (target != null) reservedTargets.Remove(target);
        target = null;

        gathering = false;
        GoHome();
    }

    void GoHome()
    {
        if (Warehouse.I != null && Warehouse.I.dropPoint != null)
        {
            SetNewGoal(Warehouse.I.dropPoint.position);
        }
        else
        {
            SetNewGoal(transform.position);
        }
    }

    void FindNewTarget()
    {
        if (gathering || isGoingHome) return;

        var nodes = GameObject.FindObjectsOfType<ResourceNode>();
        float best = float.MaxValue;
        ResourceNode pick = null;

        foreach (var n in nodes)
        {
            if (n == null || !n.isActiveAndEnabled || n.Depleted) continue;
            if (reservedTargets.Contains(n)) continue;

            float d = Vector2.Distance(transform.position, n.transform.position);
            if (d < best) { best = d; pick = n; }
        }

        if (pick != null)
        {
            target = pick;
            reservedTargets.Add(pick);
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

    public void ReleaseFromHome()
    {
        isGoingHome = false;
        reachedHome = false;
    }
}
