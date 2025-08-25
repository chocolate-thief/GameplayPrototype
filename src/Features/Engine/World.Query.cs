using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataDriveGameplayPrototype.Features.Engine;

public partial class World {
  public QueryContainer<T1> Query<T1>() where T1 : struct {
    return new QueryContainer<T1>(this);
  }

  public QueryContainer<T1, T2> Query<T1, T2>() where T1 : struct where T2 : struct {
    return new QueryContainer<T1, T2>(this);
  }

  public QueryContainer<T1, T2, T3> Query<T1, T2, T3>() where T1 : struct where T2 : struct where T3 : struct {
    return new QueryContainer<T1, T2, T3>(this);
  }

  public readonly struct QueryBase {
    internal readonly World World;
    internal readonly HashSet<Type> WithTags;
    internal readonly HashSet<Type> WithoutTags;
    internal readonly List<Type[]> AnyGroups;

    internal QueryBase(World world) {
      World = world;
      WithTags = [];
      WithoutTags = [];
      AnyGroups = [];
    }

    internal bool PassesFilters(int e) {
      foreach (var t in WithTags)
        if (!World.Has(e, t))
          return false;
      foreach (var t in WithoutTags)
        if (World.Has(e, t))
          return false;
      foreach (var group in AnyGroups) {
        var ok = false;
        for (var i = 0; i < group.Length; i++)
          if (World.Has(e, group[i])) {
            ok = true;
            break;
          }

        if (!ok)
          return false;
      }

      return true;
    }
  }

