using System;
using System.Collections.Generic;

// The lakes an old island keeps (#1770), each with its reason in the ground: where a bar of hard rock crosses a valley, where a slide came down and dammed one, and in the hollow scooped out under the summit. It shapes the ground alone, a hollow with one low place in its lip; the water in it is the hill lakes' (HillWater), and so is the stream that leaves over the lip. Metres in double, only + - x / and roots.
public sealed class OldLakes
{
    public enum Why
    {
        Bar,
        Slide,
        Hollow,
    }

    public struct Lake
    {
        public Why why;
        public double x, y, surface, area;
    }

    public const double LeastArea = 2900.0, LeastShare = 0.0025, MostShare = 0.03, OverTheSea = 5.0, WidestDam = 84.0, Crest = 1.7, Deep = 1.7, Apart = 170.0, SecondFrom = 520000.0, ThirdFrom = 1700000.0, SteepestBed = 0.17, OutletHalf = 5.0, Bends = 16.0, Bows = 170.0, BowlBends = 34.0, BowlSteep = 0.75, HollowFrom = 0.42, HollowSteepest = 0.34;
    static readonly double[] Heights = { 3.0, 4.5, 6.0, 8.0, 10.0 };

    public readonly List<Lake> lakes = new();
    readonly double[] h;
    readonly int[] holds;
    readonly int wide, seed;
    readonly double cell, land, top;
    readonly StreamBeds beds;
    readonly int[] seen;
    int look;

    public OldLakes(double[] h, int[] holds, int wide, double cell, StreamBeds beds, int seed)
    {
        (this.h, this.holds, this.wide, this.cell, this.beds, this.seed) = (h, holds, wide, cell, beds, seed);
        seen = new int[h.Length];
        foreach (double g in h)
        {
            if (g > 0.0) land += cell * cell;
            top = Math.Max(top, g);
        }
        int most = land > ThirdFrom ? 3 : land > SecondFrom ? 2 : 1;
        bool hollowFirst = Seeded.Plan(seed, 1780) < 0.35f;
        if (hollowFirst) Hollow();
        while (lakes.Count < most && Dam()) { }
        if (!hollowFirst && lakes.Count < most) Hollow();
    }

    double Least => Math.Max(LeastArea, land * LeastShare);

    bool Clear(double x, double y)
    {
        foreach (var l in lakes)
            if ((l.x - x) * (l.x - x) + (l.y - y) * (l.y - y) < Apart * Apart) return false;
        return true;
    }

    int At(double x, double y) => (int)Math.Floor(y / cell + 0.5) * wide + (int)Math.Floor(x / cell + 0.5);

    bool Inside(double x, double y) => x > cell * 3.0 && y > cell * 3.0 && x < (wide - 4) * cell && y < (wide - 4) * cell;

    struct Found
    {
        public StreamBed on;
        public int k;
        public double x, y, wayX, wayY, surface, left, right, score;
        public List<int> wet;
    }

    bool Dam()
    {
        var best = new Found { score = 0.0 };
        foreach (var b in beds.all)
            for (int k = 24; k < b.many - 14; k += 5) Across(b, k, ref best);
        if (best.wet == null) return false;
        Raise(best);
        return true;
    }

    void Across(StreamBed b, int k, ref Found best)
    {
        if (b.slope[k] / 256.0 > SteepestBed || b.water[k] < Least * 2.5) return;
        double x = b.x[k] / 256.0, y = b.y[k] / 256.0, bed = (b.bed[k] + (double)b.bank[k]) / OldLand.Metre;
        if (bed < OverTheSea || !Inside(x, y) || !Clear(x, y)) return;
        double wx = b.x[k + 4] - (double)b.x[k - 4], wy = b.y[k + 4] - (double)b.y[k - 4], way = Math.Max(1.0, Math.Sqrt(wx * wx + wy * wy));
        foreach (double tall in Heights)
        {
            var f = new Found { on = b, k = k, x = x, y = y, wayX = wx / way, wayY = wy / way, surface = bed + tall };
            if (!Shut(ref f)) continue;
            f.wet = Flooded(f);
            double area = (f.wet?.Count ?? 0) * cell * cell;
            if (area < Least) continue;
            f.score = Math.Min(area, Least * 3.0) / ((f.left + f.right + 12.0) * (tall + 2.0)) * (0.8 + 0.4 * Seeded.Grain(seed + 91, k, (int)b.water[k]));
            if (f.score > best.score) best = f;
        }
    }

    bool Shut(ref Found f)
    {
        (f.left, f.right) = (Side(f, 1.0), Side(f, -1.0));
        return f.left > 0.0 && f.right > 0.0;
    }

