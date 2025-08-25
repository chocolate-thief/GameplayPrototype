using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataDriveGameplayPrototype.Features.Engine;

public partial class World {
  private static int[] Snapshot(IComponentStore s) {
    var arr = new int[s.Count];
    var i = 0;
    foreach (var e in s.Entities)
      arr[i++] = e;
    if (i != arr.Length)
      Array.Resize(ref arr, i);
    return arr;
  }

  public void ForEachParallel<T1>(RefAction<T1> action, int? degreeOfParallelism = null) where T1 : struct {
    var s1 = GetStore<T1>();
    var arr = Snapshot(s1);
    var opt = degreeOfParallelism.HasValue
      ? new ParallelOptions { MaxDegreeOfParallelism = degreeOfParallelism.Value }
      : new ParallelOptions();
    Parallel.ForEach(
      arr, opt, e => {
        ref var c1 = ref s1.GetRef(e);
        action(e, ref c1);
      }
    );
  }

  public void ForEachParallel<T1, T2>(RefAction<T1, T2> action, int? degreeOfParallelism = null)
    where T1 : struct where T2 : struct {
    var s1 = GetStore<T1>();
    var s2 = GetStore<T2>();
    var baseStore = s1.Count <= s2.Count
      ? (IComponentStore)s1
      : s2;
    var cand = new List<int>(baseStore.Count);
    foreach (var e in baseStore.Entities)
      if (s1.Has(e) && s2.Has(e))
        cand.Add(e);

    var arr = cand.ToArray();
    var opt = degreeOfParallelism.HasValue
      ? new ParallelOptions { MaxDegreeOfParallelism = degreeOfParallelism.Value }
      : new ParallelOptions();
    Parallel.ForEach(
      arr, opt, e => {
        ref var c1 = ref s1.GetRef(e);
        ref var c2 = ref s2.GetRef(e);
        action(e, ref c1, ref c2);
      }
    );
  }

  public void ForEachParallel<T1, T2, T3>(RefAction<T1, T2, T3> action, int? degreeOfParallelism = null)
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

    var cand = new List<int>(baseStore.Count);
    foreach (var e in baseStore.Entities)
      if (s1.Has(e) && s2.Has(e) && s3.Has(e))
        cand.Add(e);

    var arr = cand.ToArray();
    var opt = degreeOfParallelism.HasValue
      ? new ParallelOptions { MaxDegreeOfParallelism = degreeOfParallelism.Value }
      : new ParallelOptions();
    Parallel.ForEach(
      arr, opt, e => {
        ref var c1 = ref s1.GetRef(e);
        ref var c2 = ref s2.GetRef(e);
        ref var c3 = ref s3.GetRef(e);
        action(e, ref c1, ref c2, ref c3);
      }
    );
  }
}
