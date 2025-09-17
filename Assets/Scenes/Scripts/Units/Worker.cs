using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class Worker : MonoBehaviour
{
    [Header("Worker Settings")]
    public float moveSpeed = 4f;
    public int carryCap = 10;
    public bool workAtNight = false; // default: nghỉ ban đêm

    Rigidbody2D rb;
    ResourceNode target;
    int carrying = 0;
    Vector2 goal;
    bool gathering = false;
    bool isNightTime = false;

    ResourceTypeSO carryingType;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        goal = transform.position;

        if (DayNightCycle.I != null)
        {
            isNightTime = DayNightCycle.I.isNight;
            DayNightCycle.I.OnDayStart += OnDayStarted;
            DayNightCycle.I.OnNightStart += OnNightStarted;
        }

        if (!isNightTime || workAtNight)
            FindNewTarget();
    }

    void OnDestroy()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart -= OnDayStarted;
            DayNightCycle.I.OnNightStart -= OnNightStarted;
        }
    }

    void OnDayStarted()
    {
        isNightTime = false;

        // Worker ra khỏi nhà
        if (NightShelter.I != null && NightShelter.I.mainHouse != null)
        {
            House h = NightShelter.I.mainHouse.GetComponent<House>();
            if (h != null && h.doorPoint != null)
                transform.position = h.doorPoint.position;
            else
                transform.position = NightShelter.I.mainHouse.position;
        }

        gameObject.SetActive(true);
        FindNewTarget();
    }

    void OnNightStarted()
    {
        isNightTime = true;

        if (!workAtNight)
        {
            // Worker bị đưa vào nhà và disable ở NightShelter
            if (NightShelter.I != null && NightShelter.I.mainHouse != null)
            {
                transform.position = NightShelter.I.mainHouse.position;
            }
            gameObject.SetActive(false);
        }
    }

    void FixedUpdate()
    {
        if (!rb || isNightTime && !workAtNight) return;

        Vector2 pos = rb.position;
        float arriveDist = 0.2f;

        // di chuyển
        if (!gathering)
        {
            Vector2 to = goal - pos;
            if (to.sqrMagnitude > arriveDist * arriveDist)
            {
                Vector2 dir = to.normalized;
                rb.MovePosition(pos + dir * moveSpeed * Time.fixedDeltaTime);
            }
        }

        // tới node resource
        if (!gathering && target != null &&
            Vector2.Distance(pos, (Vector2)target.transform.position) <= (target.radius + 0.05f))
        {
            StartCoroutine(GatherRoutine());
        }

        // tới warehouse
        if (!gathering && target == null &&
            Warehouse.I != null && Warehouse.I.dropPoint != null &&
            Vector2.Distance(pos, (Vector2)Warehouse.I.dropPoint.position) <= arriveDist)
        {
            if (carrying > 0 && carryingType != null)
            {
                ResourceSystem.I.Add(carryingType, carrying);
            }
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

        while (target != null &&
               target.isActiveAndEnabled &&
               !target.Depleted &&
               carrying < carryCap)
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
        float best = float.MaxValue;
        ResourceNode pick = null;
        foreach (var n in nodes)
        {
            if (n == null || !n.isActiveAndEnabled || n.Depleted) continue;
            float d = Vector2.Distance(transform.position, n.transform.position);
            if (d < best) { best = d; pick = n; }
        }
        if (pick != null) { target = pick; goal = target.transform.position; }
        else { GoHome(); }
    }
    public void ResetForNewDay()
    {
        gathering = false;
        target = null;
        carrying = 0;
        carryingType = null;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // Tìm target mới để làm
        FindNewTarget();
    }

}
