
using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float speed = 6f;
    public float damage = 10f;
    public float lifetime = 5f;

    private Rigidbody2D rb;
    private bool initialized;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 direction)
    {
        if (rb == null)
        {
            Debug.LogError(
                "BossProjectile: Rigidbody2D missing!"
            );
            return;
        }

        initialized = true;

        rb.linearVelocity =
            direction.normalized * speed;

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!initialized)
            return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null)
            return;

        player.TakeDamage(damage);
        Destroy(gameObject);
    }
}
