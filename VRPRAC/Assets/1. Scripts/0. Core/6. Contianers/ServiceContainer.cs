using UnityEngine;

public class ServiceContainer : MonoBehaviour
{
    private DelayService _delayService;
    private GameService _gameService;

    private void Awake()
    {
        BootStrap();
        Register();
    }

    private void BootStrap()
    {
        _delayService = new DelayService(this);
        _gameService = new GameService();
    }

    private void Register()
    {
        ServiceLocator.Register<IDelayService>(_delayService);
        ServiceLocator.Register<IGameService>(_gameService);
    }
}
