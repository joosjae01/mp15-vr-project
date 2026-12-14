using UnityEngine;

public class AlterController : MonoBehaviour, IInteractor
{
    [SerializeField] private MeshRenderer _renderer;
    [SerializeField] private LayerMask _alterableLayer;
    [SerializeField] private Transform _alterPivot;
    [SerializeField] private float _rotatePeriod;
    [SerializeField] private float _rotateSpeed;

    private IInteractable _holdItem;
    private Rigidbody _holdRigidbody;
    public GameObject InteractorObject => gameObject;
    public IInteractable CurrentTarget => _holdItem;

    private bool _isAltered;

    private void Start() => Init();
    private void FixedUpdate()
    {
        Rotate();
        CheckInteractor();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            _renderer.enabled = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (_holdItem == null)
        {
            if (other.TryGetComponent<IInteractable>(out IInteractable interactable) && interactable.Interactor == null)
            {
                _holdItem = interactable;
                _holdRigidbody = _holdItem.GameObject.GetComponent<Rigidbody>();
                TryInteract();
                _renderer.enabled = false;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            _renderer.enabled = false;
        }
    }

    public bool TryInteract()
    {
        if (_holdItem == null) return false;
        SetItem();
        StartRotate();
        return true;
    }

    private void SetItem()
    {
        if (_holdItem == null) return;

        Transform item = _holdItem.GameObject.transform;
        item.SetParent(_alterPivot);
        item.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        _holdRigidbody.linearVelocity = Vector3.zero;
        _holdRigidbody.angularVelocity = Vector3.zero;
        _holdRigidbody.isKinematic = true;
        _holdRigidbody.useGravity = false;
    }

    private void StartRotate()
    {
        if (_holdItem == null) return;
        _isAltered = true;
    }

    private void StopRotate()
    {
        _isAltered = false;

        Transform item = _holdItem.GameObject.transform;

        if (item.parent == _alterPivot)
        {
            item.SetParent(null);
        }

        _holdRigidbody.linearVelocity = Vector3.zero;
        _holdRigidbody.angularVelocity = Vector3.zero;
        _holdRigidbody.isKinematic = false;
        _holdRigidbody.useGravity = true;

        _holdRigidbody = null;
        _holdItem = null;
    }

    private void Rotate()
    {
        if (!_isAltered) return;
        if (_holdItem != null)
        {
            _holdItem.GameObject.transform.Rotate(Vector3.up * _rotateSpeed * Time.deltaTime);
        }
    }

    private void CheckInteractor()
    {
        if (_holdItem == null) return;
        if (_holdItem.Interactor != null) StopRotate();
    }

    private void Init()
    {
        _renderer.enabled = false;
    }
}
