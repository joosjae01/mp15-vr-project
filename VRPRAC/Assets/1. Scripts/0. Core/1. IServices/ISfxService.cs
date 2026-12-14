using UnityEngine;

public interface ISfxService
{
    public void PlaySfx(AudioClip clip);
    public void SetVolume(float volume);
    public void SetMute(bool isMuted);
}
