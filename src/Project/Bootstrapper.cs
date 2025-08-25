using DataDriveGameplayPrototype.Core.Infrastructure;

using Godot;

namespace DataDriveGameplayPrototype.Project;

public partial class Bootstrapper : Node2D {
  private SceneTree _sceneTree;
  private Window _root;

  public override void _Ready() {
    _sceneTree = GetTree();
    _root = _sceneTree.Root;

    Callable.From(Bootstrap)
      .CallDeferred();
  }

  private void Bootstrap() {
    var engine = SceneFactory.InstantiateScript<Engine, Node2D>(_root);
    engine.StartGame();

    Callable.From(QueueFree)
      .CallDeferred();
  }
}
