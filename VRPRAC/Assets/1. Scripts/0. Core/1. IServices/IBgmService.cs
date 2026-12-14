using UnityEngine;

public interface IBgmService
{
    public bool IsPlaying { get; }
    public void PlayBgm(AudioClip clip);
    public void PauseBgm();
    public void ResumeBgm();
    public void SetVolume(float volume);
    public void SetMute(bool isMuted);
}
