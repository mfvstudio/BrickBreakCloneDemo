using Godot;

public partial class SoundManager: AudioStreamPlayer2D
{
    private AudioStreamRandomizer Randomizer;
    public SoundManager()
    {
        Randomizer = new();
        for (int i = 2; i < 10; i++)
        {
            Randomizer.AddStream(i - 2, AudioStreamWav.LoadFromFile(string.Format("res://assets/sounds/Modern{0}.wav", i)));
        }
        Randomizer.PlaybackMode = AudioStreamRandomizer.PlaybackModeEnum.Random;
        Stream = Randomizer;
    }
}
