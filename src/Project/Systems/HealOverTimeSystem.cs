using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Events;
using DataDriveGameplayPrototype.Project.Tags;

namespace DataDriveGameplayPrototype.Project.Systems;

public sealed class HealOverTimeSystem : ISystem {
  private readonly IntervalTimer _tickTimer;

  public HealOverTimeSystem(float tickInterval) {
    _tickTimer = new IntervalTimer(tickInterval);
  }

  public void Update(World world, float fdt) {
    if (!_tickTimer.Update(fdt))
      return;

    world.Query<Health>()
      .Without<IsDisabled>()
      .ForEachParallel(
        (int entity, ref Health health) => {
          world.Events.Emit(new HealEvent { Entity = entity, Amount = 1 });
        }
      );
  }
}


/// <summary>
/// A timer utility for handling time-based intervals with accumulation.
/// </summary>
public sealed class IntervalTimer {
  private float _accumulator;
  private readonly float _interval;

  /// <summary>
  /// Initializes a new interval timer.
  /// </summary>
  /// <param name="interval">The interval duration in seconds</param>
  public IntervalTimer(float interval) {
    _interval = interval;
  }

  /// <summary>
  /// Gets the current interval duration.
  /// </summary>
  public float Interval => _interval;

  /// <summary>
  /// Gets the current accumulated time.
  /// </summary>
  public float AccumulatedTime => _accumulator;

  /// <summary>
  /// Gets the progress towards the next interval (0.0 to 1.0).
  /// </summary>
  public float Progress => _accumulator / _interval;

  /// <summary>
  /// Updates the timer with the given fixed delta time.
  /// </summary>
  /// <param name="fdt">Time elapsed since last update (fixed)</param>
  /// <returns>True if the interval has elapsed and was reset</returns>
  public bool Update(float fdt) {
    _accumulator += fdt;
        
    if (HasElapsed) {
      Reset();
      return true;
    }
        
    return false;
  }

  /// <summary>
  /// Resets the timer to zero.
  /// </summary>
  public void Reset() {
    _accumulator = 0f;
  }

  /// <summary>
  /// Checks if the interval has elapsed without updating or resetting.
  /// </summary>
  public bool HasElapsed => _accumulator >= _interval;
}
