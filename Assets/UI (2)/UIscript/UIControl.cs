using UnityEngine;

public class UIControl : MonoBehaviour
{


    // Gọi hàm này khi bấm nút Resume
    public void OnResumeButtonClicked()
    {
        isPaused = false;
        Time.timeScale = 1;
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
        if (gametoolUI != null)
        {
            gametoolUI.SetActive(true);
        }
    }
    private bool isPaused = false;

    // Kéo thả UI pause vào trường này trong Inspector
    public GameObject pauseMenu;

    // Gọi hàm này khi bấm nút Pause ở góc màn hình
    public void OnPauseButtonClicked()
    {
        TogglePause();
    }

    void Update()
    {
        // Bấm phím Esc để xử lý UI hoặc pause
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool toolUIActive = toolUI != null && toolUI.activeSelf;
            bool contructorUIActive = contructorUI != null && contructorUI.activeSelf;
            bool characterUIActive = characterUI != null && characterUI.activeSelf;

            if (toolUIActive || contructorUIActive || characterUIActive)
            {
                if (toolUIActive)
                    toolUI.SetActive(false);
                if (contructorUIActive)
                    contructorUI.SetActive(false);
                if (characterUIActive)
                    characterUI.SetActive(false);
                if (gametoolUI != null)
                    gametoolUI.SetActive(true);
            }
            else
            {
                TogglePause();
            }
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(isPaused);
        }
        if (gametoolUI != null)
        {
            gametoolUI.SetActive(!isPaused);
        }
    }

    // Gọi hàm này khi bấm nút Exit to MainMenu
    public void OnExitToMainMenuButtonClicked()
    {
        // Khởi động lại tiến trình game
        Time.timeScale = 1;
        isPaused = false;
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
        // Chuyển về scene MainMenu
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    // Gọi hàm này khi bấm nút Retry để reset màn chơi
    public void OnRetryButtonClicked()
    {
        Time.timeScale = 1;
        isPaused = false;
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
        // Load lại scene hiện tại
        var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene);
    }
    // Kéo thả các UI vào Inspector
    public GameObject gametoolUI;
    public GameObject contructorUI;
    public GameObject toolUI;
    public GameObject characterUI;
    public GameObject gameOverUI;
    public GameObject ToolGameButtonUI;
    // Chọn các button GameTool trong Inspector
    [Header("GameTool Buttons")]
    public GameObject[] gameToolButtons;

    // Bật tất cả button trong danh sách
    public void ShowAllGameToolButtons()
    {
        if (gameToolButtons == null) return;
        foreach (var btn in gameToolButtons)
        {
            if (btn != null)
                btn.SetActive(true);
        }
    }

    // Ẩn tất cả button trong danh sách
    public void HideAllGameToolButtons()
    {
        if (gameToolButtons == null) return;
        foreach (var btn in gameToolButtons)
        {
            if (btn != null)
                btn.SetActive(false);
        }
    }
    // Hiện UI GameOver và dừng game

    // Hàm tua nhanh game, gán cho nút UI
    public void ToggleFastTime()
    {
        if (DayNightCycle.I != null)
            DayNightCycle.I.fastTime = !DayNightCycle.I.fastTime;
    }
    public void ShowGameOverUI()
    {
        if (gameOverUI != null)
            gameOverUI.SetActive(true);
        Time.timeScale = 0;

    }
    public void HideGameOverUI()
    {
        if (gameOverUI != null)
            gameOverUI.SetActive(false);
        Time.timeScale = 1;
        // Reset lại scene hiện tại
        var currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene);
    }

    // Bật/tắt GametoolUI
    public void ShowGametoolUI()
    {
        if (gametoolUI != null)
            gametoolUI.SetActive(true);
    }
    public void HideGametoolUI()
    {
        if (gametoolUI != null)
            gametoolUI.SetActive(false);
    }

    // Bật/tắt ContructorUI
    public void ShowContructorUI()
    {
        if (gametoolUI != null)
            gametoolUI.SetActive(false);
        if (contructorUI != null)
            contructorUI.SetActive(true);
    }
    public void HideContructorUI()
    {
        if (contructorUI != null)
            contructorUI.SetActive(false);
        if (gametoolUI != null)
            gametoolUI.SetActive(true);
    }

    // Bật/tắt ToolUI
    public void ShowToolUI()
    {
        if (gametoolUI != null)
            gametoolUI.SetActive(false);
        if (toolUI != null)
            toolUI.SetActive(true);
    }
    public void HideToolUI()
    {
        if (toolUI != null)
            toolUI.SetActive(false);
        if (gametoolUI != null)
            gametoolUI.SetActive(true);
    }
    //Bật/tắt character UI
    public void ShowCharacterUI()
    {
        if (gametoolUI != null)
            gametoolUI.SetActive(false);
        if (characterUI != null)
            characterUI.SetActive(true);
    }
    public void HideCharacterUI()
    {
        if (characterUI != null)
            characterUI.SetActive(false);
        if (gametoolUI != null)
            gametoolUI.SetActive(true);
    }
    // Bật/tắt một nút ToolGame riêng biệt
    public void ToggleToolGameButton(GameObject button)
    {
        if (ToolGameButtonUI == null) return;
        bool isActive = button.activeSelf;
        button.SetActive(!isActive);
    }
}
