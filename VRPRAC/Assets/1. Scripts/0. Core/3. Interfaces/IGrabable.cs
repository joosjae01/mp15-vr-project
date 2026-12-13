using UnityEngine;

public interface IGrabable
{
    public void Grab(Transform pivot);
    public void Unleash(Transform pivot);
}
