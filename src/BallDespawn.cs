using Godot;
using System;

public partial class BallDespawn : Area2D
{
    [Signal]
    public delegate void BallDespawnedEventHandler();
    private void OnBodyEntered(Node2D body)
    {
        if (body.Name.ToString().Contains("Ball"))
        {
            EmitSignalBallDespawned();
            body.QueueFree();
        }
    }
}
