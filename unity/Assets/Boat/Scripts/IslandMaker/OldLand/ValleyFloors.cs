using System;
using System.Collections.Generic;

// The floors an old island's streams have made (#1770): where a stream runs gently its valley is flat to either side, wider the more water comes down, and bends up into its sides with no edge: a place lies as low as the lowest of the floors near it would have it, so that no step is left where two of them meet or a stream bends; and where a steep brook comes out on gentle ground it has laid a fan. Heights are metres in double and the sums only + - x / and roots, the same everywhere.
public sealed class ValleyFloors
{
    public const double Gentlest = 0.05, Steepest = 0.15, FloorLeast = 5.0, FloorPerRoot = 0.062, FloorMost = 78.0, FloorFrom = 7.0, FloorWhole = 14.0, DigsMost = 22.0, Bends = 46.0, Wall = 0.8, Rises = 0.02, FillsMost = 1.6;
    public const double FanSteep = 0.15, FanGentle = 0.1, FanLeast = 34.0, FanPerRoot = 0.09, FanTall = 3.4, FanApart = 90.0;
    public const int FanLooks = 18;

    readonly double[] h;
    readonly int wide;
    readonly double cell;
    readonly StreamBeds beds;
    readonly int seed;
    double[] least, level, within;

    public ValleyFloors(double[] h, int wide, double cell, StreamBeds beds, int seed)
    {
        (this.h, this.wide, this.cell, this.beds, this.seed) = (h, wide, cell, beds, seed);
        Fans();
        Floors();
    }

    public static double Half(double water, double slope)
    {
        double gentle = Math.Max(0.0, Math.Min(1.0, (Steepest - slope) / (Steepest - Gentlest)));
        return gentle * Math.Min(FloorMost, FloorLeast + FloorPerRoot * Math.Sqrt(water));
    }

    void Floors()
    {
        (least, level, within) = ((double[])h.Clone(), new double[h.Length], new double[h.Length]);
        for (int c = 0; c < h.Length; c++) (level[c], within[c]) = (double.MaxValue, double.MaxValue);
        foreach (var b in beds.all)
            for (int k = 0; k < b.many; k += 2) Lies(b, k);
        for (int c = 0; c < h.Length; c++)
        {
            if (least[c] < h[c]) h[c] = least[c];
            else if (within[c] < 1.0) h[c] += Math.Min(level[c] - h[c], FillsMost) * (1.0 - PlainSums.Edge(0.5, 1.0, within[c]));
        }
    }

    void Lies(StreamBed b, int k)
    {
        double half = Half(b.water[k], b.slope[k] / 256.0), banks = (b.bed[k] + (double)b.bank[k]) / OldLand.Metre, reach = Reach(half), whole = PlainSums.Edge(FloorFrom, FloorWhole, half);
        if (half < FloorFrom) return;
        Near(b.x[k] / 256.0, b.y[k] / 256.0, reach, (c, d) =>
        {
            double floor = half * (0.72 + 0.56 * PlainSums.Patch(seed + 71, c % wide * cell / 34.0, c / wide * cell / 34.0)), to = banks + Profile(d, floor);
            level[c] = Math.Min(level[c], to);
            within[c] = Math.Min(within[c], d / floor);
            double over = h[c] - to;
            if (over > 0.0) least[c] = Math.Min(least[c], h[c] - over * DigsMost / (DigsMost + over) * whole * (1.0 - PlainSums.Edge(reach * 0.4, reach, d)));
        });
    }

    static double Reach(double half) => half * 2.2 + 44.0;

    static double Profile(double d, double floor)
    {
        double past = Math.Max(0.0, d - floor), bent = Math.Min(past, Bends);
        return Rises * d + bent * bent * Wall / (2.0 * Bends) + (past - bent) * Wall;
    }

    void Near(double x, double y, double reach, Action<int, double> take)
    {
        int i0 = Math.Max(0, (int)Math.Ceiling((x - reach) / cell)), i1 = Math.Min(wide - 1, (int)Math.Floor((x + reach) / cell)), j0 = Math.Max(0, (int)Math.Ceiling((y - reach) / cell)), j1 = Math.Min(wide - 1, (int)Math.Floor((y + reach) / cell));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                double dx = i * cell - x, dy = j * cell - y, d = dx * dx + dy * dy;
                if (d <= reach * reach) take(j * wide + i, Math.Sqrt(d));
            }
    }

    void Fans()
    {
        var laid = new List<(double x, double y)>();
        foreach (var b in beds.all)
            for (int k = FanLooks; k < b.many - FanLooks; k += 3)
            {
                double before = (b.bed[k - FanLooks] - (double)b.bed[k]) / OldLand.Metre / (FanLooks * 2.0), after = (b.bed[k] - (double)b.bed[k + FanLooks]) / OldLand.Metre / (FanLooks * 2.0);
                if (before < FanSteep || after > FanGentle) continue;
                double x = b.x[k] / 256.0, y = b.y[k] / 256.0, ax = b.x[k + FanLooks] / 256.0 - x, ay = b.y[k + FanLooks] / 256.0 - y, way = Math.Max(1.0, Math.Sqrt(ax * ax + ay * ay));
                if (laid.Exists(f => (f.x - x) * (f.x - x) + (f.y - y) * (f.y - y) < FanApart * FanApart)) continue;
                laid.Add((x, y));
                double reach = FanLeast + FanPerRoot * Math.Sqrt(b.water[k]);
                Near(x, y, reach, (c, d) =>
                {
                    double along = ((c % wide * cell - x) * ax + (c / wide * cell - y) * ay) / way;
                    double open = PlainSums.Edge(0.25, 0.75, d > cell ? along / d : 1.0), far = 1.0 - d / reach;
                    h[c] += FanTall * open * far * PlainSums.Edge(0.0, 0.25, d / reach);
                });
                k += FanLooks;
            }
    }
}
