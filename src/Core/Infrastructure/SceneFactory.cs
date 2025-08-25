using System;

using Godot;

namespace DataDriveGameplayPrototype.Core.Infrastructure;

public static class SceneFactory {
  public static TTargetNode InstantiatePacked<TTargetNode, TBaseNode>(
    Node parent,
    string path,
    string nameAddition = null,
    Action<TTargetNode> injectionFn = null,
    Action<TTargetNode> setupFn = null
  ) where TTargetNode : Node {
    var name = typeof(TTargetNode).Name;
    var packedScene = ResourceLoader.Load<PackedScene>(path);
    var instance = packedScene.Instantiate<TTargetNode>();

    instance.Name = $"{typeof(TBaseNode).Name} {name}";

    if (nameAddition != null)
      instance.Name += $" {nameAddition}";

    injectionFn?.Invoke(instance);

    // ReSharper disable once SuspiciousTypeConversion.Global
    (instance as IResolveable)?.Resolve();
    // ReSharper disable once SuspiciousTypeConversion.Global
    (instance as IInitializable)?.Initialize();

    setupFn?.Invoke(instance);

    parent.AddChild(instance);

    return instance;
  }

  public static TTargetNode InstantiateScript<TTargetNode, TBaseNode>(
    Node parent,
    string nameAddition = null,
    Action<TTargetNode> injectionFn = null,
    Action<TTargetNode> setupFn = null
  ) where TTargetNode : Node {
    var filePath = ResourceTree.GetFilePath<TTargetNode>();
    var script = ResourceLoader.Load<CSharpScript>(filePath);
    var instance = (TTargetNode)script.New();

    instance.Name = $"{typeof(TBaseNode).Name} {typeof(TTargetNode).Name}";

    if (nameAddition != null)
      instance.Name += $" {nameAddition}";

    injectionFn?.Invoke(instance);

    // ReSharper disable once SuspiciousTypeConversion.Global
    (instance as IResolveable)?.Resolve();
    // ReSharper disable once SuspiciousTypeConversion.Global
    (instance as IInitializable)?.Initialize();

    setupFn?.Invoke(instance);

    parent.AddChild(instance);

    return instance;
  }

  public static TPrimitiveNode InstantiatePrimitive<TPrimitiveNode>(
    Node parent,
    string name
  ) where TPrimitiveNode : Node, new() {
    Node instance = new TPrimitiveNode { Name = $"{typeof(TPrimitiveNode).Name} {name}" };

    parent.AddChild(instance);

    return (TPrimitiveNode)instance;
  }
}
