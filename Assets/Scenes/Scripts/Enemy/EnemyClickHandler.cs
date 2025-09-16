using UnityEngine;

[RequireComponent(typeof(BaseEnemy))]
public class EnemyClickHandler : MonoBehaviour
{
    [Header("Click to Attack Settings")]
    public int clickDamage = 25;
    public float clickCooldown = 0.5f;
    
    [Header("Visual Feedback")]
    public Color hoverColor = Color.red;
    public Color clickColor = Color.yellow;
    
    private BaseEnemy enemy;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float lastClickTime;
    private bool isHovering = false;

    void Awake()
    {
        enemy = GetComponent<BaseEnemy>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void OnMouseEnter()
    {
        if (enemy.IsDead) return;
        
        isHovering = true;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = hoverColor;
        }
    }

    void OnMouseExit()
    {
        isHovering = false;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    void OnMouseDown()
    {
        if (enemy.IsDead) return;
        
        // Kiểm tra cooldown
        if (Time.time < lastClickTime + clickCooldown)
            return;
            
        AttackEnemy();
        lastClickTime = Time.time;
    }

    void AttackEnemy()
    {
        if (enemy == null) return;
        
        // Visual feedback
        if (spriteRenderer != null)
        {
            StartCoroutine(FlashColor());
        }
        
        // Gây damage
        enemy.TakeDamage(clickDamage);
        Debug.Log($"Player tấn công {enemy.name} gây {clickDamage} damage!");
    }

    System.Collections.IEnumerator FlashColor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = clickColor;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = isHovering ? hoverColor : originalColor;
        }
    }
}