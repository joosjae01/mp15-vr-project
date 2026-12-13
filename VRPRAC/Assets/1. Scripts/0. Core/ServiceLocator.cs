using System;
using System.Collections.Generic;
public static class ServiceLocator
{
    public static IReadOnlyDictionary<Type, object> Services => _services;
    private static readonly Dictionary<Type, object> _services = new();

    public static void Register<T>(T service) where T : class
    {
        if (_services.ContainsKey(typeof(T))) return;

        _services[typeof(T)] = service;
    }

    public static void Unregister<T>(T service) where T : class
    {
        if (!_services.ContainsKey(typeof(T))) return;

        _services.Remove(typeof(T));
    }

    public static T Get<T>() where T : class
    {
        if (!_services.ContainsKey(typeof(T))) return null;

        return (T)_services[typeof(T)];
    }
}
