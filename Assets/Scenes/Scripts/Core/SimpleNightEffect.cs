using UnityEngine;
using UnityEngine.UI;

public class SimpleNightEffect : MonoBehaviour
{
    [Header("Night Effect Settings")]
    public Color dayColor = new Color(0.85f, 0.95f, 1f, 1f);   // Sáng xanh nhạt
    public Color nightColor = new Color(0.1f, 0.15f, 0.3f, 1f); // Tối xanh đậm
    
    [Header("UI Overlay")]
    public Canvas nightCanvas;
    public Image nightOverlay;
    public Color overlayColor = new Color(0f, 0f, 0.5f, 0.4f); // Xanh trong suốt
    
    private Camera mainCamera;
    
    void Start()
    {
        mainCamera = Camera.main;
        
        CreateNightOverlay();
        
        // Subscribe events
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart += OnDayStart;
            DayNightCycle.I.OnNightStart += OnNightStart;
        }
        
        Debug.Log("[SimpleNightEffect] 🌙 Night effect system started!");
    }
    
    void Update()
    {
        UpdateNightEffect();
    }
    
    void CreateNightOverlay()
    {
        // Tạo Canvas cho overlay
        GameObject canvasGO = new GameObject("NightCanvas");
        canvasGO.transform.SetParent(transform);
        
        nightCanvas = canvasGO.AddComponent<Canvas>();
        nightCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        nightCanvas.sortingOrder = 1000; // Trên hết
        
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        
        // Tạo overlay image
        GameObject overlayGO = new GameObject("NightOverlay");
        overlayGO.transform.SetParent(canvasGO.transform, false);
        
        nightOverlay = overlayGO.AddComponent<Image>();
        nightOverlay.color = overlayColor;
        nightOverlay.raycastTarget = false;
        
        // Full screen
        RectTransform rt = nightOverlay.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
        
        // Bắt đầu ẩn
        nightOverlay.gameObject.SetActive(false);
    }
    
    void UpdateNightEffect()
    {
        if (DayNightCycle.I == null) return;
        
        if (DayNightCycle.I.isNight)
        {
            ApplyNightEffect();
        }
        else
        {
            ApplyDayEffect();
        }
    }
    
    void ApplyNightEffect()
    {
        // Camera background
        if (mainCamera != null)
        {
            mainCamera.backgroundColor = nightColor;
        }
        
        // UI Overlay
        if (nightOverlay != null)
        {
            if (!nightOverlay.gameObject.activeInHierarchy)
            {
                nightOverlay.gameObject.SetActive(true);
                Debug.Log("[SimpleNightEffect] 🌙 Night overlay ON");
            }
            
            // Fade dựa trên progress
            Color currentOverlay = overlayColor;
            float progress = DayNightCycle.I.timeProgress;
            
            if (progress < 0.1f)
            {
                // Fade in
                currentOverlay.a = Mathf.Lerp(0f, overlayColor.a, progress / 0.1f);
            }
            else if (progress > 0.9f)
            {
                // Fade out
                currentOverlay.a = Mathf.Lerp(overlayColor.a, 0f, (progress - 0.9f) / 0.1f);
            }
            
            nightOverlay.color = currentOverlay;
        }
    }
    
    void ApplyDayEffect()
    {
        // Camera background
        if (mainCamera != null)
        {
            mainCamera.backgroundColor = dayColor;
        }
        
        // UI Overlay
        if (nightOverlay != null && nightOverlay.gameObject.activeInHierarchy)
        {
            nightOverlay.gameObject.SetActive(false);
            Debug.Log("[SimpleNightEffect] ☀️ Night overlay OFF");
        }
    }
    
    void OnDayStart()
    {
        Debug.Log("[SimpleNightEffect] ☀️ Switching to DAY colors");
        ApplyDayEffect();
    }
    
    void OnNightStart()
    {
        Debug.Log("[SimpleNightEffect] 🌙 Switching to NIGHT colors");
        ApplyNightEffect();
    }
    
    void OnDestroy()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart -= OnDayStart;
            DayNightCycle.I.OnNightStart -= OnNightStart;
        }
    }
}