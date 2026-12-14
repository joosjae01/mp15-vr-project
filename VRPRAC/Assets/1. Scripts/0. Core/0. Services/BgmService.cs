using UnityEngine;

public class BgmService : MonoBehaviour, IBgmService
{
    public bool IsPlaying { get; private set; }
    private AudioSource _audioSource;
    private AudioClip _currentClip;

    private void Awake()
    {
        CacheComponents();
        Register();
    }

    private void OnDestroy() => Unregister();

    public void PauseBgm()
    {
        if (!IsPlaying) return;
        _audioSource.Pause();
        IsPlaying = false;
    }

    public void PlayBgm(AudioClip clip)
    {
        if(_currentClip == clip) return;

        _currentClip = clip;
        _audioSource.clip = clip;
        _audioSource.Play();
        IsPlaying = true;
    }

    public void ResumeBgm()
    {
        if(IsPlaying) return;
        _audioSource.Play();
        IsPlaying = true;
    }

    public void SetMute(bool isMuted) => _audioSource.mute = isMuted;
    public void SetVolume(float volume) => _audioSource.volume = volume;

    private void CacheComponents()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.loop = true;
    }

    private void Register() => ServiceLocator.Register<IBgmService>(this);
    private void Unregister() => ServiceLocator.Unregister<IBgmService>(this);
}
