using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class Worker : MonoBehaviour
{
    [Header("Movement / Carry")]
    public float moveSpeed = 4f;
    public int carryCap = 10;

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
        goal = transform.position;
        FindNewTarget();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (rb) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
        gathering = false;
        target = null;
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
        goal = worldPos;
    }

    void FixedUpdate()
    {
        if (!rb) return;

        Vector2 pos = rb.position;
        float arriveDist = 0.2f;

        if (!gathering)
        {
            Vector2 to = goal - pos;
            if (to.sqrMagnitude > arriveDist * arriveDist)
            {
                Vector2 dir = to.normalized;
                rb.MovePosition(pos + dir * moveSpeed * Time.fixedDeltaTime);
            }
        }

        if (!gathering && target != null &&
            Vector2.Distance(pos, (Vector2)target.transform.position) <= (target.radius + 0.05f))
        {
            StartCoroutine(GatherRoutine());
        }

        if (!gathering && target == null &&
            Warehouse.I != null && Warehouse.I.dropPoint != null &&
            Vector2.Distance(pos, (Vector2)Warehouse.I.dropPoint.position) <= arriveDist)
        {
            if (carrying > 0 && carryingType != null && ResourceSystem.I != null)
                ResourceSystem.I.Add(carryingType, carrying);

            carrying = 0;
            carryingType = null;
            FindNewTarget();
        }

        if (!gathering && target == null && (goal == (Vector2)transform.position))
            FindNewTarget();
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
            goal = Warehouse.I.dropPoint.position;
        else
            goal = transform.position;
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

        if (pick != null) { target = pick; goal = target.transform.position; }
        else { GoHome(); }
    }

    public bool IsBusy => gathering || target != null;
    public Vector2 GetGoal() => goal;
    public ResourceNode CurrentTarget => target;
}
