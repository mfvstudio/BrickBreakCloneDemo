using System;
using Godot;

public class Utils
{
    public static RandomNumberGenerator Rand = new();

    public static string LoadLevel(string level)
    {
        string lvl = String.Format("res://assets/levels/{0}.txt", level);
        using var file = FileAccess.Open(lvl, FileAccess.ModeFlags.Read);
        if (file == null)
        {
            GD.Print("Failed to open file");
            return null;
        }
        return file.GetAsText();
    }
}
