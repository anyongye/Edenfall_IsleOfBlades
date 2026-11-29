
using UnityEngine;

public class AutoBow : MonoBehaviour
{
    [Header("Projectile")]
    public GameObject arrowPrefab;
    public float projectileDamage = 10f;
    public int projectilePierce = 0;

    [Header("Attack")]
    public float attackRange = 7f;
    public float attackInterval = 0.8f;

    private float attackTimer;

    [Header("Object Pool")]
    public GameObjectPool arrowPool;

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        attackTimer -= Time.deltaTime;

        if (attackTimer > 0f)
            return;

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

        float nearestDistance =
            attackRange * attackRange;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null)
                continue;

            float distance = (
                enemy.transform.position -
                transform.position
            ).sqrMagnitude;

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
        if (arrowPrefab == null)
        {
            Debug.LogWarning(
                "AutoBow: Arrow Prefab is missing!"
            );
            return;
        }

        Vector2 direction = (
            target.transform.position -
            transform.position
        ).normalized;

        GameObject arrow;

        if (arrowPool != null)
        {
            arrow = arrowPool.Get(
                transform.position,
                Quaternion.identity
            );
        }
        else
        {
            arrow = Instantiate(
                arrowPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        if (arrow == null)
            return;

        ArrowProjectile projectile =
            arrow.GetComponent<ArrowProjectile>();

        if (projectile != null)
        {
            projectile.damage = projectileDamage;
            projectile.pierceCount = projectilePierce;
            projectile.Initialize(direction);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    AudioManager.Instance.bowShoot,
                    0.5f
                );
            }
        }
        else
        {
            Debug.LogError(
                "AutoBow: ArrowProjectile missing!"
            );
            Destroy(arrow);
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

    public void AddPierce()
    {
        projectilePierce++;
    }
}
