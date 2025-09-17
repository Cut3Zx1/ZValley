using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public static GameUI I;
    
    [Header("Resource Display")]
    public Text foodText;
    public Text woodText;
    public Text stoneText;
    
    [Header("Population Display")]
    public Text populationText;
    public Text workersText;
    public Text defendersText;
    public Text idleText;
    
    [Header("Defense Display")]
    public Text wallsText;
    public Text defensePostsText;
    
    [Header("Time Display")]
    public Text timeText;
    public Text dayNightText;
    public Image dayNightIndicator;
    public Color dayColor = Color.yellow;
    public Color nightColor = Color.blue;
    
    [Header("Debug Panel")]
    public GameObject debugPanel;
    public Text debugText;
    public bool showDebugPanel = true;
    
    [Header("Control Buttons")]
    public Button buildModeButton;
    public Button pauseButton;
    public Button speedUpButton;
    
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
        // Setup button listeners
        if (buildModeButton != null)
        {
            buildModeButton.onClick.AddListener(ToggleBuildMode);
        }
        
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(TogglePause);
        }
        
        if (speedUpButton != null)
        {
            speedUpButton.onClick.AddListener(ToggleSpeed);
        }
        
        // Initialize debug panel state
        if (debugPanel != null)
        {
            debugPanel.SetActive(showDebugPanel);
        }
    }
    
    void Update()
    {
        UpdateResourceDisplay();
        UpdatePopulationDisplay();
        //UpdateDefenseDisplay();
        UpdateTimeDisplay();
        UpdateDebugDisplay();
        
        HandleInput();
    }
    
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            ToggleDebugPanel();
        }
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TogglePause();
        }
    }
    
    private void UpdateResourceDisplay()
    {
        if (ResourceSystem.I != null)
        {
            if (foodText != null)
                foodText.text = $"Food: {ResourceSystem.I.Get(ResourceSystem.I.foodType)}";
                
            if (woodText != null)
                woodText.text = $"Wood: {ResourceSystem.I.Get(ResourceSystem.I.woodType)}";
                
            if (stoneText != null)
                stoneText.text = $"Stone: {ResourceSystem.I.Get(ResourceSystem.I.stoneType)}";
        }
    }
    
    private void UpdatePopulationDisplay()
    {
        if (PeopleSystem.I != null)
        {
            if (populationText != null)
                populationText.text = $"Population: {PeopleSystem.I.Population}/{PeopleSystem.I.MaxPopulation}";
                
            if (workersText != null)
                workersText.text = $"Workers: {PeopleSystem.I.Workers}";
                
            if (defendersText != null)
                defendersText.text = $"Defenders: {PeopleSystem.I.Defenders}";
                
            if (idleText != null)
                idleText.text = $"Idle: {PeopleSystem.I.Idle}";
        }
    }
    
    //private void UpdateDefenseDisplay()
    //{
    //    if (WallBuilder.I != null)
    //    {
    //        if (wallsText != null)
    //        {
    //            int totalWalls = WallBuilder.I.GetTotalWallCount();
    //            int healthyWalls = WallBuilder.I.GetHealthyWallCount();
    //            wallsText.text = $"Walls: {healthyWalls}/{totalWalls}";
    //        }
                
            /*if (defensePostsText != null)
            {
                DefensePost[] posts = WallBuilder.I.GetAllDefensePosts();
                int occupiedPosts = 0;
                foreach (var post in posts)
                {
                    if (post != null && post.IsOccupied()) occupiedPosts++;
                }
                defensePostsText.text = $"Defense Posts: {occupiedPosts}/{posts.Length}";
            }*/ // Tạm thời comment WallBuilder references
    //    }
    //}
    
    private void UpdateTimeDisplay()
    {
        if (DayNightCycle.I != null)
        {
            if (timeText != null)
            {
                float timePercent = DayNightCycle.I.GetTimePercent();
                string timeString = $"Time: {timePercent:P0}";
                timeText.text = timeString;
            }
            
            if (dayNightText != null)
            {
                dayNightText.text = DayNightCycle.I.isNight ? "NIGHT" : "DAY";
            }
            
            if (dayNightIndicator != null)
            {
                dayNightIndicator.color = DayNightCycle.I.isNight ? nightColor : dayColor;
            }
        }
    }
    
    private void UpdateDebugDisplay()
    {
        if (debugText != null && debugPanel != null && debugPanel.activeInHierarchy)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            
            sb.AppendLine("=== DEBUG INFO ===");
            sb.AppendLine($"FPS: {1f / Time.unscaledDeltaTime:F1}");
            sb.AppendLine($"Time Scale: {Time.timeScale}");
            sb.AppendLine();
            
            // Resource gathering rates
            if (ResourceSystem.I != null)
            {
                sb.AppendLine("RESOURCES:");
                sb.AppendLine($"  Food: {ResourceSystem.I.Get(ResourceSystem.I.foodType)}");
                sb.AppendLine($"  Wood: {ResourceSystem.I.Get(ResourceSystem.I.woodType)}");
                sb.AppendLine($"  Stone: {ResourceSystem.I.Get(ResourceSystem.I.stoneType)}");
                sb.AppendLine();
            }
            
            // Active resource nodes
            ResourceNode[] nodes = FindObjectsOfType<ResourceNode>();
            int activeNodes = 0;
            foreach (var node in nodes)
            {
                if (node != null && node.isActiveAndEnabled && !node.Depleted) activeNodes++;
            }
            sb.AppendLine($"Active Resource Nodes: {activeNodes}/{nodes.Length}");
            
            // Enemy information
            BaseEnemy[] enemies = FindObjectsOfType<BaseEnemy>();
            int aliveEnemies = 0;
            foreach (var enemy in enemies)
            {
                if (enemy != null && enemy.IsAlive) aliveEnemies++;
            }
            sb.AppendLine($"Active Enemies: {aliveEnemies}");
            
            // Citizen information
            if (CitizenManager.I != null)
            {
                sb.AppendLine($"Active Citizens: {CitizenManager.I.GetActiveCitizenCount()}");
                sb.AppendLine($"  Workers: {CitizenManager.I.GetCitizenCount(CitizenRole.Worker)}");
                sb.AppendLine($"  Defenders: {CitizenManager.I.GetCitizenCount(CitizenRole.Defender)}");
            }
            
            sb.AppendLine();
            sb.AppendLine("CONTROLS:");
            sb.AppendLine("F1: Toggle Debug");
            sb.AppendLine("Space: Pause");
            sb.AppendLine("B: Build Mode");
            
            debugText.text = sb.ToString();
        }
    }
    
    // Button handlers
    private void ToggleBuildMode()
    {
        /*if (WallBuilder.I != null)
        {
            WallBuilder.I.ToggleBuildMode();
        }*/ // Tạm thời comment WallBuilder
    }
    
    private void TogglePause()
    {
        Time.timeScale = Time.timeScale > 0 ? 0 : 1;
        if (pauseButton != null)
        {
            Text buttonText = pauseButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = Time.timeScale > 0 ? "Pause" : "Resume";
            }
        }
    }
    
    private void ToggleSpeed()
    {
        if (Time.timeScale <= 1f)
        {
            Time.timeScale = 2f;
        }
        else if (Time.timeScale <= 2f)
        {
            Time.timeScale = 4f;
        }
        else
        {
            Time.timeScale = 1f;
        }
        
        if (speedUpButton != null)
        {
            Text buttonText = speedUpButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = $"Speed x{Time.timeScale}";
            }
        }
    }
    
    private void ToggleDebugPanel()
    {
        showDebugPanel = !showDebugPanel;
        if (debugPanel != null)
        {
            debugPanel.SetActive(showDebugPanel);
        }
    }
    
    // Public methods for external systems to call
    public void ShowMessage(string message, float duration = 3f)
    {
        StartCoroutine(ShowMessageCoroutine(message, duration));
    }
    
    private System.Collections.IEnumerator ShowMessageCoroutine(string message, float duration)
    {
        // This could be expanded to show messages in a dedicated UI area
        Debug.Log($"[GameUI] Message: {message}");
        yield return new WaitForSeconds(duration);
    }
    
    public void UpdateBuildModeButton(bool isBuildMode)
    {
        if (buildModeButton != null)
        {
            Text buttonText = buildModeButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = isBuildMode ? "Exit Build" : "Build Mode";
            }
            
            // Change button color
            ColorBlock colors = buildModeButton.colors;
            colors.normalColor = isBuildMode ? Color.red : Color.white;
            buildModeButton.colors = colors;
        }
    }
}