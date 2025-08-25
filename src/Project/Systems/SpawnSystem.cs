using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Prefabs;
using DataDriveGameplayPrototype.Project.Requests;

using Godot;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class SpawnSystem : ISystem {
  private readonly Window _root;
  private readonly PrefabRegistry _prefabs;

  public SpawnSystem(Window root, PrefabRegistry prefabs) {
    _root = root;
    _prefabs = prefabs;
  }

  public void Update(World world, float fdt) {
    world.Events.ForEach<SpawnRequest>(
      spawnRequest => {
        if (!_prefabs.TryGet(spawnRequest.Name, out var prefab))
          return;

        var entity = prefab.Create(world);

        ref var position = ref world.Get<Position>(entity);
        position.X = spawnRequest.X;
        position.Y = spawnRequest.Y;

        var node = prefab.Spawn(entity, _root);
        node.Position = new Vector2(spawnRequest.X, spawnRequest.Y);
        node.SetMeta("eid", entity);

        prefab.OnSpawn?.Invoke(world, entity, node);
      }
    );

    world.Events.ForEach<DespawnRequest>(
      despawnRequest => {
        if (world.Has<LinkNode2D>(despawnRequest.Entity))
          world.Get<LinkNode2D>(despawnRequest.Entity).Node?.QueueFree();

        world.Destroy(despawnRequest.Entity);
      }
    );
  }
}
