
using System.Collections.Generic;
using UnityEngine;

public class GameObjectPool : MonoBehaviour
{
    [Header("Pool Settings")]
    public GameObject prefab;

    [Min(0)]
    public int initialSize = 20;

    [Min(1)]
    public int maxRetained = 100;

    private readonly Queue<GameObject> available =
        new Queue<GameObject>();

    private readonly HashSet<GameObject> inUse =
        new HashSet<GameObject>();

    void Awake()
    {
        if (prefab == null)
        {
            Debug.LogError("Pool prefab is missing.", this);
            return;
        }

        int count = Mathf.Min(
            initialSize,
            maxRetained
        );

        for (int i = 0; i < count; i++)
        {
            available.Enqueue(CreateObject());
        }
    }

    GameObject CreateObject()
    {
        GameObject obj = Instantiate(prefab, transform);

        obj.SetActive(false);

        PooledObject pooled =
            obj.GetComponent<PooledObject>();

        if (pooled == null)
        {
            pooled = obj.AddComponent<PooledObject>();
        }

        pooled.SetPool(this);

        return obj;
    }

    public GameObject Get(
        Vector3 position,
        Quaternion rotation)
    {
        if (prefab == null)
            return null;

        GameObject obj = null;

        while (available.Count > 0 && obj == null)
        {
            obj = available.Dequeue();
        }

        if (obj == null)
        {
            obj = CreateObject();
        }

        obj.transform.SetPositionAndRotation(
            position,
            rotation
        );

        inUse.Add(obj);

        obj.SetActive(true);

        return obj;
    }

    public void Release(GameObject obj)
    {
        if (obj == null)
            return;

        if (!inUse.Remove(obj))
            return;

        obj.SetActive(false);

        obj.transform.SetParent(transform);

        if (available.Count >= maxRetained)
        {
            Destroy(obj);
        }
        else
        {
            available.Enqueue(obj);
        }
    }

    public int ActiveCount => inUse.Count;
    public int AvailableCount => available.Count;
}
