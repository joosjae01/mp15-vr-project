using UnityEngine;

public class GameService : IGameService
{
    public bool IsPaused { get; private set; }

    public GameService()
    {
        IsPaused = false;
    }

    public void ChangeScene(SceneTypeSO sceneTypeSO) => sceneTypeSO.LoadScene();

    public void Pause()
    {
        if (IsPaused) return;
        Time.timeScale = 0.0f;
        IsPaused = true;
    }

    public void Resume()
    {
        if (!IsPaused) return;
        Time.timeScale = 1.0f;
        IsPaused = false;
    }
}
