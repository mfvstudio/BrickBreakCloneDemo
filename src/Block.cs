using Godot;
using System;

public partial class Block : StaticBody2D
{

    private float BlockWidth = 16;
    private BlockItem item = BlockItem.NONE;
    public void Break()
    {
        GetParent<BlockHandler>().NotifyBreak(item);
        SetDeferred("Monitoring", false);
        QueueFree();
    }

    public void SetTexture(BlockColor color)
    {
        float margin;
        switch (color)
        {
            case BlockColor.Orange:
                margin = 12;
                break;
            case BlockColor.Torquise:
                margin = 8;
                break;
            case BlockColor.Green:
                margin = 4;
                break;
            default:
                margin = 0;
                break;
        }
        var text = GetNode<Sprite2D>("Sprite2D");
        text.RegionEnabled = true;
        text.RegionRect = new Rect2(new Vector2(16 + (BlockWidth * margin), 0), 15, 7);

        float r = Utils.Rand.Randf();
        GD.Print(r);
        if (r >= .2 && r <= .35)
        {
            GD.Print("GeneratedExtraBallBlock");
            item = BlockItem.EXTRA_BALL;
        }
        else if (r <= .18 && r >= .08)
        {
            GD.Print("GeneratedIncreaseSizeBlock");
            item = BlockItem.INCREASE_PADDLE_SIZE;
            margin += 3;
        }
        else if (r <= .07)
        {
            GD.Print("GenearatedDecreaseSizeBlock");
            item = BlockItem.DECREASE_PADDLE_SIZE;
            margin += 1;
        }
        else
        {
            margin += 2;
        }
        text.RegionRect = new Rect2(new Vector2(16 + (BlockWidth * margin), 0), 15, 7);
    }
}

public enum BlockColor
{
    Yellow,
    Green,
    Torquise,
    Orange
}

public enum BlockItem
{
    NONE,
    EXTRA_BALL,
    INCREASE_PADDLE_SIZE,
    DECREASE_PADDLE_SIZE
}
