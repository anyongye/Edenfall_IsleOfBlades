
using UnityEngine;

public class PooledObject : MonoBehaviour
{
    private GameObjectPool ownerPool;

    public void SetPool(GameObjectPool pool)
    {
        ownerPool = pool;
    }

    public void Release()
    {
        if (ownerPool != null)
        {
            ownerPool.Release(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
