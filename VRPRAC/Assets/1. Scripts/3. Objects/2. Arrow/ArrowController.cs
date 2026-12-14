using UnityEngine;
using UnityEngine.UIElements;

public class ArrowController : MonoBehaviour, IPoolable, IArrow
{
    [Header("Force Bonus (forward)")][SerializeField] private float _forwardForceRate;
    [Header("Force Bonus (up)")][SerializeField] private float _upForceRate;
    
    public GameObject GameObject { get => gameObject; }
    public ObjectPool Source { get; set; }

    private Rigidbody _rigidBody;

    private void Awake() => CacheComponents();

    public void ReturnToPool() => Source.Push(this);
    private void CacheComponents()
    {
        _rigidBody = GetComponent<Rigidbody>();
    }

    public void SetToFire(float tension, Transform muzzlePoint)
    {
        transform.SetPositionAndRotation(muzzlePoint.position, muzzlePoint.rotation);
        _rigidBody.AddForce(muzzlePoint.forward * tension * _forwardForceRate);
        _rigidBody.AddForce(muzzlePoint.up * tension * _upForceRate);
    }
}
