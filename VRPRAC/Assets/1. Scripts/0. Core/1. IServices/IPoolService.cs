using UnityEngine;

public interface IPoolService
{
    public void CreatePool(GameObject prefab, int count);
    public IPoolable Take(GameObject prefab);
    public IPoolable Take(GameObject prefab, Transform transform);
    public void Push(IPoolable poolable);
}
