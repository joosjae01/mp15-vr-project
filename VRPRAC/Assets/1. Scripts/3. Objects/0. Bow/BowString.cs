using UnityEngine;
using UnityEngine.Events;

public class BowString : MonoBehaviour, IInteractable, IGrabable
{
    [SerializeField] private float _maxPullDistance;

    public UnityAction<Transform> OnPulled;
    public UnityAction<float> OnReleased;

    private Transform _pullingHand;
    private Vector3 _firstPosition;

    public bool CanPull { get; private set; } = false;

    private void Start() => Init();
    private void LateUpdate() => MoveToHand();

    private void MoveToHand()
    {
        if (_pullingHand == null) return;

        transform.position = _pullingHand.position;
    }

    public void Grab(Transform pivot)
    {
        if (!CanPull || _pullingHand != null) return;

        _pullingHand = pivot;
        OnPulled?.Invoke(_pullingHand);
    }

    public void Interact(IInteractor interactor) => Grab(interactor.InteractorObject.transform);

    public void OnFocus(IInteractor interactor)
    {
        
    }

    public void OnUnFocus(IInteractor interactor)
    {
        
    }

    public void Unleash(Transform pivot)
    {
        if (_pullingHand == null) return;

        float tension = CalculateTension();
        OnReleased?.Invoke(tension);
        transform.localPosition = _firstPosition;

        _pullingHand = null;
    }

    private float CalculateTension()
    {
        if(_pullingHand == null) return 0.0f;

        Vector3 handOffset = _pullingHand.position - transform.position;
        float distance = Vector3.Dot(handOffset, -transform.forward);

        if(distance < 0.0f) distance = 0.0f;
        else if(distance > _maxPullDistance) distance = _maxPullDistance;

        return distance / _maxPullDistance;
    }

    public void SetPull(bool canpull) => CanPull = canpull;
    private void Init()
    {
        _firstPosition = transform.localPosition;
    }
}
