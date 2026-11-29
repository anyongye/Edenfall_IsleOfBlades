
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Dash")]
    public float dashSpeed = 13f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 2f;

    [Header("Runtime Stats")]
    [SerializeField]
    private float moveSpeedMultiplier = 1f;

    [SerializeField]
    private float effectiveMoveSpeed;

    [SerializeField]
    private float actualVelocity;

    [SerializeField]
    private bool debugMovement = false;

    private Rigidbody2D rb;

    private Vector2 movement;
    private Vector2 dashDirection;

    private float dashTimer;
    private float cooldownTimer;
    private float debugTimer;

    private bool isDashing;

    public float EffectiveMoveSpeed =>
        moveSpeed * moveSpeedMultiplier;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        moveSpeedMultiplier = 1f;
        effectiveMoveSpeed = EffectiveMoveSpeed;
    }

    void Update()
    {
        effectiveMoveSpeed = EffectiveMoveSpeed;

        if (rb != null)
        {
            actualVelocity = rb.linearVelocity.magnitude;
        }

        if (Time.timeScale == 0f)
            return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            StartDash();
        }

        if (debugMovement)
        {
            debugTimer += Time.deltaTime;

            if (debugTimer >= 1f)
            {
                debugTimer = 0f;

                Debug.Log(
                    "Base Speed: " + moveSpeed +
                    " | Multiplier: " + moveSpeedMultiplier +
                    " | Effective Speed: " + EffectiveMoveSpeed +
                    " | Actual Velocity: " + actualVelocity,
                    this
                );
            }
        }
    }

    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (isDashing)
        {
            rb.linearVelocity =
                dashDirection * dashSpeed;

            dashTimer -= Time.fixedDeltaTime;

            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }
        else
        {
            rb.linearVelocity =
                movement * EffectiveMoveSpeed;
        }
    }

    void StartDash()
    {
        if (isDashing || cooldownTimer > 0f)
            return;

        if (movement == Vector2.zero)
            return;

        isDashing = true;
        dashDirection = movement;

        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;

        Debug.Log("Player Dash!");
    }

    public void IncreaseMoveSpeed(float percentage)
    {
        if (percentage <= 0f)
            return;

        float oldSpeed = EffectiveMoveSpeed;

        moveSpeedMultiplier *= 1f + percentage;

        effectiveMoveSpeed = EffectiveMoveSpeed;

        Debug.Log(
            "Movement Speed: " +
            oldSpeed + " -> " + EffectiveMoveSpeed,
            this
        );
    }

    void OnDisable()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
