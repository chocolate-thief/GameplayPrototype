using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace DataDriveGameplayPrototype.Features.Engine;

public static class WorldSerializer {
  private static bool ShouldSkip(Type t) {
    return Attribute.IsDefined(t, typeof(SkipSaveAttribute));
  }

  public static void Save(World w, Stream stream, Dictionary<string, int> named = null) {
    var doc = new SaveDoc();
    if (named != null)
      doc.Named = named;

    var opts = new JsonSerializerOptions { WriteIndented = true, IncludeFields = true };
    foreach (var (type, store) in w.EnumerateStores()) {
      if (ShouldSkip(type))
        continue;

      // Reflection: ComponentStore<T>.Read(int)
      var read = store.GetType().GetMethod("Read");
      var list = new List<Entry>();
      foreach (var e in store.Entities) {
        var val = read.Invoke(store, new object[] { e }); // boxed T
        list.Add(new Entry { E = e, Value = val });
      }

      if (list.Count > 0)
        doc.Components[type.AssemblyQualifiedName] = list;
    }

    JsonSerializer.Serialize(stream, doc, opts);
  }

  public static Dictionary<string, int> Load(World w, Stream stream) {
    var opts = new JsonSerializerOptions { IncludeFields = true };
    var doc = JsonSerializer.Deserialize<SaveDoc>(stream, opts);
    if (doc == null)
      return new Dictionary<string, int>();

    foreach (var kv in doc.Components) {
      var t = Type.GetType(kv.Key);
      if (t == null || ShouldSkip(t))
        continue;
      var add = typeof(World).GetMethod("Add").MakeGenericMethod(t);
      foreach (var row in kv.Value) {
        w.CreateAt(row.E);
        var boxed = JsonSerializer.Deserialize(JsonSerializer.SerializeToUtf8Bytes(row.Value, opts), t, opts);
        add.Invoke(w, new[] { row.E, boxed });
      }
    }

    return doc.Named ?? new Dictionary<string, int>();
  }

  public class SaveDoc {
    public int Version { get; set; } = 1;
    public Dictionary<string, List<Entry>> Components { get; set; } = new();
    public Dictionary<string, int> Named { get; set; } = new();
  }

  public class Entry {
    public int E { get; set; }
    public object Value { get; set; }
  }
}
