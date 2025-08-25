using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Tags;

using Godot;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class PlayerMoveSystem : ISystem {
  public float Speed = 180f;

  public void Update(World world, float fdt) {
    world.Query<MoveInput, Velocity>()
      .Without<IsDisabled>()
      .With<IsPlayer>()
      .ForEach(
        (int entity, ref MoveInput moveInput, ref Velocity velocity) => {
          velocity.X = moveInput.X * Speed;
          velocity.Y = moveInput.Y * Speed;
        }
      );
  }
}
