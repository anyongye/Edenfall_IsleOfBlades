
using UnityEngine;

public class VFXManager : MonoBehaviour
{
    public static VFXManager Instance
    {
        get;
        private set;
    }

    [Header("Pools")]
    public GameObjectPool hitSparkPool;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public bool PlayHitSpark(Vector3 position)
    {
        if (hitSparkPool == null)
            return false;

        return hitSparkPool.Get(
            position,
            Quaternion.identity
        ) != null;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
