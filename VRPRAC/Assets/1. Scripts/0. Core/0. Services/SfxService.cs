using System.Collections.Generic;
using UnityEngine;

public class SfxService : MonoBehaviour, ISfxService
{
    [SerializeField] private float _coolDown;
    private AudioSource _audioSource;
    private Dictionary<AudioClip, float> _audioCoolDict = new();

    private void Awake()
    {
        CacheComponents();
        Register();
    }

    private void OnDestroy() => Unregister();

    public void PlaySfx(AudioClip clip)
    {
        if (_audioCoolDict.TryGetValue(clip, out float coolDown)) return;
        if ((Time.time - coolDown) > _coolDown) _audioSource.PlayOneShot(clip);
    }
    public void SetMute(bool isMuted) => _audioSource.mute = isMuted;
    public void SetVolume(float volume) => _audioSource.volume = volume;

    private void CacheComponents() => _audioSource = GetComponent<AudioSource>();
    private void Register() => ServiceLocator.Register<ISfxService>(this);
    private void Unregister() => ServiceLocator.Unregister<ISfxService>(this);
}
