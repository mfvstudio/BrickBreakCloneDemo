using System;
using Godot;

public partial class BlockHandler : Node2D
{
    [Signal]
    public delegate void BlockBreakEventHandler(BlockItem item, int blockCount);
    private PackedScene BlockScene;
    [Export]
    private Vector2 BlockScale = new Vector2(5, 5);
    private int CurrentBlocks;

    public override void _Ready()
    {
        BlockScene = GD.Load<PackedScene>("res://scenes/block.tscn");
        CurrentBlocks = 0;
        string lvl;
        switch (GetParent<Main>().Level)
        {
            case Levels.LEVEL_ONE:
                lvl = "levelOne";
                break;
            case Levels.LEVEL_TWO:
                lvl = "levelTwo";
                break;
            case Levels.LEVEL_THREE:
                lvl = "levelThree";
                break;
            default:
                throw new Exception("Level not set in BlockHandler");
        }
        GenerateLevel(lvl);
    }

    private void GenerateLevel(string lvl)
    {
        string layout = Utils.LoadLevel(lvl);
        string[] rows = layout.Split("\n");
        for (int i = 0; i < rows.Length; i++)
        {
            string row = rows[i];
            for (int j = 0; j < row.Length; j++)
            {
                Char c = row[j];
                if (c == '*')
                {
                    continue;
                }
                    BlockColor col;
                switch (c)
                {
                    case 'Y':
                        col = BlockColor.Yellow;
                        break;
                    case 'G':
                        col = BlockColor.Green;
                        break;
                    case 'T':
                        col = BlockColor.Torquise;
                        break;
                    default:
                        col = BlockColor.Orange;
                        break;
                }
                GenerateBlock(new Vector2(j, i), col);
            }
        }
    }

    private void GenerateBlock(Vector2 pos, BlockColor col)
    {
        CurrentBlocks++;
        Block b = BlockScene.Instantiate<Block>();
        AddChild(b);
        b.Scale = BlockScale;
        b.Position = new Vector2(pos.X * 5 * 16, pos.Y * 5 * 8);
        b.SetTexture(col);
    }


    public void NotifyBreak(BlockItem item)
    {
        CurrentBlocks--;
        EmitSignalBlockBreak(item, CurrentBlocks);
    }
}
