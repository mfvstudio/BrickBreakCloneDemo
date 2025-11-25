using System;
using Godot;

public partial class Main : Node2D
{
    [Signal]
    public delegate void GameEndedEventHandler(bool hasWon);
    [Signal]
    public delegate void LoseLifeEventHandler(int c);
    private PlayerController Paddle;
    private PackedScene BallScene;
    private int BallsGenerated;
    private float CurrentBallsCount;
    [Export]
    private int MaxLives = 3;
    public int CurrentLives;
    public Levels Level;
    public AudioStreamPlayer2D SoundManager;
    private Timer StartTimer;
    private Label StartLabel;
    /**
    - Add Option to adjust sound effect volume
    */

    public override void _Ready()
    {
        GetNode<BlockHandler>("BlockHandler").BlockBreak += HandleBlockBreak;
        GetNode<BallDespawn>("BallDespawn").BallDespawned += BallDespawned;
        Paddle = GetNode<PlayerController>("Paddle");
        SoundManager = GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D");
        StartLabel = GetNode<Control>("UI").GetNode<Label>("StartTimerLabel");
        StartTimer = GetNode<Timer>("StartTimer");
        StartTimer.WaitTime = 3;
        StartTimer.OneShot = true;
        BallScene = GD.Load<PackedScene>("res://scenes/ball.tscn");
        CurrentLives = MaxLives;
        BallsGenerated = 0;
        StartTimer.Start();
    }

    public override void _Process(double delta)
    {
        if (StartTimer.TimeLeft > 0)
        {
            StartLabel.Show();
            StartLabel.Text =  Mathf.Ceil(StartTimer.TimeLeft).ToString();
        }
        else
        {
            StartLabel.Hide();
        }
    }

    private void OnStartTimeout()
    {
        CreateExtraBall();
    }

    public void BallDespawned()
    {
        CurrentBallsCount--;
        if (CurrentBallsCount == 0)
        {
            CurrentLives--;
            GD.Print("Lives: ", CurrentLives);
            EmitSignalLoseLife(CurrentLives);
            if (CurrentLives > 0)
            {
                CreateExtraBall();
            }
            else
            {
                GameOver(false);
            }
        }
    }

    private void GameOver(bool hasWon)
    {
        GetTree().Paused = true;
        EmitSignalGameEnded(hasWon);
    }

    private void HandleBlockBreak(BlockItem item, int count)
    {
        if (count == 0)
        {
            GameOver(true);
        }
        GD.Print(item);
        switch (item)
        {
            case BlockItem.INCREASE_PADDLE_SIZE:
                Paddle.IncreasePaddleSize();
                break;
            case BlockItem.DECREASE_PADDLE_SIZE:
                Paddle.DecreasePaddleSize();
                break;
            case BlockItem.EXTRA_BALL:
                CreateExtraBall();
                break;
            default:
                break;
        }
    }

    private void CreateExtraBall()
    {
        BallsGenerated++;
        CurrentBallsCount++;
        Ball b = BallScene.Instantiate<Ball>();
        b.GlobalPosition = new Vector2(Paddle.GlobalPosition.X, Paddle.GlobalPosition.Y - 50);
        b.Scale *= 5;
        b.Name = "Ball_" + BallsGenerated;
        CallDeferred("add_child", b);
    }
}

public enum Levels
{
    LEVEL_ONE,
    LEVEL_TWO,
    LEVEL_THREE
}