    double Side(Found f, double side)
    {
        for (double d = cell; d <= WidestDam; d += cell)
        {
            double x = f.x - f.wayY * d * side, y = f.y + f.wayX * d * side;
            if (!Inside(x, y)) return 0.0;
            int c = At(x, y);
            if (holds[c] < 200) return 0.0;
            if (h[c] >= f.surface + 0.8) return d;
        }
        return 0.0;
    }

    List<int> Flooded(Found f)
    {
        look++;
        int from = At(f.on.x[f.k - 5] / 256.0, f.on.y[f.k - 5] / 256.0), most = (int)(land * MostShare / (cell * cell));
        if (h[from] >= f.surface) return null;
        var wet = new List<int> { from };
        seen[from] = look;
        for (int n = 0; n < wet.Count; n++)
        {
            int c = wet[n], i = c % wide, j = c / wide;
            if (wet.Count > most || holds[c] < 230 || i < 2 || j < 2 || i > wide - 3 || j > wide - 3) return null;
            for (int q = 0; q < 4; q++)
            {
                int o = q == 0 ? c + 1 : q == 1 ? c - 1 : q == 2 ? c + wide : c - wide;
                if (seen[o] == look || h[o] >= f.surface) continue;
                double dx = o % wide * cell - f.x, dy = o / wide * cell - f.y, along = dx * f.wayX + dy * f.wayY, across = -dx * f.wayY + dy * f.wayX;
                bool barred = along > -cell && across < f.left + cell && across > -f.right - cell;
                if (barred) continue;
                if (along > 3.0 * cell) return null;
                seen[o] = look;
                wet.Add(o);
            }
        }
        return wet;
    }

