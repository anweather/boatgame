using System;
using System.Collections.Generic;

// The water that comes into an old island's lakes (#1770): a lake that only gives would run dry. On the ground as it is left, every place's water is led down (LowestFirst from the sea), and into each lake the way that brings the most is followed up its valley to where it rises. Metres in double, only + - x / and roots.
public sealed class OldInlets
{
    public const double Rises = 500.0, Shortest = 24.0, Trickle = 0.0005;

    public readonly List<List<(int x, int y, double water)>> lines = new();
    readonly double[] stands, water;
    readonly int[] into, order;
    readonly int wide;
    readonly double cell;

    public OldInlets(double[] stands, int wide, double cell, List<OldLakes.Lake> lakes)
    {
        (this.stands, this.wide, this.cell) = (stands, wide, cell);
        if (lakes.Count == 0) return;
        (water, into, order) = (new double[stands.Length], new int[stands.Length], new int[stands.Length]);
        Led(Drained());
        foreach (var lake in lakes) Into(lake);
    }

    int Drained()
    {
        int n = stands.Length, reached = 0;
        var level = new double[n];
        var done = new bool[n];
        var open = new LowestFirst(n);
        for (int c = 0; c < n; c++)
        {
            int x = c % wide, y = c / wide;
            into[c] = -1;
            if (stands[c] > 0.0 && x > 0 && y > 0 && x < wide - 1 && y < wide - 1) continue;
            (done[c], level[c]) = (true, stands[c]);
            open.Push(Math.Floor(level[c] * 1000.0), c);
        }
        while (open.Count > 0)
        {
            int c = open.Pop();
            order[reached++] = c;
            Round(c, level, done, open);
        }
        return reached;
    }

    void Round(int c, double[] level, bool[] done, LowestFirst open)
    {
        int x = c % wide, y = c / wide;
        double steepest = 0.0;
        for (int k = 0; k < 9; k++)
        {
            int i = x + k % 3 - 1, j = y + k / 3 - 1, o = j * wide + i;
            if (k == 4 || i < 0 || j < 0 || i >= wide || j >= wide) continue;
            double falls = (level[c] - level[o]) / (k % 2 == 0 ? 1.4142135623730951 : 1.0);
            if (into[c] >= 0 && done[o] && falls > steepest) (steepest, into[c]) = (falls, o);
            if (done[o]) continue;
            (done[o], into[o], level[o]) = (true, c, Math.Max(stands[o], level[c] + Trickle));
            open.Push(Math.Floor(level[o] * 1000.0), o);
        }
    }

    void Led(int reached)
    {
        for (int r = reached - 1; r >= 0; r--)
        {
            int c = order[r];
            if (into[c] < 0) continue;
            water[c] += cell * cell;
            water[into[c]] += water[c];
        }
    }

    HashSet<int> Wet(int first, double surface)
    {
        var wet = new HashSet<int> { first };
        var line = new List<int> { first };
        for (int n = 0; n < line.Count; n++)
            for (int k = 1; k < 9; k += 2)
                if (line[n] + (k / 3 - 1) * wide + k % 3 - 1 is var o && o >= 0 && o < stands.Length && stands[o] > 0.0 && stands[o] < surface && wet.Add(o)) line.Add(o);
        return wet;
    }

    void Into(OldLakes.Lake lake)
    {
        int first = (int)Math.Floor(lake.y / cell + 0.5) * wide + (int)Math.Floor(lake.x / cell + 0.5), best = -1;
        if (stands[first] >= lake.surface) return;
        var wet = Wet(first, lake.surface);
        for (int r = 0; r < order.Length; r++)
            if (order[r] is var c && into[c] >= 0 && wet.Contains(into[c]) && !wet.Contains(c) && stands[c] > lake.surface && (best < 0 || water[c] > water[best])) best = c;
        if (best < 0) return;
        var line = new List<(int x, int y, double water)> { At(into[best]) };
        for (int c = best; c >= 0 && water[c] >= Rises; c = Main(c)) line.Add(At(c));
        if (line.Count * cell < Shortest) return;
        line.Reverse();
        lines.Add(line);
    }

    (int, int, double) At(int c) => (c % wide, c / wide, water[c]);

    int Main(int c)
    {
        int best = -1;
        for (int k = 0; k < 9; k++)
        {
            int o = c + (k / 3 - 1) * wide + k % 3 - 1;
            if (k != 4 && o >= 0 && o < into.Length && into[o] == c && (best < 0 || water[o] > water[best])) best = o;
        }
        return best;
    }
}
