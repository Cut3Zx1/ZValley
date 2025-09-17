using UnityEngine;

/// <summary>
/// Script này kiểm soát việc người dân có thể đi qua tường hay không
/// Ban ngày: Tự do đi lại
/// Ban đêm: Không được ra ngoài tường
/// </summary>
public class WallBoundary : MonoBehaviour
{
    [Header("Cài đặt ranh giới")]
    public bool isGate = false; // Đây có phải là cổng không?
    public bool blocksDuringNight = true; // Chặn vào ban đêm
    public LayerMask citizenLayers = 1 << 8; // Layer của người dân
    
    [Header("Tường có máu")]
    public bool hasHealth = true;
    public int maxHealth = 100;
    public int currentHealth;
    
    [Header("Visual")]
    public SpriteRenderer wallRenderer;
    public Color healthyColor = Color.white;
    public Color damagedColor = Color.red;
    public Color destroyedColor = Color.gray;
    
    private BoxCollider2D wallCollider;
    private bool isNightTime = false;
    private const float DAMAGED_THRESHOLD = 0.5f;
    
    // Events
    public System.Action<WallBoundary> OnWallDestroyed;
    
    void Start()
    {
        wallCollider = GetComponent<BoxCollider2D>();
        if (wallCollider == null)
        {
            wallCollider = gameObject.AddComponent<BoxCollider2D>();
            wallCollider.isTrigger = true; // Bắt đầu là trigger để detect
        }
        
        if (wallRenderer == null)
        {
            wallRenderer = GetComponent<SpriteRenderer>();
        }
        
        // Khởi tạo máu
        if (hasHealth && currentHealth <= 0)
        {
            currentHealth = maxHealth;
        }
        
        // Đăng ký sự kiện ngày đêm
        SubscribeToDayNightCycle();
        
        UpdateWallState();
        UpdateVisual();
        
        Debug.Log($"[WallBoundary] {name} initialized - Gate: {isGate}, Health: {currentHealth}/{maxHealth}");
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
            UpdateWallState();
        }
    }
    
    private void OnDayStarted()
    {
        isNightTime = false;
        UpdateWallState();
        Debug.Log($"[WallBoundary] {name} - Ban ngày: Người dân có thể đi qua");
    }
    
    private void OnNightStarted()
    {
        isNightTime = true;
        UpdateWallState();
        Debug.Log($"[WallBoundary] {name} - Ban đêm: {(isGate ? "Cổng đóng" : "Tường chặn người dân")}");
    }
    
    private void UpdateWallState()
    {
        if (wallCollider == null) return;
        
        bool shouldBlock = false;
        
        if (hasHealth && currentHealth <= 0)
        {
            // Tường bị phá thì không chặn ai
            shouldBlock = false;
        }
        else if (isGate)
        {
            // Cổng: Mở ban ngày, đóng ban đêm
            shouldBlock = isNightTime && blocksDuringNight;
        }
        else
        {
            // Tường thường: Luôn chặn
            shouldBlock = true;
        }
        
        // Chặn = solid collider, không chặn = trigger
        wallCollider.isTrigger = !shouldBlock;
        
        Debug.Log($"[WallBoundary] {name} state: {(shouldBlock ? "BLOCKING" : "PASSABLE")} (Night: {isNightTime}, Health: {currentHealth}/{maxHealth})");
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[WallBoundary] OnTriggerEnter2D: {other.name}, Layer: {other.gameObject.layer}, CitizenLayers: {citizenLayers.value}");
        
        // Kiểm tra nếu là người dân (CitizenBase hoặc Worker)
        if (((1 << other.gameObject.layer) & citizenLayers) != 0)
        {
            Debug.Log($"[WallBoundary] Layer match! Checking components on {other.name}");
            
            CitizenBase citizen = other.GetComponent<CitizenBase>();
            Worker worker = other.GetComponent<Worker>();
            
            Debug.Log($"[WallBoundary] CitizenBase: {(citizen != null ? "Found" : "Null")}, Worker: {(worker != null ? "Found" : "Null")}");
            
            if (citizen != null)
            {
                HandleCitizenAttemptingToPass(citizen, other);
            }
            else if (worker != null)
            {
                HandleWorkerAttemptingToPass(worker, other);
            }
            else
            {
                Debug.LogWarning($"[WallBoundary] {other.name} không có CitizenBase hoặc Worker component!");
            }
        }
        else
        {
            Debug.Log($"[WallBoundary] Layer không khớp. {other.name} layer {other.gameObject.layer} không trong citizenLayers {citizenLayers.value}");
        }
    }
    
    void OnTriggerStay2D(Collider2D other)
    {
        // Kiểm tra liên tục - quan trọng vì Worker có thể di chuyển nhanh
        if (((1 << other.gameObject.layer) & citizenLayers) != 0)
        {
            Worker worker = other.GetComponent<Worker>();
            CitizenBase citizen = other.GetComponent<CitizenBase>();
            
            if (worker != null)
            {
                // Kiểm tra xem có nên chặn không
                bool shouldBlock = ShouldBlockMovement();
                if (shouldBlock)
                {
                    Debug.Log($"[WallBoundary] BLOCKING Worker {worker.name} - đang ở trong trigger!");
                    PushWorkerBack(worker, other);
                }
            }
            else if (citizen != null)
            {
                bool shouldBlock = ShouldBlockMovement();
                if (shouldBlock)
                {
                    Debug.Log($"[WallBoundary] BLOCKING Citizen {citizen.name} - đang ở trong trigger!");
                    PushCitizenBack(citizen, other);
                }
            }
        }
    }
    
    private bool ShouldBlockMovement()
    {
        if (hasHealth && currentHealth <= 0)
        {
            return false; // Tường bị phá - không chặn
        }
        
        if (isGate)
        {
            return isNightTime && blocksDuringNight; // Cổng chỉ chặn ban đêm
        }
        else
        {
            return true; // Tường thường luôn chặn
        }
    }
    
    private void HandleCitizenAttemptingToPass(CitizenBase citizen, Collider2D citizenCollider)
    {
        if (hasHealth && currentHealth <= 0)
        {
            // Tường bị phá - cho đi qua
            Debug.Log($"[WallBoundary] {citizen.name} đi qua tường bị phá");
            return;
        }
        
        if (isGate)
        {
            if (isNightTime && blocksDuringNight)
            {
                // Cổng đóng ban đêm - không cho qua
                Debug.Log($"[WallBoundary] {citizen.name} bị chặn tại cổng ban đêm");
                PushCitizenBack(citizen, citizenCollider);
            }
            else
            {
                // Cổng mở - cho qua
                Debug.Log($"[WallBoundary] {citizen.name} đi qua cổng");
            }
        }
        else
        {
            // Tường thường - không bao giờ cho qua
            Debug.Log($"[WallBoundary] {citizen.name} bị chặn tại tường");
            PushCitizenBack(citizen, citizenCollider);
        }
    }
    
    private void HandleWorkerAttemptingToPass(Worker worker, Collider2D workerCollider)
    {
        if (hasHealth && currentHealth <= 0)
        {
            // Tường bị phá - cho đi qua
            Debug.Log($"[WallBoundary] {worker.name} đi qua tường bị phá");
            return;
        }
        
        if (isGate)
        {
            if (isNightTime && blocksDuringNight)
            {
                // Cổng đóng ban đêm - không cho qua
                Debug.Log($"[WallBoundary] Worker {worker.name} bị chặn tại cổng ban đêm");
                PushWorkerBack(worker, workerCollider);
            }
            else
            {
                // Cổng mở - cho qua
                Debug.Log($"[WallBoundary] Worker {worker.name} đi qua cổng");
            }
        }
        else
        {
            // Tường thường - không bao giờ cho qua
            Debug.Log($"[WallBoundary] Worker {worker.name} bị chặn tại tường");
            PushWorkerBack(worker, workerCollider);
        }
    }
    
    private void PushWorkerBack(Worker worker, Collider2D workerCollider)
    {
        // Đẩy worker về phía trong (tránh xa tường)
        Vector2 wallPos = transform.position;
        Vector2 workerPos = workerCollider.transform.position;
        
        Vector2 pushDirection = (workerPos - wallPos).normalized;
        Vector2 newPosition = wallPos + pushDirection * 3f; // Đẩy ra xa 3 unit (tăng từ 2)
        
        // Cường chế di chuyển - dùng cả Rigidbody và Transform
        Rigidbody2D workerRb = workerCollider.GetComponent<Rigidbody2D>();
        if (workerRb != null)
        {
            workerRb.MovePosition(newPosition);
            workerRb.linearVelocity = Vector2.zero; // Dừng hẳn
        }
        
        // Cường chế transform (vì Worker dùng transform.Translate)
        workerCollider.transform.position = newPosition;
        
        Debug.Log($"[WallBoundary] CƯơNG CHẾ ĐẨY Worker {worker.name} từ {workerPos} về {newPosition}");
    }
    
    private void PushCitizenBack(CitizenBase citizen, Collider2D citizenCollider)
    {
        // Đẩy người dân về phía trong (tránh xa tường)
        Vector2 wallPos = transform.position;
        Vector2 citizenPos = citizenCollider.transform.position;
        
        Vector2 pushDirection = (citizenPos - wallPos).normalized;
        Vector2 newPosition = wallPos + pushDirection * 2f; // Đẩy ra xa 2 unit
        
        // Di chuyển người dân
        Rigidbody2D citizenRb = citizenCollider.GetComponent<Rigidbody2D>();
        if (citizenRb != null)
        {
            citizenRb.MovePosition(newPosition);
        }
        else
        {
            citizenCollider.transform.position = newPosition;
        }
        
        Debug.Log($"[WallBoundary] Đẩy {citizen.name} về vị trí {newPosition}");
    }
    
    // Hệ thống máu cho tường
    public void TakeDamage(int damage)
    {
        if (!hasHealth) return;
        
        int actualDamage = Mathf.Min(damage, currentHealth);
        currentHealth -= actualDamage;
        
        Debug.Log($"[WallBoundary] {name} nhận {actualDamage} sát thương. Máu: {currentHealth}/{maxHealth}");
        
        UpdateVisual();
        
        if (currentHealth <= 0)
        {
            OnWallDestroyed?.Invoke(this);
            Debug.Log($"[WallBoundary] {name} đã bị phá hủy!");
        }
        
        UpdateWallState();
    }
    
    public void RepairWall(int healAmount)
    {
        if (!hasHealth) return;
        
        int actualHeal = Mathf.Min(healAmount, maxHealth - currentHealth);
        currentHealth += actualHeal;
        
        Debug.Log($"[WallBoundary] {name} được sửa chữa {actualHeal}. Máu: {currentHealth}/{maxHealth}");
        
        UpdateVisual();
        UpdateWallState();
    }
    
    private void UpdateVisual()
    {
        if (wallRenderer == null || !hasHealth) return;
        
        float healthPercent = (float)currentHealth / maxHealth;
        
        if (currentHealth <= 0)
        {
            wallRenderer.color = destroyedColor;
        }
        else if (healthPercent <= DAMAGED_THRESHOLD)
        {
            wallRenderer.color = Color.Lerp(destroyedColor, damagedColor, healthPercent / DAMAGED_THRESHOLD);
        }
        else
        {
            wallRenderer.color = Color.Lerp(damagedColor, healthyColor, (healthPercent - DAMAGED_THRESHOLD) / (1f - DAMAGED_THRESHOLD));
        }
    }
    
    public bool IsDestroyed()
    {
        return hasHealth && currentHealth <= 0;
    }
    
    public bool IsGateOpen()
    {
        if (!isGate) return false;
        if (IsDestroyed()) return true; // Cổng bị phá = mở
        return !isNightTime || !blocksDuringNight;
    }
    
    // Context menu để test
    [ContextMenu("Nhận 25 sát thương")]
    void TestDamage()
    {
        TakeDamage(25);
    }
    
    [ContextMenu("Sửa chữa đầy")]
    void TestRepair()
    {
        RepairWall(maxHealth);
    }
    
    [ContextMenu("Phá hủy")]
    void TestDestroy()
    {
        TakeDamage(currentHealth);
    }
    
    void OnDrawGizmosSelected()
    {
        // Vẽ collider
        if (wallCollider != null)
        {
            Gizmos.color = wallCollider.isTrigger ? Color.green : Color.red;
            Gizmos.DrawWireCube(transform.position + (Vector3)wallCollider.offset, wallCollider.size);
        }
        
        // Thanh máu
        if (hasHealth)
        {
            Vector3 healthBarPos = transform.position + Vector3.up * 1.5f;
            float healthPercent = (float)currentHealth / maxHealth;
            
            // Nền
            Gizmos.color = Color.black;
            Gizmos.DrawCube(healthBarPos, new Vector3(1.5f, 0.15f, 0));
            
            // Thanh máu
            Gizmos.color = Color.Lerp(Color.red, Color.green, healthPercent);
            Vector3 healthSize = new Vector3(1.5f * healthPercent, 0.1f, 0);
            Vector3 healthOffset = new Vector3(-0.75f + (0.75f * healthPercent), 0, 0);
            Gizmos.DrawCube(healthBarPos + healthOffset, healthSize);
        }
        
        // Chỉ báo loại
        Gizmos.color = isGate ? Color.blue : Color.gray;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.3f);
        
        // Trạng thái ngày/đêm
        if (Application.isPlaying)
        {
            Gizmos.color = isNightTime ? Color.magenta : Color.yellow;
            Gizmos.DrawWireSphere(transform.position + Vector3.down * 0.5f, 0.2f);
        }
    }
}