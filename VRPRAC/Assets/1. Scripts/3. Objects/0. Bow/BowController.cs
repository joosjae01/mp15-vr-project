using System.Collections.Generic;
using UnityEngine;

public class BowController : MonoBehaviour, IInteractable, IGrabable
{
    [Header("Transform of Muzzle")][SerializeField] private Transform _muzzlePoint;
    [Header("Bow String")][SerializeField] private BowString _bowString;
    [Header("Minimum Tension for Fire")][SerializeField] private float _minTension;
    [Header("Maximum Tension of Fire")][SerializeField] private float _maxTension;
    [Header("Offset for (Bow to Player)")][SerializeField] private float _offset;
    [Header("Arrow Prefab")][SerializeField] private GameObject _arrowPrefab;

    public FloatVariable Tension;
    public GameObject GameObject{ get => gameObject; }
    public IInteractor Interactor { get; private set; }

    public GameEvent OnBowEquip;
    public GameEvent OnBowReleased;
    public GameEvent OnTensionChanged;

    private IPoolService _poolService;
    private IArrow _currentArrow;

    private Rigidbody _rigidbody;
    private Outline _outline;

    private Transform _targetHand;
    private Transform _pullingHand;

    private HashSet<IInteractor> _hoveringInteractor = new();
    private TensionBarController _tensionBar;

    private void Awake() => CacheComponents();
    private void OnEnable() => BindEvents();
    private void Start()
    {
        Init();
        GetServices();
    }
    private void OnDisable() => UnbindEvents();

    public void Grab(Transform pivot)
    {
        if (_targetHand != null) return;
        transform.SetParent(pivot);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        transform.localPosition = Vector3.forward * _offset;
        _targetHand = pivot;
        _rigidbody.isKinematic = true;
        _bowString.SetPull(true);
        OnBowEquip?.Raise();
        _tensionBar.Active();
        _bowString.gameObject.SetActive(true);
    }

    public void Interact(IInteractor interactor)
    {
        Interactor = interactor;
        Grab(interactor.InteractorObject.transform);
    }

    public void OnFocus(IInteractor interactor)
    {
        _hoveringInteractor.Add(interactor);
        if (_hoveringInteractor.Count < 1) return;
        _outline.enabled = true;
    }
    public void OnUnFocus(IInteractor interactor)
    {
        _hoveringInteractor.Remove(interactor);
        if(_hoveringInteractor.Count >= 1) return;
        _outline.enabled = false;
    }

    public void Unleash(Transform pivot)
    {
        Interactor = null;
        if (_targetHand != pivot) return;
        if (_targetHand == null) return;

        _bowString.SetPull(false);
        _bowString.Unleash(pivot);

        _targetHand = null;
        _pullingHand = null;
        _rigidbody.isKinematic = false;

        transform.SetParent(null);
        _bowString.gameObject.SetActive(false);
        _tensionBar.Deactive();
        OnBowReleased?.Raise();
    }

    private void HandleOnPulled(Transform pullingHand) => _pullingHand = pullingHand;
    private void HandleOnReleased()
    {
        if (Tension.Value < _minTension) return;

        _currentArrow = (IArrow)_poolService.Take(_arrowPrefab);
        _currentArrow.SetToFire(Tension.Value, _muzzlePoint);
        Debug.Log($"{name} = 현재 장력 : {Tension.Value}");
        Tension.Value = 0.0f;
        OnTensionChanged?.Raise();

        _pullingHand = null;
        transform.localRotation = Quaternion.identity;
    }

    private void BindEvents()
    {
        _bowString.OnPulled += HandleOnPulled;
        _bowString.OnReleased += HandleOnReleased;
    }

    private void UnbindEvents()
    {
        _bowString.OnPulled -= HandleOnPulled;
        _bowString.OnReleased -= HandleOnReleased;
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _outline = GetComponent<Outline>();
        _tensionBar = GetComponent<TensionBarController>();
    }

    private void GetServices()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
    }

    private void Init()
    {
        _bowString.gameObject.SetActive(false);
    }
}
