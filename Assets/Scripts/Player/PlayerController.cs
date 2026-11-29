
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Dash")]
    public float dashSpeed = 13f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 2f;

    private Rigidbody2D rb;

    private Vector2 movement;
    private Vector2 dashDirection;

    private float dashTimer;
    private float cooldownTimer;

    private bool isDashing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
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
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.linearVelocity = dashDirection * dashSpeed;

            dashTimer -= Time.fixedDeltaTime;

            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }
        else
        {
            rb.linearVelocity = movement * moveSpeed;
        }
    }

    void StartDash()
    {
        if (isDashing || cooldownTimer > 0f)
        {
            return;
        }

        if (movement == Vector2.zero)
        {
            return;
        }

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

        moveSpeed *= 1f + percentage;

        Debug.Log(
            "Movement speed increased to: " +
            moveSpeed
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
