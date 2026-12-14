using UnityEngine;

public class VFXController : MonoBehaviour, IPoolable
{
    [Header("Particle Prefab")]
    [SerializeField] private ParticleSystem _particle;

    public GameObject GameObject { get => gameObject; }
    public ObjectPool Source { get; set; }
    
    private IDelayService _delayService;
    private Transform _target;

    private void Start() => GetServices();
    private void OnDisable() => Init();
    private void FixedUpdate() => Chase();

    private void Chase()
    {
        if (_target == null) return;
        transform.position = _target.position;
    }

    private void Init()
    {
        if (_target != null) _target = null;
    }

    private void GetServices()
    {
        _delayService = ServiceLocator.Get<IDelayService>();
    }

    public void Play()
    {
        if (_delayService == null) GetServices();
        _delayService.Delay(_particle.main.duration, ReturnToPool);
    }
    public void Play(Transform target) => _target = target;
    public void ReturnToPool() => Source.Push(this);
}
