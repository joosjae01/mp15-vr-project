using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private GameObject _prefab;
    private int _capacity;
    private Stack<IPoolable> _pool;

    public ObjectPool(GameObject prefab, int capacity)
    {
        _prefab = prefab;
        _capacity = capacity;
        _pool = new(capacity);
    }

    public void CreatePool(Transform transform)
    {
        for(int i = 0; i < _capacity; i++)
        {
            GameObject tempObject = Object.Instantiate(_prefab, transform);
            IPoolable poolable = tempObject.GetComponent<IPoolable>();
            poolable.GameObject = tempObject;
            poolable.GameObject.SetActive(false);
            poolable.Source = this;
            _pool.Push(poolable);
        }
    }

    public IPoolable Take()
    {
        if (_pool.Count == 0) return null;

        IPoolable poolable = _pool.Pop();
        poolable.GameObject.SetActive(true);
        return poolable;
    }

    public void Push(IPoolable poolable)
    {
        poolable.GameObject.SetActive(false);
        _pool.Push(poolable);
    }
}
