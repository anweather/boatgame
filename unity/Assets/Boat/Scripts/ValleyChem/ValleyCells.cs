using System;
using System.IO;
using System.Text.RegularExpressions;
using Chem;

// The valley isle's cells as the chemistry core's source (I26a, D41, D55): each cell of the isle's file made as the core's ground by its look, as the user ruled (RULINGS.md, "The valley isle's chemistry", 2026-12-05): Low, Mid and Field grass, High brush, Beach sand, Cliff stone, Road dirt, Lake, River and Sea water; versioned by the file's inputs, so a world made from another file is another world. HourWetness is the isle's one number for the hour and the weather (#1621, GrassWater), added to every grass cell's wetness before it is read dry, plain or lush; 0 is the clear day's mean. Own is the same isle with an hour of its own.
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

    public const string Grass = "grass", DryGrass = "dry-grass", LushGrass = "lush-grass";
    public const int Whole = 65536, PatchCells = 15, TuftCells = 4, DryBelow = 25000, LushFrom = 41000;
    const int PatchSalt = 0x67726173, TuftSalt = 0x74756674, CellSalt = 0x63656c6c;

    public static bool IsGrass(string terrain) => terrain == Grass || terrain == DryGrass || terrain == LushGrass;

    public const string Brush = "brush";

    public static bool Burns(string terrain) => IsGrass(terrain) || terrain == Brush;

    public static int WetnessOfLook(MadeLook look) => look switch
    {
        MadeLook.Low => 5000,
        MadeLook.Field => -5000,
        _ => 0,
    };

    public readonly IsleFileGround ground;
    public readonly uint seed;

    public ValleyCells(IsleFileGround ground, string inputs, uint seed = ValleyChemistry.Seed)
    {
        this.ground = ground ?? throw new ArgumentNullException(nameof(ground));
        if (string.IsNullOrEmpty(inputs)) throw new ArgumentException("the isle's file names no inputs", nameof(inputs));
        this.seed = seed;
        Version = "valley-isle:" + inputs + ":grass-" + seed;
    }

    ValleyCells(ValleyCells of)
    {
        ground = of.ground;
        seed = of.seed;
        Version = of.Version;
    }

    public ValleyCells Own() => new ValleyCells(this);

    public int HourWetness { get; set; }

    public const string AsItStands = ":as-it-stands";

    public static ValleyCells Read(string folder, uint seed = ValleyChemistry.Seed, IMadeGround stands = null)
    {
        string header = File.ReadAllText(Path.Combine(folder, IsleFileGround.HeaderName));
        string coast = IsleFileGround.Coast ? ":coast" : "";
        if (OneGround.Of(stands) is { } one) return new ValleyCells(one, InputsOf(header) + coast + AsItStands, seed);
        return new ValleyCells(IsleFileGround.Of(header, File.ReadAllBytes(Path.Combine(folder, IsleFileGround.RowsName))).AsItLies(), InputsOf(header) + coast, seed);
    }

    public int Wetness(int x, int y) => (2 * Noise(PatchSalt, PatchCells, x, y) + Noise(TuftSalt, TuftCells, x, y) + (int)Corner(CellSalt, x, y)) / 4;

    int Noise(int salt, int span, int x, int y)
    {
        int gx = Math.DivRem(x, span, out int fx), gy = Math.DivRem(y, span, out int fy);
        long top = Corner(salt, gx, gy) * (span - fx) + Corner(salt, gx + 1, gy) * fx;
        long bottom = Corner(salt, gx, gy + 1) * (span - fx) + Corner(salt, gx + 1, gy + 1) * fx;
        return (int)((top * (span - fy) + bottom * fy) / (span * span));
    }

    long Corner(int salt, int gx, int gy) => WorldHash.Hash4(unchecked((int)seed), salt, gx, gy) & (Whole - 1);

    public string GrassAt(MadeLook look, int x, int y)
    {
        int wet = Wetness(x, y) + WetnessOfLook(look) + HourWetness;
        return wet < DryBelow ? DryGrass : wet >= LushFrom ? LushGrass : Grass;
    }

    public Ground At(int x, int y)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return Of(MadeLook.Sea);
        var look = ground.LookOf(x, y);
        var made = Of(look);
        return made.terrain == Grass ? new Ground(GrassAt(look, x, y), made.water) : made;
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
        var made = At(x, y);
        cell.T = made.terrain;
        cell.Water = made.water;
    }
}
