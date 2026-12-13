using System.Collections.Generic;
using UnityEngine;

public class PoolService : MonoBehaviour, IPoolService
{
    [Header("Context SO for Pooling")]
    [SerializeField] private List<PoolContextSO> _contextSOList;
    private Dictionary<GameObject, ObjectPool> _poolDict = new();

    private void Awake()
    {
        Init();
        Register();
    }

    public void CreatePool(GameObject prefab, int count)
    {
        ObjectPool _pool = new(prefab, count);
        GameObject temp = new(prefab.name);
        temp.transform.SetParent(transform);
        _pool.CreatePool(temp.transform);
        _poolDict[prefab] = _pool;
    }

    public void Push(IPoolable poolable) => poolable.Source.Push(poolable);
    public IPoolable Take(GameObject prefab) => _poolDict[prefab].Take();
    public IPoolable Take(GameObject prefab, Transform transform)
    {
        IPoolable poolable = _poolDict[prefab].Take();
        poolable.GameObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
        return poolable;
    }

    private void Init()
    {
        foreach (PoolContextSO contextSO in _contextSOList)
        {
            foreach (PoolContext context in contextSO.ListToPool)
            {
                CreatePool(context.Prefab, context.Count);
            }
        }
    }
    private void Register() => ServiceLocator.Register<IPoolService>(this);
}
