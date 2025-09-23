using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    [Header("Pathfinding")]
    public Pathfinding pathfinder;
    public float speed = 3.5f;
    public float repathInterval = 1f;
    public float arriveDistance = 0.35f;   // nới nhẹ để coi như đã đứng vào point

    [Header("Combat")]
    public float attackRange = 0.9f;       // tăng nhẹ (tùy map/collider), có thể 0.8–1.2
    public float attackInterval = 1.2f;
    public int damage = 10;

    private Rigidbody2D rb;
    private List<Node> path;
    private int pathIndex;
    private float repathTimer;
    private float lastAttackTime;

    private Transform attackPoint;
    private AttackPoint reservedPoint;
    private WallHealth wallHealth;
    private Collider2D wallCol;

    // Debug
    private Vector2 dbgClosest;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        if (!pathfinder) pathfinder = FindFirstObjectByType<Pathfinding>();
        wallHealth = FindFirstObjectByType<WallHealth>();
        if (wallHealth) wallCol = wallHealth.GetComponent<Collider2D>();

        // Chọn AttackPoint gần nhất còn trống
        var points = FindObjectsByType<AttackPoint>(FindObjectsSortMode.None);
        if (points.Length > 0)
        {
            float min = Mathf.Infinity;
            AttackPoint best = null;
            foreach (var p in points)
            {
                if (!p.IsAvailable) continue;
                float d = Vector2.Distance(transform.position, p.transform.position);
                if (d < min) { min = d; best = p; }
            }

            if (best)
            {
                attackPoint = best.transform;
                reservedPoint = best;
                reservedPoint.Reserve(this);
                RequestPath();
            }
            else
            {
                Debug.LogWarning("[Enemy] Không còn AttackPoint trống.");
            }
        }
        else
        {
            Debug.LogError("[Enemy] Không thấy AttackPoint nào trong scene.");
        }
    }

    void Update()
    {
        if (!attackPoint || !wallHealth || !wallCol) return;

        // Đã tới AttackPoint? (path xong hoặc khoảng cách đủ gần)
        bool reachedPoint = (path != null && pathIndex >= path.Count) ||
                            (Vector2.Distance(transform.position, attackPoint.position) <= arriveDistance);

        if (!reachedPoint)
        {
            // Chưa tới → tiếp tục đi path
            repathTimer += Time.deltaTime;
            if (repathTimer >= repathInterval)
            {
                repathTimer = 0f;
                RequestPath();
            }
            FollowPath();
            return;
        }

        // Đã tới point → đứng yên & kiểm tra tường
        rb.linearVelocity = Vector2.zero;

        // Dùng collider của tường để lấy điểm gần nhất
        dbgClosest = wallCol.ClosestPoint(transform.position);
        float distToWall = Vector2.Distance(transform.position, dbgClosest);

        // Nếu hơi xa (do cell/grid) kề thêm nửa bước cho chắc
        if (distToWall > attackRange * 0.95f && distToWall < attackRange * 1.5f)
        {
            Vector2 dir = (dbgClosest - (Vector2)transform.position).normalized;
            rb.MovePosition(rb.position + dir * (speed * 0.5f * Time.deltaTime)); // lách nhẹ
            return;
        }

        if (distToWall <= attackRange)
        {
            TryAttack();
        }
    }

    void RequestPath()
    {
        if (!pathfinder || !attackPoint) return;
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
        Vector2 to = targetPos - (Vector2)transform.position;

        if (to.magnitude > arriveDistance)
        {
            rb.linearVelocity = to.normalized * speed;
        }
        else
        {
            pathIndex++;
        }
    }

    void TryAttack()
    {
        if (Time.time - lastAttackTime < attackInterval) return;

        wallHealth.TakeDamage(damage);
        lastAttackTime = Time.time;
        Debug.Log($"⚔ [Enemy] {name} attack wall → {damage} dmg | dist={Vector2.Distance(transform.position, dbgClosest):0.00}");
    }

    void OnDestroy()
    {
        if (reservedPoint != null) reservedPoint.Release(this);
    }

    void OnDrawGizmosSelected()
    {
        // Vẽ line tới điểm gần nhất trên tường cho dễ debug
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.15f);
        if (wallCol)
        {
            Vector2 c = wallCol.ClosestPoint(transform.position);
            Gizmos.DrawLine(transform.position, c);
            Gizmos.DrawWireSphere(c, 0.1f);
        }

        // Vẽ vòng attack quanh AttackPoint
        if (attackPoint)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}
