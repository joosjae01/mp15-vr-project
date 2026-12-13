using System;
using System.Collections;
using UnityEngine;

public class DelayService : IDelayService
{
    private MonoBehaviour _runner;

    public DelayService(MonoBehaviour runner)
    {
        _runner = runner;
    }

    public Coroutine Delay(float lifetime, Action action)
    {
        return _runner.StartCoroutine(DelayRoutine(lifetime, action));
    }

    public Coroutine Repeat(float preiod, Action action)
    {
        return _runner.StartCoroutine(RepeatRoutine(preiod, action));
    }

    public void Stop(Coroutine routine)
    {
        _runner.StopCoroutine(routine);
    }

    private IEnumerator DelayRoutine(float lifetime, Action action)
    {
        yield return WaitCache.GetWait(lifetime);
        action?.Invoke();
    }

    private IEnumerator RepeatRoutine(float perioad, Action action)
    {
        while (true)
        {
            yield return WaitCache.GetWait(perioad);
            action?.Invoke();
        }
    }
}
