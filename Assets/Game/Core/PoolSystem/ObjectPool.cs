using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private readonly Dictionary<int, Stack<GameObject>> _pools = new();

    private readonly Dictionary<GameObject, (int PrefabId, bool IsPooled)> _instanceToPool = new();

    #region GetGenerics

    public T GetPool<T>(T prefab, Vector3 pos, Quaternion quaternion) where T : MonoBehaviour
    {
        var result = GetPoolInternal(prefab.gameObject, pos, quaternion)
            .GetComponent<T>();

        if (result is IPool item)
            item.OnSpawn();

        return result;
    }

    public T GetPool<T>(T prefab, Vector3 pos) where T : MonoBehaviour
    {
        return GetPool(prefab, pos, prefab.transform.rotation);
    }

    #endregion

    #region GetGameObject

    public GameObject GetPool(GameObject prefab, Vector3 pos, Quaternion quaternion)
    {
        var result = GetPoolInternal(prefab, pos, quaternion);

        result.GetComponent<IPool>()?.OnSpawn();

        return result;
    }

    public GameObject GetPool(GameObject prefab, Vector3 pos)
    {
        return GetPool(prefab, pos, prefab.transform.rotation);
    }

    #endregion

    private GameObject GetPoolInternal(GameObject prefab, Vector3 pos, Quaternion quaternion)
    {
        int id = prefab.GetInstanceID();
        var pool = GetOrCreatePool(id);

        if (pool.Count > 0)
        {
            var result = pool.Pop();

            _instanceToPool[result] = (id, false);

            result.transform.SetPositionAndRotation(pos, quaternion);
            result.SetActive(true);

            return result;
        }

        return CreateInstance(prefab, id, pos, quaternion);
    }

    private Stack<GameObject> GetOrCreatePool(int id)
    {
        if (!_pools.TryGetValue(id, out var pool))
        {
            pool = new Stack<GameObject>();
            _pools.Add(id, pool);
        }

        return pool;
    }

    private GameObject CreateInstance(GameObject prefab, int id, Vector3 pos, Quaternion quaternion)
    {
        var result = Object.Instantiate(prefab, pos, quaternion);

        _instanceToPool.Add(result, (id, false));

        return result;
    }

    #region PreLaunch

    public void PoolPreLaunch<T>(T prefab, int count) where T : MonoBehaviour
    {
        PoolPreLaunch(prefab.gameObject, count);
    }

    public void PoolPreLaunch(GameObject prefab, int count)
    {
        int id = prefab.GetInstanceID();
        var pool = GetOrCreatePool(id);

        for (int i = 0; i < count; i++)
        {
            var result = CreateInstance(
                prefab, id, Vector3.zero, Quaternion.identity);

            _instanceToPool[result] = (id, true);

            result.SetActive(false);
            pool.Push(result);
        }
    }

    #endregion

    #region SetPool

    public void SetPool(GameObject target)
    {
        if (!_instanceToPool.TryGetValue(target, out var data))
        {
            Object.Destroy(target);
            return;
        }

        if (data.IsPooled)
            return;

        _instanceToPool[target] = (data.PrefabId, true);

        target.GetComponent<IPool>()?.OnDespawn();
        target.SetActive(false);

        _pools[data.PrefabId].Push(target);
    }

    public void SetPool(Transform target)
    {
        SetPool(target.gameObject);
    }

    public void SetPool<T>(T target) where T : MonoBehaviour
    {
        SetPool(target.gameObject);
    }

    #endregion

    public void Reset()
    {
        _pools.Clear();
        _instanceToPool.Clear();
    }
}