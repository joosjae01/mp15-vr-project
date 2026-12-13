using System;
using UnityEngine;

public interface IDelayService
{
    public Coroutine Delay(float lifetime, Action action);
    public Coroutine Repeat(float period, Action action);
    public void Stop(Coroutine routine);
}
