using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EffectService : MonoBehaviour, IEffectService
{
    private readonly Dictionary<AuraContext, VFXController> _currentEffects = new();
    private IPoolService _poolService;

    private void Awake() => RegisterServices();
    private void Start() => GetServices();

    public void PlayAura(Transform target, GameObject prefab)
    {
        AuraContext context = new(target, prefab);

        if (_currentEffects.ContainsKey(context)) return;
        _currentEffects[context] = _poolService.Take(prefab).GameObject.GetComponent<VFXController>();
        _currentEffects[context].Play(target);
    }

    public void StopAura(Transform target, GameObject prefab)
    {
        AuraContext context = new(target, prefab);

        if(!_currentEffects.ContainsKey(context)) return;
        _currentEffects[context].ReturnToPool();
        _currentEffects.Remove(context);
    }

    public void PlayVFX(GameObject prefab, Vector3 targetPos)
    {
        VFXController temp = _poolService.Take(prefab).GameObject.GetComponent<VFXController>();
        temp.transform.position = targetPos;
        temp.Play();
    }

    private void GetServices()
    {
        _poolService = ServiceLocator.Get<IPoolService>();
    }

    private void RegisterServices()
    {
        ServiceLocator.Register<IEffectService>(this);
    }
}
