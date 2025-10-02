using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;
#nullable enable
/// <summary>
/// Pooling manager to manage runtime allocation and deallocation of assets
/// </summary>
public class PoolingManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("IPoolable Prefab")]
    public GameObject PreFab;
    public uint PoolCount = 15;
    [SerializeField]
    public bool UseAuthorTimeObjects;
    public List<GameObject> AuthoringTimeReferences;
    private List<(GameObject, IPoolable)> Pool = new();
    private ConcurrentStack<int> free_objs = new();
    void Awake()
    {
        HandleInitialLoad();
    }
    void Start()
    {
        foreach (var go in AuthoringTimeReferences)
        {
            var poolable = go.GetComponent<IPoolable>();
            if (poolable.start_enabled)
            {
                poolable.ResetToReady();
                poolable.OnAllocate(null);
            }
        }
    }
    private void HandleInitialLoad()
    {
        string instance_type = PreFab.gameObject.GetComponent<IPoolable>().GetInstanceType();

        var i = 0;
        if (UseAuthorTimeObjects)
        {
            Debug.Log("Start");
            if (AuthoringTimeReferences != null && AuthoringTimeReferences.Count > 0)
            {

                PoolCount = (uint)Mathf.Max(PoolCount, AuthoringTimeReferences.Count);

                foreach (var go in AuthoringTimeReferences)
                {
                    var poolable = go.GetComponent<IPoolable>();
                    if (poolable == null || poolable.GetInstanceType() != instance_type)
                    {
                        continue;
                    }
                    Pool.Add((go, poolable));

                    poolable.pool_id = i;
                    poolable.poolingManager = this;

                    Debug.Log($"Attached from reference pool: {i}");
                    i++;
                }
            }
        }
        for (; i < PoolCount; i++)
        {
            var _obj = Instantiate(PreFab, this.gameObject.transform);
            var _iface = _obj.gameObject.GetComponent<IPoolable>();
            //Debug.Assert(_iface != null, "Invalid type instantiated at runtime");
            _iface.pool_id = i;
            _iface.poolingManager = this;
            _iface.OnRelease();
            //ResetObject(_iface);
            Pool.Add((_obj, _iface));
            free_objs.Push(i);
        }
    }
    public GameObject? Spawn(Vector3 position, Vector3 velocity,object? initialParams)
    {
        if (free_objs.TryPop(out var idx))
        {
            var obj = Pool[idx];
            var poolable = obj.Item2;
            poolable.ResetToReady();
            poolable.MoveToPoint(position, velocity);
            poolable.OnAllocate(initialParams);
            //Debug.Log($"Spawn new {poolable.GetType()} : {idx} {free_objs.Count}");
            return obj.Item1;
        }
        return null;
    }
    public void Despawn(int idx)
    {
        if (idx <= Pool.Count && idx >= 0)
        {
            ResetObject(Pool[idx].Item2);
        }

    }
    private void ResetObject(IPoolable poolableObject)
    {
        poolableObject.OnRelease();
        //Debug.Log($"Some thing returned {poolableObject.GetType()} : {poolableObject.pool_id}");
        free_objs.Push(poolableObject.pool_id);
    }
    void OnDestroy()
    {
        foreach (var obj in Pool)
        {
            if (obj.Item2 != null && obj.Item1!=null)
            {
                obj.Item2.OnRelease();
                Destroy(obj.Item1);
            }
        }
    }
}
