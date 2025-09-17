using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainUI : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;
    public GameObject loadingPanel;
    
    [Header("Main Menu Buttons")]
    public Button playButton;
    public Button settingsButton;
    public Button creditsButton;
    public Button exitButton;
    
    [Header("Settings")]
    public Slider volumeSlider;
    public Button backFromSettingsButton;
    
    [Header("Credits")]
    public Button backFromCreditsButton;
    
    [Header("Loading")]
    public Slider loadingBar;
    public Text loadingText;
    
    [Header("Game Settings")]
    public string gameSceneName = "SampleScene";
    public bool fadeTransition = true;
    public float fadeTime = 1f;
    
    [Header("Background")]
    public Sprite backgroundImage;
    public bool stretchBackground = true;
    
    [Header("Audio")]
    public AudioSource bgMusic;
    public AudioClip buttonClickSound;
    public AudioClip startGameSound;
    
    private CanvasGroup canvasGroup;
    
    void Start()
    {
        InitializeUI();
        PlayBackgroundMusic();
    }
    
    void InitializeUI()
    {
        // Get canvas group for fade effects
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        // Setup button listeners
        if (playButton) playButton.onClick.AddListener(StartGame);
        if (settingsButton) settingsButton.onClick.AddListener(OpenSettings);
        if (creditsButton) creditsButton.onClick.AddListener(OpenCredits);
        if (exitButton) exitButton.onClick.AddListener(ExitGame);
        
        if (backFromSettingsButton) backFromSettingsButton.onClick.AddListener(CloseSettings);
        if (backFromCreditsButton) backFromCreditsButton.onClick.AddListener(CloseCredits);
        
        // Setup volume slider
        if (volumeSlider) 
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }
        
        // Setup background image if provided
        SetupBackgroundImage();
        
        // Show main menu initially
        ShowMainMenu();
        
        Debug.Log("[MainUI] Initialized successfully");
    }
    
    void PlayBackgroundMusic()
    {
        if (bgMusic && !bgMusic.isPlaying)
        {
            bgMusic.loop = true;
            bgMusic.volume = 0.5f;
            bgMusic.Play();
            Debug.Log("[MainUI] Background music started");
        }
    }
    
    public void StartGame()
    {
        Debug.Log("[MainUI] Starting game...");
        PlaySound(startGameSound);
        
        if (fadeTransition)
            StartCoroutine(StartGameWithFade());
        else
            LoadGameScene();
    }
    
    IEnumerator StartGameWithFade()
    {
        // Fade out
        yield return StartCoroutine(FadeOut());
        
        // Show loading panel
        ShowLoadingPanel();
        
        // Load game scene
        yield return StartCoroutine(LoadGameSceneAsync());
    }
    
    IEnumerator FadeOut()
    {
        float timer = 0;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, timer / fadeTime);
            yield return null;
        }
        canvasGroup.alpha = 0f;
    }
    
    IEnumerator LoadGameSceneAsync()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(gameSceneName);
        asyncLoad.allowSceneActivation = false;
        
        while (!asyncLoad.isDone)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            
            if (loadingBar) loadingBar.value = progress;
            if (loadingText) loadingText.text = $"Loading... {(int)(progress * 100)}%";
            
            // When loading reaches 90%, it's ready
            if (asyncLoad.progress >= 0.9f)
            {
                if (loadingText) loadingText.text = "Press any key to continue...";
                
                // Wait for input or auto-continue after delay
                yield return new WaitForSeconds(1f);
                asyncLoad.allowSceneActivation = true;
            }
            
            yield return null;
        }
    }
    
    void LoadGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    
    public void OpenSettings()
    {
        Debug.Log("[MainUI] Opening settings");
        PlaySound(buttonClickSound);
        ShowSettingsPanel();
    }
    
    public void CloseSettings()
    {
        Debug.Log("[MainUI] Closing settings");
        PlaySound(buttonClickSound);
        ShowMainMenu();
    }
    
    public void OpenCredits()
    {
        Debug.Log("[MainUI] Opening credits");
        PlaySound(buttonClickSound);
        ShowCreditsPanel();
    }
    
    public void CloseCredits()
    {
        Debug.Log("[MainUI] Closing credits");
        PlaySound(buttonClickSound);
        ShowMainMenu();
    }
    
    public void ExitGame()
    {
        Debug.Log("[MainUI] Exiting game");
        PlaySound(buttonClickSound);
        
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
        Debug.Log($"[MainUI] Volume changed to {value:F2}");
    }
    
    void ShowMainMenu()
    {
        SetPanelActive(mainMenuPanel, true);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(creditsPanel, false);
        SetPanelActive(loadingPanel, false);
    }
    
    void ShowSettingsPanel()
    {
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(settingsPanel, true);
        SetPanelActive(creditsPanel, false);
        SetPanelActive(loadingPanel, false);
    }
    
    void ShowCreditsPanel()
    {
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(creditsPanel, true);
        SetPanelActive(loadingPanel, false);
    }
    
    void ShowLoadingPanel()
    {
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(settingsPanel, false);
        SetPanelActive(creditsPanel, false);
        SetPanelActive(loadingPanel, true);
    }
    
    void SetPanelActive(GameObject panel, bool active)
    {
        if (panel) panel.SetActive(active);
    }
    
    void PlaySound(AudioClip clip)
    {
        if (clip && bgMusic)
        {
            bgMusic.PlayOneShot(clip);
        }
    }
    
    void Update()
    {
        // Quick start with Enter key
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (mainMenuPanel && mainMenuPanel.activeInHierarchy)
            {
                StartGame();
            }
        }
        
        // ESC to go back/exit
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel && settingsPanel.activeInHierarchy)
            {
                CloseSettings();
            }
            else if (creditsPanel && creditsPanel.activeInHierarchy)
            {
                CloseCredits();
            }
            else if (mainMenuPanel && mainMenuPanel.activeInHierarchy)
            {
                ExitGame();
            }
        }
    }
    
    void SetupBackgroundImage()
    {
        if (backgroundImage != null)
        {
            // Find background image component
            Transform bgTransform = transform.Find("Background");
            if (bgTransform != null)
            {
                Image bgImageComponent = bgTransform.GetComponent<Image>();
                if (bgImageComponent != null)
                {
                    bgImageComponent.sprite = backgroundImage;
                    
                    if (stretchBackground)
                    {
                        // Stretch to fill screen
                        bgImageComponent.preserveAspect = false;
                        bgImageComponent.type = Image.Type.Simple;
                    }
                    else
                    {
                        bgImageComponent.preserveAspect = true;
                        bgImageComponent.type = Image.Type.Simple;
                    }
                    
                    Debug.Log("[MainUI] Background image set successfully");
                }
            }
        }
    }
    
    void OnDestroy()
    {
        // Save settings
        PlayerPrefs.Save();
    }
}
