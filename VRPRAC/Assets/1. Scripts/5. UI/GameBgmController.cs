using UnityEngine;

public class GameBgmController : MonoBehaviour
{
    [SerializeField] private AudioClip _defaultBgm;
    [SerializeField] private AudioClip _inGameBgm;
    [SerializeField] private AudioClip _tenseBgm;

    private IBgmService _bgmService;

    private void Start()
    {
        GetServices();
        PlayDefaultBgm();
    }

    public void PlayDefaultBgm()
    {
        Debug.Log($"{name} : {_defaultBgm} 재생");
        _bgmService.PlayBgm(_defaultBgm);
    }
    public void PlayInGameBgm()
    {
        Debug.Log($"{name} : {_inGameBgm} 재생");
        _bgmService.PlayBgm(_inGameBgm);
    }
    public void PlayTenseBgm()
    {
        Debug.Log($"{name} : {_tenseBgm} 재생");
        _bgmService.PlayBgm(_tenseBgm);
    }

    private void GetServices()
    {
        _bgmService = ServiceLocator.Get<IBgmService>();
    }
}
