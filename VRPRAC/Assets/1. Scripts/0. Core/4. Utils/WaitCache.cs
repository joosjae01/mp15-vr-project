using System.Collections.Generic;
using UnityEngine;

public static class WaitCache
{
    private static readonly Dictionary<float, WaitForSeconds> _waitDict = new();

    public static WaitForSeconds GetWait(float time)
    {
        if (!_waitDict.ContainsKey(time))
        {
            WaitForSeconds wait = new WaitForSeconds(time);
            _waitDict[time] = wait;
            return wait;
        }

        return _waitDict[time];
    }
}
