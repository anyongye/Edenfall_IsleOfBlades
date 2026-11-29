
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;

    [Header("Invincibility")]
    public float invincibilityDuration = 0.5f;

    private float currentHealth;
    private float invincibilityTimer;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    public bool IsDead { get; private set; }

    void Awake()
    {
        currentHealth = maxHealth;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Update()
    {
        if (IsDead) return;

        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;

            if (invincibilityTimer <= 0f)
            {
                invincibilityTimer = 0f;

                if (spriteRenderer != null)
                {
                    spriteRenderer.color = originalColor;
                }
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || invincibilityTimer > 0f)
        {
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0f);

        Debug.Log("Player HP: " + currentHealth);

        invincibilityTimer = invincibilityDuration;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.playerHit
            );
        }
        if (currentHealth <= 0f)
        {
            Die();
        }
    }


    public void Heal(float amount)
    {
        if (amount <= 0f || currentHealth <= 0f)
            return;

        float previousHealth = currentHealth;

        currentHealth = Mathf.Min(
            currentHealth + amount,
            maxHealth
        );

        float actualHealing =
            currentHealth - previousHealth;

        Debug.Log(
            "Player healed: " + actualHealing +
            " HP. Current HP: " + currentHealth
        );
    }

    public bool IsFullHealth
    {
        get
        {
            return currentHealth >= maxHealth;
        }
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    void Die()
    {
        IsDead = true;

        Debug.Log("GAME OVER");

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.gray;
        }

        PlayerController controller =
            GetComponent<PlayerController>();

        if (controller != null)
        {
            controller.enabled = false;
        }

        AutoBow bow = GetComponent<AutoBow>();

        if (bow != null)
        {
            bow.enabled = false;
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
