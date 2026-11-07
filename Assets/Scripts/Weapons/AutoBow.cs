
using UnityEngine;

public class AutoBow : MonoBehaviour
{
    public GameObject arrowPrefab;

    public float attackRange = 7f;
    public float attackInterval = 0.8f;

    public float projectileDamage = 10f;

    private float attackTimer;

    void Update()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer > 0f) return;

        EnemyHealth target = FindNearestEnemy();

        if (target != null)
        {
            Shoot(target);
            attackTimer = attackInterval;
        }
    }

    EnemyHealth FindNearestEnemy()
    {
        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        EnemyHealth nearest = null;
        float nearestDistance = attackRange;

        foreach (EnemyHealth enemy in enemies)
        {
            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    void Shoot(EnemyHealth target)
    {
        if (arrowPrefab == null) return;

        Vector2 direction =
            (target.transform.position -
             transform.position).normalized;

        GameObject arrow = Instantiate(
            arrowPrefab,
            transform.position,
            Quaternion.identity
        );

        ArrowProjectile projectile =
            arrow.GetComponent<ArrowProjectile>();

        if (projectile != null)
        {
            projectile.damage = projectileDamage;
            projectile.Initialize(direction);
        }
    }


    public void IncreaseDamage(float multiplier)
    {
        projectileDamage *= multiplier;
    }

    public void IncreaseRange(float multiplier)
    {
        attackRange *= multiplier;
    }

    public void IncreaseAttackSpeed(float multiplier)
    {
        if (multiplier <= 0f) return;

        attackInterval /= multiplier;
    }


}
