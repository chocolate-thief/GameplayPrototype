using System;
using System.IO;
using System.Reflection;

using Godot;

namespace DataDriveGameplayPrototype.Core.Infrastructure;

public static class ResourceTree {
  public static string GetFilePath<T>() where T : Node {
    var type = typeof(T);

    foreach (var attribute in type.GetCustomAttributes<ScriptPathAttribute>()) {
      var scriptName = Path.GetFileNameWithoutExtension(attribute.Path);

      if (scriptName == type.Name)
        return attribute.Path;
    }

    throw new InvalidOperationException(
      $"Type '{type}' does not have a ScriptPathAttribute or Path has not matched."
    );
  }
}
