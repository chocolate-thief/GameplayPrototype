using System;

using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Events;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class DamageSystem : ISystem {
  public void Update(World world, float fdt) {
    world.Events.ForEach<DamageEvent>(
      @event => {
        if (world.Has<Health>(@event.Entity)) {
          ref var health = ref world.Get<Health>(@event.Entity);

          health.Value = Math.Max(0, health.Value - @event.Amount);
        }
      }
    );
  }
}
