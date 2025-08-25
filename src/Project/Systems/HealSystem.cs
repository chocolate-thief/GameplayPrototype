using System;

using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Events;

using Godot;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class HealSystem : ISystem {
  public void Update(World world, float fdt) {
    world.Events.ForEach<HealEvent>(
      @event => {
        if (world.Has<Health, HealthMax>(@event.Entity)) {
          ref var health = ref world.Get<Health>(@event.Entity);
          ref var healthMax = ref world.Get<HealthMax>(@event.Entity);

          health.Value = Math.Min(health.Value + @event.Amount, healthMax.Value);
          
          GD.Print($"Healed {@event.Entity}: {health.Value}/{healthMax.Value}");
        }
      }
    );
  }
}
