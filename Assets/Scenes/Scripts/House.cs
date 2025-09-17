using UnityEngine;

public class House : MonoBehaviour
{
    [Header("House Settings")]
    public string houseName = "Main House";
    public Transform doorPoint; // nơi worker spawn ra buổi sáng

    void Awake()
    {
        // Nếu chưa gán doorPoint thì dùng luôn transform
        if (doorPoint == null)
            doorPoint = transform;
    }

    void OnDrawGizmos()
    {
        if (doorPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(doorPoint.position, 0.3f);
            Gizmos.DrawLine(transform.position, doorPoint.position);
        }
    }
}
