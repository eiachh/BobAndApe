using System;
using Package;
using System.Collections.Generic;

public static class EventBus
{
    private static readonly Dictionary<Type, List<Action<object>>> subscribers = new();

    public static void Subscribe<T>(Action<T> handler) where T : class
    {
        Type eventType = typeof(T);
        if (!subscribers.ContainsKey(eventType))
        {
            subscribers[eventType] = new List<Action<object>>();
        }
        subscribers[eventType].Add(obj => handler((T)obj));
    }

    public static void Publish<T>(T eventData) where T : class
    {
        Type eventType = typeof(T);
        if (subscribers.TryGetValue(eventType, out var handlers))
        {
            foreach (var handler in handlers)
            {
                handler(eventData);
            }
        }
    }
}
