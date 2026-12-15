using System.Collections.Generic;
using UnityEngine;

public abstract class GameEventListener<T> : MonoBehaviour
{
    public List<GameEventContext<T>> Context;

    private void OnEnable()
    {
        foreach(GameEventContext<T> ctx in Context)
        {
            ctx.GameEvent.RegisterListener(this);
        }
    }

    private void OnDisable()
    {
        foreach (GameEventContext<T> ctx in Context)
        {
            ctx.GameEvent.UnregisterListener(this);
        }
    }

    public void OnEventRaised(T value)
    {
        foreach(GameEventContext<T> ctx in Context)
        {
            ctx.Response?.Invoke(value);
        }
    }
}
