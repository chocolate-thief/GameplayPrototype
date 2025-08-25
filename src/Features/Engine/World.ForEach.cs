namespace DataDriveGameplayPrototype.Features.Engine;

public partial class World {
  public void ForEach<T1>(RefAction<T1> action) where T1 : struct {
    var s1 = GetStore<T1>();
    foreach (var e in s1.Entities)
      action(e, ref s1.GetRef(e));
  }

  public void ForEach<T1, T2>(RefAction<T1, T2> action)
    where T1 : struct where T2 : struct {
    var s1 = GetStore<T1>();
    var s2 = GetStore<T2>();
    if (s1.Count <= s2.Count) {
      foreach (var e in s1.Entities)
        if (s2.Has(e))
          action(e, ref s1.GetRef(e), ref s2.GetRef(e));
    } else {
      foreach (var e in s2.Entities)
        if (s1.Has(e))
          action(e, ref s1.GetRef(e), ref s2.GetRef(e));
    }
  }

  public void ForEach<T1, T2, T3>(RefAction<T1, T2, T3> action)
    where T1 : struct where T2 : struct where T3 : struct {
    var s1 = GetStore<T1>();
    var s2 = GetStore<T2>();
    var s3 = GetStore<T3>();
    IComponentStore baseStore = s1;
    var baseCount = s1.Count;
    if (s2.Count < baseCount) {
      baseStore = s2;
      baseCount = s2.Count;
    }

    if (s3.Count < baseCount) {
      baseStore = s3;
    }

    foreach (var e in baseStore.Entities)
      if (s1.Has(e) && s2.Has(e) && s3.Has(e))
        action(e, ref s1.GetRef(e), ref s2.GetRef(e), ref s3.GetRef(e));
  }
}
