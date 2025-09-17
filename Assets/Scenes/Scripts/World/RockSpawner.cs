using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    [Header("Rock Spawning Settings")]
    public RockNode rockPrefab;              // Prefab đá
    public ResourceTypeSO stoneType;         // Resource type cho đá
    public Vector2 areaMin = new(-15, -8);   // Vùng spawn rộng hơn
    public Vector2 areaMax = new(15, 8);
    public int spawnCount = 4;               // Ít nhất vì đá quý hiếm
    public float minDistance = 3f;           // Khoảng cách lớn hơn

    [Header("Rock Variety")]
    public bool allowRespawning = true;      // Có cho phép đá hồi sinh
    public float respawnTimeMin = 90f;       // 1.5 phút
    public float respawnTimeMax = 180f;      // 3 phút
    public int stoneYieldMin = 15;
    public int stoneYieldMax = 40;

    private System.Collections.Generic.List<Vector2> spawnedPositions = new();

    [ContextMenu("Spawn Rocks")]
    public void SpawnRocks()
    {
        spawnedPositions.Clear();
        
        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 position = FindValidSpawnPosition();
            if (position != Vector2.zero)
            {
                SpawnRock(position);
                spawnedPositions.Add(position);
            }
        }
    }

    private Vector2 FindValidSpawnPosition()
    {
        int maxAttempts = 50;  // Nhiều attempt hơn vì area lớn
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 candidate = new(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y)
            );

            // Kiểm tra khoảng cách với đá đã spawn
            bool validPosition = true;
            foreach (Vector2 existing in spawnedPositions)
            {
                if (Vector2.Distance(candidate, existing) < minDistance)
                {
                    validPosition = false;
                    break;
                }
            }

            // Kiểm tra không spawn quá gần center (để lại chỗ cho base)
            if (Vector2.Distance(candidate, Vector2.zero) < 4f)
            {
                validPosition = false;
            }

            if (validPosition)
            {
                return candidate;
            }
        }
        
        // Fallback: spawn ở góc
        return new Vector2(
            Random.value > 0.5f ? areaMax.x - 2 : areaMin.x + 2,
            Random.value > 0.5f ? areaMax.y - 2 : areaMin.y + 2
        );
    }

    private void SpawnRock(Vector2 position)
    {
        var rock = Instantiate(rockPrefab, position, Quaternion.identity);
        
        // Cấu hình resource type
        rock.resourceType = stoneType;
        
        // Randomize các thông số đá
        rock.minStoneYield = stoneYieldMin;
        rock.maxStoneYield = stoneYieldMax;
        rock.amount = Random.Range(rock.minStoneYield, rock.maxStoneYield);
        rock.gatherPerSec = Random.Range(0.2f, 0.4f);  // Chậm nhất
        
        // Cấu hình respawn
        rock.respawns = allowRespawning;
        if (allowRespawning)
        {
            rock.respawnTime = Random.Range(respawnTimeMin, respawnTimeMax);
        }
        
        // Đặt tên cho dễ debug
        rock.name = $"Rock_{spawnedPositions.Count + 1}";
    }

    [ContextMenu("Clear All Rocks")]
    public void ClearAllRocks()
    {
        RockNode[] allRocks = FindObjectsOfType<RockNode>();
        for (int i = 0; i < allRocks.Length; i++)
        {
            if (Application.isPlaying)
                Destroy(allRocks[i].gameObject);
            else
                DestroyImmediate(allRocks[i].gameObject);
        }
        spawnedPositions.Clear();
    }

    [ContextMenu("Force Respawn All Rocks")]
    public void ForceRespawnAllRocks()
    {
        RockNode[] allRocks = FindObjectsOfType<RockNode>();
        foreach (var rock in allRocks)
        {
            if (rock.respawns)
            {
                rock.SendMessage("ForceRespawn", SendMessageOptions.DontRequireReceiver);
            }
        }
    }

    // Hiển thị vùng spawn trong Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.5f, 0.5f, 1f, 0.3f);  // Màu xanh dương cho đá
        Vector3 center = new((areaMin.x + areaMax.x) / 2, (areaMin.y + areaMax.y) / 2, 0);
        Vector3 size = new(areaMax.x - areaMin.x, areaMax.y - areaMin.y, 0);
        Gizmos.DrawCube(center, size);
        
        // Hiển thị min distance và safe zone
        Gizmos.color = Color.blue;
        foreach (Vector2 pos in spawnedPositions)
        {
            Gizmos.DrawWireSphere(pos, minDistance);
        }
        
        // Hiển thị vùng cấm gần center
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Vector3.zero, 4f);
    }
}