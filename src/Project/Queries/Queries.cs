using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Tags;

namespace DataDriveGameplayPrototype.Project.Queries;

public static class Queries {
  public static int FindPlayer(World world) {
    var id = -1;
    world.Query<IsPlayer>().ForEach((int entity, ref IsPlayer isPlayer) => id = entity);
    return id;
  }
}
