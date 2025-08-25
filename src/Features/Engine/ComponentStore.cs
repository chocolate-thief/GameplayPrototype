using System;
using System.Collections.Generic;

namespace DataDriveGameplayPrototype.Features.Engine;

public sealed class ComponentStore<TComponent> : IComponentStore where TComponent : struct {
  private readonly List<int> _entities = [];
  private TComponent[] _components = new TComponent[16];
  private bool[] _has = new bool[16];
  private int _count;

  public int Count => _count;

  public bool Has(int entity) {
    return entity > 0 && entity < _has.Length && _has[entity];
  }

  public IEnumerable<int> Entities => _entities;

  public void Remove(int entity) {
    if (!Has(entity))
      return;

    _has[entity] = false;
    _count--;
    var entityIndex = _entities.IndexOf(entity);
    if (entityIndex >= 0) {
      var lastEntity = _entities[^1];
      _entities[entityIndex] = lastEntity;
      _entities.RemoveAt(_entities.Count - 1);
    }
  }

  public TComponent Read(int entity) {
    return _components[entity];
  }

  private void EnsureCapacity(int minSize) {
    if (minSize <= _components.Length)
      return;

    var newSize = _components.Length;
    while (newSize < minSize)
      newSize *= 2;

    Array.Resize(ref _components, newSize);
    Array.Resize(ref _has, newSize);
  }

  public void Add(int entity, in TComponent component) {
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(entity);

    EnsureCapacity(entity + 1);

    if (!_has[entity]) {
      _has[entity] = true;
      _entities.Add(entity);
      _count++;
    }

    _components[entity] = component;
  }

  public ref TComponent GetRef(int entity) {
    if (!Has(entity))
      throw new InvalidOperationException($"Entity {entity} has no {typeof(TComponent).Name}");

    return ref _components[entity];
  }
}
