using UnityEngine;

public class ResourceTicker : MonoBehaviour
{
    public ResourceTypeSO food, wood, stone;
    public float foodPerMin = 10f, woodPerMin = 6f, stonePerMin = 4f;

    float a, b, c;

    void Update()
    {
        a += foodPerMin / 60f * Time.deltaTime;
        b += woodPerMin / 60f * Time.deltaTime;
        c += stonePerMin / 60f * Time.deltaTime;

        if (a >= 1f)
        {
            int k = Mathf.FloorToInt(a);
            ResourceSystem.I.Add(food, k);
            a -= k;
        }
        if (b >= 1f)
        {
            int k = Mathf.FloorToInt(b);
            ResourceSystem.I.Add(wood, k);
            b -= k;
        }
        if (c >= 1f)
        {
            int k = Mathf.FloorToInt(c);
            ResourceSystem.I.Add(stone, k);
            c -= k;
        }
    }
}
