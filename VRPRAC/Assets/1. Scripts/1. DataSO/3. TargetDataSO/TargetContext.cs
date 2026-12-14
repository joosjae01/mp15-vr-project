using System;
using UnityEngine;

[Serializable]
public struct TargetContext
{
    public GameObject Prefab;
    public float Weight;

    public TargetContext(GameObject prefab, float weight)
    {
        Prefab = prefab;
        Weight = weight;
    }
}
