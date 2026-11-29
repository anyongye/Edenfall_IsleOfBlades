using UnityEngine;

public class OneShotVFX : MonoBehaviour
{
    [Header("Lifetime")]
    [SerializeField]
    private float lifetime = 0.8f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
