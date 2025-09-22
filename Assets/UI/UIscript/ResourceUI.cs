using UnityEngine;
using TMPro;

public class ResourceUI : MonoBehaviour
{
    public TMP_Text stoneText;
    public TMP_Text woodText;
    public TMP_Text foodText;

    [Header("Hiển thị thời gian/ngày/đêm")]
    public TMP_Text timeText;

    void Update()
    {
        if (ResourceSystem.I != null)
        {
            int stone = ResourceSystem.I.Get(ResourceSystem.I.stoneType);
            int wood = ResourceSystem.I.Get(ResourceSystem.I.woodType);
            int food = ResourceSystem.I.Get(ResourceSystem.I.foodType);
            UpdateResourceUI(stone, wood, food);
        }

        // Hiển thị thời gian/ngày/đêm
        if (DayNightCycle.I != null && timeText != null)
        {
            string timeStr = DayNightCycle.I.GetTimeString();
            timeText.text = $"Thời gian: {timeStr}";
        }
    }

    // Hàm cập nhật số lượng tài nguyên lên UI
    public void UpdateResourceUI(int stone, int wood, int food)
    {
        if (stoneText != null)
            stoneText.text = "Đá: " + stone.ToString();
        if (woodText != null)
            woodText.text = "Gỗ: " + wood.ToString();
        if (foodText != null)
            foodText.text = "Thực: " + food.ToString();
    }
}
