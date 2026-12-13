using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PoolContextSO", menuName = "Scriptable Objects/PoolContextSO")]
public class PoolContextSO : ScriptableObject
{
    [SerializeField] public List<PoolContext> ListToPool = new();
}
