using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BowString : MonoBehaviour, IInteractable, IGrabable
{
    [SerializeField] private float _maxPullDistance;
    [SerializeField] private float _pullingSpeed;
    [SerializeField] private List<Transform> _stringPoints;

    public FloatVariable Tension;
    public GameEvent OnTensionChanged;
    private LineRenderer _lineRenderer;

    public UnityAction<Transform> OnPulled;
    public UnityAction OnReleased;
    public GameObject GameObject { get; }
    public IInteractor Interactor { get; private set; }

    private Transform _pullingHand;
    private Vector3 _firstPosition;

    public bool CanPull { get; private set; } = false;
    private float _elapsed;

    private void Awake() => CacheComponents();
    private void Start() => Init();
    private void FixedUpdate()
    {
        MoveToHand();
        LinkStrings();
        Tension.Value = CalculateTension();
        OnTensionChanged?.Raise();
    }

    private void MoveToHand()
    {
        if (_pullingHand == null) return;

        _elapsed += Time.deltaTime;
        if (_elapsed >= 1) _elapsed = 1.0f;
        transform.position = Vector3.Lerp(transform.position, _pullingHand.position, _pullingSpeed * _elapsed);
    }

    private void LinkStrings()
    {
        _lineRenderer.SetPosition(0, _stringPoints[0].position);
        _lineRenderer.SetPosition(1, transform.position);
        _lineRenderer.SetPosition(2, _stringPoints[1].position);
    }

    public void Grab(Transform pivot)
    {
        if (!CanPull || _pullingHand != null) return;

        _pullingHand = pivot;
        _elapsed = 0.0f;
        OnPulled?.Invoke(_pullingHand);
    }

    public void Interact(IInteractor interactor)
    {
        Interactor = interactor;
        Grab(interactor.InteractorObject.transform);
    }

    public void OnFocus(IInteractor interactor)
    {
        
    }

    public void OnUnFocus(IInteractor interactor)
    {
        
    }

    public void Unleash(Transform pivot)
    {
        if (_pullingHand == null) return;

        OnReleased?.Invoke();
        transform.localPosition = _firstPosition;
        _elapsed = 0.0f;
        _pullingHand = null;
        Interactor = null;
    }

    private float CalculateTension()
    {
        if(_pullingHand == null) return 0.0f;

        Vector3 handOffset = transform.localPosition - _firstPosition;
        float pullForce = -handOffset.z;
        float distance = Mathf.Clamp(pullForce, 0.0f, _maxPullDistance);

        if(distance < 0.0f) distance = 0.0f;
        else if(distance > _maxPullDistance) distance = _maxPullDistance;

        return distance / _maxPullDistance;
    }

    public void SetPull(bool canpull) => CanPull = canpull;
    private void Init()
    {
        _firstPosition = transform.localPosition;
        _elapsed = 0.0f;

        _lineRenderer.positionCount = _stringPoints.Count + 1;
    }

    private void CacheComponents()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }
}
