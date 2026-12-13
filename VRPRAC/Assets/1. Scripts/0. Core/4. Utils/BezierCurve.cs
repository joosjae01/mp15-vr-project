using System.Collections.Generic;
using UnityEngine;

public static class BezierCurve
{
    public static Vector3 GetCurve(Vector3 muzzle, Vector3 height, Vector3 target, float ratio)
    {
        Vector3 muzzleToHeight = Vector3.Lerp(muzzle, height, ratio);
        Vector3 heightToTarget = Vector3.Lerp(height, target, ratio);

        return Vector3.Lerp(muzzleToHeight, heightToTarget, ratio);
    }

    public static Vector3 GetCurve(Vector3 muzzle, Vector3 p1, Vector3 p2, Vector3 target, float ratio)
    {
        Vector3 muzzleToP1= Vector3.Lerp(muzzle, p1, ratio);
        Vector3 p1ToP2 = Vector3.Lerp(p1, p2, ratio);
        Vector3 p2ToTarget = Vector3.Lerp(p2, target, ratio);

        return GetCurve(muzzleToP1, p1ToP2, p2ToTarget, ratio);
    }

    public static Vector3 GetCurve(List<Vector3> vectorList, float ratio)
    {
        List<Vector3> temp = new();

        for (int i = 1; i < vectorList.Count; i++)
        {
            Vector3 lerp = Vector3.Lerp(vectorList[i - 1], vectorList[i], ratio);
            temp.Add(lerp);
        }

        if (temp.Count == 1) return temp[0];
        else return GetCurve(temp, ratio);
    }
}