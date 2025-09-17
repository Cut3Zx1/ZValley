using UnityEngine;

/// <summary>
/// Script này chặn Worker di chuyển khi gặp tường
/// Vì Worker dùng Transform.Translate nên bỏ qua Physics collision
/// </summary>
public class MovementBlocker : MonoBehaviour
{
    [Header("Movement Blocking")]
    public LayerMask obstacleLayer = (1 << 10) | (1 << 20); // Layer 10 và 20 cho tường/cổng
    public float checkRadius = 0.5f;
    public float minDistanceFromWall = 0.6f;
    
    private Vector3 lastValidPosition;
    private Worker worker;
    
    void Start()
    {
        worker = GetComponent<Worker>();
        lastValidPosition = transform.position;
        
        Debug.Log($"[MovementBlocker] Attached to {name}");
    }
    
    void Update()
    {
        CheckMovementBlocking();
    }
    
    void LateUpdate()
    {
        // Kiểm tra lại sau khi tất cả movement đã hoàn thành
        CheckMovementBlocking();
    }
    
    private void CheckMovementBlocking()
    {
        Vector3 currentPosition = transform.position;
        
        // DEBUG: In ra thông tin mỗi frame
        if (Time.frameCount % 60 == 0) // Mỗi 60 frame (khoảng 1 giây)
        {
            Debug.Log($"[MovementBlocker] {name} - Position: {currentPosition}, ObstacleLayer: {obstacleLayer.value}");
        }
        
        // Kiểm tra xem vị trí hiện tại có bị chặn không
        if (IsPositionBlocked(currentPosition))
        {
            // Đẩy Worker về vị trí hợp lệ cuối cùng
            Debug.LogError($"[MovementBlocker] *** FORCE BLOCKING *** Worker {name} bị chặn tại {currentPosition}, CƯờNG CHẾ đẩy về {lastValidPosition}");
            
            // CƯờng chế vị trí - không cho Worker thoát
            transform.position = lastValidPosition;
            
            // Dừng Worker hoàn toàn
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
            
            // Thử reset Worker goal nếu có thể
            if (worker != null)
            {
                // Nếu Worker có public goal field, reset nó
                var goalField = typeof(Worker).GetField("goal", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (goalField != null)
                {
                    goalField.SetValue(worker, (Vector2)lastValidPosition);
                    Debug.Log($"[MovementBlocker] Reset Worker goal to {lastValidPosition}");
                }
            }
        }
        else
        {
            // Vị trí hợp lệ - cập nhật lastValidPosition
            lastValidPosition = currentPosition;
        }
    }
    
    private bool IsPositionBlocked(Vector3 position)
    {
        // Kiểm tra xem có collider nào chặn đường không
        Collider2D hitCollider = Physics2D.OverlapCircle(position, checkRadius, obstacleLayer);
        
        // DEBUG: Kiểm tra xem có SimpleWall/SimpleGate nào không (bỏ qua layer)
        Collider2D[] allCollidersAnyLayer = Physics2D.OverlapCircleAll(position, checkRadius);
        SimpleWall anyWall = null;
        SimpleGate anyGate = null;
        
        foreach (var col in allCollidersAnyLayer)
        {
            if (anyWall == null) anyWall = col.GetComponent<SimpleWall>();
            if (anyGate == null) anyGate = col.GetComponent<SimpleGate>();
        }
        
        if (anyWall != null || anyGate != null)
        {
            string foundInfo = "";
            if (anyWall != null) foundInfo += $"Wall:{anyWall.name}(Layer{anyWall.gameObject.layer}) ";
            if (anyGate != null) foundInfo += $"Gate:{anyGate.name}(Layer{anyGate.gameObject.layer}) ";
            Debug.LogWarning($"[MovementBlocker] Found Wall/Gate but layer mismatch! {foundInfo} - Expected Layer: {LayerMask.LayerToName(10)}");
        }
        
        // DEBUG: Kiểm tra tất cả colliders trong vùng
        Collider2D[] allColliders = Physics2D.OverlapCircleAll(position, checkRadius);
        if (allColliders.Length > 0 && Time.frameCount % 120 == 0)
        {
            Debug.Log($"[MovementBlocker] Found {allColliders.Length} colliders at {position}:");
            foreach (var col in allColliders)
            {
                SimpleWall wall = col.GetComponent<SimpleWall>();
                SimpleGate gate = col.GetComponent<SimpleGate>();
                string componentInfo = "";
                if (wall != null) componentInfo = " [SimpleWall]";
                else if (gate != null) componentInfo = " [SimpleGate]";
                
                Debug.Log($"  - {col.name} (Layer {col.gameObject.layer}){componentInfo}");
            }
        }
        
        // Kiểm tra Wall/Gate ở bất kỳ layer nào (fix layer mismatch)
        if (anyWall != null || anyGate != null)
        {
            Debug.LogWarning($"[MovementBlocker] Testing Wall/Gate blocking (ignoring layer for now)...");
            
            if (anyWall != null)
            {
                bool wallBlocks = anyWall.blockMovement && !anyWall.IsDestroyed();
                Debug.LogWarning($"[MovementBlocker] Wall {anyWall.name}: blockMovement={anyWall.blockMovement}, isDestroyed={anyWall.IsDestroyed()}, willBlock={wallBlocks}");
                if (wallBlocks)
                {
                    Debug.LogError($"[MovementBlocker] *** BLOCKED BY WALL: {anyWall.name} (Layer {anyWall.gameObject.layer}) ***");
                    return true;
                }
            }
            
            if (anyGate != null)
            {
                bool gateBlocks = anyGate.IsClosed();
                Debug.LogWarning($"[MovementBlocker] Gate {anyGate.name}: isClosed={anyGate.IsClosed()}, willBlock={gateBlocks}");
                if (gateBlocks)
                {
                    Debug.LogError($"[MovementBlocker] *** BLOCKED BY CLOSED GATE: {anyGate.name} (Layer {anyGate.gameObject.layer}) ***");
                    return true;
                }
            }
        }
        
        if (hitCollider != null)
        {
            Debug.Log($"[MovementBlocker] Hit collider: {hitCollider.name} (Layer {hitCollider.gameObject.layer}) at position {position}");
            
            // Kiểm tra xem có phải là tường không (code cũ)
            SimpleWall wall = hitCollider.GetComponent<SimpleWall>();
            SimpleGate gate = hitCollider.GetComponent<SimpleGate>();
            
            if (wall != null)
            {
                // Tường luôn chặn (trừ khi bị phá)
                bool wallBlocks = wall.blockMovement && !wall.IsDestroyed();
                Debug.Log($"[MovementBlocker] Wall {wall.name}: blockMovement={wall.blockMovement}, isDestroyed={wall.IsDestroyed()}, willBlock={wallBlocks}");
                if (wallBlocks)
                {
                    Debug.LogWarning($"[MovementBlocker] *** BLOCKED BY WALL: {wall.name} ***");
                    return true;
                }
            }
            else if (gate != null)
            {
                // Cổng chỉ chặn khi đóng
                bool gateBlocks = gate.IsClosed();
                Debug.Log($"[MovementBlocker] Gate {gate.name}: isClosed={gate.IsClosed()}, willBlock={gateBlocks}");
                if (gateBlocks)
                {
                    Debug.LogWarning($"[MovementBlocker] *** BLOCKED BY CLOSED GATE: {gate.name} ***");
                    return true;
                }
            }
            else
            {
                // Obstacle khác
                Debug.LogWarning($"[MovementBlocker] *** BLOCKED BY OBSTACLE: {hitCollider.name} ***");
                return true;
            }
        }
        else
        {
            // DEBUG: Không có obstacle nào trong obstacleLayer
            if (Time.frameCount % 300 == 0) // 5 giây 1 lần
            {
                Debug.Log($"[MovementBlocker] No obstacles found at {position} for layer {obstacleLayer.value}");
            }
        }
        
        return false;
    }
    
    // Kiểm tra xem Worker có thể di chuyển đến vị trí không
    public bool CanMoveTo(Vector3 targetPosition)
    {
        return !IsPositionBlocked(targetPosition);
    }
    
    // Tìm vị trí gần nhất có thể di chuyển đến
    public Vector3 GetNearestValidPosition(Vector3 desiredPosition)
    {
        if (!IsPositionBlocked(desiredPosition))
        {
            return desiredPosition;
        }
        
        // Thử các hướng xung quanh
        Vector3[] directions = {
            Vector3.up,
            Vector3.down,
            Vector3.left,
            Vector3.right,
            Vector3.up + Vector3.left,
            Vector3.up + Vector3.right,
            Vector3.down + Vector3.left,
            Vector3.down + Vector3.right
        };
        
        foreach (var direction in directions)
        {
            Vector3 testPosition = desiredPosition + direction * minDistanceFromWall;
            if (!IsPositionBlocked(testPosition))
            {
                return testPosition;
            }
        }
        
        // Không tìm được vị trí hợp lệ - trả về lastValidPosition
        return lastValidPosition;
    }
    
    void OnDrawGizmosSelected()
    {
        // Vẽ vùng kiểm tra
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, checkRadius);
        
        // Vẽ vị trí hợp lệ cuối cùng
        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(lastValidPosition, 0.2f);
            
            // Vẽ đường từ vị trí hiện tại đến vị trí hợp lệ
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, lastValidPosition);
        }
    }
}