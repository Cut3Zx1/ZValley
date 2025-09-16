using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class BaseZone : MonoBehaviour
{
    BoxCollider2D box;
    void Awake() { box = GetComponent<BoxCollider2D>(); }
    public bool Contains(Vector2 worldPos)
    {
        return box.OverlapPoint(worldPos);
    }
}