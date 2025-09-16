using UnityEngine;

[CreateAssetMenu(menuName = "Data/Building Type")]
public class BuildingTypeSO : ScriptableObject
{
    public string id = "Tent";
    public GameObject prefab;     // prefab nhà/bàn/… 
    public int woodCost = 5;
    public int stoneCost = 0;
    public int foodCost = 0;
    public Vector2Int size = new(1, 1); // số ô (nếu cần)
    public BuildZone.ZoneType allowedZone = BuildZone.ZoneType.Any;
}