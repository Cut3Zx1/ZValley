using UnityEngine;

public class BaseArena : MonoBehaviour
{
    public static BaseArena I;

    [Header("Base Bounds (world space)")]
    public Rect bounds = new Rect(-20, -20, 40, 40);

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    // kiểm tra 1 vị trí có nằm trong base không
    public bool Contains(Vector3 worldPos)
    {
        return bounds.Contains(new Vector2(worldPos.x, worldPos.y));
    }

    // hiển thị gizmos
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 0.8f, 1f, 0.15f);
        Vector3 c = new Vector3(bounds.x + bounds.width * 0.5f,
                                bounds.y + bounds.height * 0.5f,
                                0f);
        Vector3 s = new Vector3(bounds.width, bounds.height, 0.1f);
        Gizmos.DrawCube(c, s);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(c, s);
    }
}
