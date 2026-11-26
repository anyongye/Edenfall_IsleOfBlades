
using System.Collections.Generic;
using UnityEngine;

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

    private readonly HashSet<EnemyHealth> hitEnemies =
        new HashSet<EnemyHealth>();

    private int remainingPierces;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 direction)
    {
        direction = direction.normalized;

        remainingPierces = pierceCount;
        hitEnemies.Clear();

        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            angle + rotationOffset
        );

        rb.linearVelocity = direction * speed;

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy == null)
            return;

        // Prevent multiple hits on the same enemy.
        if (hitEnemies.Contains(enemy))
            return;

        hitEnemies.Add(enemy);

        enemy.TakeDamage(damage);

        if (remainingPierces > 0)
        {
            remainingPierces--;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
