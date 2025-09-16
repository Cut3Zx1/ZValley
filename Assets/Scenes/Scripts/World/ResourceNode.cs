using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    public ResourceTypeSO resourceType;  // loại resource (Food, Wood, Stone)
    public int amount = 20;              // trữ lượng
    public float gatherPerSec = 1f;      // mỗi giây hái được bao nhiêu
    public float radius = 0.5f;          // bán kính đứng hái

    public bool Depleted => amount <= 0;

    // Worker gọi mỗi giây khi đang hái
    public int GatherOneSecond()
    {
        if (Depleted) return 0;
        int got = Mathf.Min(Mathf.CeilToInt(gatherPerSec), amount);
        amount -= got;
        if (Depleted) gameObject.SetActive(false);   // hết thì disable
        return got;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
