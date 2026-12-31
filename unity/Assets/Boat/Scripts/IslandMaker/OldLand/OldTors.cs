using System;
using System.Collections.Generic;

// Where the rock breaks through an old island's tops (#1770): water and wind have carried off what lay round the hardest of it, so low crags stand on the crests and shoulders, in two steps and a little apart, never on the highest place itself nor where a lake lies. Their walls are steep enough to be the island's own cliff, so they are drawn as its rock. Metres in double, only + - x / and roots.
public sealed class OldTors
{
    public struct Tor
    {
        public double x, y, wayX, wayY, along, across, tall;

        public double Reach => Math.Max(along, across) * 1.35;
    }

    public const double HighFrom = 0.52, ClearOfTop = 11.0, Apart = 25.0, StandsOut = 0.22, FlatTo = 0.5, SecondStep = 0.48, FirstStep = 0.55, ShareOfHill = 0.09, LowestHill = 12.0;
    public const int Most = 9, MostOnAGreat = 34, Ring = 5;

    public readonly List<Tor> tors = new();

    public OldTors(double[] h, int[] holds, int wide, double cell, int seed, bool great, List<OldLakes.Lake> lakes, double tallest)
    {
        double top = 0.0;
        int at = 0;
        for (int c = 0; c < h.Length; c++)
            if (h[c] > top) (top, at) = (h[c], c);
        if (top < LowestHill || tallest <= 0.0) return;
        int ring = Math.Max(2, (int)Math.Floor(Ring * 4.0 / cell + 0.5));
        var found = new List<(double good, int c)>();
        for (int j = ring + 1; j < wide - ring - 1; j++)
            for (int i = ring + 1; i < wide - ring - 1; i++)
            {
                int c = j * wide + i;
                if (h[c] < top * (great ? 0.42 : HighFrom) || holds[c] < 256) continue;
                double round = (h[c + ring] + h[c - ring] + h[c + ring * wide] + h[c - ring * wide] + h[c + ring + ring * wide] + h[c - ring + ring * wide] + h[c + ring - ring * wide] + h[c - ring - ring * wide]) / 8.0, over = h[c] - round;
                if (over < StandsOut) continue;
                found.Add((over * (0.5 + Seeded.Grain(seed + 61, i, j)) + 5.0 * h[c] / top, c));
            }
        found.Sort((a, b) => a.good != b.good ? b.good.CompareTo(a.good) : a.c.CompareTo(b.c));
        foreach (var (_, c) in found)
        {
            if (tors.Count >= (great ? MostOnAGreat : Most)) break;
            int k = tors.Count;
            double x = (c % wide + Seeded.Grain(seed + 62, c, 1) - 0.5) * cell, y = (c / wide + Seeded.Grain(seed + 62, c, 2) - 0.5) * cell, size = Seeded.Grain(seed + 62, c, 3);
            if (Near(at % wide * cell, at / wide * cell, x, y, ClearOfTop + 4.0 * size) || tors.Exists(t => Near(t.x, t.y, x, y, Apart)) || lakes.Exists(l => Near(l.x, l.y, x, y, 60.0 + Math.Sqrt(l.area)))) continue;
            double dx = h[c + 1] - h[c - 1], dy = h[c + wide] - h[c - wide], falls = Math.Sqrt(dx * dx + dy * dy);
            if (falls < 1e-6) (dx, dy, falls) = (1.0, 0.0, 1.0);
            tors.Add(new Tor { x = x, y = y, wayX = -dy / falls, wayY = dx / falls, along = 5.0 + 6.0 * size, across = 3.4 + 2.6 * Seeded.Grain(seed + 62, c, 4), tall = Math.Min(top * ShareOfHill, tallest) * (0.55 + 0.45 * size) });
        }
    }

    static bool Near(double ax, double ay, double x, double y, double within) => (ax - x) * (ax - x) + (ay - y) * (ay - y) < within * within;

    public static double Over(Tor t, int seed, double x, double y)
    {
        double dx = x - t.x, dy = y - t.y, a = (dx * t.wayX + dy * t.wayY) / t.along, b = (dy * t.wayX - dx * t.wayY) / t.across, off = Math.Sqrt(a * a + b * b) * (0.8 + 0.45 * PlainSums.Patch(seed + 63, x / 4.2, y / 4.2));
        if (off >= 1.0) return 0.0;
        return t.tall * (FirstStep * (1.0 - PlainSums.Edge(0.74, 1.0, off)) + SecondStep * (1.0 - PlainSums.Edge(FlatTo - 0.12, FlatTo + 0.14, off - 0.12 * a)));
    }
}
