using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MainUISetup : MonoBehaviour
{
    [Header("Auto Setup")]
    public KeyCode setupKey = KeyCode.F8;
    public bool setupOnStart = false;
    
    [Header("UI Settings")]
    public Color backgroundColor = new Color(0.1f, 0.1f, 0.15f, 0.9f);
    public Color buttonColor = new Color(0.2f, 0.3f, 0.5f, 1f);
    public Color buttonHighlight = new Color(0.3f, 0.5f, 0.8f, 1f);
    public Font uiFont;
    
    void Start()
    {
        if (setupOnStart)
        {
            SetupMainUI();
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(setupKey))
        {
            SetupMainUI();
        }
    }
    
    [ContextMenu("Setup Main UI")]
    public void SetupMainUI()
    {
        Debug.Log("[MainUISetup] Creating complete Main UI...");
        
        // Find or create Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            CreateCanvas();
            canvas = FindObjectOfType<Canvas>();
        }
        
        // Create MainUI GameObject
        GameObject mainUIObj = new GameObject("MainUI");
        mainUIObj.transform.SetParent(canvas.transform, false);
        
        // Add MainUI component
        MainUI mainUI = mainUIObj.AddComponent<MainUI>();
        mainUIObj.AddComponent<CanvasGroup>();
        
        // Create Background
        CreateBackground(mainUIObj);
        
        // Create Main Menu Panel
        GameObject mainMenuPanel = CreateMainMenuPanel(mainUIObj);
        
        // Create Settings Panel
        GameObject settingsPanel = CreateSettingsPanel(mainUIObj);
        
        // Create Credits Panel
        GameObject creditsPanel = CreateCreditsPanel(mainUIObj);
        
        // Create Loading Panel
        GameObject loadingPanel = CreateLoadingPanel(mainUIObj);
        
        // Create Audio Source
        AudioSource audioSource = mainUIObj.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        
        // Link components to MainUI
        mainUI.mainMenuPanel = mainMenuPanel;
        mainUI.settingsPanel = settingsPanel;
        mainUI.creditsPanel = creditsPanel;
        mainUI.loadingPanel = loadingPanel;
        mainUI.bgMusic = audioSource;
        
        // Link buttons
        LinkMainMenuButtons(mainUI, mainMenuPanel);
        LinkSettingsButtons(mainUI, settingsPanel);
        LinkCreditsButtons(mainUI, creditsPanel);
        LinkLoadingComponents(mainUI, loadingPanel);
        
        Debug.Log("[MainUISetup] Main UI created successfully!");
    }
    
    void CreateCanvas()
    {
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        
        canvasObj.AddComponent<GraphicRaycaster>();
        
        // Create EventSystem if none exists
        if (!FindObjectOfType<EventSystem>())
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();
        }
    }
    
    void CreateBackground(GameObject parent)
    {
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(parent.transform, false);
        
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        bgRect.anchoredPosition = Vector2.zero;
        
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = backgroundColor;
        bgImage.raycastTarget = false;
        
        // Set as background layer
        bgObj.transform.SetAsFirstSibling();
    }
    
    GameObject CreateMainMenuPanel(GameObject parent)
    {
        GameObject panel = new GameObject("MainMenuPanel");
        panel.transform.SetParent(parent.transform, false);
        
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        
        // Title
        CreateTitle(panel, "VALLEY", new Vector2(0, 200));
        
        // Buttons
        CreateButton(panel, "PLAY", new Vector2(0, 50), new Vector2(300, 60));
        CreateButton(panel, "SETTINGS", new Vector2(0, -20), new Vector2(300, 60));
        CreateButton(panel, "CREDITS", new Vector2(0, -90), new Vector2(300, 60));
        CreateButton(panel, "EXIT", new Vector2(0, -160), new Vector2(300, 60));
        
        return panel;
    }
    
    GameObject CreateSettingsPanel(GameObject parent)
    {
        GameObject panel = new GameObject("SettingsPanel");
        panel.transform.SetParent(parent.transform, false);
        
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        
        panel.SetActive(false);
        
        // Title
        CreateTitle(panel, "SETTINGS", new Vector2(0, 200));
        
        // Volume Label
        CreateLabel(panel, "Volume", new Vector2(0, 100));
        
        // Volume Slider
        CreateSlider(panel, "VolumeSlider", new Vector2(0, 50));
        
        // Back Button
        CreateButton(panel, "BACK", new Vector2(0, -100), new Vector2(200, 50));
        
        return panel;
    }
    
    GameObject CreateCreditsPanel(GameObject parent)
    {
        GameObject panel = new GameObject("CreditsPanel");
        panel.transform.SetParent(parent.transform, false);
        
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        
        panel.SetActive(false);
        
        // Title
        CreateTitle(panel, "CREDITS", new Vector2(0, 200));
        
        // Credits text
        CreateLabel(panel, "Game Development: Your Name\\nEngine: Unity\\nYear: 2024", new Vector2(0, 50));
        
        // Back Button
        CreateButton(panel, "BACK", new Vector2(0, -100), new Vector2(200, 50));
        
        return panel;
    }
    
    GameObject CreateLoadingPanel(GameObject parent)
    {
        GameObject panel = new GameObject("LoadingPanel");
        panel.transform.SetParent(parent.transform, false);
        
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = Vector2.zero;
        
        panel.SetActive(false);
        
        // Loading text
        CreateLabel(panel, "Loading...", new Vector2(0, 50));
        
        // Loading bar
        CreateSlider(panel, "LoadingBar", new Vector2(0, 0));
        
        return panel;
    }
    
    void CreateTitle(GameObject parent, string text, Vector2 position)
    {
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(parent.transform, false);
        
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchoredPosition = position;
        titleRect.sizeDelta = new Vector2(600, 80);
        
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = text;
        titleText.fontSize = 48;
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.color = Color.white;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.fontStyle = FontStyle.Bold;
    }
    
    GameObject CreateButton(GameObject parent, string text, Vector2 position, Vector2 size)
    {
        GameObject buttonObj = new GameObject(text + "Button");
        buttonObj.transform.SetParent(parent.transform, false);
        
        RectTransform buttonRect = buttonObj.AddComponent<RectTransform>();
        buttonRect.anchoredPosition = position;
        buttonRect.sizeDelta = size;
        
        Image buttonImage = buttonObj.AddComponent<Image>();
        buttonImage.color = buttonColor;
        
        Button button = buttonObj.AddComponent<Button>();
        
        // Button colors
        ColorBlock colors = button.colors;
        colors.normalColor = buttonColor;
        colors.highlightedColor = buttonHighlight;
        colors.pressedColor = new Color(buttonHighlight.r * 0.8f, buttonHighlight.g * 0.8f, buttonHighlight.b * 0.8f, 1f);
        button.colors = colors;
        
        // Button text
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);
        
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;
        
        Text buttonText = textObj.AddComponent<Text>();
        buttonText.text = text;
        buttonText.fontSize = 24;
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.color = Color.white;
        buttonText.alignment = TextAnchor.MiddleCenter;
        buttonText.fontStyle = FontStyle.Bold;
        
        return buttonObj;
    }
    
    void CreateLabel(GameObject parent, string text, Vector2 position)
    {
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(parent.transform, false);
        
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchoredPosition = position;
        labelRect.sizeDelta = new Vector2(400, 30);
        
        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = text;
        labelText.fontSize = 18;
        labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        labelText.color = Color.white;
        labelText.alignment = TextAnchor.MiddleCenter;
    }
    
    GameObject CreateSlider(GameObject parent, string name, Vector2 position)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent.transform, false);
        
        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchoredPosition = position;
        sliderRect.sizeDelta = new Vector2(300, 20);
        
        Slider slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.5f;
        
        // Background
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(sliderObj.transform, false);
        RectTransform bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        bgRect.anchoredPosition = Vector2.zero;
        Image bgImage = bg.AddComponent<Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 1f);
        slider.targetGraphic = bgImage;
        
        // Handle
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(sliderObj.transform, false);
        RectTransform handleRect = handle.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(20, 20);
        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = buttonHighlight;
        slider.handleRect = handleRect;
        
        return sliderObj;
    }
    
    void LinkMainMenuButtons(MainUI mainUI, GameObject panel)
    {
        mainUI.playButton = panel.transform.Find("PLAYButton")?.GetComponent<Button>();
        mainUI.settingsButton = panel.transform.Find("SETTINGSButton")?.GetComponent<Button>();
        mainUI.creditsButton = panel.transform.Find("CREDITSButton")?.GetComponent<Button>();
        mainUI.exitButton = panel.transform.Find("EXITButton")?.GetComponent<Button>();
    }
    
    void LinkSettingsButtons(MainUI mainUI, GameObject panel)
    {
        mainUI.volumeSlider = panel.transform.Find("VolumeSlider")?.GetComponent<Slider>();
        mainUI.backFromSettingsButton = panel.transform.Find("BACKButton")?.GetComponent<Button>();
    }
    
    void LinkCreditsButtons(MainUI mainUI, GameObject panel)
    {
        mainUI.backFromCreditsButton = panel.transform.Find("BACKButton")?.GetComponent<Button>();
    }
    
    void LinkLoadingComponents(MainUI mainUI, GameObject panel)
    {
        mainUI.loadingBar = panel.transform.Find("LoadingBar")?.GetComponent<Slider>();
        mainUI.loadingText = panel.transform.Find("Label")?.GetComponent<Text>();
    }
}