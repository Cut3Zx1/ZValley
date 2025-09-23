using UnityEngine;
using UnityEngine.UI;

public class IconButtonSwitcher : MonoBehaviour
{
    public Sprite icon1; // Gán icon 1 từ Inspector
    public Sprite icon2; // Gán icon 2 từ Inspector

    private Button button;
    private Image buttonImage;
    private bool isIcon1Active = true;

    void Start()
    {
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();

        if (button != null)
        {
            // Gán sự kiện OnClick cho button
            button.onClick.AddListener(OnButtonClick);
        }

        // Đảm bảo icon ban đầu là icon 1
        if (buttonImage != null)
        {
            buttonImage.sprite = icon1;
        }
    }

    void OnButtonClick()
    {
        if (isIcon1Active)
        {
            // Chuyển sang icon 2
            buttonImage.sprite = icon2;
        }
        else
        {
            // Chuyển lại icon 1
            buttonImage.sprite = icon1;
        }

        // Đảo ngược trạng thái
        isIcon1Active = !isIcon1Active;
    }
}