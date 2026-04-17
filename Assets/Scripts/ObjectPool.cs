using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolRx : MonoBehaviour
{
    public static ObjectPoolRx Instance;

    private Dictionary<GameObject, Queue<GameObject>> _poolDictionary = new();

    private void Awake()
    {
        Instance = this;
    }

    public GameObject Get(GameObject prefab)
    {
        if (!_poolDictionary.ContainsKey(prefab))
            _poolDictionary[prefab] = new Queue<GameObject>();

        if (_poolDictionary[prefab].Count > 0)
        {
            var obj = _poolDictionary[prefab].Dequeue();
            obj.SetActive(true);
            return obj;
        }
        else
        {
            var obj = Instantiate(prefab);
            var pooled = obj.GetComponent<PooledObject>();
            if (pooled == null)
                pooled = obj.AddComponent<PooledObject>();
            pooled.Prefab = prefab;
            return obj;
        }
    }

    public void Return(GameObject obj)
    {
        var pooled = obj.GetComponent<PooledObject>();
        if (pooled == null || pooled.Prefab == null)
        {
            Debug.LogError("Returned object has no PooledObject component or Prefab reference.");
            Destroy(obj);
            return;
        }

        obj.SetActive(false);
        if (!_poolDictionary.ContainsKey(pooled.Prefab))
            _poolDictionary[pooled.Prefab] = new Queue<GameObject>();

        _poolDictionary[pooled.Prefab].Enqueue(obj);
    }
}