using Godot;
using System;
using System.Drawing;

public partial class PlayerController : CharacterBody2D
{
    [Export]
    public float Speed = 1500f;
    [Export]
    private float IncreaseAmount = .5f;

    public override void _Process(double delta)
    {
        float horizontal = Input.GetActionStrength("moveRight") - Input.GetActionStrength("moveLeft");
        Velocity = Vector2.Right * (horizontal * Speed);
        MoveAndSlide();
    }

    public void IncreasePaddleSize()
    {
        GD.Print("Paddle scale is: ", Scale);
        if (Scale.X > 10)
        {
            return;
        }
        Scale = new Vector2(Scale.X + (Scale.X * .5f), Scale.Y);
    }

    public void DecreasePaddleSize()
    {
        GD.Print("Paddle scale is: ", Scale);
        if (Scale.X <= 2.5)
        {
            return;
        }
        Scale = new Vector2(Scale.X - (Scale.X * .5f), Scale.Y);
    }
}
