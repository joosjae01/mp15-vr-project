using UnityEngine;

public class ServiceContainer : MonoBehaviour
{
    private ScoreService _scoreService;
    private DelayService _delayService;
    private GameService _gameService;

    private void Awake()
    {
        BootStrap();
        Register();
    }

    private void BootStrap()
    {
        _scoreService = new ScoreService(0);
        _delayService = new DelayService(this);
        _gameService = new GameService();
    }

    private void Register()
    {
        ServiceLocator.Register<IScoreService>(_scoreService);
        ServiceLocator.Register<IDelayService>(_delayService);
        ServiceLocator.Register<IGameService>(_gameService);
    }
}
