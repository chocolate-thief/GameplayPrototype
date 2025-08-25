using System.Collections.Generic;
using System.IO;

using DataDriveGameplayPrototype.Core.Infrastructure;
using DataDriveGameplayPrototype.Features.Engine;
using DataDriveGameplayPrototype.Project.Components;
using DataDriveGameplayPrototype.Project.Prefabs;
using DataDriveGameplayPrototype.Project.Requests;
using DataDriveGameplayPrototype.Project.Systems;
using DataDriveGameplayPrototype.Project.Tags;

using Godot;

using FileAccess = Godot.FileAccess;

namespace DataDriveGameplayPrototype.Project;

public partial class Engine : Node2D {
  private const float FixedDeltaTime = 1f / 60f;
  private const int MaxStepsPerFrame = 8;
  private World _world;
  private ISystem[] _simulationSystems;
  private RenderSystem _renderSystem;
  private InputSystem _inputSystem;
  private double _acc;
  private int _player;

  public override void _Ready() {
    var root = GetTree()
      .Root;
    var prefabs = new PrefabRegistry();

    prefabs.Register(
      "Player", new Prefab {
        Create = world => {
          var entity = world.Create();
          world.Add(entity, new Position { X = 100, Y = 100 });
          world.Add(entity, new Velocity());
          world.Add(entity, new MoveInput());
          world.Add(entity, new Health { Value = 10 });
          world.Add(entity, new HealthMax { Value = 100 });
          world.Add(entity, new IsPlayer());
          return entity;
        },
        Spawn = (entity, parent) => {
          return SceneFactory.InstantiatePacked<Player, Node2D>(parent, "./scenes/scn_player.tscn", $"({entity})");
        },
        OnSpawn = (world, entity, node) => world.Add(entity, new LinkNode2D { Node = node }),
      }
    );
    prefabs.Register(
      "Enemy", new Prefab {
        Create = world => {
          var entity = world.Create();
          world.Add(entity, new Position { X = 0, Y = 0 });
          world.Add(entity, new Velocity());
          world.Add(entity, new Health { Value = 5 });
          world.Add(entity, new HealthMax { Value = 50 });
          world.Add(entity, new IsEnemy());
          return entity;
        },
        Spawn = (entity, parent) => {
          return SceneFactory.InstantiatePacked<Enemy, Node2D>(parent, "./scenes/scn_enemy.tscn", $"({entity})");
        },
        OnSpawn = (world, entity, node) => world.Add(entity, new LinkNode2D { Node = node }),
      }
    );

    _world = new World();

    _inputSystem = new InputSystem();
    _renderSystem = new RenderSystem();
    _simulationSystems = [
      new SnapshotPreviousPositionSystem(),
      new PlayerMoveSystem(),
      new HealOverTimeSystem(1f),
      new HealSystem(),
      new SpawnSystem(root, prefabs),
      new EnemyPlayerChaseSystem(0.25f, 50f, 25f),
      new MoveSystem(),
    ];
  }

  public override void _Input(InputEvent input) {
    if (input is InputEventKey { Pressed: false, Keycode: Key.F1 })
      SpawnPlayer();
    if (input is InputEventKey { Pressed: false, Keycode: Key.F2 })
      DespawnPlayer();
    if (input is InputEventKey { Pressed: false, Keycode: Key.F4 })
      SpawnEnemy();
    if (input is InputEventKey { Pressed: false, Keycode: Key.F9 })
      SaveGame();
    if (input is InputEventKey { Pressed: false, Keycode: Key.F12 })
      LoadGame();
  }

  public override void _Process(double dt) {
    ReadInputs();

    _acc += dt;
    var steps = 0;
    while (_acc >= FixedDeltaTime && steps < MaxStepsPerFrame) {
      Simulate(FixedDeltaTime);
      _acc -= FixedDeltaTime;
      steps++;
    }

    if (steps == MaxStepsPerFrame)
      _acc = 0;

    var alpha = (float)(_acc / FixedDeltaTime);
    Render(alpha);
  }

  private void ReadInputs() {
    _inputSystem.Sample(_world);
  }

  private void Simulate(float fdt) {
    foreach (var simulationSystem in _simulationSystems)
      simulationSystem.Update(_world, fdt);
  }

  private void Render(float alpha) {
    _renderSystem.Render(_world, alpha);
  }

  private void SpawnPlayer() {
    _world?.Events.Emit(new SpawnRequest { Name = "Player", X = 100, Y = 100 });
  }

  private void SpawnEnemy() {
    _world?.Events.Emit(new SpawnRequest { Name = "Enemy", X = 200, Y = 200 });
  }

  private void DespawnPlayer() {
    _world?.Events.Emit(new DespawnRequest { Entity = Queries.Queries.FindPlayer(_world) });
  }

  private void SaveGame() {
    using var file = FileAccess.Open("user://save.json", FileAccess.ModeFlags.Write);
    using var memoryStream = new MemoryStream();

    WorldSerializer.Save(_world, memoryStream, new Dictionary<string, int> { { "player", _player } });

    file.StoreBuffer(memoryStream.ToArray());
  }

  private bool LoadGame() {
    if (!FileAccess.FileExists("user://save.json"))
      return false;

    using var file = FileAccess.Open("user://save.json", FileAccess.ModeFlags.Read);
    using var memoryStream = new MemoryStream(file.GetBuffer((long)file.GetLength()));

    _world = new World();

    var named = WorldSerializer.Load(_world, memoryStream);
    // if (!named.TryGetValue("player", out var entity))
    //   _world.Add(entity, new LinkNode2D { Node = _playerPrefab.Instantiate<Node2D>() });

    return true;
  }

  // WorldItem-Entities: passende Node2D erstellen (Sprite/Label) und Link setzen.
  // foreach (var e in _w.Query<ItemStack>().With<WorldItem>().EnumerateEntities())
  // {
  //   var stack = _w.Get<ItemStack>(e);
  //   var pos = _w.Get<Position>(e);
  //   var node = LootScene?.Instantiate<Godot.Node2D>() ?? new Godot.Node2D();
  //   node.Position = new Godot.Vector2(pos.X, pos.Y);
  //   node.SetMeta("eid", e); node.AddToGroup("loot");
  //   AddChild(node);
  //   _w.Add(e, new LinkNode2D{ Node = node });
  // }
  public void StartGame() {
    _world?.Events.Emit(new SpawnRequest { Name = "Player", X = 100, Y = 100 });
  }
}
