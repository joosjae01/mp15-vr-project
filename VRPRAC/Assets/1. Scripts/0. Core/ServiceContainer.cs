using UnityEngine;

public class ServiceContainer : MonoBehaviour
{
    private DelayService _delayService;
    private void Awake()
    {
        BootStrap();
        Register();
    }

    private void BootStrap()
    {
        _delayService = new DelayService(this);
    }

    private void Register()
    {
        ServiceLocator.Register<IDelayService>(_delayService);
    }
}
