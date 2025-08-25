using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Tags;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class MoveSystem : ISystem {
  public void Update(World world, float fdt) {
    world.Query<Position, Velocity>()
      .Without<IsDisabled>()
      .ForEach(
        (int entity, ref Position position, ref Velocity velocity) => {
          position.X += velocity.X * fdt;
          position.Y += velocity.Y * fdt;
        }
      );
  }
}
