using System;
using System.Collections.Generic;

// The floors an old island's streams have made (#1770): where a stream runs gently its valley is flat to either side, wider the more water comes down, with a terrace or two standing a man's height and more over it, the floors it had before it cut deeper; and where a steep brook comes out on gentle ground it has laid a fan. Heights are metres in double and the sums only + - x / and roots, the same everywhere.
public sealed class ValleyFloors
{
    public const double Gentlest = 0.05, Steepest = 0.15, FloorLeast = 5.0, FloorPerRoot = 0.062, FloorMost = 78.0, FloorFrom = 7.0, Riser = 5.0, Step = 2.6, Tread = 0.8, Wall = 0.8, Rises = 0.012, FillsMost = 1.6;
    public const double FanSteep = 0.15, FanGentle = 0.1, FanLeast = 34.0, FanPerRoot = 0.09, FanTall = 3.4, FanApart = 90.0;
    public const int FanLooks = 18;

    readonly double[] h;
    readonly int wide;
    readonly double cell;
    readonly StreamBeds beds;
    readonly int seed;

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
        var off = new double[h.Length];
        var by = new int[h.Length];
        for (int c = 0; c < off.Length; c++) (off[c], by[c]) = (double.MaxValue, -1);
        for (int s = 0; s < beds.all.Count; s++)
            for (int k = 0; k < beds.all[s].many; k += 2) Nearest(beds.all[s], k, s * 65536 + k, off, by);
        for (int c = 0; c < h.Length; c++)
        {
            if (by[c] < 0) continue;
            var b = beds.all[by[c] >> 16];
            int k = by[c] & 65535;
            double half = Half(b.water[k], b.slope[k] / 256.0), d = off[c] * half, reach = Reach(half);
            if (d <= b.half[k] / 256.0 + cell) continue;
            double level = (b.bed[k] + (double)b.bank[k]) / OldLand.Metre, ragged = half * (0.72 + 0.56 * PlainSums.Patch(seed + 71, c % wide * cell / 34.0, c / wide * cell / 34.0)), to = level + Profile(d, ragged);
            if (h[c] > to) h[c] -= (h[c] - to) * (1.0 - PlainSums.Edge(reach * 0.65, reach, d));
            else if (d < ragged) h[c] = Math.Min(to, h[c] + FillsMost);
        }
    }

    void Nearest(StreamBed b, int k, int named, double[] off, int[] by)
    {
        double half = Half(b.water[k], b.slope[k] / 256.0);
        if (half < FloorFrom) return;
        Near(b.x[k] / 256.0, b.y[k] / 256.0, Reach(half), (c, d) =>
        {
            if (d / half >= off[c]) return;
            off[c] = d / half;
            by[c] = named;
        });
    }

    static double Reach(double half) => half * (1.3 + 2.0 * Tread) + 26.0;

    static double Profile(double d, double floor)
    {
        double up = Rises * d, first = floor, second = first + Riser + floor * Tread, third = second + Riser + floor * Tread * 0.6;
        up += Step * PlainSums.Edge(first, first + Riser, d);
        if (floor > 14.0) up += Step * PlainSums.Edge(second, second + Riser, d);
        double from = floor > 14.0 ? third : second;
        return up + Math.Max(0.0, d - from) * Wall;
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
