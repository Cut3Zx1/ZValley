using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class Worker : MonoBehaviour
{
    public float moveSpeed = 4f;
    public int carryCap = 10;

    Rigidbody2D rb;
    ResourceNode target;
    int carrying = 0;
    Vector2 goal;
    bool gathering = false;

    // lưu loại resource mà worker đang mang
    ResourceTypeSO carryingType;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void Start()
    {
        goal = transform.position;
        FindNewTarget();

        // Khi spawn, tính vào dân số + biến thành worker
        if (PeopleSystem.I != null)
        {
            if (PeopleSystem.I.TryBirthOne()) // tăng Population + Idle
            {
                PeopleSystem.I.RegisterWorker(); // chuyển 1 Idle thành Worker
                Debug.Log("Worker registered in PeopleSystem");
            }
            else
            {
                Debug.LogWarning("Không thể thêm Worker, đã full dân số!");
            }
        }
    }

    void OnDestroy()
    {
        // Khi chết hoặc bị xóa, trả lại slot Idle
        if (PeopleSystem.I != null)
        {
            PeopleSystem.I.UnregisterWorker(died: false);
        }
    }

    void FixedUpdate()
    {
        if (!rb) return;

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

        // bắt đầu hái (chỉ 1 coroutine)
        if (!gathering && target != null &&
            Vector2.Distance(pos, (Vector2)target.transform.position) <= (target.radius + 0.05f))
        {
            StartCoroutine(GatherRoutine());
        }

        // đã về kho
        if (!gathering && target == null &&
            Warehouse.I != null && Warehouse.I.dropPoint != null &&
            Vector2.Distance(pos, (Vector2)Warehouse.I.dropPoint.position) <= arriveDist)
        {
            if (carrying > 0 && carryingType != null)
            {
                ResourceSystem.I.Add(carryingType, carrying); // chỉ cộng khi về kho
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
        if (rb) rb.linearVelocity = Vector2.zero;   // dừng khi hái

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
                carryingType = target.resourceType; // nhớ loại resource đang mang
            }
        }

        target = null;
        GoHome(); // luôn set goal về kho
        gathering = false;
    }

    void GoHome()
    {
        if (Warehouse.I != null && Warehouse.I.dropPoint != null)
            goal = Warehouse.I.dropPoint.position;
        else
            goal = transform.position; // không cho chạy về (0,0)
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
}
