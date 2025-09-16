using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("Health Bar Settings")]
    public Canvas healthBarCanvas;
    public Image healthBarFill;
    public GameObject healthBarObject;
    public float yOffset = 1f;
    public bool hideWhenFullHealth = true;
    
    private BaseEnemy enemy;
    private Camera mainCamera;
    
    void Awake()
    {
        enemy = GetComponentInParent<BaseEnemy>();
        mainCamera = Camera.main;
        
        // Tạo health bar nếu chưa có
        if (healthBarCanvas == null)
        {
            CreateHealthBar();
        }
    }

    void Start()
    {
        if (enemy != null)
        {
            UpdateHealthBar();
        }
    }

    void Update()
    {
        if (enemy == null || enemy.IsDead)
        {
            if (healthBarObject != null)
                healthBarObject.SetActive(false);
            return;
        }

        UpdateHealthBar();
        UpdatePosition();
    }

    void CreateHealthBar()
    {
        // Tạo Canvas cho health bar
        GameObject canvasGO = new GameObject("HealthBarCanvas");
        canvasGO.transform.SetParent(transform);
        
        healthBarCanvas = canvasGO.AddComponent<Canvas>();
        healthBarCanvas.renderMode = RenderMode.WorldSpace;
        healthBarCanvas.worldCamera = mainCamera;
        healthBarCanvas.sortingOrder = 10;
        
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.scaleFactor = 0.01f;
        scaler.dynamicPixelsPerUnit = 10f;
        
        // Tạo background
        GameObject bgGO = new GameObject("Background");
        bgGO.transform.SetParent(canvasGO.transform, false);
        
        Image bgImage = bgGO.AddComponent<Image>();
        bgImage.color = Color.black;
        bgImage.raycastTarget = false;
        
        RectTransform bgRect = bgGO.GetComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(100, 10);
        
        // Tạo fill
        GameObject fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(bgGO.transform, false);
        
        healthBarFill = fillGO.AddComponent<Image>();
        healthBarFill.color = Color.red;
        healthBarFill.type = Image.Type.Filled;
        healthBarFill.raycastTarget = false;
        
        RectTransform fillRect = fillGO.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        fillRect.anchoredPosition = Vector2.zero;
        
        healthBarObject = canvasGO;
    }

    void UpdateHealthBar()
    {
        if (enemy == null || healthBarFill == null) return;
        
        float healthPercentage = (float)enemy.CurrentHealth / enemy.maxHealth;
        healthBarFill.fillAmount = healthPercentage;
        
        // Đổi màu dựa trên % máu
        if (healthPercentage > 0.6f)
            healthBarFill.color = Color.green;
        else if (healthPercentage > 0.3f)
            healthBarFill.color = Color.yellow;
        else
            healthBarFill.color = Color.red;
        
        // Ẩn health bar khi full máu
        if (hideWhenFullHealth && healthBarObject != null)
        {
            healthBarObject.SetActive(healthPercentage < 1f);
        }
    }

    void UpdatePosition()
    {
        if (healthBarCanvas == null) return;
        
        Vector3 worldPosition = transform.position + Vector3.up * yOffset;
        healthBarCanvas.transform.position = worldPosition;
        
        // Luôn quay về camera
        if (mainCamera != null)
        {
            healthBarCanvas.transform.LookAt(mainCamera.transform);
            healthBarCanvas.transform.Rotate(0, 180, 0);
        }
    }
}