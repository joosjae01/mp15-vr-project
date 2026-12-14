using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TargetListSO", menuName = "Scriptable Objects/TargetListSO")]
public class TargetListSO : ScriptableObject
{
    public List<TargetContext> TargetList = new();
}
