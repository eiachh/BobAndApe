using System;
using Package;
using System.Collections.Generic;
using Godot;

public static class EventBus
{
    private static readonly Dictionary<Type, List<Action<object>>> subscribers = new();

    public static void Subscribe<T>(Action<T> handler) where T : class
    {
        GD.Print("EventBus subscribing to event of type: " + typeof(T).Name);
        Type eventType = typeof(T);
        if (!subscribers.ContainsKey(eventType))
        {
            subscribers[eventType] = new List<Action<object>>();
        }
        subscribers[eventType].Add(obj => handler((T)obj));
        GD.Print("Current dictionary keys in EventBus: ");
        foreach (var key in subscribers.Keys)
        {
            GD.Print("- " + key.Name);
            GD.Print("Handlers of this key: " + subscribers[key]);
        }
    }

    public static void Publish(IPackage eventData)
    {
        if (eventData == null) return;
        Type eventType = eventData.GetType();
        GD.Print("EventBus publishing event of type: " + eventType.Name);
        if (subscribers.TryGetValue(eventType, out var handlers))
        {
            foreach (var handler in handlers)
            {
                try
                {
                    handler(eventData);
                }
                catch (Exception ex)
                {
                    GD.PrintErr($"Event handler error for {eventType.Name}: {ex.Message}");
                }
            }
        }
        else
        {
            GD.Print($"No subscribers for type: {eventType.Name}");
        }
    }
}
