// Finds where broken rock would hold a player (brief 601): every floor of a square of columns a metre apart, one over another where rock hangs over, walked by the body's measures; whatever can be dropped into and not left again is filled in thought from its lowest lip and looked at again, until nothing holds. A floor is a height with the next rock over it.
using System.Collections.Generic;
using UnityEngine;

public sealed class HollowsChoked
{
    public const float Jump = 1f, Head = 2f, Squeezes = 1.4f, LipLeft = 0.55f, Falls = 0.9f, Lies = 1f, NextTo = 1.5f, Closed = 0.2f;
    const int Rounds = 10;
    const float Nothing = -1000f;

    readonly int wide, deep;
    readonly int[] first, column;
    readonly float[] floor, roof;
    readonly bool[] free, shut;

    public readonly Dictionary<int, float> heaped = new();
    public int left;

    public HollowsChoked(int wide, int deep, int[] first, float[] floor, float[] roof, bool[] freeColumn)
    {
        (this.wide, this.deep, this.first, this.floor, this.roof) = (wide, deep, first, floor, roof);
        column = new int[floor.Length];
        free = new bool[floor.Length];
        shut = new bool[floor.Length];
        Columns(freeColumn);
        bool[] leaves = new bool[floor.Length], seen = new bool[floor.Length];
        var next = new int[floor.Length];
        for (int round = 0; round < Rounds && Choke(leaves, seen, next) > 0; round++) { }
    }

    public sealed class Packed
    {
        const int Run = 64;
        readonly int wide, deep;
        readonly ushort[][] many;
        readonly int[] free, shut;
        readonly float[] floor;
        readonly RareGrid roof;

        public Packed(HollowsChoked of)
        {
            (wide, deep, floor) = (of.wide, of.deep, of.floor);
            roof = new RareGrid(of.roof, float.MaxValue);
            many = new ushort[(wide * deep + Run - 1) / Run][];
            var open = new List<int>();
            for (int c = 0; c < wide * deep; c++)
            {
                int here = of.first[c + 1] - of.first[c];
                if (here == 0) continue;
                (many[c / Run] ??= new ushort[Run])[c % Run] = checked((ushort)here);
                if (of.free[of.first[c]]) open.Add(c);
            }
            free = open.ToArray();
            var closed = new List<int>();
            for (int k = 0; k < of.shut.Length; k++)
                if (of.shut[k]) closed.Add(k);
            shut = closed.ToArray();
        }

        public HollowsChoked Whole() => new(this);

        internal void Into(out int wide, out int deep, out int[] first, out float[] floor, out float[] roof, out bool[] free, out int[] shut)
        {
            (wide, deep, floor, shut) = (this.wide, this.deep, this.floor, this.shut);
            first = new int[wide * deep + 1];
            for (int c = 0; c < wide * deep; c++) first[c + 1] = first[c] + (many[c / Run] is { } run ? run[c % Run] : 0);
            free = new bool[wide * deep];
            foreach (int c in this.free) free[c] = true;
            roof = this.roof.Whole(floor.Length);
        }
    }

    HollowsChoked(Packed from)
    {
        from.Into(out wide, out deep, out first, out floor, out roof, out var freeColumn, out int[] closed);
        column = new int[floor.Length];
        free = new bool[floor.Length];
        shut = new bool[floor.Length];
        Columns(freeColumn);
        foreach (int k in closed) shut[k] = true;
    }

    void Columns(bool[] freeColumn)
    {
        for (int c = 0; c < wide * deep; c++)
            for (int k = first[c]; k < first[c + 1]; k++) (column[k], free[k]) = (c, freeColumn[c]);
    }

    float jump = Jump, room = Head;
    bool[] surely, narrow, barred;

    bool Opens(int k, int d)
    {
        int o = Beside(column[k], d);
        if (o < 0) return true;
        for (int g = first[o]; g < first[o + 1]; g++)
            if (floor[g] <= floor[k] + jump && roof[g] >= floor[k] + Head) return true;
        return false;
    }

    public bool Surely(int x, int z, float high)
    {
        if (x < 0 || z < 0 || x >= wide || z >= deep) return true;
        int c = z * wide + x;
        for (int k = first[c]; k < first[c + 1]; k++)
            if (surely[k] && Mathf.Abs(floor[k] - high) < NextTo) return true;
        return first[c] == first[c + 1];
    }

    public List<(int column, int wide, int deep)> Doubts(float surelyJumps, float surelyFits, int least, bool roofsDoubted = false, System.Func<int, int, float, bool> bars = null)
    {
        (jump, room) = (surelyJumps, surelyFits);
        barred = bars == null ? null : Barred(bars);
        narrow = new bool[floor.Length];
        for (int k = 0; k < narrow.Length; k++) narrow[k] = !Opens(k, 3) && !Opens(k, 5) || !Opens(k, 1) && !Opens(k, 7) || roofsDoubted && roof[k] < float.MaxValue;
        var seen = new bool[floor.Length];
        var leaves = surely = new bool[floor.Length];
        Leaves(leaves, new int[floor.Length]);
        var all = new List<(int, int, int)>();
        for (int k = 0; k < floor.Length; k++)
        {
            if (leaves[k] || seen[k] || shut[k]) continue;
            int x0 = int.MaxValue, z0 = int.MaxValue, x1 = 0, z1 = 0;
            var some = Together(k, leaves, seen);
            if (some.Count < least) continue;
            foreach (int g in some) (x0, z0, x1, z1) = (Mathf.Min(x0, column[g] % wide), Mathf.Min(z0, column[g] / wide), Mathf.Max(x1, column[g] % wide), Mathf.Max(z1, column[g] / wide));
            all.Add((z0 * wide + x0, x1 - x0, z1 - z0));
        }
        return all;
    }

