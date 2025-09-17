using UnityEngine;

/// <summary>
/// Script đơn giản cho cổng - chỉ chặn người dân ban đêm
/// </summary>
public class SimpleGate : MonoBehaviour
{
    [Header("Cài đặt cổng")]
    public LayerMask citizenLayers = 1 << 8; // Layer của người dân
    public bool blockDuringNight = true; // Chặn vào ban đêm
    
    [Header("Visual (Tùy chọn)")]
    public SpriteRenderer gateRenderer;
    public Sprite openSprite;
    public Sprite closedSprite;
    
    private BoxCollider2D gateCollider;
    private bool isNightTime = false;
    
    void Start()
    {
        // Lấy hoặc tạo collider
        gateCollider = GetComponent<BoxCollider2D>();
        if (gateCollider == null)
        {
            gateCollider = gameObject.AddComponent<BoxCollider2D>();
        }
        
        // Lấy renderer nếu có
        if (gateRenderer == null)
        {
            gateRenderer = GetComponent<SpriteRenderer>();
        }
        
        // Đăng ký sự kiện ngày đêm
        SubscribeToDayNightCycle();
        
        // Cập nhật trạng thái ban đầu
        UpdateGateState();
        
        Debug.Log($"[SimpleGate] {name} đã khởi tạo");
    }
    
    void OnDestroy()
    {
        // Hủy đăng ký
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart -= OnDayStarted;
            DayNightCycle.I.OnNightStart -= OnNightStarted;
        }
    }
    
    private void SubscribeToDayNightCycle()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart += OnDayStarted;
            DayNightCycle.I.OnNightStart += OnNightStarted;
            
            // Đặt trạng thái ban đầu
            isNightTime = DayNightCycle.I.isNight;
        }
    }
    
    private void OnDayStarted()
    {
        isNightTime = false;
        UpdateGateState();
        Debug.Log($"[SimpleGate] {name} - Ban ngày: Cổng MỞ");
    }
    
    private void OnNightStarted()
    {
        isNightTime = true;
        UpdateGateState();
        Debug.Log($"[SimpleGate] {name} - Ban đêm: Cổng ĐÓNG");
    }
    
    private void UpdateGateState()
    {
        if (gateCollider == null) return;
        
        bool shouldBlock = isNightTime && blockDuringNight;
        
        // Cổng mở = Trigger (cho đi qua), Cổng đóng = Solid (chặn)
        gateCollider.isTrigger = !shouldBlock;
        
        // Cập nhật sprite nếu có
        if (gateRenderer != null && openSprite != null && closedSprite != null)
        {
            gateRenderer.sprite = shouldBlock ? closedSprite : openSprite;
        }
        
        Debug.Log($"[SimpleGate] {name} trạng thái: {(shouldBlock ? "ĐÓNG (Chặn)" : "MỞ (Cho qua)")}");
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ được gọi khi cổng mở (isTrigger = true)
        if (((1 << other.gameObject.layer) & citizenLayers) != 0)
        {
            Debug.Log($"[SimpleGate] {other.name} đi qua cổng (cổng đang mở)");
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Được gọi khi cổng đóng (isTrigger = false) và có người đụng vào
        if (((1 << collision.gameObject.layer) & citizenLayers) != 0)
        {
            Debug.Log($"[SimpleGate] {collision.gameObject.name} bị chặn tại cổng (cổng đang đóng)");
        }
    }
    
    // API công khai
    public bool IsOpen()
    {
        return !isNightTime || !blockDuringNight;
    }
    
    public bool IsClosed()
    {
        return isNightTime && blockDuringNight;
    }
    
    // Context menu để test
    [ContextMenu("Đóng cổng")]
    public void CloseGate()
    {
        isNightTime = true;
        blockDuringNight = true;
        UpdateGateState();
    }
    
    [ContextMenu("Mở cổng")]
    public void OpenGate()
    {
        isNightTime = false;
        UpdateGateState();
    }
    
    void OnDrawGizmosSelected()
    {
        // Vẽ collider
        if (gateCollider != null)
        {
            Gizmos.color = gateCollider.isTrigger ? Color.green : Color.red;
            Vector3 center = transform.position + (Vector3)gateCollider.offset;
            Gizmos.DrawWireCube(center, gateCollider.size);
        }
        
        // Chỉ báo trạng thái
        if (Application.isPlaying)
        {
            Gizmos.color = IsOpen() ? Color.green : Color.red;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 1.5f, 0.3f);
            
            // Hiển thị ngày/đêm
            Gizmos.color = isNightTime ? Color.blue : Color.yellow;
            Gizmos.DrawWireSphere(transform.position + Vector3.down * 0.5f, 0.2f);
        }
    }
    
    void OnGUI()
    {
        if (!Application.isPlaying || Camera.main == null) return;
        
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f);
        if (screenPos.z > 0 && screenPos.x >= 0 && screenPos.x <= Screen.width && screenPos.y >= 0 && screenPos.y <= Screen.height)
        {
            string gateInfo = IsOpen() ? "MỞ" : "ĐÓNG";
            GUI.Label(new Rect(screenPos.x - 20, Screen.height - screenPos.y, 40, 20), gateInfo);
        }
    }
}