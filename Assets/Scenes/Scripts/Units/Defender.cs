using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class Defender : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 3f;
    public float attackRange = 1.2f;
    public int attackDamage = 10;
    public float attackCooldown = 1.2f;

    [Header("Limits")]
    public Transform baseCenter;
    public float baseRadius = 12f;

    private Rigidbody2D rb;
    private Pathfinding pathfinder;
    private List<Node> currentPath;
    private int pathIndex;

    private Transform defenseSpot;
    private Transform home;

    private bool goingHome = false;
    private bool reachedHome = false;
    private float lastAttackTime;

    private GoblinEnemy currentTarget;

    private WallHealth wall;   // <-- giữ tham chiếu instance WallHealth

    public bool HasReachedHome() => reachedHome;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Init(Transform defenseSpot, Pathfinding pf, Transform home)
    {
        this.defenseSpot = defenseSpot;
        this.pathfinder = pf;
        this.home = home;

        reachedHome = false;
        goingHome = false;
        currentTarget = null;

        // tìm WallHealth instance trong scene
        wall = FindObjectOfType<WallHealth>();
        if (wall != null)
            wall.OnWallAttacked += OnWallAttacked;   // đăng ký event

        if (defenseSpot != null)
            SetNewGoal(defenseSpot.position);
    }

    void OnDestroy()
    {
        // hủy đăng ký khi bị destroy
        if (wall != null)
            wall.OnWallAttacked -= OnWallAttacked;
    }

    void FixedUpdate()
    {
        if (currentTarget != null)
        {
            float dist = Vector2.Distance(transform.position, currentTarget.transform.position);

            if (dist <= attackRange)
            {
                rb.linearVelocity = Vector2.zero;
                TryAttack(currentTarget);
            }
            else if (InsideBase(currentTarget.transform.position))
            {
                // liên tục cập nhật để bám theo Goblin
                SetNewGoal(currentTarget.transform.position);
                FollowPath();
            }
            else
            {
                currentTarget = null; // quái ra khỏi base thì bỏ
            }
        }
        else
        {
            FollowPath();
        }

        if (goingHome && currentPath != null && pathIndex >= currentPath.Count)
        {
            if (Vector2.Distance(rb.position, home.position) <= 0.5f)
            {
                reachedHome = true;
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }
    }

    // Nhận sự kiện khi Wall bị tấn công
    private void OnWallAttacked(EnemyController enemy)
    {
        var goblin = enemy.GetComponent<GoblinEnemy>();
        if (goblin != null && InsideBase(goblin.transform.position))
        {
            currentTarget = goblin;
            Debug.Log($"[Defender] 🛡 Xuất kích chống {goblin.name}");
            SetNewGoal(goblin.transform.position);
        }
    }

    private void TryAttack(GoblinEnemy target)
    {
        if (target == null) return;

        if (Time.time - lastAttackTime >= attackCooldown)
        {
            target.TakeDamage(attackDamage);
            Debug.Log($"[Defender] ⚔ Attacked {target.name} → {attackDamage} dmg");
            lastAttackTime = Time.time;
        }
    }

    private void SetNewGoal(Vector2 worldPos)
    {
        if (pathfinder != null && InsideBase(worldPos))
        {
            currentPath = pathfinder.FindPath(transform.position, worldPos);
            pathIndex = 0;
        }
    }

    private void FollowPath()
    {
        if (currentPath != null && pathIndex < currentPath.Count)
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
    }

    public void GoHome()
    {
        goingHome = true;
        reachedHome = false;
        SetNewGoal(home.position);
    }

    private bool InsideBase(Vector2 pos)
    {
        return Vector2.Distance(baseCenter.position, pos) <= baseRadius;
    }
}
