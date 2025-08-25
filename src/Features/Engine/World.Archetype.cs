using System;

namespace DataDriveGameplayPrototype.Features.Engine;

public partial class World {
  public ArchetypeContainer<T1> Archetype<T1>() where T1 : struct {
    return new ArchetypeContainer<T1>();
  }

  public ArchetypeContainer<T1, T2> Archetype<T1, T2>() where T1 : struct where T2 : struct {
    return new ArchetypeContainer<T1, T2>();
  }

  public ArchetypeContainer<T1, T2, T3> Archetype<T1, T2, T3>() where T1 : struct where T2 : struct where T3 : struct {
    return new ArchetypeContainer<T1, T2, T3>();
  }

  public sealed class ArchetypeContainer<T1> where T1 : struct {
    private bool _hasDefaults;
    private T1 _d1;

    public ArchetypeContainer<T1> WithDefaults(in T1 d1) {
      _d1 = d1;
      _hasDefaults = true;
      return this;
    }

    public int Create(World w, in T1 c1) {
      var e = w.Create();
      w.Add(e, c1);
      return e;
    }

    public int Create(World w) {
      if (!_hasDefaults)
        throw new InvalidOperationException("No defaults set for archetype.");
      return Create(w, _d1);
    }

    public void CreateBatch(World w, int count, Func<int, T1> factory) {
      for (var i = 0; i < count; i++)
        Create(w, factory(i));
    }
  }

  public sealed class ArchetypeContainer<T1, T2> where T1 : struct where T2 : struct {
    private bool _hasDefaults;
    private T1 _d1;
    private T2 _d2;

    public ArchetypeContainer<T1, T2> WithDefaults(in T1 d1, in T2 d2) {
      _d1 = d1;
      _d2 = d2;
      _hasDefaults = true;
      return this;
    }

    public int Create(World w, in T1 c1, in T2 c2) {
      var e = w.Create();
      w.Add(e, c1);
      w.Add(e, c2);
      return e;
    }

    public int Create(World w) {
      if (!_hasDefaults)
        throw new InvalidOperationException("No defaults set for archetype.");
      return Create(w, _d1, _d2);
    }

    public void CreateBatch(World w, int count, Func<int, (T1, T2)> factory) {
      for (var i = 0; i < count; i++) {
        var (a, b) = factory(i);
        Create(w, a, b);
      }
    }
  }

  public sealed class ArchetypeContainer<T1, T2, T3> where T1 : struct where T2 : struct where T3 : struct {
    private bool _hasDefaults;
    private T1 _d1;
    private T2 _d2;
    private T3 _d3;

    public ArchetypeContainer<T1, T2, T3> WithDefaults(in T1 d1, in T2 d2, in T3 d3) {
      _d1 = d1;
      _d2 = d2;
      _d3 = d3;
      _hasDefaults = true;
      return this;
    }

    public int Create(World w, in T1 c1, in T2 c2, in T3 c3) {
      var e = w.Create();
      w.Add(e, c1);
      w.Add(e, c2);
      w.Add(e, c3);
      return e;
    }

    public int Create(World w) {
      if (!_hasDefaults)
        throw new InvalidOperationException("No defaults set for archetype.");
      return Create(w, _d1, _d2, _d3);
    }

    public void CreateBatch(World w, int count, Func<int, (T1, T2, T3)> factory) {
      for (var i = 0; i < count; i++) {
        var (a, b, c) = factory(i);
        Create(w, a, b, c);
      }
    }
  }
}
