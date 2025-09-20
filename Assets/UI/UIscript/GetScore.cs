using UnityEngine;
using TMPro;

public class GetDay : MonoBehaviour
{
    private TMP_Text tmpText;

    void Awake()
    {
        tmpText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        UpdateDayUI();
    }

    private void UpdateDayUI()
    {
        int currentDay = 1;
        if (DayNightCycle.I != null)
            currentDay = DayNightCycle.I.currentDay;
        if (tmpText != null)
            tmpText.text = $"Số ngày sống sót:\n{currentDay}";
    }
}
