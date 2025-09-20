using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    // Gọi hàm này khi bấm nút Play
    public void OnPlayButtonClicked()
    {
        // Đổi tên scene bên dưới thành tên scene bạn muốn chuyển tới
        SceneManager.LoadScene("SampleScene");
    }

    // Gọi hàm này khi bấm nút Exit
    public void OnExitButtonClicked()
    {
        Application.Quit();
        // Nếu đang chạy trong Editor, dừng Play mode
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
