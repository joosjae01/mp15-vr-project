using UnityEngine;

public struct AuraContext
{
    public GameObject Prefab { get; private set; }
    public Transform Target { get; private set; }

    public AuraContext(Transform target, GameObject prefab)
    {
        Target = target;
        Prefab = prefab;
    }
}
