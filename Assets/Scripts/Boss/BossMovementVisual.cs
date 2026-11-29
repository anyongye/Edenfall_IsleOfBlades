
using UnityEngine;

public class BossMovementVisual : MonoBehaviour
{
    [Header("References")]
    public Transform bossVisual;
    public BossController bossController;

    [Header("Normal Movement")]
    public float bobHeight = 0.08f;
    public float bobFrequency = 2.5f;
    public float walkTilt = 3f;

    [Header("Enraged Movement")]
    public float enragedBobHeight = 0.12f;
    public float enragedBobFrequency = 3.5f;

    [Header("Dash")]
    public float dashTilt = 12f;

    [Header("Settings")]
    public float smoothing = 12f;
    public float movementThreshold = 0.01f;

    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;

    private Vector2 previousPosition;
    private Vector2 moveDirection;

    private float bobTimer;
    private float currentBob;
    private float currentTilt;
    private float lastMovementTime;

    void Awake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }

        if (bossVisual == null)
        {
            bossVisual = transform.Find("BossVisual");
        }

        if (bossVisual != null)
        {
            originalLocalPosition =
                bossVisual.localPosition;

            originalLocalRotation =
                bossVisual.localRotation;
        }

        previousPosition = transform.position;
    }

    void LateUpdate()
    {
        if (bossVisual == null ||
            bossController == null)
            return;

        Vector2 position = transform.position;

        Vector2 movement =
            position - previousPosition;

        previousPosition = position;

        if (Time.timeScale == 0f)
            return;

        if (movement.sqrMagnitude >
            movementThreshold * movementThreshold)
        {
            moveDirection = movement.normalized;
            lastMovementTime = Time.time;
        }

        bool isMoving =
            Time.time - lastMovementTime < 0.08f;

        float targetBob = 0f;
        float targetTilt = 0f;

        bool isEnraged = bossController.IsPhaseTwo;

        float height = isEnraged
            ? enragedBobHeight
            : bobHeight;

        float frequency = isEnraged
            ? enragedBobFrequency
            : bobFrequency;

        switch (bossController.CurrentState)
        {
            case BossController.BossState.Chase:

                if (isMoving)
                {
                    bobTimer += Time.deltaTime
                        * frequency
                        * Mathf.PI
                        * 2f;

                    targetBob =
                        Mathf.Abs(Mathf.Sin(bobTimer))
                        * height;

                    targetTilt =
                        Mathf.Sin(bobTimer) * walkTilt;
                }
                else
                {
                    bobTimer = 0f;
                }

                break;

            case BossController.BossState.Windup:

                targetTilt = 0f;
                bobTimer = 0f;
                break;

            case BossController.BossState.Dash:

                targetTilt =
                    -moveDirection.x * dashTilt;

                break;

            case BossController.BossState.Cast:

                targetTilt = 0f;
                break;

            default:

                targetBob = 0f;
                targetTilt = 0f;
                break;
        }

        float blend = 1f - Mathf.Exp(
            -smoothing * Time.deltaTime
        );

        currentBob = Mathf.Lerp(
            currentBob,
            targetBob,
            blend
        );

        currentTilt = Mathf.Lerp(
            currentTilt,
            targetTilt,
            blend
        );

        bossVisual.localPosition =
            originalLocalPosition +
            new Vector3(0f, currentBob, 0f);

        bossVisual.localRotation =
            originalLocalRotation *
            Quaternion.Euler(
                0f,
                0f,
                currentTilt
            );
    }

    void OnDisable()
    {
        if (bossVisual == null)
            return;

        bossVisual.localPosition =
            originalLocalPosition;

        bossVisual.localRotation =
            originalLocalRotation;
    }
}
