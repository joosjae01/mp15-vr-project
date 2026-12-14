public interface IGameService
{
    public bool IsPaused { get; }
    public void Pause();
    public void Resume();
    public void ChangeScene(SceneTypeSO sceneTypeSO);
}
