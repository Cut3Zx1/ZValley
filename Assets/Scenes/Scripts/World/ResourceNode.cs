using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    public ResourceTypeSO resourceType;   // loại resource
    public int amount = 20;               // tổng trữ lượng
    public float gatherPerSec = 1f;       // hái được bao nhiêu mỗi giây
    public float radius = 0.5f;           // bán kính để worker đứng

    public bool Depleted => amount <= 0;

    public virtual int GatherOneSecond()
    {
        if (Depleted) return 0;
        int got = Mathf.Min(Mathf.CeilToInt(gatherPerSec), amount);
        amount -= got;
        if (Depleted) gameObject.SetActive(false);   // hết thì ẩn đi
        return got;
    }

    // 🔥 phải để protected virtual để RockNode/TreeNode override hoặc gọi được
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
