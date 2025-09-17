using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ResourcePriorityUI : MonoBehaviour
{
    [Header("Resource Priority Controls")]
    public Slider foodPrioritySlider;
    public Slider woodPrioritySlider;
    public Slider stonePrioritySlider;
    
    [Header("Priority Labels")]
    public Text foodPriorityLabel;
    public Text woodPriorityLabel;
    public Text stonePriorityLabel;
    
    [Header("Resource Status")]
    public Text foodStatusText;
    public Text woodStatusText;
    public Text stoneStatusText;
    
    [Header("Worker Assignment")]
    public Button autoAssignButton;
    public Button redistributeButton;
    public Text assignmentStatusText;
    
    [Header("Settings")]
    public bool autoUpdatePriorities = true;
    
    // Priority storage (0 = low, 1 = medium, 2 = high)
    private Dictionary<ResourceTypeSO, int> resourcePriorities = new Dictionary<ResourceTypeSO, int>();
    private bool isAutoAssign = true;
    
    void Start()
    {
        InitializePriorities();
        SetupSliderListeners();
        SetupButtonListeners();
    }
    
    void Update()
    {
        UpdateResourceStatus();
        UpdatePriorityLabels();
        UpdateAssignmentStatus();
        
        if (autoUpdatePriorities)
        {
            UpdateWorkerPriorities();
        }
    }
    
    private void InitializePriorities()
    {
        if (ResourceSystem.I != null)
        {
            // Initialize with default priorities
            if (ResourceSystem.I.foodType != null)
                resourcePriorities[ResourceSystem.I.foodType] = 2; // High priority
                
            if (ResourceSystem.I.woodType != null)
                resourcePriorities[ResourceSystem.I.woodType] = 1; // Medium priority
                
            if (ResourceSystem.I.stoneType != null)
                resourcePriorities[ResourceSystem.I.stoneType] = 1; // Medium priority
        }
        
        // Set slider values
        if (foodPrioritySlider != null) foodPrioritySlider.value = 2f;
        if (woodPrioritySlider != null) woodPrioritySlider.value = 1f;
        if (stonePrioritySlider != null) stonePrioritySlider.value = 1f;
    }
    
    private void SetupSliderListeners()
    {
        if (foodPrioritySlider != null)
        {
            foodPrioritySlider.onValueChanged.AddListener(OnFoodPriorityChanged);
        }
        
        if (woodPrioritySlider != null)
        {
            woodPrioritySlider.onValueChanged.AddListener(OnWoodPriorityChanged);
        }
        
        if (stonePrioritySlider != null)
        {
            stonePrioritySlider.onValueChanged.AddListener(OnStonePriorityChanged);
        }
    }
    
    private void SetupButtonListeners()
    {
        if (autoAssignButton != null)
        {
            autoAssignButton.onClick.AddListener(ToggleAutoAssign);
        }
        
        if (redistributeButton != null)
        {
            redistributeButton.onClick.AddListener(RedistributeWorkers);
        }
    }
    
    private void OnFoodPriorityChanged(float value)
    {
        int priority = Mathf.RoundToInt(value);
        if (ResourceSystem.I?.foodType != null)
        {
            resourcePriorities[ResourceSystem.I.foodType] = priority;
        }
    }
    
    private void OnWoodPriorityChanged(float value)
    {
        int priority = Mathf.RoundToInt(value);
        if (ResourceSystem.I?.woodType != null)
        {
            resourcePriorities[ResourceSystem.I.woodType] = priority;
        }
    }
    
    private void OnStonePriorityChanged(float value)
    {
        int priority = Mathf.RoundToInt(value);
        if (ResourceSystem.I?.stoneType != null)
        {
            resourcePriorities[ResourceSystem.I.stoneType] = priority;
        }
    }
    
    private void UpdateResourceStatus()
    {
        if (ResourceSystem.I == null) return;
        
        if (foodStatusText != null)
        {
            int food = ResourceSystem.I.Get(ResourceSystem.I.foodType);
            int activeNodes = CountActiveNodes(ResourceSystem.I.foodType);
            foodStatusText.text = $"Food: {food} ({activeNodes} nodes)";
        }
        
        if (woodStatusText != null)
        {
            int wood = ResourceSystem.I.Get(ResourceSystem.I.woodType);
            int activeNodes = CountActiveNodes(ResourceSystem.I.woodType);
            woodStatusText.text = $"Wood: {wood} ({activeNodes} nodes)";
        }
        
        if (stoneStatusText != null)
        {
            int stone = ResourceSystem.I.Get(ResourceSystem.I.stoneType);
            int activeNodes = CountActiveNodes(ResourceSystem.I.stoneType);
            stoneStatusText.text = $"Stone: {stone} ({activeNodes} nodes)";
        }
    }
    
    private void UpdatePriorityLabels()
    {
        if (foodPriorityLabel != null)
        {
            int priority = GetResourcePriority(ResourceSystem.I?.foodType);
            foodPriorityLabel.text = GetPriorityString(priority);
        }
        
        if (woodPriorityLabel != null)
        {
            int priority = GetResourcePriority(ResourceSystem.I?.woodType);
            woodPriorityLabel.text = GetPriorityString(priority);
        }
        
        if (stonePriorityLabel != null)
        {
            int priority = GetResourcePriority(ResourceSystem.I?.stoneType);
            stonePriorityLabel.text = GetPriorityString(priority);
        }
    }
    
    private void UpdateAssignmentStatus()
    {
        if (assignmentStatusText != null)
        {
            string status = isAutoAssign ? "AUTO ASSIGN" : "MANUAL";
            int activeWorkers = CountActiveWorkers();
            assignmentStatusText.text = $"{status} ({activeWorkers} workers active)";
        }
        
        if (autoAssignButton != null)
        {
            Text buttonText = autoAssignButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = isAutoAssign ? "Manual Mode" : "Auto Mode";
            }
        }
    }
    
    private void UpdateWorkerPriorities()
    {
        if (!isAutoAssign) return;
        
        // Update worker priorities based on UI settings
        WorkerUnit[] workers = FindObjectsOfType<WorkerUnit>();
        foreach (var worker in workers)
        {
            if (worker != null)
            {
                UpdateWorkerPreferredResources(worker);
            }
        }
    }
    
    private void UpdateWorkerPreferredResources(WorkerUnit worker)
    {
        if (ResourceSystem.I == null) return;
        
        // Create priority ordered list
        List<ResourceTypeSO> prioritizedResources = new List<ResourceTypeSO>();
        
        // Add resources in priority order (high to low)
        for (int priority = 2; priority >= 0; priority--)
        {
            if (GetResourcePriority(ResourceSystem.I.foodType) == priority && ResourceSystem.I.foodType != null)
                prioritizedResources.Add(ResourceSystem.I.foodType);
                
            if (GetResourcePriority(ResourceSystem.I.woodType) == priority && ResourceSystem.I.woodType != null)
                prioritizedResources.Add(ResourceSystem.I.woodType);
                
            if (GetResourcePriority(ResourceSystem.I.stoneType) == priority && ResourceSystem.I.stoneType != null)
                prioritizedResources.Add(ResourceSystem.I.stoneType);
        }
        
        // Update worker's preferred resources
        worker.preferredResources = prioritizedResources.ToArray();
    }
    
    private int CountActiveNodes(ResourceTypeSO resourceType)
    {
        if (resourceType == null) return 0;
        
        ResourceNode[] nodes = FindObjectsOfType<ResourceNode>();
        int count = 0;
        foreach (var node in nodes)
        {
            if (node != null && node.resourceType == resourceType && 
                node.isActiveAndEnabled && !node.Depleted)
            {
                count++;
            }
        }
        return count;
    }
    
    private int CountActiveWorkers()
    {
        WorkerUnit[] workers = FindObjectsOfType<WorkerUnit>();
        int activeCount = 0;
        foreach (var worker in workers)
        {
            if (worker != null && worker.IsAlive && worker.CurrentState != CitizenState.Sleeping)
            {
                activeCount++;
            }
        }
        return activeCount;
    }
    
    private int GetResourcePriority(ResourceTypeSO resourceType)
    {
        if (resourceType == null) return 0;
        return resourcePriorities.ContainsKey(resourceType) ? resourcePriorities[resourceType] : 1;
    }
    
    private string GetPriorityString(int priority)
    {
        return priority switch
        {
            0 => "Low",
            1 => "Medium", 
            2 => "High",
            _ => "Unknown"
        };
    }
    
    private void ToggleAutoAssign()
    {
        isAutoAssign = !isAutoAssign;
        Debug.Log($"[ResourcePriorityUI] Auto assign: {isAutoAssign}");
    }
    
    private void RedistributeWorkers()
    {
        Debug.Log("[ResourcePriorityUI] Redistributing workers based on priorities");
        UpdateWorkerPriorities();
        
        // Force workers to find new targets based on new priorities
        WorkerUnit[] workers = FindObjectsOfType<WorkerUnit>();
        foreach (var worker in workers)
        {
            if (worker != null && worker.CurrentState == CitizenState.Working)
            {
                // This would ideally trigger the worker to re-evaluate their current target
                Debug.Log($"[ResourcePriorityUI] Updated priorities for {worker.name}");
            }
        }
    }
    
    // Public API for other systems
    public int GetPriority(ResourceTypeSO resourceType)
    {
        return GetResourcePriority(resourceType);
    }
    
    public void SetPriority(ResourceTypeSO resourceType, int priority)
    {
        if (resourceType != null)
        {
            resourcePriorities[resourceType] = Mathf.Clamp(priority, 0, 2);
        }
    }
    
    // Context menu for testing
    [ContextMenu("Set Food High Priority")]
    void SetFoodHighPriority()
    {
        if (foodPrioritySlider != null) foodPrioritySlider.value = 2f;
    }
    
    [ContextMenu("Balance All Priorities")]
    void BalanceAllPriorities()
    {
        if (foodPrioritySlider != null) foodPrioritySlider.value = 1f;
        if (woodPrioritySlider != null) woodPrioritySlider.value = 1f;
        if (stonePrioritySlider != null) stonePrioritySlider.value = 1f;
    }
}