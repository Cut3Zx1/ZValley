using UnityEngine;

public class HousingBuilding : MonoBehaviour
{
    public int housingProvided = 4;

    void OnEnable()
    {
        if (PeopleSystem.I) PeopleSystem.I.AddHousing(housingProvided);
    }

    void OnDisable()
    {
        if (PeopleSystem.I) PeopleSystem.I.AddHousing(-housingProvided);
    }
}
