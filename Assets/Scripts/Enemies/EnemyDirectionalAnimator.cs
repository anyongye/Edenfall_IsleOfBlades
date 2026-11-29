
using UnityEngine;

public class EnemyDirectionalAnimator : MonoBehaviour
{
    [Header("References")]
    public Animator animator;

    [Header("Animation State Names")]
    public string walkDown = "Goblin_Walk_Down";
    public string walkUp = "Goblin_Walk_Up";
    public string walkLeft = "Goblin_Walk_Left";
    public string walkRight = "Goblin_Walk_Right";

    [Header("Movement Settings")]
    public float movementThreshold = 0.001f;
    public float directionChangeInterval = 0.12f;

    private Vector2 previousPosition;
    private string currentState = "";
    private float lastDirectionChangeTime =
        float.NegativeInfinity;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        previousPosition = transform.position;
        currentState = "";
        lastDirectionChangeTime =
            float.NegativeInfinity;
    }

    void LateUpdate()
    {
        Vector2 position = transform.position;
        Vector2 movement = position - previousPosition;

        previousPosition = position;

        if (animator == null ||
            Time.timeScale == 0f)
            return;

        animator.speed = 1f;

        if (movement.sqrMagnitude <
            movementThreshold * movementThreshold)
            return;

        string nextState;

        if (Mathf.Abs(movement.x) >
            Mathf.Abs(movement.y))
        {
            nextState = movement.x > 0
                ? walkRight
                : walkLeft;
        }
        else
        {
            nextState = movement.y > 0
                ? walkUp
                : walkDown;
        }

        // Do not restart the same animation.
        if (currentState == nextState)
            return;

        // Prevent rapid direction switching.
        if (Time.time - lastDirectionChangeTime <
            directionChangeInterval)
            return;

        int stateHash = Animator.StringToHash(
            "Base Layer." + nextState
        );

        if (!animator.HasState(0, stateHash))
            return;

        // Preserve walking animation progress.
        float animationProgress = Mathf.Repeat(
            animator.GetCurrentAnimatorStateInfo(0)
                .normalizedTime,
            1f
        );

        animator.Play(
            stateHash,
            0,
            animationProgress
        );

        currentState = nextState;
        lastDirectionChangeTime = Time.time;
    }
}
