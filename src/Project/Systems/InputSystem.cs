using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Tags;

using Godot;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class InputSystem {
  public void Sample(World world) {
    var x = 0f;
    var y = 0f;

    if (Input.IsActionPressed("ui_right"))
      x += 1f;
    if (Input.IsActionPressed("ui_left"))
      x -= 1f;
    if (Input.IsActionPressed("ui_down"))
      y += 1f;
    if (Input.IsActionPressed("ui_up"))
      y -= 1f;

    world.Query<MoveInput>().With<IsPlayer>().ForEach(
      (int entity, ref MoveInput moveInput) => {
        moveInput.X = x;
        moveInput.Y = y;
      }
    );
  }
}
