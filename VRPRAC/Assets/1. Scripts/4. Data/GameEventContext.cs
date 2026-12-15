using System;
using UnityEngine.Events;

[Serializable]
public struct GameEventContext
{
    public GameEvent Event;
    public UnityEvent Response;
}
