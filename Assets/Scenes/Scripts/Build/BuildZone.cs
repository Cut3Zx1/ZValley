using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class BuildZone : MonoBehaviour
{
    public enum ZoneType { Any, Farm, Military, Utility }
    [Header("Loại khu vực cho phép xây")]
    public ZoneType type = ZoneType.Any;

    [HideInInspector] public bool isOccupied = false;

    BoxCollider2D col;

    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    public bool Contains(Vector2 worldPos)
    {
        var size = Vector2.Scale(col.size, transform.lossyScale);
        var center = (Vector2)transform.TransformPoint(col.offset);
        var min = center - size * 0.5f;
        var max = center + size * 0.5f;

        return (worldPos.x >= min.x && worldPos.x <= max.x &&
                worldPos.y >= min.y && worldPos.y <= max.y);
    }

    // NEW: vị trí spawn công trình
    public Vector3 GetBuildPosition()
    {
        return transform.position;
    }

    void OnDrawGizmos()
    {
        var bc = GetComponent<BoxCollider2D>();
        if (!bc) return;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0, 1, 0, 0.12f);
        Gizmos.DrawCube(bc.offset, bc.size);
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(bc.offset, bc.size);
        Gizmos.matrix = Matrix4x4.identity;
    }
}
