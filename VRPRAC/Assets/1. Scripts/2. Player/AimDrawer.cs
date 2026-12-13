using UnityEngine;

public class AimRenderer : MonoBehaviour
{
    [SerializeField] private SphereCaster _sphereCaster;
    [SerializeField] private float _maxLength; 
    [SerializeField][Range(0.0f, 5.0f)] private float _height;
    [SerializeField][Range(0, 20)] private int _segments;

    private LineRenderer _lineRenderer;
    private Vector3[] _points;

    private void Awake() => CacheComponents();
    private void OnEnable() => BindEvents();
    private void Start() => Init();
    private void OnDisable() => UnbindEvents();

    private void DrawCurve(Vector3 target)
    {
        Vector3 muzzle = transform.position;
        Vector3 p1 = Vector3.Lerp(muzzle, target, 0.33f) + Vector3.up * _height;
        Vector3 p2 = Vector3.Lerp(muzzle, target, 0.66f) + Vector3.up * _height;

        for(int i = 0; i < _segments; i++)
        {
            float ratio = i / (float)(_segments - 1);
            _points[i] = BezierCurve.GetCurve(muzzle, p1, p2, target, ratio);
        }

        _lineRenderer.positionCount = _segments;
        _lineRenderer.SetPositions(_points);
    }

    private void DrawLine()
    {
        Vector3 muzzle = transform.position;
        Vector3 endPoint = muzzle + transform.forward * _maxLength;

        _lineRenderer.positionCount = 2;
        _lineRenderer.SetPosition(0, muzzle);
        _lineRenderer.SetPosition(1, endPoint);
    }

    private void CacheComponents()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    private void Init()
    {
        _points = new Vector3[_segments];
    }

    private void BindEvents()
    {
        _lineRenderer.enabled = true;
        _sphereCaster.AddHoverListener(DrawCurve);
        _sphereCaster.AddLostListener(DrawLine);
    }

    private void UnbindEvents()
    {
        _lineRenderer.enabled = false;
        _sphereCaster.RemoveHoverListener(DrawCurve);
        _sphereCaster.RemoveLostListener(DrawLine);
    }
}
