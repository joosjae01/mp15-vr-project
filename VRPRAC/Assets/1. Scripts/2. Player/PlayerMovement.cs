using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveInput;
    [SerializeField] private InputActionReference _rotateInput;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _rotateSpeed;
    private Vector3 _direction;
    private Rigidbody _rigidBody;

    private int _rotateDirection;
    private bool _isMoving;
    private bool _isRotating;

    private void Awake() => CacheComponents();

    private void OnEnable()
    {
        ActiveInputEvents();
        BindInputEvents();
    }

    private void FixedUpdate()
    {
        Move();
        Rotate();
    }

    private void Move()
    {
        if (!_isMoving) return;
        _rigidBody.linearVelocity = (_direction * _moveSpeed);
    }

    private void Rotate()
    {
        if (!_isRotating) return;
        transform.Rotate(Vector3.up, _rotateSpeed * Time.deltaTime * _rotateDirection);
    }

    private void OnDisable()
    {
        DeactiveInputEvents();
        UnbindInputEvents();
    }

    private void OnMoveInputStarted(InputAction.CallbackContext ctx)
    {
        _direction = new Vector3(
            ctx.ReadValue<Vector2>().normalized.x,
            0,
            ctx.ReadValue<Vector2>().normalized.y);
        _isMoving = true;
    }

    private void OnMoveInputStopped(InputAction.CallbackContext ctx)
    {
        _direction = Vector3.zero;
        _rigidBody.linearVelocity = Vector3.zero;
        _isMoving = false;
    }

    private void OnRotateInputStarted(InputAction.CallbackContext ctx)
    {
        if (ctx.ReadValue<Vector2>().y > 0)
        {
            _rotateDirection = -1;
        }
        else
        {
            _rotateDirection = 1;
        }
        _isRotating = true;
    }

    private void OnRotateInputStopped(InputAction.CallbackContext ctx)
    {
        _rotateDirection = 0;
        _isRotating = false;
    }

    private void ActiveInputEvents()
    {
        _moveInput.action.Enable();
        _rotateInput.action.Enable();
    }

    private void DeactiveInputEvents()
    {
        _moveInput.action.Disable();
        _rotateInput.action.Disable();
    }

    private void BindInputEvents()
    {
        _moveInput.action.performed += OnMoveInputStarted;
        _moveInput.action.canceled += OnMoveInputStopped;
        _rotateInput.action.performed += OnRotateInputStarted;
        _rotateInput.action.canceled += OnRotateInputStopped;
    }

    private void UnbindInputEvents()
    {
        _moveInput.action.performed -= OnMoveInputStarted;
        _moveInput.action.canceled -= OnMoveInputStopped;
        _rotateInput.action.performed -= OnRotateInputStarted;
        _rotateInput.action.canceled -= OnRotateInputStopped;
    }

    private void CacheComponents()
    {
        _rigidBody = GetComponent<Rigidbody>();
    }
}
