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
    private void FixedUpdate() => Rotate();
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<IInteractable>(out IInteractable interactable))
        {
            _renderer.enabled = true;     
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (_holdItem == null)
        {
            if(other.TryGetComponent<IInteractable>(out IInteractable interactable) && interactable.Interactor == null)
            {
                if(interactable.Interactor == null)
                {
                    _holdItem = interactable;
                    _holdRigidbody = _holdItem.GameObject.GetComponent<Rigidbody>();
                    TryInteract();
                }
            }
        }

        else
        {
           CheckInteractor();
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
        if(_holdItem == null) return;
        _holdRigidbody.isKinematic = true;
        _holdRigidbody.useGravity = false;
        _holdItem.GameObject.transform.position = _alterPivot.transform.position;
    }

    private void StartRotate()
    {
        if (_holdItem == null) return;
        _isAltered = true;
    }

    private void StopRotate()
    {
        _isAltered = false;
        _holdRigidbody.isKinematic = false;
        _holdRigidbody.useGravity = true;
        _holdItem = null;
    }

    private void Rotate()
    {
        if (!_isAltered) return;
        if(_holdItem != null)
        {
            _holdItem.GameObject.transform.Rotate(Vector3.up * _rotateSpeed *  Time.deltaTime);
        }
    }

    private void CheckInteractor()
    {
        if (_holdItem == null) return;

        if(_holdItem.Interactor != null)
        {
            StopRotate();
        }
    }

    private void Init()
    {
        _renderer.enabled = false;
    }
}
