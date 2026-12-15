using UnityEngine;

public class TargetController : MonoBehaviour, ITarget, IPoolable
{
    [Range(0, 10)][SerializeField] private int _point;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private LayerMask _arrowLayer;
    [SerializeField] private LayerMask _removerLayer;
    public GameEvent<int> OnTargetHitted;

    public bool IsReturned { get; private set;}
    public GameObject GameObject { get => gameObject; }
    public ObjectPool Source { get; set; }

    private void FixedUpdate() => Move();
    private void OnTriggerEnter(Collider other)
    {
        if((_arrowLayer.value & (1 << other.gameObject.layer))!= 0)
        {
            RaiseScore();
            ReturnToPool();
        } else if((_removerLayer.value & (1 << other.gameObject.layer))!= 0){
            ReturnToPool();
        }
    }

    private void Move() => transform.Translate(transform.right * _moveSpeed * Time.deltaTime, Space.World);

    public void RaiseScore()
    {
        OnTargetHitted?.Raise(_point);
    }

    public void ReturnToPool()
    {
        if (IsReturned) return;
        Source.Push(this);
    }
}
