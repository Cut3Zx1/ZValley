using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StatusUI : MonoBehaviour
{
    [Header("Top Icons")]
    public Sprite dayIcon;
    public Sprite phaseIcon; // cái này bỏ nếu không dùng nữa
    public Sprite speedIcon;
    public Sprite populationIcon;

    [Header("Phase Icons")]
    public Sprite sunIcon;   // icon mặt trời
    public Sprite moonIcon;  // icon mặt trăng

    [Header("Bottom Icons")]
    public Sprite foodIcon;
    public Sprite woodIcon;
    public Sprite stoneIcon;

    private TextMeshProUGUI dayText, phaseText, speedText, popText;
    private TextMeshProUGUI foodText, woodText, stoneText;

    // giữ reference tới icon Phase để đổi sprite
    private Image phaseImage;

    void Start()
    {
        CreateTopBar();
        CreateBottomRightUI();
    }

    void Update()
    {
        // ==== Top bar ====
        if (DayNightCycle.I != null)
        {
            dayText.text = $"Day {DayNightCycle.I.currentDay}";

            bool isDay = DayNightCycle.I.IsDay();
            phaseText.text = isDay ? "Phase: DAY" : "Phase: NIGHT";
            phaseImage.sprite = isDay ? sunIcon : moonIcon;

            speedText.text = $"Speed: {(DayNightCycle.I.fastTime ? "ON" : "OFF")}";
        }

        if (PeopleSystem.I != null)
        {
            popText.text = $"Population: {PeopleSystem.I.Population}/{PeopleSystem.I.MaxPopulation}";
        }

        // ==== Bottom right ====
        if (ResourceSystem.I != null)
        {
            foodText.text = ResourceSystem.I.Get(ResourceSystem.I.foodType).ToString();
            woodText.text = ResourceSystem.I.Get(ResourceSystem.I.woodType).ToString();
            stoneText.text = ResourceSystem.I.Get(ResourceSystem.I.stoneType).ToString();
        }
    }

    // === Top bar (icon + text) ===
    void CreateTopBar()
    {
        Canvas canvas = FindOrCreateCanvas();

        GameObject panelObj = new GameObject("TopBarPanel", typeof(RectTransform));
        panelObj.transform.SetParent(canvas.transform, false);

        RectTransform panelRT = panelObj.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0, 1);
        panelRT.anchorMax = new Vector2(0, 1);
        panelRT.pivot = new Vector2(0, 1);
        panelRT.anchoredPosition = new Vector2(65, -10);
        panelRT.sizeDelta = new Vector2(1000, 30);

        HorizontalLayoutGroup hLayout = panelObj.AddComponent<HorizontalLayoutGroup>();
        hLayout.childAlignment = TextAnchor.UpperLeft;
        hLayout.spacing = 15;
        hLayout.padding = new RectOffset(5, 5, 2, 2);
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = false;

        (_, dayText) = MakeRow("DayRow", panelObj, dayIcon);
        (phaseImage, phaseText) = MakeRow("PhaseRow", panelObj, sunIcon); // ban đầu icon là mặt trời
        (_, speedText) = MakeRow("SpeedRow", panelObj, speedIcon);
        (_, popText) = MakeRow("PopRow", panelObj, populationIcon);
    }

    // === Bottom right (Food, Wood, Stone) ===
    void CreateBottomRightUI()
    {
        Canvas canvas = FindOrCreateCanvas();

        GameObject panelObj = new GameObject("BottomRightPanel", typeof(RectTransform));
        panelObj.transform.SetParent(canvas.transform, false);

        RectTransform panelRT = panelObj.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(1, 0);
        panelRT.anchorMax = new Vector2(1, 0);
        panelRT.pivot = new Vector2(1, 0);
        panelRT.anchoredPosition = new Vector2(-10, 10);
        panelRT.sizeDelta = new Vector2(400, 30);

        HorizontalLayoutGroup hLayout = panelObj.AddComponent<HorizontalLayoutGroup>();
        hLayout.childAlignment = TextAnchor.LowerRight;
        hLayout.spacing = 15;
        hLayout.padding = new RectOffset(5, 5, 2, 2);
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = false;

        (_, foodText) = MakeRow("FoodRow", panelObj, foodIcon);
        (_, woodText) = MakeRow("WoodRow", panelObj, woodIcon);
        (_, stoneText) = MakeRow("StoneRow", panelObj, stoneIcon);
    }

    // === Utility tạo 1 row (icon + text) ===
    (Image, TextMeshProUGUI) MakeRow(string name, GameObject parent, Sprite icon)
    {
        GameObject rowObj = new GameObject(name, typeof(RectTransform));
        rowObj.transform.SetParent(parent.transform, false);

        HorizontalLayoutGroup hLayout = rowObj.AddComponent<HorizontalLayoutGroup>();
        hLayout.childAlignment = TextAnchor.MiddleLeft;
        hLayout.spacing = 5;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = false;

        // Icon
        GameObject iconObj = new GameObject("Icon", typeof(Image));
        iconObj.transform.SetParent(rowObj.transform, false);
        Image img = iconObj.GetComponent<Image>();
        img.sprite = icon;
        RectTransform iconRT = iconObj.GetComponent<RectTransform>();
        iconRT.sizeDelta = new Vector2(18, 18);

        // Text
        GameObject textObj = new GameObject("Text", typeof(TextMeshProUGUI));
        textObj.transform.SetParent(rowObj.transform, false);
        TextMeshProUGUI txt = textObj.GetComponent<TextMeshProUGUI>();
        txt.fontSize = 10;
        txt.color = Color.white;
        txt.alignment = TextAlignmentOptions.MidlineLeft;

        return (img, txt);
    }

    // === Utility ===
    Canvas FindOrCreateCanvas()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject cObj = new GameObject("Canvas", typeof(Canvas));
            canvas = cObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            cObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cObj.AddComponent<GraphicRaycaster>();
        }
        return canvas;
    }
}
