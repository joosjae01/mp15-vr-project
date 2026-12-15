using System.Collections.Generic;
using UnityEngine;

public class GameEventListener : MonoBehaviour
{
    public List<GameEventContext> Context;

    private void OnEnable()
    {
        foreach(GameEventContext ctx in Context)
        {
            ctx.Event.RegisterListener(this);
        }
    }

    private void OnDisable()
    {
        foreach(GameEventContext ctx in Context)
        {
            ctx.Event.UnregisterListener(this);
        }
    }

    public void OnEventRaised()
    {
        foreach (GameEventContext ctx in Context)
        {
            ctx.Response?.Invoke();
        }
    }
}
