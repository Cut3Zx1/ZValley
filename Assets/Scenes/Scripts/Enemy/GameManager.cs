using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject gameOverPanel;   // Panel hiện khi thua
    public GameObject winPanel;        // (tuỳ chọn) Panel hiện khi thắng

    private bool isGameOver = false;

    void Awake()
    {
        // Tắt panel lúc mới bắt đầu
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    /// <summary>Gọi khi tường bị phá hủy hoặc điều kiện thua.</summary>
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("[GameManager] GAME OVER!");
        if (gameOverPanel) gameOverPanel.SetActive(true);

        Time.timeScale = 0f; // pause game
    }

    /// <summary>Gọi khi người chơi thắng (tuỳ chọn).</summary>
    public void WinGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("[GameManager] YOU WIN!");
        if (winPanel) winPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    /// <summary>Restart lại scene hiện tại.</summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Thoát game (chỉ hoạt động khi build).</summary>
    public void QuitGame()
    {
        Debug.Log("[GameManager] Quit Game");
        Application.Quit();
    }
}
