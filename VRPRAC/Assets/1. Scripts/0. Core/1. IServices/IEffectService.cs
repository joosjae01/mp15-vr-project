using UnityEngine;

public interface IEffectService
{
    public void PlayVFX(GameObject prefab, Vector3 targetPos);
    public void PlayAura(Transform target, GameObject prefab);
    public void StopAura(Transform target, GameObject prefab);
}
