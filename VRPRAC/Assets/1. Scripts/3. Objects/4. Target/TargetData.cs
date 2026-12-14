using System.Collections.Generic;
using UnityEngine;

public class TargetData
{
    private List<TargetContext> _contextList;

    public TargetData(TargetListSO listSO)
    {
        _contextList = new();
        _contextList.AddRange(listSO.TargetList);
    }

    public TargetContext GetRandomPrefab()
    {
        float randomValue = Random.value;
        float cumulative = 0.0f;

        foreach(TargetContext ctx in _contextList)
        {
            cumulative += ctx.Weight;

            if(randomValue < cumulative) return ctx;
        }

        return default;
    }
}
