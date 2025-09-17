using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    [Header("Tree Spawning Settings")]
    public TreeNode treePrefab;              // Prefab cây
    public ResourceTypeSO woodType;          // Resource type cho gỗ
    public Vector2 areaMin = new(-12, -4);   // Vùng spawn khác berry bushes
    public Vector2 areaMax = new(12, 4);
    public int spawnCount = 6;               // Ít hơn berry vì cây to hơn
    public float minDistance = 2f;           // Khoảng cách tối thiểu giữa các cây

    [Header("Tree Variety")]
    public float regrowthRateMin = 0.05f;
    public float regrowthRateMax = 0.15f;
    public int woodCapacityMin = 30;
    public int woodCapacityMax = 60;

    private System.Collections.Generic.List<Vector2> spawnedPositions = new();

    [ContextMenu("Spawn Trees")]
    public void SpawnTrees()
    {
        spawnedPositions.Clear();
        
        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 position = FindValidSpawnPosition();
            if (position != Vector2.zero)
            {
                SpawnTree(position);
                spawnedPositions.Add(position);
            }
        }
    }

    private Vector2 FindValidSpawnPosition()
    {
        int maxAttempts = 30;
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 candidate = new(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y)
            );

            // Kiểm tra khoảng cách với cây đã spawn
            bool validPosition = true;
            foreach (Vector2 existing in spawnedPositions)
            {
                if (Vector2.Distance(candidate, existing) < minDistance)
                {
                    validPosition = false;
                    break;
                }
            }

            if (validPosition)
            {
                return candidate;
            }
        }
        
        // Fallback: trả về vị trí ngẫu nhiên
        return new Vector2(Random.Range(areaMin.x, areaMax.x), Random.Range(areaMin.y, areaMax.y));
    }

    private void SpawnTree(Vector2 position)
    {
        var tree = Instantiate(treePrefab, position, Quaternion.identity);
        
        // Cấu hình resource type
        tree.resourceType = woodType;
        
        // Randomize các thông số cây
        tree.regrowthRate = Random.Range(regrowthRateMin, regrowthRateMax);
        tree.maxWoodCapacity = Random.Range(woodCapacityMin, woodCapacityMax);
        tree.amount = Random.Range(tree.maxWoodCapacity / 2, tree.maxWoodCapacity);
        tree.gatherPerSec = Random.Range(0.4f, 0.7f);  // Chậm hơn berry
        
        // Đặt tên cho dễ debug
        tree.name = $"Tree_{spawnedPositions.Count + 1}";
    }

    [ContextMenu("Clear All Trees")]
    public void ClearAllTrees()
    {
        TreeNode[] allTrees = FindObjectsOfType<TreeNode>();
        for (int i = 0; i < allTrees.Length; i++)
        {
            if (Application.isPlaying)
                Destroy(allTrees[i].gameObject);
            else
                DestroyImmediate(allTrees[i].gameObject);
        }
        spawnedPositions.Clear();
    }

    // Hiển thị vùng spawn trong Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.5f, 1f, 0.5f, 0.3f);
        Vector3 center = new((areaMin.x + areaMax.x) / 2, (areaMin.y + areaMax.y) / 2, 0);
        Vector3 size = new(areaMax.x - areaMin.x, areaMax.y - areaMin.y, 0);
        Gizmos.DrawCube(center, size);
        
        // Hiển thị min distance
        Gizmos.color = Color.green;
        foreach (Vector2 pos in spawnedPositions)
        {
            Gizmos.DrawWireSphere(pos, minDistance);
        }
    }
}