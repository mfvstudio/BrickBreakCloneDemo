using Godot;
using System;

public partial class MainMenu : Node2D
{
    private PackedScene LevelSelectionScene;
    private LevelSelection LevelScene;

    public override void _Ready()
    {
        LevelSelectionScene = GD.Load<PackedScene>("res://scenes/level_selection.tscn");
    }

    private void OnLevelButtonPressed()
    {
        GetTree().ChangeSceneToPacked(LevelSelectionScene);
    }

    private void OnOptionsButtonPressed()
    {

    }
    private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}
