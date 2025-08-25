using System;

using DataDriveGameplayPrototype.Features.Engine;

using Godot;

namespace DataDriveGameplayPrototype.Project.Prefabs;

public sealed class Prefab {
  public Func<World, int> Create;
  public Func<int, Window, Node2D> Spawn;
  public Action<World, int, Node2D> OnSpawn;
}
