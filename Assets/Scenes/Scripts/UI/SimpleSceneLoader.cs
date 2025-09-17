using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleSceneLoader : MonoBehaviour
{
    [Header("Scene Loading")]
    public KeyCode loadGameKey = KeyCode.Space;
    public string gameSceneName = "SampleScene";

    void Update()
    {
        // Load bằng phím tắt (Space)
        if (Input.GetKeyDown(loadGameKey))
        {
            LoadGameScene();
        }

        // Load bằng Enter
        if (Input.GetKeyDown(KeyCode.Return))
        {
            LoadGameScene();
        }
    }

    // Gọi được từ code và từ UI Button
    public void LoadGameScene()
    {
        Debug.Log($"[SimpleSceneLoader] Loading scene: {gameSceneName}");

        try
        {
            SceneManager.LoadScene(gameSceneName);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SimpleSceneLoader] Failed to load scene '{gameSceneName}': {e.Message}");
            Debug.LogError("Make sure the scene is added to Build Settings!");
        }
    }
}
