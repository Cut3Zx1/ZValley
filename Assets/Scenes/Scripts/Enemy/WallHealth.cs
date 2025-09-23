using UnityEngine;
using UnityEngine.UI;

public class WallHealth : MonoBehaviour
{
    [Header("Wall HP (shared)")]
    [Min(1)] public int maxHP = 100;
    [SerializeField] private int currentHP;

    [Header("Defense Upgrade")]
    [Min(1)] public int level = 1;
    [Tooltip("Damage nhận thực tế = rawDamage / defenseMultiplier (tối thiểu 1).")]
    [Min(1f)] public float defenseMultiplier = 1f;

    [Header("UI")]
    [Tooltip("Image kiểu Filled (Horizontal/Vertical).")]
    public Image fillImage;
    public GameManager gameManager;

    // 🔔 Event khi bị attack
    public delegate void WallAttackedHandler(EnemyController enemy);
    public event WallAttackedHandler OnWallAttacked;

    void Awake()
    {
        if (!gameManager) gameManager = FindObjectOfType<GameManager>();
    }

    void Start()
    {
        currentHP = Mathf.Clamp(currentHP <= 0 ? maxHP : currentHP, 0, maxHP);
        UpdateHealthBar();
    }

    /// <summary>Gọi khi quái gây sát thương.</summary>
    public void TakeDamage(int rawDamage, EnemyController attacker = null)
    {
        if (rawDamage <= 0 || currentHP <= 0) return;

        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(rawDamage / Mathf.Max(1f, defenseMultiplier)));
        currentHP = Mathf.Clamp(currentHP - finalDamage, 0, maxHP);

        Debug.Log($"[Wall] 🧱 Bị {attacker?.name ?? "???"} đánh {finalDamage} dmg (raw {rawDamage}) -> {currentHP}/{maxHP}");
        UpdateHealthBar();

        // Gửi event cho Defender
        if (attacker != null) OnWallAttacked?.Invoke(attacker);

        if (currentHP <= 0) Die();
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHP <= 0) return;
        currentHP = Mathf.Clamp(currentHP + amount, 0, maxHP);
        UpdateHealthBar();
    }

    public void Upgrade(int addMaxHP = 50, float addDefense = 0.5f)
    {
        level++;
        maxHP = Mathf.Max(1, maxHP + Mathf.Max(1, addMaxHP));
        defenseMultiplier = Mathf.Max(1f, defenseMultiplier + Mathf.Max(0f, addDefense));
        currentHP = maxHP;

        Debug.Log($"[Wall] Upgrade -> Lv {level}, HP {maxHP}, Defense x{defenseMultiplier:0.##}");
        UpdateHealthBar();
    }

    public void SetMaxHP(int newMax)
    {
        maxHP = Mathf.Max(1, newMax);
        currentHP = maxHP;
        UpdateHealthBar();
    }

    void Die()
    {
        Debug.Log("[Wall] 💀 Destroyed -> GAME OVER");
        if (gameManager) gameManager.GameOver();
    }

    void UpdateHealthBar()
    {
        if (fillImage) fillImage.fillAmount = (float)currentHP / maxHP;
    }

    // Getter
    public int GetHP() => currentHP;
    public int GetMaxHP() => maxHP;
    public int GetLevel() => level;
}
