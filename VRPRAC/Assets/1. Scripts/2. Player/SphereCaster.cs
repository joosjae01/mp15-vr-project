using System;
using UnityEngine;

public class SphereCaster : MonoBehaviour
{
    [Header("Ray Length")][SerializeField] private float _length;
    [Header("Ray Targets")][SerializeField] private LayerMask _targetLayer;
    [Header("Grab Targets")][SerializeField] private LayerMask _grabLayer;
    [Header("Sphere Radius")][SerializeField] private float _radius;

    private event Action<Vector3> _onTargetHovered;
    private event Action<IInteractable> _onInteractableHovered;
    private event Action _onTargetLost;
    private event Action _onInteractableLost;

    private void Update() => CastSphere();
    private void OnDestroy() => RemoveAllListener();

    private void CastSphere()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.SphereCast(ray, _radius, out hit, _length, _targetLayer))
        {
            _onTargetHovered?.Invoke(hit.point);
            if(hit.transform.TryGetComponent<IInteractable>(out IInteractable interactable))
            {
                _onInteractableHovered?.Invoke(interactable);
            }
            else
            {
                _onInteractableLost?.Invoke();
            }
        }
        else _onTargetLost?.Invoke();
    }

    public void AddHoverListener(Action<Vector3> onHover) => _onTargetHovered += onHover;
    public void AddHoverListener(Action<IInteractable> onHover) => _onInteractableHovered += onHover;
    public void AddLostListener(Action onLost) => _onTargetLost += onLost;
    public void AddInteractableLostListener(Action onLost) => _onInteractableLost += onLost;

    public void RemoveHoverListener(Action<Vector3> onHover) => _onTargetHovered -= onHover;
    public void RemoveHoverListener(Action<IInteractable> onHover) => _onInteractableHovered -= onHover;
    public void RemoveLostListener(Action action) => _onTargetLost -= action;
    public void RemoveInteractableLostListener(Action action) => _onInteractableLost -= action;


    public void RemoveAllListener()
    {
        _onTargetHovered = null;
        _onTargetLost = null;
    }
}
