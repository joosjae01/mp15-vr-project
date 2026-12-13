using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private void Awake() => RegisterService();
    private void OnDestroy() => UnregisterService();

    private void RegisterService()
    {
        ServiceLocator.Register<PlayerController>(this);
    }

    private void UnregisterService()
    {
        ServiceLocator.Unregister<PlayerController>(this);
    }
}
