using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.Events;

public class GameEventListener : MonoBehaviour
{
    public List<GameEventContext> Context;
    private Dictionary<GameEvent, UnityEvent> _eventDict = new();

    private void Awake()
    {
        foreach (GameEventContext ctx in Context)
        {
            _eventDict[ctx.Event] = ctx.Response;
        }
    }

    private void OnEnable()
    {
        foreach (GameEventContext ctx in Context)
        {
            ctx.Event.RegisterListener(this);
        }
    }

    private void OnDisable()
    {
        foreach (GameEventContext ctx in Context)
        {
            ctx.Event.UnregisterListener(this);
        }
    }

    public void OnEventRaised(GameEvent gameEvent)
    {
        if (!_eventDict.TryGetValue(gameEvent, out UnityEvent response)) return;
        response?.Invoke();
    }
}
