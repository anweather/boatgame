using System;
using System.Collections.Generic;
using Chem;
using CellWorld = Chem.World;

// The trial of #1426: before each tick, beside the valley's Blow and Throw, each grass or brush cell just above a burning cell is owed an upslope share, counted in thousandths with no draw (D23), rising with how steeply it rises over the burning cell (Gain times its rise over run to the power Bend) and with how readily it catches (its catch over plain grass's, so dry patches run and lush ones hold, and the front stays ragged); a cell whose share reaches a thousand is lit. Nothing slows a fire going down: the core's own spread is the same every way.
public sealed class SlopeTrial
{
    public const int Thousand = 1000;
    public const double Bend = 1.0, GrassCatch = 0.35;

    readonly CellWorld world;
    readonly Func<int, int, float> heightOf;
    readonly float cellMetres;
    public double Gain;
    readonly Dictionary<long, int> owed = new();
    readonly List<(int x, int y)> burning = new();

    public int Lit { get; private set; }

    public SlopeTrial(CellWorld world, Func<int, int, float> heightOf, float cellMetres, double gain)
    {
        this.world = world;
        this.heightOf = heightOf;
        this.cellMetres = cellMetres;
        Gain = gain;
    }

    public static int Share(double gain, double rise) => rise <= 0 ? 0 : Math.Min(Thousand, (int)Math.Round(gain * Math.Pow(rise, Bend)));

    public static double RiseOf(double degrees) => Math.Tan(degrees * Math.PI / 180.0);

    static readonly int[] Dx = { 0, 1, 0, -1 }, Dy = { -1, 0, 1, 0 };

    public void BeforeTick()
    {
        if (Gain <= 0) return;
        burning.Clear();
        foreach (var (cx, cy) in world.ActiveChunks)
        {
            var all = world.ChunkCells(cx, cy);
            for (int i = 0; i < all.Length; i++)
                if (all[i].Fire > 0) burning.Add(((cx << Chunks.Shift) + (i & Chunks.Mask), (cy << Chunks.Shift) + (i >> Chunks.Shift)));
        }
        foreach (var (x, y) in burning)
        {
            float h = heightOf(x, y);
            for (int d = 0; d < 4; d++)
            {
                int nx = x + Dx[d], ny = y + Dy[d];
                if (!world.IsActiveAt(nx, ny)) continue;
                var n = world.At(nx, ny);
                if (n.Fire > 0 || !Burns(n.T)) continue;
                int share = (int)Math.Round(Share(Gain, (heightOf(nx, ny) - h) / cellMetres) * world.Flammability(n) / GrassCatch);
                if (share <= 0) continue;
                long key = ((long)ny << 32) | (uint)nx;
                owed.TryGetValue(key, out int have);
                have += share;
                if (have >= Thousand)
                {
                    have -= Thousand;
                    world.Apply(nx, ny, "fire", 1, -1, false);
                    if (world.At(nx, ny).Fire > 0) Lit++;
                }
                owed[key] = have;
            }
        }
    }

    public static bool Burns(string t) => ValleyCells.IsGrass(t) || t == "brush";
}
