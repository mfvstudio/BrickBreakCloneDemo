using Godot;
using System;

public partial class Ball : CharacterBody2D
{
    [Export]
    public float Speed = 250;
    [Export]
    public float SpeedStep = 1.1f;
    public override void _Ready()
    {
        Velocity = (Vector2.Down * Speed).Rotated(Utils.Rand.Randf() * (2 * (float)Math.PI));
        Timer timer = GetNode<Timer>("Timer");
        timer.WaitTime = 5;
        timer.Timeout += OnTimerTimeout;
        timer.Start();
    }

    private void OnTimerTimeout()
    {
        Velocity *= SpeedStep;
    }
    //Now Handling Block break
    public override void _Process(double delta)
    {
        var col = MoveAndCollide(Velocity * (float)delta);
        if (col != null)
        {
            var obj = col.GetCollider();
            if (obj.HasMethod("Break"))
            {
                Block b = (Block)obj;
                b.Break();
            }
            GetParent<Main>().SoundManager.Play();
            Velocity = Velocity.Bounce(col.GetNormal());
        }
    }
}
