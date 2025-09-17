using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Victory,
    Defeat,
    Paused
}

public class GameManager : MonoBehaviour
{
    public static GameManager I;
    
    [Header("Game Settings")]
    public int survivalDays = 7; // Survive 7 days to win
    public bool checkWallHealth = true;
    
    [Header("Wall Health Settings")]
    public WallSegment[] criticalWalls; // Important walls that if destroyed = game over
    public float minWallHealthPercent = 0.1f; // If total wall health < 10% = game over
    
    [Header("Population Settings")]
    public bool checkPopulation = true;
    public int minPopulation = 1; // If population drops to 0 = game over
    
    [Header("UI References")]
    public GameObject victoryUI;
    public GameObject defeatUI;
    public GameObject pauseUI;
    
    // Game State
    public GameState CurrentState { get; private set; } = GameState.Playing;
    private int currentDay = 1;
    private bool gameEnded = false;
    
    // Events
    public System.Action<GameState> OnGameStateChanged;
    public System.Action<int> OnDayPassed;
    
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
        // Subscribe to day night cycle
        if (DayNightCycle.I != null)
        {
            DayNightCycle.I.OnNewDay += OnNewDay;
        }
        
        // Subscribe to wall events
        SubscribeToWallEvents();
        
        CurrentState = GameState.Playing;
        
        Debug.Log($"[GameManager] Game started! Goal: Survive {survivalDays} days");
    }
    
    void Update()
    {
        if (CurrentState != GameState.Playing || gameEnded) return;
        
        CheckGameConditions();
        
        // Pause game with ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }
    
    void CheckGameConditions()
    {
        // Check defeat conditions
        if (CheckDefeatConditions())
        {
            TriggerDefeat();
            return;
        }
        
        // Check victory conditions
        if (CheckVictoryConditions())
        {
            TriggerVictory();
            return;
        }
    }
    
    bool CheckDefeatConditions()
    {
        // Population check
        if (checkPopulation && PeopleSystem.I != null)
        {
            if (PeopleSystem.I.Population <= 0)
            {
                Debug.Log("[GameManager] DEFEAT: Population reached zero!");
                return true;
            }
        }
        
        // Critical walls destroyed
        if (checkWallHealth && criticalWalls != null)
        {
            int destroyedCriticalWalls = 0;
            foreach (var wall in criticalWalls)
            {
                if (wall != null && !wall.IsAlive)
                {
                    destroyedCriticalWalls++;
                }
            }
            
            if (destroyedCriticalWalls >= criticalWalls.Length / 2) // If more than half critical walls destroyed
            {
                Debug.Log($"[GameManager] DEFEAT: {destroyedCriticalWalls}/{criticalWalls.Length} critical walls destroyed!");
                return true;
            }
        }
        
        // Overall wall health check
        if (checkWallHealth && WallBuilder.I != null)
        {
            int totalWalls = WallBuilder.I.GetTotalWallCount();
            int healthyWalls = WallBuilder.I.GetHealthyWallCount();
            
            if (totalWalls > 0)
            {
                float wallHealthPercent = (float)healthyWalls / totalWalls;
                if (wallHealthPercent < minWallHealthPercent)
                {
                    Debug.Log($"[GameManager] DEFEAT: Wall health too low! {wallHealthPercent:P1} < {minWallHealthPercent:P1}");
                    return true;
                }
            }
        }
        
        return false;
    }
    
    bool CheckVictoryConditions()
    {
        // Survive target number of days
        if (currentDay >= survivalDays)
        {
            Debug.Log($"[GameManager] VICTORY: Survived {currentDay} days!");
            return true;
        }
        
        return false;
    }
    
    void TriggerVictory()
    {
        if (gameEnded) return;
        
        gameEnded = true;
        CurrentState = GameState.Victory;
        OnGameStateChanged?.Invoke(CurrentState);
        
        Time.timeScale = 0.1f; // Slow motion effect
        
        if (victoryUI != null)
            victoryUI.SetActive(true);
            
        Debug.Log("[GameManager] 🎉 VICTORY! Game completed successfully!");
    }
    
    void TriggerDefeat()
    {
        if (gameEnded) return;
        
        gameEnded = true;
        CurrentState = GameState.Defeat;
        OnGameStateChanged?.Invoke(CurrentState);
        
        Time.timeScale = 0.1f; // Slow motion effect
        
        if (defeatUI != null)
            defeatUI.SetActive(true);
            
        Debug.Log("[GameManager] 💀 DEFEAT! Game over!");
    }
    
    public void TogglePause()
    {
        if (gameEnded) return;
        
        if (CurrentState == GameState.Playing)
        {
            CurrentState = GameState.Paused;
            Time.timeScale = 0f;
            if (pauseUI != null) pauseUI.SetActive(true);
        }
        else if (CurrentState == GameState.Paused)
        {
            CurrentState = GameState.Playing;
            Time.timeScale = 1f;
            if (pauseUI != null) pauseUI.SetActive(false);
        }
        
        OnGameStateChanged?.Invoke(CurrentState);
    }
    
    void OnNewDay(int day)
    {
        currentDay = day;
        OnDayPassed?.Invoke(currentDay);
        
        Debug.Log($"[GameManager] Day {currentDay} started! ({survivalDays - currentDay} days remaining)");
    }
    
    void SubscribeToWallEvents()
    {
        // Subscribe to existing walls
        WallSegment[] existingWalls = FindObjectsOfType<WallSegment>();
        foreach (var wall in existingWalls)
        {
            if (wall != null)
            {
                wall.OnDestroyed += OnWallDestroyed;
            }
        }
        
        // Subscribe to wall builder for new walls
        if (WallBuilder.I != null)
        {
            // This would need an event in WallBuilder for when new walls are created
        }
    }
    
    void OnWallDestroyed(WallSegment wall)
    {
        Debug.Log($"[GameManager] Wall {wall.name} was destroyed!");
        
        // Check if this was a critical wall
        if (criticalWalls != null)
        {
            foreach (var criticalWall in criticalWalls)
            {
                if (criticalWall == wall)
                {
                    Debug.LogWarning($"[GameManager] CRITICAL WALL DESTROYED: {wall.name}!");
                    break;
                }
            }
        }
    }
    
    // Public API
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
    
    public int GetCurrentDay() => currentDay;
    
    public int GetRemainingDays() => Mathf.Max(0, survivalDays - currentDay);
    
    public float GetProgressPercent() => (float)currentDay / survivalDays;
    
    // Context menus for testing
    [ContextMenu("Trigger Victory")]
    void TestVictory()
    {
        TriggerVictory();
    }
    
    [ContextMenu("Trigger Defeat")]
    void TestDefeat()
    {
        TriggerDefeat();
    }
    
    void OnGUI()
    {
        if (CurrentState != GameState.Playing) return;
        
        GUILayout.BeginArea(new Rect(10, 150, 300, 100));
        GUILayout.Label("=== GAME PROGRESS ===");
        GUILayout.Label($"Day: {currentDay}/{survivalDays}");
        GUILayout.Label($"Progress: {GetProgressPercent():P1}");
        GUILayout.Label($"Remaining: {GetRemainingDays()} days");
        
        if (WallBuilder.I != null)
        {
            int healthyWalls = WallBuilder.I.GetHealthyWallCount();
            int totalWalls = WallBuilder.I.GetTotalWallCount();
            if (totalWalls > 0)
            {
                float wallHealth = (float)healthyWalls / totalWalls;
                GUILayout.Label($"Wall Health: {wallHealth:P1}");
            }
        }
        
        GUILayout.EndArea();
    }
}