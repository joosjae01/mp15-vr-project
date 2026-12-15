using UnityEngine;

public class GameBgmController : MonoBehaviour
{
    [SerializeField] private AudioClip _defaultBgm;
    [SerializeField] private AudioClip _inGameBgm;
    [SerializeField] private AudioClip _tenseBgm;

    IBgmService _bgmService;

    private void Start()
    {
        GetServices();
        PlayDefaultBgm();
    }

    public void PlayDefaultBgm() => _bgmService.PlayBgm(_defaultBgm);
    public void PlayInGameBgm() => _bgmService.PlayBgm(_inGameBgm);
    public void PlayTenseBgm() => _bgmService.PlayBgm(_tenseBgm);

    private void GetServices()
    {
        _bgmService = ServiceLocator.Get<IBgmService>();
    }
}
