using UnityEngine;

public class TreeNode : ResourceNode
{
    [Header("Tree Specific Settings")]
    public float regrowthRate = 0.1f;   // cây hồi lượng gỗ
    public int maxWoodCapacity = 50;    // sức chứa tối đa
    public float chopTime = 2f;         // thời gian chặt

    private float regrowthTimer;
    private bool isFullyGrown = true;

    protected virtual void Start()
    {
        if (gatherPerSec == 0) gatherPerSec = 0.5f;  // chậm hơn berry
        if (amount == 0) amount = Random.Range(25, maxWoodCapacity);
    }

    void Update()
    {
        if (amount < maxWoodCapacity && regrowthRate > 0)
        {
            regrowthTimer += Time.deltaTime;
            if (regrowthTimer >= 1f)
            {
                regrowthTimer = 0f;
                amount = Mathf.Min(amount + Mathf.CeilToInt(regrowthRate), maxWoodCapacity);

                if (!gameObject.activeSelf && amount > 0)
                {
                    gameObject.SetActive(true);
                    isFullyGrown = true;
                }
            }
        }
    }

    public override int GatherOneSecond()
    {
        if (Depleted) return 0;

        int gathered = Mathf.Min(Mathf.CeilToInt(gatherPerSec), amount);
        amount -= gathered;

        if (amount <= 0)
        {
            isFullyGrown = false;
            // cây tự hồi, không tắt object
        }

        return gathered;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        if (regrowthRate > 0)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.5f, Vector3.one * 0.2f);
        }
    }
}
