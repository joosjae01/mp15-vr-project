using System;
using UnityEngine.Events;

[Serializable]
public class GameEventContext<T>
{
    public GameEvent<T> GameEvent;
    public UnityEvent<T> Response;
}
