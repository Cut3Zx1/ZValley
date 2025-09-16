using UnityEngine;

public class PopulationSpawner : MonoBehaviour
{
    public Worker workerPrefab;       // Kéo prefab Worker vào đây
    public Transform spawnPoint;      // Điểm spawn (ví dụ gần Warehouse)
    public int spacing = 1;           // khoảng cách giữa các worker spawn ra

    void Start()
    {
        if (PeopleSystem.I == null) return;

        int count = PeopleSystem.I.startPopulation;
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = spawnPoint.position + new Vector3(i * spacing, 0, 0);
            Instantiate(workerPrefab, pos, Quaternion.identity);
        }
    }
}
