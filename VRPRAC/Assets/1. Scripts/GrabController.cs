using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class GrabController : MonoBehaviour, IInteractor
{
    [SerializeField] private SphereCaster _sphereCaster;
    [SerializeField] private InputActionReference _grabInput;
    [SerializeField] private AimRenderer _aimRenderer;

    public GameObject InteractorObject { get => gameObject; }
    public IInteractable CurrentTarget { get; private set; }

    private IGrabable _targetOnHand;
    private bool _onGrab;

    private void OnEnable()
    {
        ActiveInput();
        BindInputEvents();
        BindCastEvents();
    }
    private void OnDisable()
    {
        DeactiveInput();
        UnbindInputEvents();
        UnbindCastEvents();
    }

    private void GetTarget(IInteractable target)
    {
        if(CurrentTarget == target) return;
        CurrentTarget = target;
        target.OnFocus(this);
    }

    private void ReleaseTarget()
    {
        if (CurrentTarget == null) return;
        CurrentTarget.OnUnFocus(this);
        CurrentTarget = null;
    }

    public bool TryInteract()
    {
        if (CurrentTarget == null) return false;
        Debug.Log($"{name} : 현재 타겟 {CurrentTarget}");
        CurrentTarget.Interact(this);
        return true;
    }

    private void Grab()
    {
        if (CurrentTarget == null || _onGrab) return;
        if(CurrentTarget is IGrabable)
        {
            _targetOnHand = (CurrentTarget as IGrabable);
            _targetOnHand.Grab(transform);
            CurrentTarget = null;
            _onGrab = true;
            _aimRenderer.enabled = false;
            UnbindCastEvents();
        }
    }

    private void Release()
    {
        if (_targetOnHand != null)
        {
            _targetOnHand.Unleash(transform);
            _targetOnHand = null;
            _onGrab = false;
            _aimRenderer.enabled = true;
            BindCastEvents();
        }
    }

    private void StartGrab(InputAction.CallbackContext context) => Grab();
    private void StopGrab(InputAction.CallbackContext context) => Release();
    private void StartInteract(InputAction.CallbackContext context) => TryInteract(); 

    private void ActiveInput() => _grabInput.action.Enable();
    private void DeactiveInput() => _grabInput.action.Disable();

    private void BindInputEvents()
    {
        _grabInput.action.performed += StartInteract;
        _grabInput.action.performed += StartGrab;
        _grabInput.action.canceled += StopGrab;
    }

    private void UnbindInputEvents()
    {
        _grabInput.action.performed -= StartInteract;
        _grabInput.action.performed -= StartGrab;
        _grabInput.action.canceled -= StopGrab;
    }

    private void BindCastEvents()
    {
        _sphereCaster.AddHoverListener(GetTarget);
        _sphereCaster.AddInteractableLostListener(ReleaseTarget);
    }

    private void UnbindCastEvents()
    {
        _sphereCaster.RemoveHoverListener(GetTarget);
        _sphereCaster.RemoveInteractableLostListener(ReleaseTarget);
    }
}
