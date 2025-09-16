using UnityEngine;

[CreateAssetMenu(menuName = "Data/Resource Type")]
public class ResourceTypeSO : ScriptableObject
{
    public string id;      // "Food", "Wood", ...
    public Sprite icon;    // (để trống cũng được)
}