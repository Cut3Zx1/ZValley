using UnityEngine;
using System.Collections; // Cần dùng Coroutine

public class VisualGateController : MonoBehaviour
{
    [Header("Đối Tượng Cần Gán")]
    [Tooltip("GameObject chứa hình ảnh của cổng khi đóng. Sẽ được bật/tắt.")]
    public GameObject gateClosedVisuals;

    private bool isSubscribed = false; // Biến để kiểm tra đã đăng ký event chưa

    void Start()
    {
        // Vô hiệu hóa hình ảnh cổng lúc bắt đầu để tránh hiển thị sai
        if (gateClosedVisuals != null)
        {
            gateClosedVisuals.SetActive(false);
        }

        // Bắt đầu một coroutine để chờ DayNightCycle sẵn sàng
        StartCoroutine(InitializeWhenReady());
    }

    // Coroutine sẽ chạy song song, chờ cho đến khi DayNightCycle.I tồn tại
    private IEnumerator InitializeWhenReady()
    {
        // Vòng lặp này sẽ tạm dừng script cho đến khi DayNightCycle khởi tạo xong
        while (DayNightCycle.I == null)
        {
            yield return null; // Chờ đến frame tiếp theo
        }

        // Khi DayNightCycle đã sẵn sàng, tiến hành đăng ký event và cập nhật trạng thái
        SubscribeToEvents();
        UpdateGateVisuals(DayNightCycle.I.isNight);
    }

    void OnDisable()
    {
        // Hủy đăng ký event khi object này bị tắt hoặc phá hủy
        UnsubscribeFromEvents();
    }

    // Đăng ký các event từ DayNightCycle
    private void SubscribeToEvents()
    {
        if (DayNightCycle.I != null && !isSubscribed)
        {
            DayNightCycle.I.OnDayStart += HandleDayStart;
            DayNightCycle.I.OnNightStart += HandleNightStart;
            isSubscribed = true;
            Debug.Log("VisualGateController đã đăng ký event với DayNightCycle.");
        }
    }

    // Hủy đăng ký event để tránh lỗi
    private void UnsubscribeFromEvents()
    {
        if (DayNightCycle.I != null && isSubscribed)
        {
            DayNightCycle.I.OnDayStart -= HandleDayStart;
            DayNightCycle.I.OnNightStart -= HandleNightStart;
            isSubscribed = false;
        }
    }

    // ----- Các hàm xử lý sự kiện -----

    // Khi ngày bắt đầu
    private void HandleDayStart()
    {
        // isNight sẽ là false
        UpdateGateVisuals(false);
    }

    // Khi đêm bắt đầu
    private void HandleNightStart()
    {
        // isNight sẽ là true
        UpdateGateVisuals(true);
    }

    // ----- Hàm cập nhật giao diện -----

    // Hàm trung tâm để thay đổi trạng thái hình ảnh của cổng
    private void UpdateGateVisuals(bool isNight)
    {
        if (gateClosedVisuals == null) return;

        if (isNight)
        {
            // Ban đêm -> Đóng cổng (hiện hình ảnh)
            gateClosedVisuals.SetActive(true);
            Debug.Log("Cổng đã ĐÓNG (visuals on)");
        }
        else
        {
            // Ban ngày -> Mở cổng (ẩn hình ảnh)
            gateClosedVisuals.SetActive(false);
            Debug.Log("Cổng đã MỞ (visuals off)");
        }
    }
}