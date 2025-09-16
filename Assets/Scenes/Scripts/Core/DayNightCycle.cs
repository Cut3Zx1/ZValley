using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayNightCycle : MonoBehaviour
{
    public static DayNightCycle I;
    
    [Header("Day/Night Settings - TEST MODE")]
    public float dayDuration = 20f; // 20 giây = 1 ngày (test)
    public float nightDuration = 10f; // 10 giây = 1 đêm (test)
    
    [Header("Lighting")]
    public Light2D globalLight;
    public Color dayColor = Color.white;
    public Color nightColor = new Color(0.2f, 0.2f, 0.4f, 1f);
    public float dayIntensity = 1f;
    public float nightIntensity = 0.3f;
    
    [Header("Current State")]
    public bool isNight = false;
    public float currentTime = 0f;
    public int currentDay = 1;
    public float timeProgress = 0f; // 0-1, 0=bắt đầu chu kỳ, 1=kết thúc chu kỳ
    
    [Header("Debug")]
    public bool fastTime = false; // Bật để test nhanh
    public KeyCode toggleTimeKey = KeyCode.T;
    
    // Events
    public System.Action OnDayStart;
    public System.Action OnNightStart;
    public System.Action<int> OnNewDay;
    
    private float totalCycleTime;
    private bool wasNight = false;
    
    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }
    
    void Start()
    {
        totalCycleTime = dayDuration + nightDuration;
        
        // Tìm Global Light nếu chưa assign
        if (globalLight == null)
        {
            globalLight = FindObjectOfType<Light2D>();
            if (globalLight == null)
            {
                Debug.LogWarning("[DayNight] Không tìm thấy Light2D! Tự động tạo...");
                CreateGlobalLight();
            }
        }
        
        // Bắt đầu ban ngày
        isNight = false;
        currentTime = 0f;
        currentDay = 1;
        
        // Cập nhật state và lighting ban đầu
        UpdateTimeState();
        UpdateLighting();
        
        Debug.Log($"[DayNight] 🌅 Cycle started! Day: {dayDuration}s, Night: {nightDuration}s, Total: {totalCycleTime}s");
        Debug.Log($"[DayNight] 📝 Press F to force night, G to force day");
    }
    
    void Update()
    {
        // Debug toggle
        if (Input.GetKeyDown(toggleTimeKey))
        {
            fastTime = !fastTime;
            Debug.Log($"[DayNight] Fast time: {fastTime}");
        }
        
        // Force night/day hotkeys
        if (Input.GetKeyDown(KeyCode.F))
        {
            ForceNight();
        }
        
        if (Input.GetKeyDown(KeyCode.G))
        {
            ForceDay();
        }
        
        // Update time
        float timeSpeed = fastTime ? 10f : 1f;
        currentTime += Time.deltaTime * timeSpeed;
        
        // Debug time every 5 seconds (real time)
        if (Time.time % 5f < Time.deltaTime)
        {
            Debug.Log($"[DayNight] 🕰️ Time: {currentTime:F1}s/{totalCycleTime}s, Phase: {(isNight ? "NIGHT" : "DAY")}, Progress: {timeProgress:P1}");
        }
        
        // Calculate progress and phase
        UpdateTimeState();
        UpdateLighting();
        
        // Check for phase changes
        CheckPhaseChanges();
    }
    
    void UpdateTimeState()
    {
        // Tính toán phase hiện tại TRƯỚC khi reset
        wasNight = isNight;
        
        if (currentTime < dayDuration)
        {
            // Ban ngày
            isNight = false;
            timeProgress = currentTime / dayDuration;
        }
        else
        {
            // Ban đêm  
            isNight = true;
            float nightTime = currentTime - dayDuration;
            timeProgress = nightTime / nightDuration;
        }
        
        // Reset cycle khi hết thời gian (SAU KHI đã tính phase)
        if (currentTime >= totalCycleTime)
        {
            currentTime = 0f;
            currentDay++;
            OnNewDay?.Invoke(currentDay);
            Debug.Log($"[DayNight] 📅 Cycle complete! Starting Day #{currentDay}");
        }
    }
    
    void CheckPhaseChanges()
    {
        // Day -> Night
        if (!wasNight && isNight)
        {
            OnNightStart?.Invoke();
            Debug.Log($"[DayNight] 🌙 Night started! Day #{currentDay}");
        }
        
        // Night -> Day
        if (wasNight && !isNight)
        {
            OnDayStart?.Invoke();
            Debug.Log($"[DayNight] ☀️ Day started! Day #{currentDay}");
        }
    }
    
    void UpdateLighting()
    {
        if (globalLight == null) 
        {
            Debug.LogWarning("[DayNight] Global Light is null! Cannot update lighting.");
            return;
        }
        
        Color targetColor;
        float targetIntensity;
        
        if (isNight)
        {
            // Ban đêm - lerp từ day sang night dựa trên progress
            float nightProgress = timeProgress;
            
            if (nightProgress < 0.1f)
            {
                // Chuyển từ ngày sang đêm (10% đầu của đêm)
                float t = nightProgress / 0.1f;
                targetColor = Color.Lerp(dayColor, nightColor, t);
                targetIntensity = Mathf.Lerp(dayIntensity, nightIntensity, t);
            }
            else if (nightProgress > 0.9f)
            {
                // Chuyển từ đêm sang ngày (10% cuối của đêm)
                float t = (nightProgress - 0.9f) / 0.1f;
                targetColor = Color.Lerp(nightColor, dayColor, t);
                targetIntensity = Mathf.Lerp(nightIntensity, dayIntensity, t);
            }
            else
            {
                // Giữa đêm - TỐI TỐI!
                targetColor = nightColor;
                targetIntensity = nightIntensity;
            }
        }
        else
        {
            // Ban ngày - SÁNG!
            targetColor = dayColor;
            targetIntensity = dayIntensity;
        }
        
        // Áp dụng lighting
        globalLight.color = targetColor;
        globalLight.intensity = targetIntensity;
        
        // Debug khi đổi phase
        if (wasNight != isNight)
        {
            Debug.Log($"[DayNight] 💡 Lighting changed! Phase: {(isNight ? "NIGHT" : "DAY")}, Color: {targetColor}, Intensity: {targetIntensity}");
        }
        
        // Fallback: Cũng set Camera background color
        if (Camera.main != null)
        {
            Camera.main.backgroundColor = targetColor * 0.5f;
        }
        
        // Visual effect: Tạo overlay nếu cần
        CreateNightOverlay();
    }
    
    // API Methods
    public string GetTimeString()
    {
        if (isNight)
        {
            return $"Night {currentDay} ({timeProgress:P0})";
        }
        else
        {
            return $"Day {currentDay} ({timeProgress:P0})";
        }
    }
    
    public float GetTimeOfDay()
    {
        // Trả về 0-1, 0=sáng, 0.5=trưa, 1=tối
        if (isNight)
        {
            return 0.5f + (timeProgress * 0.5f); // 0.5-1.0
        }
        else
        {
            return timeProgress * 0.5f; // 0-0.5
        }
    }
    
    public void ForceNight()
    {
        currentTime = dayDuration;
        Debug.Log("[DayNight] Forced to night!");
    }
    
    public void ForceDay()
    {
        currentTime = 0f;
        Debug.Log("[DayNight] Forced to day!");
    }
    
    void CreateGlobalLight()
    {
        // Tạo GameObject cho Global Light
        GameObject lightGO = new GameObject("Global Light 2D");
        lightGO.transform.SetParent(transform);
        
        // Thêm Light2D component
        globalLight = lightGO.AddComponent<Light2D>();
        globalLight.lightType = Light2D.LightType.Global;
        globalLight.color = dayColor;
        globalLight.intensity = dayIntensity;
        
        Debug.Log("[DayNight] ✅ Tạo Global Light 2D thành công!");
    }
    
    void CreateNightOverlay()
    {
        // Tạm bỏ - sẽ implement sau nếu cần
        // Có thể tạo UI overlay màu tối cho night effect
    }
    
    void OnGUI()
    {
        // Debug UI
        GUILayout.BeginArea(new Rect(Screen.width - 250, 10, 240, 150));
        GUILayout.Label("=== DAY/NIGHT CYCLE ===");
        GUILayout.Label($"Time: {GetTimeString()}");
        GUILayout.Label($"Day #{currentDay}");
        GUILayout.Label($"Phase: {(isNight ? "🌙 NIGHT" : "☀️ DAY")}");
        GUILayout.Label($"Progress: {timeProgress:P1}");
        GUILayout.Label($"Fast Mode: {(fastTime ? "ON" : "OFF")} (Press T)");
        GUILayout.Label($"Light: {(globalLight != null ? "OK" : "NULL")}");
        
        if (GUILayout.Button("Force Night (F)"))
        {
            ForceNight();
        }
        
        if (GUILayout.Button("Force Day (G)"))
        {
            ForceDay();
        }
        
        GUILayout.EndArea();
    }
}