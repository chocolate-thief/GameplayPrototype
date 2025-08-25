using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class SnapshotPreviousPositionSystem : ISystem {
  public void Update(World world, float fdt) {
    world.Query<Position>().ForEach(
      (int entity, ref Position currentPosition) => {
        if (!world.Has<PreviousPosition>(entity))
          world.Add(entity, new PreviousPosition { X = currentPosition.X, Y = currentPosition.Y });
        else {
          ref var previousPosition = ref world.Get<PreviousPosition>(entity);

          previousPosition.X = currentPosition.X;
          previousPosition.Y = currentPosition.Y;
        }
      }
    );
  }
}
