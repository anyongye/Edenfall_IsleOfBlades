
using System.Collections.Generic;
using UnityEngine;

public class OrbitBladeDamage : MonoBehaviour
{
    public float damage = 8f;
    public float hitCooldown = 0.5f;

    private Dictionary<EnemyHealth, float> lastHitTimes =
        new Dictionary<EnemyHealth, float>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        EnemyHealth enemy =
            other.GetComponent<EnemyHealth>();

        if (enemy == null) return;

        if (lastHitTimes.TryGetValue(enemy, out float lastHit))
        {
            if (Time.time - lastHit < hitCooldown)
            {
                return;
            }
        }

        lastHitTimes[enemy] = Time.time;

        enemy.TakeDamage(damage);
    }

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }
}
