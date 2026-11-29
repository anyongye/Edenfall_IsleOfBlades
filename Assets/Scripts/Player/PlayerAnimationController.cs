
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [Header("References")]
    public Animator animator;

    [Header("Idle Animations")]
    public string idleDown = "Player_Idle_Down";
    public string idleUp = "Player_Idle_Up";
    public string idleLeft = "Player_Idle_Left";
    public string idleRight = "Player_Idle_Right";

    [Header("Walk Animations")]
    public string walkDown = "Player_Walk_Down";
    public string walkUp = "Player_Walk_Up";
    public string walkLeft = "Player_Walk_Left";
    public string walkRight = "Player_Walk_Right";

    [Header("Settings")]
    public float movementThreshold = 0.1f;

    private Vector2 lastDirection = Vector2.down;
    private string currentState = "";
    private PlayerHealth playerHealth;

    void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (animator == null)
            return;

        if (Time.timeScale == 0f)
            return;

        if (playerHealth != null &&
            playerHealth.IsDead)
            return;

        Vector2 movementInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        bool isMoving =
            movementInput.sqrMagnitude >
            movementThreshold * movementThreshold;

        if (isMoving)
        {
            UpdateFacingDirection(movementInput);
        }

        string nextState = GetAnimationState(isMoving);

        PlayAnimation(nextState);
    }

    void UpdateFacingDirection(Vector2 input)
    {
        float absX = Mathf.Abs(input.x);
        float absY = Mathf.Abs(input.y);

        // Preserve facing direction during diagonal movement.
        if (Mathf.Approximately(absX, absY))
        {
            if (lastDirection.x != 0f && absX > 0f)
            {
                lastDirection = input.x > 0f
                    ? Vector2.right
                    : Vector2.left;
            }
            else if (absY > 0f)
            {
                lastDirection = input.y > 0f
                    ? Vector2.up
                    : Vector2.down;
            }

            return;
        }

        if (absX > absY)
        {
            lastDirection = input.x > 0f
                ? Vector2.right
                : Vector2.left;
        }
        else
        {
            lastDirection = input.y > 0f
                ? Vector2.up
                : Vector2.down;
        }
    }

    string GetAnimationState(bool isMoving)
    {
        if (lastDirection == Vector2.up)
            return isMoving ? walkUp : idleUp;

        if (lastDirection == Vector2.left)
            return isMoving ? walkLeft : idleLeft;

        if (lastDirection == Vector2.right)
            return isMoving ? walkRight : idleRight;

        return isMoving ? walkDown : idleDown;
    }

    void PlayAnimation(string stateName)
    {
        if (currentState == stateName)
            return;

        int stateHash = Animator.StringToHash(
            "Base Layer." + stateName
        );

        if (!animator.HasState(0, stateHash))
            return;

        currentState = stateName;

        animator.Play(stateHash, 0, 0f);
    }
}
