using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public static class Pool
{
    public static bool usePooling = true;

    static Dictionary<GameObject, ObjectPool<GameObject>> pools = new Dictionary<GameObject, ObjectPool<GameObject>>();

    [RuntimeInitializeOnLoadMethod]
    static void Init()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        pools.Clear();
    }

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!usePooling) return Object.Instantiate(prefab, position, rotation);

        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = new ObjectPool<GameObject>(() => Create(prefab));
        }

        GameObject obj = pools[prefab].Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        foreach (TrailRenderer trail in obj.GetComponentsInChildren<TrailRenderer>()) trail.Clear();
        obj.SetActive(true);
        return obj;
    }

    static GameObject Create(GameObject prefab)
    {
        GameObject obj = Object.Instantiate(prefab);
        obj.SetActive(false);
        Pooled pooled = obj.GetComponent<Pooled>();
        if (pooled == null) pooled = obj.AddComponent<Pooled>();
        pooled.prefab = prefab;
        return obj;
    }

    public static void Despawn(GameObject obj)
    {
        Pooled pooled = obj.GetComponent<Pooled>();
        if (pooled == null || pooled.prefab == null || !pools.ContainsKey(pooled.prefab))
        {
            Object.Destroy(obj);
            return;
        }

        if (!obj.activeSelf) return;

        obj.SetActive(false);
        pools[pooled.prefab].Release(obj);
    }

    public static int CountInactive(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab)) return 0;
        return pools[prefab].CountInactive;
    }
}
