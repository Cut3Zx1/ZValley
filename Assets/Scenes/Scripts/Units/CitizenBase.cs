using UnityEngine;

public enum CitizenRole
{
    Worker,     // Gathers resources during day, sleeps at night
    Defender    // Sleeps during day, defends at night
}

public enum CitizenState
{
    Idle,
    Working,        // Worker gathering resources
    Defending,      // Defender fighting enemies
    Sleeping,       // Inactive during off-shift
    MovingToPost    // Transitioning to work/defense position
}

[RequireComponent(typeof(Rigidbody2D))]
public abstract class CitizenBase : MonoBehaviour, ICombatTarget
{
    [Header("Citizen Settings")]
    public CitizenRole role = CitizenRole.Worker;
    public float moveSpeed = 4f;
    public Transform sleepPosition;  // Where citizen sleeps (house/barracks)
    
    [Header("Combat (for Defenders)")]
    public Health health;
    public MeleeAttacker attacker;
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    // State
    public CitizenState CurrentState { get; private set; }
    protected Rigidbody2D rb;
    protected Vector2 targetPosition;
    protected bool isNightTime = false;
    protected bool isRegisteredWithPeopleSystem = false;
    
    // Combat Target Interface
    public bool IsAlive => health != null ? health.IsAlive : true;
    public bool IsDead => health != null ? !health.IsAlive : false;
    public Vector3 Position => transform.position;
    public int MaxHealth => health != null ? health.maxHealth : 100;
    public int CurrentHealth => health != null ? health.currentHealth : 100;
    
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Get health and attacker components (especially important for defenders)
        if (health == null) health = GetComponent<Health>();
        if (attacker == null) attacker = GetComponent<MeleeAttacker>();
        
        CurrentState = CitizenState.Idle;
        targetPosition = transform.position;
    }
    
    protected virtual void Start()
    {
        RegisterWithPeopleSystem();
        SubscribeToDayNightEvents();
        
        // Set initial sleep position if not assigned
        if (sleepPosition == null)
        {
            sleepPosition = FindNearestHouse();
        }
        
        // Start with correct behavior based on current time
        if (DayNightCycle.I != null)
        {
            isNightTime = DayNightCycle.I.isNight;
            OnTimeChanged(isNightTime);
        }
    }
    
    protected virtual void OnDestroy()
    {
        UnregisterFromPeopleSystem();
        UnsubscribeFromDayNightEvents();
    }
    
    protected virtual void Update()
    {
        HandleMovement();
        HandleStateLogic();
    }
    
    protected virtual void HandleMovement()
    {
        if (CurrentState == CitizenState.Sleeping) return;
        
        Vector2 currentPos = rb.position;
        float distance = Vector2.Distance(currentPos, targetPosition);
        
        if (distance > 0.2f)
        {
            Vector2 direction = (targetPosition - currentPos).normalized;
            rb.MovePosition(currentPos + direction * moveSpeed * Time.deltaTime);
        }
    }
    
    protected abstract void HandleStateLogic();
    
    // Day/Night Event Handling
    protected virtual void SubscribeToDayNightEvents()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart += OnDayStarted;
            DayNightCycle.I.OnNightStart += OnNightStarted;
        }
    }
    
    protected virtual void UnsubscribeFromDayNightEvents()
    {
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnDayStart -= OnDayStarted;
            DayNightCycle.I.OnNightStart -= OnNightStarted;
        }
    }
    
    protected virtual void OnDayStarted()
    {
        isNightTime = false;
        OnTimeChanged(false);
    }
    
    protected virtual void OnNightStarted()
    {
        isNightTime = true;
        OnTimeChanged(true);
    }
    
    protected abstract void OnTimeChanged(bool isNight);
    
    // People System Integration
    protected virtual void RegisterWithPeopleSystem()
    {
        if (PeopleSystem.I != null && !isRegisteredWithPeopleSystem)
        {
            if (PeopleSystem.I.RegisterWorker()) // Use existing API for now
            {
                isRegisteredWithPeopleSystem = true;
                Debug.Log($"[{role}] {name} registered with PeopleSystem");
            }
            else
            {
                Debug.LogWarning($"[{role}] {name} failed to register - no idle population");
            }
        }
    }
    
    protected virtual void UnregisterFromPeopleSystem()
    {
        if (PeopleSystem.I != null && isRegisteredWithPeopleSystem)
        {
            PeopleSystem.I.UnregisterWorker(died: !IsAlive);
            isRegisteredWithPeopleSystem = false;
        }
    }
    
    // Utility Methods
    protected Transform FindNearestHouse()
    {
        // Find nearest house or use warehouse as fallback
        if (Warehouse.I != null && Warehouse.I.dropPoint != null)
        {
            return Warehouse.I.dropPoint;
        }
        return transform; // Use current position as fallback
    }
    
    protected void SetState(CitizenState newState)
    {
        if (CurrentState != newState)
        {
            CitizenState oldState = CurrentState;
            CurrentState = newState;
            OnStateChanged(oldState, newState);
        }
    }
    
    protected virtual void OnStateChanged(CitizenState oldState, CitizenState newState)
    {
        if (showDebugInfo)
        {
            Debug.Log($"[{role}] {name}: {oldState} -> {newState}");
        }
    }
    
    // Combat Target Interface Implementation
    public virtual void TakeDamage(int damage, ICombatTarget attacker = null)
    {
        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
    
    public virtual void Die()
    {
        if (health != null)
        {
            health.Die();
        }
    }
    
    // Debug
    protected virtual void OnDrawGizmosSelected()
    {
        if (sleepPosition != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, sleepPosition.position);
            Gizmos.DrawWireSphere(sleepPosition.position, 0.5f);
        }
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(targetPosition, 0.3f);
        
        // Show state
        if (Application.isPlaying)
        {
            Gizmos.color = GetStateColor();
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.5f, 0.2f);
        }
    }
    
    protected Color GetStateColor()
    {
        return CurrentState switch
        {
            CitizenState.Idle => Color.white,
            CitizenState.Working => Color.green,
            CitizenState.Defending => Color.red,
            CitizenState.Sleeping => Color.blue,
            CitizenState.MovingToPost => Color.yellow,
            _ => Color.gray
        };
    }
}