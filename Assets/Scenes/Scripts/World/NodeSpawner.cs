using UnityEngine;

public class NodeSpawner : MonoBehaviour
{
    public ResourceNode prefab;      // Prefab BerryBush
    public ResourceTypeSO foodType;  // Kéo Food
    public Vector2 areaMin = new(-14, -6), areaMax = new(14, 6);
    public int spawnCount = 8;

    [ContextMenu("Spawn Now")]
    public void SpawnNow()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 p = new(Random.Range(areaMin.x, areaMax.x),
                            Random.Range(areaMin.y, areaMax.y));
            var n = Instantiate(prefab, p, Quaternion.identity);
            n.resourceType = foodType;   // ✅ đổi type -> resourceType
            n.amount = Random.Range(12, 25);
            n.gatherPerSec = 1f;
        }
    }
}