    bool[] Barred(System.Func<int, int, float, bool> bars)
    {
        var all = new bool[floor.Length];
        for (int k = 0; k < all.Length; k++) all[k] = bars(column[k] % wide, column[k] / wide, floor[k]);
        return all;
    }

    bool Steps(int a, int b, float head) => !shut[a] && !shut[b] && floor[b] - floor[a] <= jump && Passes(a, b, head);

    bool Passes(int a, int b, float head) => floor[b] > floor[a] ? roof[a] >= floor[b] + head : roof[b] >= floor[a] + head;

    int Beside(int c, int d)
    {
        int i = c % wide + d % 3 - 1, j = c / wide + d / 3 - 1;
        return d == 4 || i < 0 || j < 0 || i >= wide || j >= deep ? -1 : j * wide + i;
    }

    readonly List<int> around = new();

    List<int> Around(int k, bool straight)
    {
        around.Clear();
        for (int d = straight ? 1 : 0; d < 9; d += straight ? 2 : 1)
        {
            int o = Beside(column[k], d);
            for (int g = o < 0 ? 0 : first[o]; o >= 0 && g < first[o + 1]; g++) around.Add(g);
        }
        return around;
    }

    void Leaves(bool[] been, int[] next)
    {
        System.Array.Clear(been, 0, been.Length);
        int known = 0;
        void Take(int k)
        {
            if (barred != null && barred[k]) return;
            been[k] = true;
            if (narrow == null || !narrow[k]) next[known++] = k;
        }
        void From(int k, int o)
        {
            for (int g = first[o]; g < first[o + 1]; g++)
                if (!been[g] && Steps(g, k, room)) Take(g);
        }
        for (int k = 0; k < floor.Length; k++)
            if (free[k] && !shut[k]) Take(k);
        while (known > 0)
        {
            int k = next[--known], c = column[k], i = c % wide;
            if (c >= wide) From(k, c - wide);
            if (i > 0) From(k, c - 1);
            if (i < wide - 1) From(k, c + 1);
            if (c < wide * (deep - 1)) From(k, c + wide);
        }
    }

    int Choke(bool[] leaves, bool[] seen, int[] next)
    {
        Leaves(leaves, next);
        System.Array.Clear(seen, 0, seen.Length);
        int choked = 0;
        left = 0;
        for (int k = 0; k < floor.Length; k++)
        {
            if (leaves[k] || seen[k] || shut[k]) continue;
            var hollow = Together(k, leaves, seen);
            left++;
            if (Filled(hollow, leaves, Head) || Filled(hollow, leaves, Squeezes) || Filled(hollow, leaves, Nothing) || Whole(hollow, leaves)) choked++;
        }
        return choked;
    }

    List<int> Together(int from, bool[] leaves, bool[] seen)
    {
        var all = new List<int> { from };
        seen[from] = true;
        for (int at = 0; at < all.Count; at++)
            foreach (int g in Around(all[at], false))
            {
                if (leaves[g] || seen[g] || shut[g] || !Passes(all[at], g, Squeezes)) continue;
                seen[g] = true;
                all.Add(g);
            }
        return all;
    }

    (int at, float high) Lip(List<int> hollow, bool[] leaves, float head)
    {
        (int at, float high) lip = (-1, float.MaxValue);
        foreach (int k in hollow)
        {
            if (Over(k, leaves)) continue;
            foreach (int g in Around(k, true))
                if (leaves[g] && floor[g] > floor[k] && floor[g] < lip.high && Passes(k, g, head)) lip = (k, floor[g]);
        }
        return lip;
    }

    bool Filled(List<int> hollow, bool[] leaves, float head)
    {
        var lip = Lip(hollow, leaves, head);
        if (lip.at < 0) return false;
        int x = column[lip.at] % wide, z = column[lip.at] / wide;
        bool any = false;
        foreach (int k in hollow)
        {
            float dx = column[k] % wide - x, dz = column[k] / wide - z, to = lip.high - LipLeft - Falls * Mathf.Max(0f, Mathf.Sqrt(dx * dx + dz * dz) - Lies);
            if (to <= floor[k] || Over(k, leaves)) continue;
            shut[k] = roof[k] < to + Squeezes;
            if (shut[k]) to = roof[k] + Closed;
            floor[k] = to;
            heaped[column[k]] = to;
            any = true;
        }
        return any;
    }

    bool Whole(List<int> hollow, bool[] leaves)
    {
        bool any = false;
        foreach (int k in hollow)
        {
            if (roof[k] == float.MaxValue || Over(k, leaves)) continue;
            floor[k] = heaped[column[k]] = roof[k] + Closed;
            any = shut[k] = true;
        }
        return any;
    }

    bool Over(int k, bool[] leaves)
    {
        for (int g = first[column[k]]; g < k; g++)
            if (leaves[g]) return true;
        return false;
    }
}
