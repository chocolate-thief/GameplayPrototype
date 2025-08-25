using System.Collections.Generic;

namespace DataDriveGameplayPrototype.Features.Engine;

public interface IComponentStore {
  int Count { get; }
  IEnumerable<int> Entities { get; }
  bool Has(int entity);
  void Remove(int entity);
}
