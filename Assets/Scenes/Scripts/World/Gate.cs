using UnityEngine;

public class Gate : MonoBehaviour, ICombatTarget
{
    [Header("Cài đặt cổng")]
    public int maxHealth = 150;
    public int currentHealth;
    public bool isOpen = true;
    
    [Header("Hình ảnh")]
    public SpriteRenderer gateRenderer;
    public Sprite openSprite;  // Sprite khi cổng mở
    public Sprite closedSprite; // Sprite khi cổng đóng
    public Color healthyColor = Color.white;
    public Color damagedColor = Color.red;
    public Color destroyedColor = Color.gray;
    
    [Header("Collider")]
    public Collider2D gateCollider;
    
    [Header("Hành vi ngày/đêm")]
    public bool autoOpenCloseWithDayNight = true; // Tự động mở/đóng theo ngày đêm
    public float transitionDuration = 1f;
    
    // Ngưỡng máu để thay đổi màu sắc
    private const float DAMAGED_THRESHOLD = 0.5f;
    private const float CRITICAL_THRESHOLD = 0.25f;
    
    // Interface mục tiêu chiến đấu
    public bool IsAlive => currentHealth > 0;
    public bool IsDead => currentHealth <= 0;
    public Vector3 Position => transform.position;
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    
    // Events
    public System.Action<Gate> OnDestroyed;
    public System.Action<Gate> OnRepaired;
    public System.Action<Gate, int> OnDamaged;
    public System.Action<Gate, bool> OnGateToggled;
    
    void Start()
    {
        if (currentHealth <= 0) 
        {
            currentHealth = maxHealth;
        }
        
        if (gateRenderer == null)
        {
            gateRenderer = GetComponent<SpriteRenderer>();
        }
        
        if (gateCollider == null)
        {
            gateCollider = GetComponent<Collider2D>();
        }
        
        // Đăng ký theo chu kỳ ngày đêm
        if (autoOpenCloseWithDayNight)
        {
            SubscribeToDayNightCycle();
        }
        
        UpdateGateState();
        UpdateVisualState();
    }
    
    void OnDestroy()
    {
        // Hủy đăng ký chu kỳ ngày đêm
        if (DayNightCycle.Instance != null)
        {
            DayNightCycle.Instance.OnDayStarted -= OnDayStarted;
            DayNightCycle.Instance.OnNightStarted -= OnNightStarted;
        }
    }
    
    private void SubscribeToDayNightCycle()
    {
        if (DayNightCycle.Instance != null)
        {
            DayNightCycle.Instance.OnDayStarted += OnDayStarted;
            DayNightCycle.Instance.OnNightStarted += OnNightStarted;
            
            // Đặt trạng thái ban đầu dựa trên thời gian hiện tại
            isOpen = DayNightCycle.Instance.IsDay();
            UpdateGateState();
        }
    }
    
    private void OnDayStarted()
    {
        if (IsAlive && autoOpenCloseWithDayNight)
        {
            OpenGate();
        }
    }
    
    private void OnNightStarted()
    {
        if (IsAlive && autoOpenCloseWithDayNight)
        {
            CloseGate();
        }
    }
    
    public void OpenGate()
    {
        if (!IsAlive) return;
        
        isOpen = true;
        UpdateGateState();
        Debug.Log($"[Gate] {name} đã mở");
        OnGateToggled?.Invoke(this, true);
    }
    
    public void CloseGate()
    {
        if (!IsAlive) return;
        
        isOpen = false;
        UpdateGateState();
        Debug.Log($"[Gate] {name} đã đóng");
        OnGateToggled?.Invoke(this, false);
    }
    
    public void ToggleGate()
    {
        if (isOpen)
            CloseGate();
        else
            OpenGate();
    }
    
    private void UpdateGateState()
    {
        // Cập nhật collider - cổng chặn di chuyển khi đóng
        if (gateCollider != null)
        {
            gateCollider.enabled = !isOpen && IsAlive;
        }
        
        // Cập nhật hình ảnh
        if (gateRenderer != null)
        {
            if (openSprite != null && closedSprite != null)
            {
                gateRenderer.sprite = isOpen ? openSprite : closedSprite;
            }
        }
    }
    
    public void TakeDamage(int damage, ICombatTarget attacker = null)
    {
        if (!IsAlive) return;
        
        int actualDamage = Mathf.Min(damage, currentHealth);
        currentHealth -= actualDamage;
        
        Debug.Log($"[Gate] {name} nhận {actualDamage} sát thương. Máu: {currentHealth}/{maxHealth}");
        
        UpdateVisualState();
        OnDamaged?.Invoke(this, actualDamage);
        
        if (!IsAlive)
        {
            Die();
        }
    }
    
    public void Die()
    {
        if (currentHealth > 0) return;
        
        Debug.Log($"[Gate] {name} đã bị phá hủy!");
        
        // Cổng bị phá luôn "mở" (có thể đi qua)
        isOpen = true;
        UpdateGateState();
        UpdateVisualState();
        OnDestroyed?.Invoke(this);
    }
    
