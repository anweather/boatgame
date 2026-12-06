using System;
using System.IO;
using System.Text.RegularExpressions;
using Chem;

// The valley isle's cells as the chemistry core's source (I26a, D41, D55): each cell of the isle's file made as the core's ground by its look, as the user ruled (RULINGS.md, "The valley isle's chemistry", 2026-12-05): Low, Mid and Field grass, High brush, Beach sand, Cliff stone, Road dirt, Lake, River and Sea water; versioned by the file's inputs, so a world made from another file is another world.
public sealed class ValleyCells : IChunkSource
{
    public readonly struct Ground
    {
        public readonly string terrain;
        public readonly int water;

        public Ground(string terrain, int water)
        {
            this.terrain = terrain;
            this.water = water;
        }
    }

    public const int StandingWater = 4;

    static readonly Ground[] ByLook = MakeByLook();

    static Ground[] MakeByLook()
    {
        var by = new Ground[Enum.GetValues(typeof(MadeLook)).Length];
        by[(int)MadeLook.Beach] = new Ground("sand", 0);
        by[(int)MadeLook.Low] = new Ground("grass", 0);
        by[(int)MadeLook.Mid] = new Ground("grass", 0);
        by[(int)MadeLook.Field] = new Ground("grass", 0);
        by[(int)MadeLook.High] = new Ground("brush", 0);
        by[(int)MadeLook.Cliff] = new Ground("stone", 0);
        by[(int)MadeLook.Road] = new Ground("dirt", 0);
        by[(int)MadeLook.Lake] = new Ground("pit", StandingWater);
        by[(int)MadeLook.River] = new Ground("river", StandingWater);
        by[(int)MadeLook.Sea] = new Ground("pit", StandingWater);
        return by;
    }

    public static Ground Of(MadeLook look) => ByLook[(int)look];

    public readonly IsleFileGround ground;

    public ValleyCells(IsleFileGround ground, string inputs)
    {
        this.ground = ground ?? throw new ArgumentNullException(nameof(ground));
        if (string.IsNullOrEmpty(inputs)) throw new ArgumentException("the isle's file names no inputs", nameof(inputs));
        Version = "valley-isle:" + inputs;
    }

    public static ValleyCells Read(string folder)
    {
        string header = File.ReadAllText(Path.Combine(folder, IsleFileGround.HeaderName));
        return new ValleyCells(IsleFileGround.Of(header, File.ReadAllBytes(Path.Combine(folder, IsleFileGround.RowsName))), InputsOf(header));
    }

    public static string InputsOf(string header)
    {
        var m = Regex.Match(header, "\"inputs\"\\s*:\\s*\"([^\"]*)\"");
        if (!m.Success) throw new FormatException("the island file's header names no inputs");
        return m.Groups[1].Value;
    }

    public string Version { get; }

    public int W => ground.w;

    public int H => ground.h;

    public void Make(int x, int y, Cell cell)
    {
        var made = x >= 0 && y >= 0 && x < W && y < H ? Of(ground.LookOf(x, y)) : Of(MadeLook.Sea);
        cell.T = made.terrain;
        cell.Water = made.water;
    }
}