    void Raise(Found f)
    {
        double sides = Math.Min(Steep(f, 1.0), Steep(f, -1.0));
        bool slide = sides > 0.3 && Seeded.Plan(seed, 1781 + lakes.Count) < 0.5f;
        double thick = slide ? 19.0 : 9.0, falls = slide ? 0.3 : 0.42, reach = thick + (Crest + 11.0) / falls;
        foreach (int c in Inner(f.wet)) if (h[c] > f.surface - Deep) h[c] = f.surface - Deep;
        int i0 = Math.Max(2, (int)((f.x - WidestDam - reach) / cell)), i1 = Math.Min(wide - 3, (int)((f.x + WidestDam + reach) / cell)), j0 = Math.Max(2, (int)((f.y - WidestDam - reach) / cell)), j1 = Math.Min(wide - 3, (int)((f.y + WidestDam + reach) / cell));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                double dx = i * cell - f.x, dy = j * cell - f.y, along = dx * f.wayX + dy * f.wayY, across = -dx * f.wayY + dy * f.wayX;
                along += across * across / Bows + Bends * (PlainSums.Patch(seed + 95, across / 24.0, 0.5) - 0.5) * PlainSums.Edge(OutletHalf + 2.0, OutletHalf + 14.0, Math.Abs(across));
                if (across > f.left + 9.0 || across < -f.right - 9.0 || along < -cell * 1.5 - (slide ? 0.0 : 6.0) || along > reach) continue;
                double lumps = PlainSums.Patch(seed + 97, i * cell / (slide ? 13.0 : 9.0), j * cell / (slide ? 13.0 : 9.0)), crest = f.surface + 0.7 + Crest * 2.0 * lumps * PlainSums.Edge(OutletHalf + 3.0, OutletHalf + 16.0, Math.Abs(across));
                if (Math.Abs(across) < OutletHalf + 1.0 && along < thick + cell) crest = f.surface;
                double to = along < 0.0 ? crest + along * 0.6 : along < thick ? crest : crest - (along - thick) * falls * (0.75 + 0.5 * lumps);
                int c = j * wide + i;
                if (h[c] < to) h[c] = to;
                else if (along >= 0.0 && Math.Abs(across) < OutletHalf + 1.0 && along < thick) h[c] = Math.Min(h[c], f.surface);
            }
        lakes.Add(new Lake { why = slide ? Why.Slide : Why.Bar, x = f.on.x[f.k - 5] / 256.0, y = f.on.y[f.k - 5] / 256.0, surface = f.surface, area = f.wet.Count * cell * cell });
    }

    List<int> Inner(List<int> wet)
    {
        var inner = new List<int>();
        foreach (int c in wet)
            if (seen[c - 1] == seen[c] && seen[c + 1] == seen[c] && seen[c - wide] == seen[c] && seen[c + wide] == seen[c]) inner.Add(c);
        return inner;
    }

    double Steep(Found f, double side)
    {
        double d = side > 0.0 ? f.left : f.right, x = f.x - f.wayY * (d + 30.0) * side, y = f.y + f.wayX * (d + 30.0) * side;
        return Inside(x, y) ? (h[At(x, y)] - f.surface) / 30.0 : 0.0;
    }

    struct Scoop
    {
        public double x, y, falls, wayX, wayY, radius;
    }

    void Hollow()
    {
        double radius = Math.Max(33.0, Math.Sqrt(Least / PlainSums.Half) * 1.12), best = 0.0;
        if (radius > 70.0) return;
        int off = (int)Math.Floor(radius / cell + 0.5);
        var at = new Scoop { radius = radius };
        for (int j = off * 2 + 2; j < wide - off * 2 - 2; j += 2)
            for (int i = off * 2 + 2; i < wide - off * 2 - 2; i += 2)
            {
                int c = j * wide + i;
                if (h[c] < top * HollowFrom || h[c] < 14.0 || holds[c] < 256) continue;
                double e = h[c + off], w = h[c - off], n = h[c + off * wide], s = h[c - off * wide], dx = (e - w) / (2.0 * off * cell), dy = (n - s) / (2.0 * off * cell), falls = Math.Sqrt(dx * dx + dy * dy);
                if (falls > HollowSteepest || falls < 0.02) continue;
                double round = (e + w + n + s) / 4.0 - h[c], x = i * cell, y = j * cell, ux = dx / falls, uy = dy / falls;
                int up = At(x + ux * radius * 2.0, y + uy * radius * 2.0);
                double wall = h[up] - h[c];
                if (wall < 4.0 || !Clear(x, y) || !Worn(c, (int)Math.Ceiling(radius * 1.7 / cell))) continue;
                double good = 1.0 + round * 0.12 + Math.Min(wall, 40.0) * 0.03 - falls * 4.0;
                if (good <= best) continue;
                best = good;
                (at.x, at.y, at.falls, at.wayX, at.wayY) = (x, y, falls, ux, uy);
            }
        if (best > 0.0) Dig(at);
    }

    bool Worn(int c, int off)
    {
        for (int k = 0; k < 9; k++)
            if (h[c] > 0.0 && holds[c + (k % 3 - 1) * off + (k / 3 - 1) * off * wide] < 256) return false;
        return true;
    }

    static double Bowl(double off) => off * 0.12 + (off < BowlBends ? off * off / (2.0 * BowlBends) : off - BowlBends * 0.5) * BowlSteep;

    void Dig(Scoop at)
    {
        double radius = at.radius;
        double surface = h[At(at.x - at.wayX * radius, at.y - at.wayY * radius)] + 0.8, rim = radius + 7.0, outside = rim + (radius * at.falls * 0.6 + 4.0) / 0.55;
        int span = (int)Math.Ceiling(outside / cell);
        int ci = (int)Math.Floor(at.x / cell + 0.5), cj = (int)Math.Floor(at.y / cell + 0.5);
        for (int j = Math.Max(1, cj - span); j <= Math.Min(wide - 2, cj + span); j++)
            for (int i = Math.Max(1, ci - span); i <= Math.Min(wide - 2, ci + span); i++)
            {
                double dx = i * cell - at.x, dy = j * cell - at.y, u = i * cell * 0.8 + j * cell * 0.6, v = j * cell * 0.8 - i * cell * 0.6, ragged = 0.8 + 0.3 * PlainSums.Patch(seed + 103, u / 37.0, v / 37.0) + 0.1 * PlainSums.Patch(seed + 104, v / 17.0, u / 17.0), long1 = (dx * at.wayX + dy * at.wayY) * 1.18, wide1 = (-dx * at.wayY + dy * at.wayX) / 1.18, d = Math.Sqrt(long1 * long1 + wide1 * wide1) / ragged, down = -(dx * at.wayX + dy * at.wayY), side = Math.Abs(-dx * at.wayY + dy * at.wayX);
                int c = j * wide + i;
                if (holds[c] < 200) continue;
                double bed = d < radius - cell ? surface - 4.2 * (1.0 - d * d / (radius * radius)) - 0.5 : surface - 0.2;
                if (d < radius) h[c] = Math.Min(h[c], bed);
                if (d < radius) continue;
                double lip = surface + 0.5 + 1.6 * PlainSums.Patch(seed + 107, i * cell / 11.0, j * cell / 11.0), to = d < rim ? lip : lip - (d - rim) * 0.55;
                if (down > 0.0 && side < OutletHalf) to = d < rim + cell ? surface : surface - (d - rim - cell) * 0.55;
                if (h[c] < to) h[c] = to;
                else h[c] = Math.Min(h[c], surface + Bowl(d - radius));
            }
        lakes.Add(new Lake { why = Why.Hollow, x = at.x, y = at.y, surface = surface, area = PlainSums.Half * radius * radius });
    }
}
