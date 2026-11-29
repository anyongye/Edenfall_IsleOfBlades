
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class ArrowProjectile : MonoBehaviour
{
    [Header("Projectile Stats")]
    public float speed = 12f;
    public float damage = 10f;
    public float lifetime = 3f;

    [Header("Visual")]
    public float rotationOffset = 0f;

    // 0 means the arrow disappears after first hit.
    public int pierceCount = 0;

    private Rigidbody2D rb;
    private PooledObject pooledObject;

    private readonly HashSet<EnemyHealth> hitEnemies =
        new HashSet<EnemyHealth>();

    private int remainingPierces;
    private float lifetimeTimer;

    private bool released = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        pooledObject = GetComponent<PooledObject>();
    }

    public void Initialize(Vector2 direction)
    {
        // Reset projectile state.
        released = false;
        lifetimeTimer = lifetime;

        remainingPierces = pierceCount;
        hitEnemies.Clear();

        // Refresh pool reference if added at runtime.
        if (pooledObject == null)
        {
            pooledObject = GetComponent<PooledObject>();
        }

        direction = direction.normalized;

        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            angle + rotationOffset
        );

        rb.angularVelocity = 0f;
        rb.linearVelocity = direction * speed;
    }

    void Update()
    {
        if (released)
            return;

        lifetimeTimer -= Time.deltaTime;

        if (lifetimeTimer <= 0f)
        {
            ReturnToPool();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (released)
            return;

        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy == null)
            return;

        // Prevent multiple hits on the same enemy.
        if (!hitEnemies.Add(enemy))
            return;

        enemy.TakeDamage(damage);

        if (remainingPierces > 0)
        {
            remainingPierces--;
        }
        else
        {
            ReturnToPool();
        }
    }

    void ReturnToPool()
    {
        if (released)
            return;

        released = true;

        // Reset physics state.
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        hitEnemies.Clear();

        // Return to pool or destroy if not pooled.
        if (pooledObject != null)
        {
            pooledObject.Release();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDisable()
    {
        released = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        hitEnemies.Clear();
    }
}
