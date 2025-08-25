using System;
using System.Collections.Generic;

namespace DataDriveGameplayPrototype.Features.Engine;

public sealed class EventBus {
  private readonly Dictionary<Type, Queue<object>> _queues = new();

  private Queue<object> GetQueue(Type type) {
    if (!_queues.TryGetValue(type, out var queue)) {
      queue = new Queue<object>();
      _queues[type] = queue;
    }

    return queue;
  }

  public void Emit<T>(in T @event) where T : struct {
    GetQueue(typeof(T)).Enqueue(@event);
  }

  public void ForEach<T>(Action<T> handler) where T : struct {
    while (GetQueue(typeof(T)).TryDequeue(out var @event))
      handler((T) @event);
  }

  public void ClearAll() {
    _queues.Clear();
  }
}
