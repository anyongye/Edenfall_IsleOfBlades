
using System.Collections.Generic;
using UnityEngine;

public class RuneStaffWeapon : MonoBehaviour
{
    [Header("Damage")]
    public float damage = 12f;
    public float attackInterval = 1.5f;
    public float attackRange = 6f;

    [Header("Chain Lightning")]
    public int chainCount = 2;
    public float chainRange = 3f;
    public float chainDamageMultiplier = 0.75f;

    [Header("Visual")]
    public float lightningDuration = 0.15f;
    public float lightningWidth = 0.08f;

    private float attackTimer;
    private PlayerHealth playerHealth;
    private Material lightningMaterial;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        Shader shader = Shader.Find("Sprites/Default");

        if (shader != null)
        {
            lightningMaterial = new Material(shader);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        attackTimer -= Time.deltaTime;

        if (attackTimer > 0f)
            return;

        EnemyHealth firstTarget =
            FindNearestEnemy(
                transform.position,
                attackRange,
                new HashSet<EnemyHealth>()
            );

        if (firstTarget == null)
            return;

        CastLightning(firstTarget);

        attackTimer = attackInterval;
    }

    EnemyHealth FindNearestEnemy(
        Vector2 origin,
        float range,
        HashSet<EnemyHealth> excluded)
    {
        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        EnemyHealth nearest = null;
        float nearestDistance = range * range;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null || excluded.Contains(enemy))
                continue;

            float distance = (
                (Vector2)enemy.transform.position - origin
            ).sqrMagnitude;

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    void CastLightning(EnemyHealth firstTarget)
    {
        HashSet<EnemyHealth> hitEnemies =
            new HashSet<EnemyHealth>();

        List<Vector3> lightningPoints =
            new List<Vector3>();

        lightningPoints.Add(transform.position);

        EnemyHealth currentTarget = firstTarget;
        float currentDamage = damage;

        for (int i = 0; i <= chainCount; i++)
        {
            if (currentTarget == null)
                break;

            Vector2 hitPosition =
                currentTarget.transform.position;

            lightningPoints.Add(hitPosition);
            hitEnemies.Add(currentTarget);

            currentTarget.TakeDamage(currentDamage);

            currentDamage *= chainDamageMultiplier;

            currentTarget = FindNearestEnemy(
                hitPosition,
                chainRange,
                hitEnemies
            );
        }

        ShowLightning(lightningPoints);
    }

    void ShowLightning(List<Vector3> points)
    {
        GameObject effect = new GameObject(
            "ChainLightningEffect"
        );

        LineRenderer line =
            effect.AddComponent<LineRenderer>();

        line.useWorldSpace = true;
        line.positionCount = points.Count;

        line.startWidth = lightningWidth;
        line.endWidth = lightningWidth * 0.5f;

        line.startColor = Color.cyan;
        line.endColor = Color.white;

        line.numCapVertices = 4;
        line.sortingOrder = 20;

        if (lightningMaterial != null)
        {
            line.sharedMaterial = lightningMaterial;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    AudioManager.Instance.staffCast
                );
            }
        }

        for (int i = 0; i < points.Count; i++)
        {
            Vector3 position = points[i];
            position.z = -0.5f;

            line.SetPosition(i, position);
        }

        Destroy(effect, lightningDuration);
    }

    // For future card upgrades

    public void IncreaseDamage(float multiplier)
    {
        damage *= multiplier;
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

    public void AddChain()
    {
        chainCount++;
    }

    void OnDestroy()
    {
        if (lightningMaterial != null)
        {
            Destroy(lightningMaterial);
        }
    }
}
