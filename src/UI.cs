using Godot;

public partial class UI : Control
{
    public float PlayerScore = 0f;
    private HBoxContainer LifeContainer;
    private VBoxContainer PauseMenu;
    private Texture2D text;
    private PackedScene MainMenu;
    private AudioStreamPlayer2D SoundManager;
    private HSlider SoundSlider;
    private VBoxContainer GameResultContainer;

    public override void _Ready()
    {
        GetParent().GetNode<BlockHandler>("BlockHandler").BlockBreak += IncreasePlayerScore;
        GetParent<Main>().LoseLife += HandleLoseLife;
        GetParent<Main>().GameEnded += OnGameEnded;
        LifeContainer = GetNode<HBoxContainer>("HBoxContainer");
        text = GD.Load<Texture2D>("res://assets/sprites/UI/life_empty.png");
        MainMenu = GD.Load<PackedScene>("res://scenes/main_menu.tscn");
        PauseMenu = GetNode<VBoxContainer>("VBoxContainer");
        PauseMenu.Visible = false;
        GameResultContainer = GetNode<VBoxContainer>("GameResultContainer");
        GameResultContainer.Hide();
        SoundManager = GetParent<Main>().GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D");
        SoundSlider = PauseMenu.GetNode<VBoxContainer>("OptionsContainer").GetNode<HSlider>("HSlider");
        GD.Print("Volume: ", SoundManager.VolumeLinear);
        SoundSlider.Value = SoundManager.VolumeLinear;
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("pause_menu"))
        {
            var tree = GetTree();
            tree.Paused = !tree.Paused;
            OnBackButtonPressed();
            PauseMenu.Visible = !PauseMenu.Visible;
        }
    }

    private void OnGameEnded(bool hasWon)
    {
        GameResultContainer.Show();
        Label lab = GameResultContainer.GetNode<Label>("GameResultLabel");
        if (hasWon)
        {
            lab.Text = "You Win!";
            GameResultContainer.GetNode<Button>("RetryButton").Hide();
        }
        else
        {
            lab.Text = "You Lose..";
            GameResultContainer.GetNode<Button>("RetryButton").Show();
        }
    }

    private void HandleLoseLife(int c)
    {
        var children = LifeContainer.GetChildren();
        TextureRect t = (TextureRect)children[c];
        t.Texture = text;
    }

    private void IncreasePlayerScore(BlockItem _, int __)
    {
        PlayerScore += 1;
        GD.Print("Score: ", PlayerScore);
    }

    private void OnMainMenuButtonPressed()
    {
        GetTree().ChangeSceneToPacked(MainMenu);
    }

    private void OnBackButtonPressed()
    {
        PauseMenu.GetNode<Button>("OptionsButton").Show();
        PauseMenu.GetNode<Button>("MainMenuButton").Show();
        PauseMenu.GetNode<Button>("ExitGameButton").Show();
        PauseMenu.GetNode<VBoxContainer>("OptionsContainer").Hide();
    }

    private void OnOptionsButtonPressed()
    {
        PauseMenu.GetNode<Button>("OptionsButton").Hide();
        PauseMenu.GetNode<Button>("MainMenuButton").Hide();
        PauseMenu.GetNode<Button>("ExitGameButton").Hide();
        PauseMenu.GetNode<VBoxContainer>("OptionsContainer").Show();
    }

    private void OnSoundSliderChanged(bool changed)
    {
        if (changed)
        {
            SoundManager.VolumeLinear = (float)SoundSlider.Value;
        }
    }

    private void OnRetryButtonPressed()
    {
        GD.Print("Reloading");
        GetTree().Paused = false;
        GetTree().ReloadCurrentScene();
    }

    private void OnExitButtonPressed()
    {
        GetTree().Quit();
    }
}
