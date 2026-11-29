
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 30f;

    private float currentHealth;

    [Header("Visual Effects")]
    public GameObject hitEffectPrefab;
    public GameObject deathEffectPrefab;

    public Vector3 hitEffectOffset =
        new Vector3(0f, 0f, 0f);

    public float hitEffectInterval = 0.08f;

    private float lastHitEffectTime =
        float.NegativeInfinity;

    public bool IsDead { get; private set; }

    void Awake()
    {
        currentHealth = maxHealth;
        IsDead = false;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetHealthRatio()
    {
        if (maxHealth <= 0f)
            return 0f;

        return currentHealth / maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(
            0f,
            currentHealth - damage
        );

        PlayHitEffect();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayEnemyHit();
        }
        if (currentHealth <= 0f)
        {
            Die();
        }
    }


    void PlayHitEffect()
    {
        if (Time.time - lastHitEffectTime
            < hitEffectInterval)
            return;

        lastHitEffectTime = Time.time;

        Vector3 position =
            transform.position + hitEffectOffset;

        if (VFXManager.Instance != null &&
            VFXManager.Instance.PlayHitSpark(position))
        {
            return;
        }
        // Fallback when the pool is unavailable.
        if (hitEffectPrefab != null)
        {
            Instantiate(
                hitEffectPrefab,
                position,
                Quaternion.identity
            );
        }
    }


    void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        if (deathEffectPrefab != null)
        {
            Instantiate(
                deathEffectPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Debug.Log(gameObject.name + " defeated.");

        Destroy(gameObject);
    }
}
