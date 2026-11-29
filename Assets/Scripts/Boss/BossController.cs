
using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    private Animator animator;

    public enum BossState
    {
        Chase,
        Windup,
        Dash,
        Cast,
        Dead
    }

    [Header("References")]
    public GameObject projectilePrefab;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float dashSpeed = 12f;
    public float dashDuration = 0.35f;

    [Header("Attack Timing")]
    public float attackInterval = 3f;
    public float windupDuration = 0.65f;

    [Header("Projectile Settings")]
    public int fanProjectileCount = 5;
    public float fanSpreadAngle = 60f;
    public int ringProjectileCount = 12;

    [Header("Phase 2")]
    public float phaseTwoHealthRatio = 0.5f;
    public float phaseTwoSpeedMultiplier = 1.35f;
    public float phaseTwoAttackMultiplier = 0.75f;

    [Header("Visual Settings")]
    public Color windupColor = Color.yellow;

    public BossState CurrentState { get; private set; }
    public bool IsPhaseTwo { get; private set; }

    private Transform player;
    private PlayerHealth playerHealth;
    private Rigidbody2D rb;
    private EnemyHealth health;
    private SpriteRenderer spriteRenderer;

    private Color normalColor = Color.white;

    private float attackTimer;
    private float initialMaxHealth;
    private int attackIndex;

    private Vector2 dashDirection;
    private bool isDashing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<EnemyHealth>();

        Transform visual = transform.Find("BossVisual");

        if (visual != null)
        {
            spriteRenderer =
                visual.GetComponent<SpriteRenderer>();

            animator =
                visual.GetComponent<Animator>();
        }

        if (spriteRenderer != null)
        {
            normalColor = Color.white;
            spriteRenderer.color = normalColor;
        }

        if (health != null)
            initialMaxHealth = health.maxHealth;

        IsPhaseTwo = false;
        CurrentState = BossState.Chase;
        attackTimer = attackInterval;
    }

    void Start()
    {
        playerHealth =
            FindFirstObjectByType<PlayerHealth>();

        if (playerHealth != null)
            player = playerHealth.transform;

        if (player == null ||
            rb == null ||
            health == null)
        {
            Debug.LogError(
                "BossController: Missing references!"
            );

            enabled = false;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (playerHealth == null ||
            playerHealth.IsDead)
        {
            StopAllCoroutines();
            ResetAttackState();
            return;
        }

        CheckPhaseTransition();

        if (CurrentState != BossState.Chase)
            return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            StartCoroutine(PerformAttack());
        }
    }

    void FixedUpdate()
    {
        if (player == null ||
            playerHealth == null ||
            playerHealth.IsDead)
            return;

        if (CurrentState == BossState.Dash &&
            isDashing)
        {
            rb.linearVelocity =
                dashDirection * dashSpeed;

            return;
        }

        rb.linearVelocity = Vector2.zero;

        if (CurrentState != BossState.Chase)
            return;

        Vector2 direction =
            ((Vector2)player.position -
             rb.position).normalized;

        float speed = moveSpeed;

        if (IsPhaseTwo)
            speed *= phaseTwoSpeedMultiplier;

        rb.MovePosition(
            rb.position +
            direction * speed * Time.fixedDeltaTime
        );
    }

    void CheckPhaseTransition()
    {
        if (IsPhaseTwo || health == null)
            return;

        float currentHP = health.GetCurrentHealth();

        if (currentHP <=
            initialMaxHealth * phaseTwoHealthRatio)
        {
            IsPhaseTwo = true;

            // Switch to enraged animation.
            if (animator != null)
            {
                animator.SetBool("IsEnraged", true);
            }

            Debug.Log(
                "=== WARDEN OF EDEN: PHASE 2 ==="
            );

            // Preserve the original sprite colors.
            // Do not interrupt the windup warning.
            if (spriteRenderer != null &&
                CurrentState == BossState.Chase)
            {
                spriteRenderer.color = normalColor;
            }
        }
    }

    IEnumerator PerformAttack()
    {
        CurrentState = BossState.Windup;

        if (animator != null)
        {
            animator.SetBool("IsAttacking", true);
        }

        rb.linearVelocity = Vector2.zero;

        // Temporary attack warning color.
        if (spriteRenderer != null)
        {
            spriteRenderer.color = windupColor;
        }

        yield return new WaitForSeconds(
            windupDuration
        );

        if (playerHealth == null ||
            playerHealth.IsDead)
        {
            ResetAttackState();
            yield break;
        }

        // Restore original sprite colors after windup.
        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }

        // Phase 1: Dash and Fan Volley.
        // Phase 2: Dash, Fan Volley and Ring Burst.
        int attackType;

        if (IsPhaseTwo)
            attackType = attackIndex % 3;
        else
            attackType = attackIndex % 2;

        attackIndex++;

        switch (attackType)
        {
            case 0:
                yield return StartCoroutine(
                    DashAttack()
                );
                break;

            case 1:
                CurrentState = BossState.Cast;
                FireFan();
                yield return new WaitForSeconds(0.4f);
                break;

            case 2:
                CurrentState = BossState.Cast;
                FireRing();
                yield return new WaitForSeconds(0.4f);
                break;
        }

        ResetAttackState();

        attackTimer = IsPhaseTwo
            ? attackInterval * phaseTwoAttackMultiplier
            : attackInterval;
    }

    void ResetAttackState()
    {
        isDashing = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }

        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
        }

        if (CurrentState != BossState.Dead)
        {
            CurrentState = BossState.Chase;
        }
    }

    IEnumerator DashAttack()
    {
        CurrentState = BossState.Dash;

        dashDirection =
            ((Vector2)player.position -
             rb.position).normalized;

        if (dashDirection == Vector2.zero)
            dashDirection = Vector2.down;

        isDashing = true;

        yield return new WaitForSeconds(
            dashDuration
        );

        isDashing = false;
        rb.linearVelocity = Vector2.zero;
    }

    void FireFan()
    {
        if (player == null ||
            projectilePrefab == null)
            return;

        Vector2 direction =
            ((Vector2)player.position -
             rb.position).normalized;

        float centerAngle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        int count = Mathf.Max(1, fanProjectileCount);

        for (int i = 0; i < count; i++)
        {
            float offset = count == 1
                ? 0f
                : Mathf.Lerp(
                    -fanSpreadAngle / 2f,
                    fanSpreadAngle / 2f,
                    (float)i / (count - 1)
                );

            float angle =
                (centerAngle + offset)
                * Mathf.Deg2Rad;

            Vector2 shotDirection = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            );

            SpawnProjectile(shotDirection);
        }
    }

    void FireRing()
    {
        if (projectilePrefab == null)
            return;

        int count = Mathf.Max(1, ringProjectileCount);

        for (int i = 0; i < count; i++)
        {
            float angle =
                i * 360f / count * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            );

            SpawnProjectile(direction);
        }
    }

    void SpawnProjectile(Vector2 direction)
    {
        if (projectilePrefab == null)
            return;

        Vector3 spawnPosition =
            transform.position +
            (Vector3)(direction.normalized * 1.2f);

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        BossProjectile bossProjectile =
            projectile.GetComponent<BossProjectile>();

        if (bossProjectile != null)
        {
            bossProjectile.Initialize(direction);
        }
        else
        {
            Debug.LogError(
                "Boss projectile component missing!"
            );

            Destroy(projectile);
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
        ResetAttackState();
    }
}
