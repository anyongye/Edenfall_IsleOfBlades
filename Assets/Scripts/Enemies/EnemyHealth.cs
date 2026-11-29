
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

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void PlayHitEffect()
    {
        if (hitEffectPrefab == null)
            return;

        if (Time.time - lastHitEffectTime
            < hitEffectInterval)
            return;

        lastHitEffectTime = Time.time;

        Instantiate(
            hitEffectPrefab,
            transform.position + hitEffectOffset,
            Quaternion.identity
        );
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
