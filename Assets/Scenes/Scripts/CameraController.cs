using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Controls")]
    public float zoomSpeed = 5.0f;
    public float minZoom = 2f;
    public float maxZoom = 20f;

    [Header("Map Boundaries")]
    public Tilemap mapBoundsTilemap;

    private Camera cam;
    private Vector3 dragOrigin;
    private Vector3 minBounds;
    private Vector3 maxBounds;
    private bool areBoundsSet = false;

    void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            Debug.LogError("LỖI NGHIÊM TRỌNG: Không tìm thấy component 'Camera' trên đối tượng này!");
            this.enabled = false;
            return;
        }

        if (!cam.orthographic)
        {
            Debug.LogWarning("Camera Controller: Script này được thiết kế cho camera Orthographic.");
        }
    }

    void Start()
    {
        InitializeBounds();
    }

    void LateUpdate()
    {
        if (!areBoundsSet) return;

        HandleZoom();
        HandlePanning();
        ClampCameraPosition();
    }

    private void InitializeBounds()
    {
        if (mapBoundsTilemap == null)
        {
            Debug.LogError("LỖI CÀI ĐẶT: Bạn chưa kéo Tilemap vào ô 'Map Bounds Tilemap' trong Inspector!");
            areBoundsSet = false;
            return;
        }

        mapBoundsTilemap.CompressBounds();


        Transform tilemapTransform = mapBoundsTilemap.transform;
        minBounds = tilemapTransform.TransformPoint(mapBoundsTilemap.localBounds.min);
        maxBounds = tilemapTransform.TransformPoint(mapBoundsTilemap.localBounds.max);

        //Kiểm tra kích thước sau khi đã chuyển đổi
        if ((maxBounds - minBounds).magnitude < 0.1f)
        {
            Debug.LogWarning("CẢNH BÁO: Tilemap được gán có thể đang bị trống. Giới hạn camera có thể không chính xác.");
        }

        areBoundsSet = true;
        Debug.Log("Camera bounds đã được thiết lập thành công.");
    }

    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            cam.orthographicSize -= scroll * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }

    private void HandlePanning()
    {
        if (Input.GetMouseButtonDown(1))
        {
            dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
        }
        if (Input.GetMouseButton(1))
        {
            Vector3 difference = dragOrigin - cam.ScreenToWorldPoint(Input.mousePosition);
            transform.position += difference;
        }
    }

    private void ClampCameraPosition()
    {
        float camHeight = cam.orthographicSize;
        float camWidth = cam.orthographicSize * cam.aspect;

        float minX = minBounds.x + camWidth;
        float maxX = maxBounds.x - camWidth;
        float minY = minBounds.y + camHeight;
        float maxY = maxBounds.y - camHeight;

        if (minX > maxX)
        {
            minX = (minBounds.x + maxBounds.x) / 2;
            maxX = minX;
        }
        if (minY > maxY)
        {
            minY = (minBounds.y + maxBounds.y) / 2;
            maxY = minY;
        }

        float newX = Mathf.Clamp(transform.position.x, minX, maxX);
        float newY = Mathf.Clamp(transform.position.y, minY, maxY);

        transform.position = new Vector3(newX, newY, transform.position.z);
    }
}