  public readonly struct QueryContainer<T1> where T1 : struct {
    private readonly QueryBase _base;

    internal QueryContainer(World w) {
      _base = new QueryBase(w);
    }

    public QueryContainer<T1> With<TTag>() where TTag : struct {
      _base.WithTags.Add(typeof(TTag));
      return this;
    }

    public QueryContainer<T1> Without<TTag>() where TTag : struct {
      _base.WithoutTags.Add(typeof(TTag));
      return this;
    }

    public QueryContainer<T1> Any<TA>() where TA : struct {
      _base.AnyGroups.Add([typeof(TA)]);
      return this;
    }

    public QueryContainer<T1> Any<TA, TB>() where TA : struct where TB : struct {
      _base.AnyGroups.Add([typeof(TA), typeof(TB)]);
      return this;
    }

    public QueryContainer<T1> Any<TA, TB, TC>() where TA : struct where TB : struct where TC : struct {
      _base.AnyGroups.Add([typeof(TA), typeof(TB), typeof(TC)]);
      return this;
    }

    public void ForEach(RefAction<T1> action) {
      var s1 = _base.World.GetStore<T1>();
      foreach (var e in s1.Entities)
        if (_base.PassesFilters(e))
          action(e, ref s1.GetRef(e));
    }

    public void ForEachParallel(RefAction<T1> action, int? degreeOfParallelism = null) {
      var s1 = _base.World.GetStore<T1>();
      var cand = new List<int>(s1.Count);
      foreach (var e in s1.Entities)
        if (_base.PassesFilters(e))
          cand.Add(e);
      var arr = cand.ToArray();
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
  }

  public readonly struct QueryContainer<T1, T2> where T1 : struct where T2 : struct {
    private readonly QueryBase _base;

    internal QueryContainer(World w) {
      _base = new QueryBase(w);
    }

    public QueryContainer<T1, T2> With<TTag>() where TTag : struct {
      _base.WithTags.Add(typeof(TTag));
      return this;
    }

    public QueryContainer<T1, T2> Without<TTag>() where TTag : struct {
      _base.WithoutTags.Add(typeof(TTag));
      return this;
    }

    public QueryContainer<T1, T2> Any<TA>() where TA : struct {
      _base.AnyGroups.Add([typeof(TA)]);
      return this;
    }

    public QueryContainer<T1, T2> Any<TA, TB>() where TA : struct where TB : struct {
      _base.AnyGroups.Add([typeof(TA), typeof(TB)]);
      return this;
    }

    public QueryContainer<T1, T2> Any<TA, TB, TC>() where TA : struct where TB : struct where TC : struct {
      _base.AnyGroups.Add([typeof(TA), typeof(TB), typeof(TC)]);
      return this;
    }

    public void ForEach(RefAction<T1, T2> action) {
      var s1 = _base.World.GetStore<T1>();
      var s2 = _base.World.GetStore<T2>();
      var baseStore = s1.Count <= s2.Count
        ? (IComponentStore)s1
        : s2;

      foreach (var e in baseStore.Entities)
        if (s1.Has(e) && s2.Has(e) && _base.PassesFilters(e))
          action(e, ref s1.GetRef(e), ref s2.GetRef(e));
    }

    public void ForEachParallel(RefAction<T1, T2> action, int? degreeOfParallelism = null) {
      var s1 = _base.World.GetStore<T1>();
      var s2 = _base.World.GetStore<T2>();
      var baseStore = s1.Count <= s2.Count
        ? (IComponentStore)s1
        : s2;

      var cand = new List<int>(baseStore.Count);
      foreach (var e in baseStore.Entities)
        if (s1.Has(e) && s2.Has(e) && _base.PassesFilters(e))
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
  }

  public readonly struct QueryContainer<T1, T2, T3> where T1 : struct where T2 : struct where T3 : struct {
    private readonly QueryBase _base;

    internal QueryContainer(World w) {
      _base = new QueryBase(w);
    }

    public QueryContainer<T1, T2, T3> With<TTag>() where TTag : struct {
      _base.WithTags.Add(typeof(TTag));
      return this;
    }

    public QueryContainer<T1, T2, T3> Without<TTag>() where TTag : struct {
      _base.WithoutTags.Add(typeof(TTag));
      return this;
    }

    public QueryContainer<T1, T2, T3> Any<TA>() where TA : struct {
      _base.AnyGroups.Add([typeof(TA)]);
      return this;
    }

    public QueryContainer<T1, T2, T3> Any<TA, TB>() where TA : struct where TB : struct {
      _base.AnyGroups.Add([typeof(TA), typeof(TB)]);
      return this;
    }

    public QueryContainer<T1, T2, T3> Any<TA, TB, TC>() where TA : struct where TB : struct where TC : struct {
      _base.AnyGroups.Add([typeof(TA), typeof(TB), typeof(TC)]);
      return this;
    }

    public void ForEach(RefAction<T1, T2, T3> action) {
      var s1 = _base.World.GetStore<T1>();
      var s2 = _base.World.GetStore<T2>();
      var s3 = _base.World.GetStore<T3>();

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
        if (s1.Has(e) && s2.Has(e) && s3.Has(e) && _base.PassesFilters(e))
          action(e, ref s1.GetRef(e), ref s2.GetRef(e), ref s3.GetRef(e));
    }

    public void ForEachParallel(RefAction<T1, T2, T3> action, int? degreeOfParallelism = null) {
      var store1 = _base.World.GetStore<T1>();
      var store2 = _base.World.GetStore<T2>();
      var store3 = _base.World.GetStore<T3>();

      IComponentStore baseStore = store1;
      var baseCount = store1.Count;
      if (store2.Count < baseCount) {
        baseStore = store2;
        baseCount = store2.Count;
      }

      if (store3.Count < baseCount) {
        baseStore = store3;
      }

      var candidates = new List<int>(baseCount);
      foreach (var entity in baseStore.Entities)
        if (store1.Has(entity) && store2.Has(entity) && store3.Has(entity) && _base.PassesFilters(entity))
          candidates.Add(entity);

      var options = degreeOfParallelism.HasValue
        ? new ParallelOptions { MaxDegreeOfParallelism = degreeOfParallelism.Value }
        : new ParallelOptions();

      Parallel.ForEach(
        candidates.ToArray(), options, entity => {
          ref var component1 = ref store1.GetRef(entity);
          ref var component2 = ref store2.GetRef(entity);
          ref var component3 = ref store3.GetRef(entity);
          action(entity, ref component1, ref component2, ref component3);
        }
      );
    }
  }
}
