using DataDriveGameplayPrototype.Project.Components;

namespace DataDriveGameplayPrototype.Core;

public static class Rng {
  public static uint Next(ref RngState r) {
    var s = r.Seed;
    if (s == 0)
      s = 0x9E3779B97F4A7C15UL;
    s ^= s << 7;
    s ^= s >> 9;
    r.Seed = s;
    return (uint)(s & 0xFFFFFFFF);
  }

  public static float Next01(ref RngState r) {
    return Next(ref r) / (float)uint.MaxValue;
  }

  public static int Range(ref RngState r, int min, int max) {
    return min + (int)(Next01(ref r) * (max - min + 1));
  }
}
