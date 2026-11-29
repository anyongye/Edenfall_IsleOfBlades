
using System.Collections;
using UnityEngine;

public class OneShotVFX : MonoBehaviour
{
    [SerializeField]
    private float lifetime = 0.7f;

    [SerializeField]
    private bool ignoreTimeScale = true;

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.updateMode = ignoreTimeScale
                ? AnimatorUpdateMode.UnscaledTime
                : AnimatorUpdateMode.Normal;
        }
    }

    void OnEnable()
    {
        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }

        StartCoroutine(ReturnAfterLifetime());
    }

    IEnumerator ReturnAfterLifetime()
    {
        if (ignoreTimeScale)
        {
            yield return new WaitForSecondsRealtime(
                lifetime
            );
        }
        else
        {
            yield return new WaitForSeconds(
                lifetime
            );
        }

        PooledObject pooled =
            GetComponent<PooledObject>();

        if (pooled != null)
        {
            pooled.Release();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }
}
