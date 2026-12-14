using System;
using UnityEngine;

[Serializable]
public struct PoolContext
{
    [Header("Prefab")]
    public GameObject Prefab;
    [Header("Count for Pooling")]
    [Range(5, 100)]
    public int Count;
}
