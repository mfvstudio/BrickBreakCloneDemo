using Godot;
using System;

public partial class LevelSelection : Node2D
{
    private PackedScene GameScene;
    private PackedScene MainMenu;

    public override void _Ready()
    {
        GameScene = GD.Load<PackedScene>("res://scenes/main.tscn");
        MainMenu = GD.Load<PackedScene>("res://scenes/main_menu.tscn");
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("pause_menu"))
        {
            GetTree().ChangeSceneToPacked(MainMenu);
        }
    }
    private void OnLevelOneSelected()
    {
        LoadScene(Levels.LEVEL_ONE);
    }
    private void OnLevelTwoSelected()
    {
        LoadScene(Levels.LEVEL_TWO);
    }

    private void OnLevelThreeSelected()
    {
        LoadScene(Levels.LEVEL_THREE);
    }

    private void LoadScene(Levels level)
    {
        Main scene = GameScene.Instantiate<Main>();
        scene.Level = level;
        CallDeferred("queue_free");
        GetTree().Root.AddChild(scene);
        GetTree().CurrentScene = scene;
    }
}
