using UnityEngine;

public interface IPoolable
{
    public bool IsReturned { get; }
    public GameObject GameObject { get; }
    public ObjectPool Source {  get; set; }
    public void ReturnToPool();
}
