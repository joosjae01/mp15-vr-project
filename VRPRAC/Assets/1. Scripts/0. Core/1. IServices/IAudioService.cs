using UnityEngine;

public interface IAudioService
{
    public void PlayBGM(AudioClip clip);
    public void StopBGM(AudioClip clip);
    public void PlaySFX(AudioClip clip);
}
