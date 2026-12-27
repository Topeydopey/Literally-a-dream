using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Reuses spawned objects instead of creating and destroying one every time. Used objects are
/// switched off and switched back on for the next spawn, so scripts on them reset in OnEnable.
/// </summary>
public class PooledObject : MonoBehaviour
{
    private static readonly Dictionary<GameObject, Stack<PooledObject>> available = new Dictionary<GameObject, Stack<PooledObject>>();

    private GameObject prefab; // What this is a copy of

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, float lifetime)
    {
        PooledObject pooled = TakeAvailable(prefab);
        if (pooled != null)
        {
            pooled.transform.SetPositionAndRotation(position, rotation);
            pooled.gameObject.SetActive(true);
        }
        else
        {
            pooled = Instantiate(prefab, position, rotation).AddComponent<PooledObject>();
            pooled.prefab = prefab;
        }

        pooled.Invoke(nameof(ReturnToPool), lifetime);
        return pooled.gameObject;
    }

    /// <summary>Removes an object early. Objects placed in the scene by hand are destroyed instead.</summary>
    public static void Despawn(GameObject target)
    {
        if (target.TryGetComponent(out PooledObject pooled))
        {
            pooled.ReturnToPool();
        }
        else
        {
            Destroy(target);
        }
    }

    private static PooledObject TakeAvailable(GameObject prefab)
    {
        if (!available.TryGetValue(prefab, out Stack<PooledObject> stack)) return null;

        while (stack.Count > 0)
        {
            PooledObject pooled = stack.Pop();
            if (pooled != null) return pooled; // Ones from an unloaded scene are gone, so skip them
        }
        return null;
    }

    private void ReturnToPool()
    {
        if (!gameObject.activeSelf) return; // Already returned

        CancelInvoke();
        gameObject.SetActive(false);

        if (!available.TryGetValue(prefab, out Stack<PooledObject> stack))
        {
            stack = new Stack<PooledObject>();
            available[prefab] = stack;
        }
        stack.Push(this);
    }
}