    public bool TryRepair(int healAmount)
    {
        if (currentHealth >= maxHealth) return false;
        
        int actualHeal = Mathf.Min(healAmount, maxHealth - currentHealth);
        currentHealth += actualHeal;
        
        Debug.Log($"[Gate] {name} được sửa chữa {actualHeal}. Máu: {currentHealth}/{maxHealth}");
        
        UpdateVisualState();
        
        // Kích hoạt lại hành vi ngày đêm nếu được sửa chữa
        if (IsAlive && autoOpenCloseWithDayNight && DayNightCycle.Instance != null)
        {
            isOpen = DayNightCycle.Instance.IsDay();
            UpdateGateState();
        }
        
        OnRepaired?.Invoke(this);
        return true;
    }
    
    public bool TryRepairWithResources()
    {
        if (currentHealth >= maxHealth) return false;
        
        int missingHealth = maxHealth - currentHealth;
        int repairCost = Mathf.CeilToInt(missingHealth * 0.6f); // Đắt hơn tường một chút
        
        // Tính chi phí tài nguyên
        int woodCost = repairCost / 2;
        int stoneCost = repairCost / 3;
        
        if (ResourceSystem.I != null && ResourceSystem.I.CanPay(0, woodCost, stoneCost))
        {
            if (ResourceSystem.I.TrySpend(0, woodCost, stoneCost))
            {
                TryRepair(missingHealth);
                return true;
            }
        }
        
        return false;
    }
    
    private void UpdateVisualState()
    {
        if (gateRenderer == null) return;
        
        float healthPercent = (float)currentHealth / maxHealth;
        
        if (!IsAlive)
        {
            gateRenderer.color = destroyedColor;
        }
        else if (healthPercent <= CRITICAL_THRESHOLD)
        {
            gateRenderer.color = Color.Lerp(destroyedColor, damagedColor, healthPercent / CRITICAL_THRESHOLD);
        }
        else if (healthPercent <= DAMAGED_THRESHOLD)
        {
            gateRenderer.color = Color.Lerp(damagedColor, healthyColor, (healthPercent - CRITICAL_THRESHOLD) / (DAMAGED_THRESHOLD - CRITICAL_THRESHOLD));
        }
        else
        {
            gateRenderer.color = healthyColor;
        }
    }
    
    public float GetHealthPercent()
    {
        return (float)currentHealth / maxHealth;
    }
    
    public string GetHealthString()
    {
        return $"{currentHealth}/{maxHealth}";
    }
    
    // Menu ngữ cảnh để test
    [ContextMenu("Nhận 50 sát thương")]
    void TestDamage()
    {
        TakeDamage(50);
    }
    
    [ContextMenu("Sửa chữa đầy")]
    void TestRepair()
    {
        TryRepair(maxHealth);
    }
    
    [ContextMenu("Bật/tắt cổng")]
    void TestToggle()
    {
        ToggleGate();
    }
    
    [ContextMenu("Phá hủy cổng")]
    void TestDestroy()
    {
        TakeDamage(currentHealth);
    }
    
    // Debug Gizmos
    void OnDrawGizmosSelected()
    {
        // Thanh máu phía trên cổng
        Vector3 healthBarPos = transform.position + Vector3.up * 2f;
        float healthPercent = IsAlive ? (float)currentHealth / maxHealth : 0f;
        
        // Nền
        Gizmos.color = Color.black;
        Gizmos.DrawCube(healthBarPos, new Vector3(2f, 0.2f, 0));
        
        // Thanh máu
        Gizmos.color = Color.Lerp(Color.red, Color.green, healthPercent);
        Vector3 healthBarSize = new Vector3(2f * healthPercent, 0.15f, 0);
        Vector3 healthBarOffset = new Vector3(-1f + (1f * healthPercent), 0, 0);
        Gizmos.DrawCube(healthBarPos + healthBarOffset, healthBarSize);
        
        // Chỉ báo trạng thái cổng
        Gizmos.color = isOpen ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, 1f);
        
        // Trạng thái collider
        if (gateCollider != null)
        {
            Gizmos.color = gateCollider.enabled ? Color.red : Color.green;
            if (gateCollider is BoxCollider2D box)
            {
                Gizmos.DrawWireCube(transform.position + (Vector3)box.offset, box.size);
            }
        }
    }
    
    void OnGUI()
    {
        if (!Application.isPlaying) return;
        
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.5f);
        if (screenPos.z > 0)
        {
            string gateInfo = $"{currentHealth}/{maxHealth} - {(isOpen ? "MỞ" : "ĐÓNG")}";
            if (!IsAlive) gateInfo += " - ĐÃ PHÁ HỦY";
            
            GUI.Label(new Rect(screenPos.x - 60, Screen.height - screenPos.y, 120, 20), gateInfo);
        }
    }
}