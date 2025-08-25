using System;
using System.Collections.Generic;

namespace DataDriveGameplayPrototype.Features.Engine;

public partial class World {
  public delegate void RefAction<T1>(int e, ref T1 c1)
    where T1 : struct;

  public delegate void RefAction<T1, T2>(int e, ref T1 c1, ref T2 c2)
    where T1 : struct where T2 : struct;

  public delegate void RefAction<T1, T2, T3>(int e, ref T1 c1, ref T2 c2, ref T3 c3)
    where T1 : struct where T2 : struct where T3 : struct;

  private readonly Dictionary<Type, IComponentStore> _stores = new();
  private int _nextId = 1;

  public EventBus Events { get; } = new();

  public int Create() {
    return _nextId++;
  }

  public void Destroy(int entity) {
    foreach (var store in _stores.Values)
      store.Remove(entity);
  }

  public int CreateAt(int entityIndex) {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(entityIndex);
    _nextId = Math.Max(_nextId, entityIndex + 1);
    return entityIndex;
  }

  public IEnumerable<(Type type, IComponentStore store)> EnumerateStores() {
    foreach (var kvp in _stores)
      yield return (kvp.Key, kvp.Value);
  }

  private ComponentStore<T> GetStore<T>() where T : struct {
    var t = typeof(T);
    if (!_stores.TryGetValue(t, out var raw)) {
      raw = new ComponentStore<T>();
      _stores[t] = raw;
    }

    return (ComponentStore<T>)raw;
  }

  public void Add<TComponent>(int entity, in TComponent component)
    where TComponent : struct {
    GetStore<TComponent>().Add(entity, component);
  }

  public bool Has<TComponent>(int entity)
    where TComponent : struct {
    return GetStore<TComponent>().Has(entity);
  }

  public bool Has<TComponent1, TComponent2>(int entity)
    where TComponent1 : struct
    where TComponent2 : struct {
    return GetStore<TComponent1>().Has(entity)
           && GetStore<TComponent2>().Has(entity);
  }

  public bool Has<TComponent1, TComponent2, TComponent3>(int entity)
    where TComponent1 : struct
    where TComponent2 : struct
    where TComponent3 : struct {
    return GetStore<TComponent1>().Has(entity)
           && GetStore<TComponent2>().Has(entity)
           && GetStore<TComponent3>().Has(entity);
  }

  public void Remove<TComponent>(int entity)
    where TComponent : struct {
    GetStore<TComponent>().Remove(entity);
  }

  public ref TComponent Get<TComponent>(int entity)
    where TComponent : struct {
    return ref GetStore<TComponent>().GetRef(entity);
  }

  public bool Has(int entity, Type t) {
    return _stores.TryGetValue(t, out var s) && s.Has(entity);
  }
}
