using UnityEngine;

public class ArrowController : MonoBehaviour, IPoolable, IArrow
{
    [Header("Force Bonus")][SerializeField] private float _forwardForceRate;
    [SerializeField] private Transform _arrowTip;
    [SerializeField] private float _lifeTime;
    
    public GameObject GameObject { get => gameObject; }
    public ObjectPool Source { get; set; }
    public bool IsReturned{ get; private set; }

    private Coroutine _returnRoutine;
    private Rigidbody _rigidBody;
    private IDelayService _delayService;

    private bool _isFlying;

    private void Awake() => CacheComponents();
    private void OnEnable() => IsReturned = false;
    private void FixedUpdate() => SetDirection();

    private void SetDirection()
    {
        if (!_isFlying) return;

        if(_rigidBody.linearVelocity ==  Vector3.zero) return;
        transform.rotation = Quaternion.LookRotation(_rigidBody.linearVelocity);
    }

    public void ReturnToPool()
    {
        if (IsReturned) return;
        Source.Push(this);
        Init();
        IsReturned = true;
    }

    private void CacheComponents()
    {
        _rigidBody = GetComponent<Rigidbody>();
        _rigidBody.centerOfMass = _arrowTip.localPosition;
    }

    private void StartReturn()
    {
        if (_delayService == null) _delayService = ServiceLocator.Get<IDelayService>();
        _returnRoutine = _delayService.Delay(_lifeTime, ReturnToPool);
    }

    private void StopReturn()
    {
        if (_returnRoutine == null) return;
        StopCoroutine(_returnRoutine);
        _returnRoutine = null;
    }

    private void Init()
    {
        _isFlying = false;
        _rigidBody.linearVelocity = Vector3.zero;
        _rigidBody.angularVelocity = Vector3.zero;
        StopReturn();
    }

    public void SetToFire(float tension, Transform muzzlePoint)
    {
        transform.SetPositionAndRotation(muzzlePoint.position, muzzlePoint.rotation);
        _rigidBody.AddForce(muzzlePoint.forward * tension * _forwardForceRate, ForceMode.Impulse);

        _isFlying = true;
        StartReturn();
    }
}
