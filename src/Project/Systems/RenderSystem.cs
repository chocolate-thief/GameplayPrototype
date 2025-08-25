using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Tags;

using Godot;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class RenderSystem {
  public void Render(World world, float alpha) {
    world.Query<Position, PreviousPosition, LinkNode2D>()
      .Without<IsDisabled>()
      .ForEach(
        (int entity, ref Position currentPosition, ref PreviousPosition previousPosition, ref LinkNode2D link) => {
          if (link.Node == null)
            return;

          var x = previousPosition.X + (currentPosition.X - previousPosition.X) * alpha;
          var y = previousPosition.Y + (currentPosition.Y - previousPosition.Y) * alpha;

          link.Node.Position = new Vector2(x, y);
        }
      );
  }
}
