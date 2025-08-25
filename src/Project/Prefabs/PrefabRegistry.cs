using System;
using System.Collections.Generic;

namespace DataDriveGameplayPrototype.Project.Prefabs;

public sealed class PrefabRegistry {
  private readonly Dictionary<string, Prefab> _map = new(StringComparer.OrdinalIgnoreCase);

  public void Register(string name, Prefab prefab) {
    _map[name] = prefab;
  }

  public bool TryGet(string name, out Prefab prefab) {
    return _map.TryGetValue(name, out prefab);
  }
}
