using UnityEngine;
using UnityEngine.InputSystem;

public class MagicCaster : MonoBehaviour
{
    [Header("Trigger Input")][SerializeField] private InputActionReference _triggerInput;
    [SerializeField] private SphereCaster _sphereCaster;
    [SerializeField] private GameObject _vfxPrefab;

    private Vector3 _targetPos;

    private IEffectService _effectService;
    private void OnEnable()
    {
        ActiveInputs();
        BindEvents();
    }
    private void Start() => GetServices();
    private void OnDisable()
    {
        DeactiveInputs();
        UnbindEvents();
    }

    private void GetTarget(Vector3 target) => _targetPos = target;

    private void Cast() => _effectService.PlayVFX(_vfxPrefab, _targetPos);

    private void OnTriggerInput(InputAction.CallbackContext ctx) => Cast();

    private void GetServices()
    {
        _effectService = ServiceLocator.Get<IEffectService>();
    }

    private void ActiveInputs()
    {
        _triggerInput.action.Enable();
    }

    private void DeactiveInputs()
    {
        _triggerInput.action.Disable();
    }

    private void BindEvents()
    {
        _sphereCaster.AddHoverListener(GetTarget);
        _triggerInput.action.performed += OnTriggerInput;
    }

    private void UnbindEvents()
    {
        _sphereCaster.RemoveHoverListener(GetTarget);
        _triggerInput.action.performed -= OnTriggerInput;
    }
}
