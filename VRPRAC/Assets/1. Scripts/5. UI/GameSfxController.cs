using UnityEngine;

public class GameSfxController : MonoBehaviour
{
    [SerializeField] private AudioClip _arrowShot;
    [SerializeField] private AudioClip _arrowHit;
    [SerializeField] private AudioClip _targetHit;
    [SerializeField] private AudioClip _buttonPressed;
    [SerializeField] private AudioClip _bowEquiped;

    private ISfxService _sfxService;

    private void Start() => GetServices();

    public void PlayArrowShot() => _sfxService.PlaySfx(_arrowShot);
    public void PlayArrowHit() => _sfxService.PlaySfx(_arrowHit);
    public void PlayTargetHit(int point) => _sfxService.PlaySfx(_targetHit);
    public void PlayButtonPressed() => _sfxService.PlaySfx(_buttonPressed);
    public void PlayBowEquiped() => _sfxService.PlaySfx(_bowEquiped);

    private void GetServices()
    {
        _sfxService = ServiceLocator.Get<ISfxService>();
    }
}
