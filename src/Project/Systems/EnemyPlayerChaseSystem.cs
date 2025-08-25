using System;

using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Tags;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class EnemyPlayerChaseSystem : ISystem {
  private readonly float _chaseSpeed;
  private readonly float _meleeRange;
  private readonly IntervalTimer _updateTimer;

  public EnemyPlayerChaseSystem(float updateInterval, float chaseSpeed, float meleeRange) {
    _updateTimer = new IntervalTimer(updateInterval);
    _chaseSpeed = chaseSpeed;
    _meleeRange = meleeRange;
  }

  public void Update(World world, float fdt) {
    if (!_updateTimer.Update(fdt))
      return;

    var player = Queries.Queries.FindPlayer(world);

    if (player < 0 || !world.Has<Position>(player))
      return;

    var playerPosition = world.Get<Position>(player);

    world.Query<Position, Velocity>().With<IsEnemy>().ForEach(
      (int entity, ref Position enemyPosition, ref Velocity enemyVelocity) => {
        var dx = playerPosition.X - enemyPosition.X;
        var dy = playerPosition.Y - enemyPosition.Y;

        var distance = MathF.Max(0.0001f, MathF.Sqrt(dx * dx + dy * dy));

        if (distance <= _meleeRange) {
          enemyVelocity.X = 0;
          enemyVelocity.Y = 0;
        } else {
          enemyVelocity.X = _chaseSpeed * dx / distance;
          enemyVelocity.Y = _chaseSpeed * dy / distance;
        }

      }
    );
  }
}
