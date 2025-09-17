using UnityEngine;

public class RockNode : ResourceNode
{
    [Header("Rock Specific Settings")]
    public int minStoneYield = 10;
    public int maxStoneYield = 30;
    public float mineTime = 3f;           // thời gian đào (chậm)
    public bool respawns = false;
    public float respawnTime = 120f;

    private float respawnTimer;
    private bool isExhausted = false;
    private Vector3 originalPosition;

    protected virtual void Start()
    {
        if (gatherPerSec == 0) gatherPerSec = 0.3f;  // chậm nhất
        if (amount == 0) amount = Random.Range(minStoneYield, maxStoneYield);
        originalPosition = transform.position;
    }

    void Update()
    {
        if (isExhausted && respawns)
        {
            respawnTimer += Time.deltaTime;
            if (respawnTimer >= respawnTime)
            {
                RespawnRock();
            }
        }
    }

    public override int GatherOneSecond()
    {
        if (Depleted) return 0;

        int baseGather = Mathf.Min(Mathf.CeilToInt(gatherPerSec), amount);

        // 20% cơ hội được thêm đá
        if (Random.Range(0f, 1f) < 0.2f)
        {
            baseGather += 1;
        }

        amount -= baseGather;

        if (amount <= 0)
        {
            ExhaustRock();
        }

        return baseGather;
    }

    private void ExhaustRock()
    {
        isExhausted = true;
        respawnTimer = 0f;

        if (respawns)
        {
            GetComponent<Renderer>()?.material.SetColor("_Color", Color.gray);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void RespawnRock()
    {
        isExhausted = false;
        amount = Random.Range(minStoneYield, maxStoneYield);
        respawnTimer = 0f;

        GetComponent<Renderer>()?.material.SetColor("_Color", Color.white);
        gameObject.SetActive(true);
    }

    void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        if (respawns)
        {
            Gizmos.color = isExhausted ? Color.red : Color.blue;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.8f, Vector3.one * 0.3f);

            if (isExhausted && respawnTime > 0)
            {
                float progress = respawnTimer / respawnTime;
                Gizmos.color = Color.Lerp(Color.red, Color.blue, progress);
                Gizmos.DrawSphere(transform.position + Vector3.up * 1.2f, 0.1f * progress);
            }
        }
    }

    [ContextMenu("Force Respawn")]
    void ForceRespawn()
    {
        if (isExhausted) RespawnRock();
    }

    [ContextMenu("Exhaust Rock")]
    void ForceExhaust()
    {
        amount = 0;
        ExhaustRock();
    }
}
