using System;
using System.Collections.Generic;

// No water stands on an old island but in its own lakes (#1770): the shore's wall is held while the ground behind it is worn, and what is left hollow there would be a lake with no reason. A shallow hollow is filled to its lip, as silt fills it; through the lip of a deep one the water has cut a way out, a notch down to the sea or to lower ground, a little valley where the wall is broken. Metres in double, only + - x / and roots.
public sealed class OldOutlets
{
    const double Trickle = 0.004, Shallow = 3.5, Still = 0.05, Side = 0.62, Half = 5.0, Falls = 0.006;
    const int Rounds = 3;

    public readonly double[] stands;
    readonly int wide;
    readonly double cell;
    readonly double[] level;
    readonly int[] from;
    readonly bool[] lake;

    public OldOutlets(double[] stands, int wide, double cell, List<OldLakes.Lake> lakes)
    {
        (this.stands, this.wide, this.cell) = (stands, wide, cell);
        (level, from, lake) = (new double[stands.Length], new int[stands.Length], new bool[stands.Length]);
        Flood();
        foreach (var l in lakes) Kept(l);
        for (int round = 0; round < Rounds && Cut(); round++) Flood();
        for (int c = 0; c < stands.Length; c++)
            if (!lake[c] && stands[c] > 0.0) stands[c] = Math.Max(stands[c], level[c]);
    }

    void Flood()
    {
        int n = stands.Length;
        var done = new bool[n];
        var open = new LowestFirst(n);
        for (int c = 0; c < n; c++)
        {
            int x = c % wide, y = c / wide;
            from[c] = -1;
            if (stands[c] > 0.0 && x > 0 && y > 0 && x < wide - 1 && y < wide - 1) continue;
            (done[c], level[c]) = (true, stands[c]);
            open.Push(Math.Floor(level[c] * 1000.0), c);
        }
        while (open.Count > 0)
        {
            int c = open.Pop(), x = c % wide, y = c / wide;
            for (int k = 0; k < 9; k++)
            {
                int i = x + k % 3 - 1, j = y + k / 3 - 1, o = j * wide + i;
                if (i < 0 || j < 0 || i >= wide || j >= wide || done[o]) continue;
                (done[o], from[o]) = (true, c);
                level[o] = Math.Max(stands[o], level[c] + Trickle);
                open.Push(Math.Floor(level[o] * 1000.0), o);
            }
        }
    }

    List<int> Hollow(int first, bool[] seen)
    {
        var line = new List<int> { first };
        seen[first] = true;
        for (int k = 0; k < line.Count; k++)
            for (int q = 0; q < 4; q++)
            {
                int o = line[k] + (q == 0 ? 1 : q == 1 ? -1 : q == 2 ? wide : -wide);
                if (o < 0 || o >= seen.Length || seen[o] || stands[o] <= 0.0 || level[o] <= stands[o] + Still) continue;
                seen[o] = true;
                line.Add(o);
            }
        return line;
    }

    void Kept(OldLakes.Lake l)
    {
        int first = (int)Math.Floor(l.y / cell + 0.5) * wide + (int)Math.Floor(l.x / cell + 0.5);
        if (level[first] > stands[first] + Still && !lake[first]) Hollow(first, lake);
    }

    bool Cut()
    {
        var seen = (bool[])lake.Clone();
        bool any = false;
        for (int c = 0; c < stands.Length; c++)
        {
            if (seen[c] || stands[c] <= 0.0 || level[c] <= stands[c] + Still) continue;
            var hollow = Hollow(c, seen);
            int deep = c;
            foreach (int h in hollow)
                if (level[h] - stands[h] > level[deep] - stands[deep]) deep = h;
            if (level[deep] - stands[deep] <= Shallow) continue;
            any = true;
            double at = stands[deep];
            for (int o = from[deep]; o >= 0 && stands[o] > at - Falls * cell; o = from[o])
            {
                at = Math.Max(OldLand.Dry, at - Falls * cell);
                Notch(o, at);
            }
        }
        return any;
    }

    void Notch(int c, double at)
    {
        int x = c % wide, y = c / wide, off = (int)Math.Ceiling((Half + 34.0) / cell);
        for (int j = Math.Max(0, y - off); j <= Math.Min(wide - 1, y + off); j++)
            for (int i = Math.Max(0, x - off); i <= Math.Min(wide - 1, x + off); i++)
            {
                double far = Math.Sqrt((double)(i - x) * (i - x) + (j - y) * (j - y)) * cell * (0.62 + 0.76 * PlainSums.Patch(77, i * cell / 19.0, j * cell / 19.0)), to = at + Math.Max(0.0, far - Half) * Side;
                int o = j * wide + i;
                if (!lake[o] && stands[o] > to) stands[o] = to;
            }
    }
}
