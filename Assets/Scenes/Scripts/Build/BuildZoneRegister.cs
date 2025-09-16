using UnityEngine;

[RequireComponent(typeof(BuildZone))]
public class BuildZoneRegister : MonoBehaviour
{
    BuildZone z;
    void Awake() { z = GetComponent<BuildZone>(); }
    void OnEnable() { BuildZoneSet.Register(z); }
    void OnDisable() { BuildZoneSet.Unregister(z); }
}
