using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyController : MonoBehaviour
{
    [Header("Pathfinding")]
    public Pathfinding pathfinder;
    public float speed = 3.5f;
    public float repathInterval = 1f;
    public float arriveDistance = 0.1f;

    [Header("Combat")]
    public float attackRange = 1.2f;
    public float attackInterval = 1.5f;
    public int damage = 10;

    private Rigidbody2D rb;
    private List<Node> path;
    private int pathIndex;
    private float repathTimer;
    private float lastAttackTime;

    private Transform attackPoint;
    private AttackPoint reservedPoint;
    private WallHealth wallHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // top-down nên tắt gravity

        if (!pathfinder) pathfinder = FindObjectOfType<Pathfinding>();
        wallHealth = FindObjectOfType<WallHealth>();

        // 🔎 Chọn AttackPoint gần nhất còn trống
        AttackPoint[] points = FindObjectsOfType<AttackPoint>();
        if (points.Length > 0)
        {
            float minDist = Mathf.Infinity;
            AttackPoint nearest = null;
            foreach (AttackPoint p in points)
            {
                if (!p.IsAvailable) continue; // bỏ qua điểm đã bị chiếm

                float d = Vector2.Distance(transform.position, p.transform.position);
                if (d < minDist)
                {
                    minDist = d;
                    nearest = p;
                }
            }

            if (nearest != null)
            {
                attackPoint = nearest.transform;
                reservedPoint = nearest;
                reservedPoint.Reserve(this); // giữ chỗ
                RequestPath();
            }
            else
            {
                Debug.LogWarning("[Enemy] Không còn AttackPoint nào trống!");
            }
        }
        else
        {
            Debug.LogError("[Enemy] Không tìm thấy AttackPoint nào trong scene!");
        }
    }

    void Update()
    {
        if (!attackPoint || !wallHealth) return;

        // Kiểm tra nếu đã tới AttackPoint
        float distToPoint = Vector2.Distance(transform.position, attackPoint.position);
        if (distToPoint <= arriveDistance)
        {
            rb.linearVelocity = Vector2.zero;

            // Nếu trong tầm đánh tường
            float distToWall = Vector2.Distance(transform.position, wallHealth.transform.position);
            if (distToWall <= attackRange)
            {
                TryAttack();
            }
            return;
        }

        // Đi path
        repathTimer += Time.deltaTime;
        if (repathTimer >= repathInterval)
        {
            repathTimer = 0;
            RequestPath();
        }

        FollowPath();
    }

    void RequestPath()
    {
        if (pathfinder == null || attackPoint == null) return;
        path = pathfinder.FindPath(transform.position, attackPoint.position);
        pathIndex = 0;
    }

    void FollowPath()
    {
        if (path == null || pathIndex >= path.Count)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 targetPos = path[pathIndex].position;
        Vector2 dir = (targetPos - (Vector2)transform.position);

        if (dir.magnitude > arriveDistance)
        {
            dir.Normalize();
            rb.linearVelocity = dir * speed;
        }
        else
        {
            pathIndex++;
        }
    }

    void TryAttack()
    {
        if (Time.time - lastAttackTime >= attackInterval)
        {
            wallHealth.TakeDamage(damage);
            lastAttackTime = Time.time;
            Debug.Log($"[Enemy] Attack wall → {damage} dmg");
        }
    }

    void OnDestroy()
    {
        // giải phóng AttackPoint khi enemy bị xoá/chết
        if (reservedPoint != null)
        {
            reservedPoint.Release(this);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
