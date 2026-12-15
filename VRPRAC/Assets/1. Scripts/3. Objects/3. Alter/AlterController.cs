using UnityEngine;

public class AlterController : MonoBehaviour, IInteractor
{
    [SerializeField] private MeshRenderer _renderer;
    [SerializeField] private LayerMask _alterableLayer;
    [SerializeField] private Transform _alterPivot;
    [SerializeField] private float _rotatePeriod;
    [SerializeField] private float _rotateSpeed;

    private IInteractable _holdItem;
    private Transform _holdTransform;
    private Rigidbody _holdRigidbody;

    public GameObject InteractorObject => gameObject;
    public IInteractable CurrentTarget => _holdItem;

    private void Start() => Init();
    private void FixedUpdate()
    {
        if (_holdItem == null) return;
        if (CheckHold())
        {
            Release();
            return;
        }
        Rotate();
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
        if (_holdItem != null) return;
        if (!other.TryGetComponent<IInteractable>(out IInteractable interactable)) return;
        if (interactable.Interactor != null) return;

        _holdItem = interactable;
        _holdTransform = interactable.GameObject.transform;
        _holdRigidbody = interactable.GameObject.GetComponent<Rigidbody>();

        TryInteract();
        _renderer.enabled = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent<IInteractable>(out IInteractable interactable)) return;

        _renderer.enabled = false;

        if (interactable == _holdItem)
        {
            Release();
        }
    }

    public bool TryInteract()
    {
        if (_holdItem == null) return false;

        _holdTransform.SetParent(_alterPivot);
        _holdTransform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        if (_holdRigidbody != null)
        {
            _holdRigidbody.linearVelocity = Vector3.zero;
            _holdRigidbody.angularVelocity = Vector3.zero;
            _holdRigidbody.isKinematic = true;
            _holdRigidbody.useGravity = false;
        }
        return true;
    }

    private void Rotate()
    {
        if (_holdItem != null)
        {
            _holdItem.GameObject.transform.Rotate(Vector3.up * _rotateSpeed * Time.deltaTime);
        }
    }

    private bool CheckHold()
    {
        return _holdTransform == null || _holdItem.Interactor != null || _holdTransform.parent != _alterPivot;
    }

    private void Release()
    {
        if(_holdTransform != null && _holdTransform.parent == _alterPivot)
        {
            _holdTransform.SetParent(null);
        }

        _holdItem = null;
        _holdRigidbody.useGravity = true;
        _holdTransform = null;
        _holdRigidbody = null;
    }

    private void Init()
    {
        _renderer.enabled = false;
    }
}
