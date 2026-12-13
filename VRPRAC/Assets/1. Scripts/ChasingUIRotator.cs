using UnityEngine;

public class ChaisingUIRotator : MonoBehaviour
{
    private Transform _playerTransform;

    private void Start() => GetTransform();
    private void LateUpdate() => WatchPlayer();

    private void WatchPlayer() => transform.LookAt(_playerTransform.position);
    private void GetTransform()
    {
        _playerTransform = ServiceLocator.Get<PlayerController>().transform;
    }
}
