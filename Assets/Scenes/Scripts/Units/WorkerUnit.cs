using UnityEngine;
using System.Collections;

public class WorkerUnit : CitizenBase
{
    [Header("Worker Settings")]
    public int carryCapacity = 10;
    public float gatherDelay = 1f;        // Time between gathering attempts
    
    [Header("Resource Priorities")]
    public ResourceTypeSO[] preferredResources; // Prioritize certain resources
    
    // Worker State
    private ResourceNode currentTarget;
    private int carrying = 0;
    private ResourceTypeSO carryingType;
    private Coroutine gatherCoroutine;
    
    protected override void Awake()
    {
        base.Awake();
        role = CitizenRole.Worker;
    }
    
    protected override void HandleStateLogic()
    {
        switch (CurrentState)
        {
            case CitizenState.Idle:
                if (!isNightTime)
                {
                    FindResourceNode();
                    if (currentTarget != null)
                    {
                        SetState(CitizenState.Working);
                        targetPosition = currentTarget.transform.position;
                    }
                }
                break;
                
            case CitizenState.Working:
                if (isNightTime)
                {
                    // Night time - go to sleep
                    StopGathering();
                    GoToSleep();
                }
                else if (currentTarget == null || currentTarget.Depleted)
                {
                    // Current target is gone/depleted
                    StopGathering();
                    if (carrying > 0)
                    {
                        GoToWarehouse();
                    }
                    else
                    {
                        SetState(CitizenState.Idle);
                    }
                }
                else if (carrying >= carryCapacity)
                {
                    // Inventory full - go to warehouse
                    StopGathering();
                    GoToWarehouse();
                }
                else
                {
                    // Check if we're at target and start gathering
                    CheckAndStartGathering();
                }
                break;
                
            case CitizenState.MovingToPost:
                // Check if we reached destination
                if (Vector2.Distance(rb.position, targetPosition) < 0.3f)
                {
                    if (currentTarget == null)
                    {
                        // Reached warehouse - drop off resources
                        DropOffResources();
                        SetState(CitizenState.Idle);
                    }
                    else if (isNightTime)
                    {
                        // Reached sleep position
                        SetState(CitizenState.Sleeping);
                    }
                }
                break;
                
            case CitizenState.Sleeping:
                if (!isNightTime)
                {
                    // Day started - wake up and start working
                    SetState(CitizenState.Idle);
                }
                break;
        }
    }
    
    protected override void OnTimeChanged(bool isNight)
    {
        if (isNight)
        {
            // Night started - workers go to sleep
            if (CurrentState != CitizenState.Sleeping)
            {
                GoToSleep();
            }
        }
        else
        {
            // Day started - workers wake up
            if (CurrentState == CitizenState.Sleeping)
            {
                SetState(CitizenState.Idle);
            }
        }
    }
    
    private void FindResourceNode()
    {
        ResourceNode[] allNodes = FindObjectsOfType<ResourceNode>();
        ResourceNode bestNode = null;
        float bestScore = float.MinValue;
        
        foreach (var node in allNodes)
        {
            if (node == null || !node.isActiveAndEnabled || node.Depleted) continue;
            
            float distance = Vector2.Distance(transform.position, node.transform.position);
            float score = CalculateResourceScore(node, distance);
            
            if (score > bestScore)
            {
                bestScore = score;
                bestNode = node;
            }
        }
        
        currentTarget = bestNode;
    }
    
    private float CalculateResourceScore(ResourceNode node, float distance)
    {
        float score = node.amount; // Base score on amount available
        
        // Distance penalty
        score -= distance * 2f;
        
        // Priority bonus for preferred resources
        if (preferredResources != null)
        {
            for (int i = 0; i < preferredResources.Length; i++)
            {
                if (preferredResources[i] == node.resourceType)
                {
                    score += 50f - (i * 10f); // Earlier in list = higher bonus
                    break;
                }
            }
        }
        
        // Bonus for having same type as currently carrying (efficiency)
        if (carryingType != null && carryingType == node.resourceType)
        {
            score += 30f;
        }
        
        return score;
    }
    
    private void CheckAndStartGathering()
    {
        if (currentTarget == null) return;
        
        float distance = Vector2.Distance(rb.position, currentTarget.transform.position);
        if (distance <= currentTarget.radius + 0.1f && gatherCoroutine == null)
        {
            gatherCoroutine = StartCoroutine(GatherFromNode());
        }
    }
    
    private IEnumerator GatherFromNode()
    {
        while (currentTarget != null && 
               !currentTarget.Depleted && 
               carrying < carryCapacity &&
               CurrentState == CitizenState.Working)
        {
            yield return new WaitForSeconds(gatherDelay);
            
            if (currentTarget != null && !currentTarget.Depleted)
            {
                int gathered = currentTarget.GatherOneSecond();
                if (gathered > 0)
                {
                    carrying += gathered;
                    carryingType = currentTarget.resourceType;
                    
                    if (showDebugInfo)
                    {
                        Debug.Log($"[Worker] {name} gathered {gathered} {carryingType.id}. Total: {carrying}/{carryCapacity}");
                    }
                }
            }
        }
        
        gatherCoroutine = null;
    }
    
    private void StopGathering()
    {
        if (gatherCoroutine != null)
        {
            StopCoroutine(gatherCoroutine);
            gatherCoroutine = null;
        }
        currentTarget = null;
    }
    
    private void GoToWarehouse()
    {
        SetState(CitizenState.MovingToPost);
        if (Warehouse.I != null && Warehouse.I.dropPoint != null)
        {
            targetPosition = Warehouse.I.dropPoint.position;
        }
        else
        {
            targetPosition = Vector2.zero; // Fallback to center
        }
    }
    
    private void GoToSleep()
    {
        StopGathering();
        SetState(CitizenState.MovingToPost);
        if (sleepPosition != null)
        {
            targetPosition = sleepPosition.position;
        }
        else
        {
            targetPosition = transform.position; // Sleep in place
        }
    }
    
    private void DropOffResources()
    {
        if (carrying > 0 && carryingType != null && ResourceSystem.I != null)
        {
            ResourceSystem.I.Add(carryingType, carrying);
            
            if (showDebugInfo)
            {
                Debug.Log($"[Worker] {name} dropped off {carrying} {carryingType.id}");
            }
            
            carrying = 0;
            carryingType = null;
        }
    }
    
    // Debug and Info
    public override string ToString()
    {
        string carryInfo = carrying > 0 ? $" (carrying {carrying} {carryingType?.id})" : "";
        return $"{name} [{role}] - {CurrentState}{carryInfo}";
    }
    
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        
        // Show current target
        if (currentTarget != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, currentTarget.transform.position);
            Gizmos.DrawWireSphere(currentTarget.transform.position, currentTarget.radius);
        }
        
        // Show carrying info
        if (Application.isPlaying && carrying > 0)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.8f, Vector3.one * 0.3f);
        }
    }
    
    void OnGUI()
    {
        // Disable to prevent WorldToScreenPoint errors
        return;
    }
}