// Finds where broken rock would hold a player (brief 601): every floor of a square of columns a metre apart, one over another where rock hangs over, walked by the body's measures; whatever can be dropped into and not left again is filled in thought from its lowest lip and looked at again, until nothing holds. A floor is a height with the next rock over it.
using System.Collections.Generic;
using UnityEngine;

public sealed class HollowsChoked
{
    public const float Jump = 1f, Head = 2f, Squeezes = 1.4f, LipLeft = 0.55f, Falls = 0.9f, Lies = 1f, Closed = 0.2f;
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
        for (int c = 0; c < wide * deep; c++)
            for (int k = first[c]; k < first[c + 1]; k++) (column[k], free[k]) = (c, freeColumn[c]);
        for (int round = 0; round < Rounds && Choke() > 0; round++) { }
    }

    bool Steps(int a, int b, float head) => !shut[a] && !shut[b] && floor[b] - floor[a] <= Jump && Passes(a, b, head);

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

    bool[] Leaves()
    {
        var been = new bool[floor.Length];
        var next = new Queue<int>();
        void Take(int k)
        {
            been[k] = true;
            next.Enqueue(k);
        }
        for (int k = 0; k < floor.Length; k++)
            if (free[k] && !shut[k]) Take(k);
        while (next.Count > 0)
        {
            int k = next.Dequeue();
            foreach (int g in Around(k, true))
                if (!been[g] && Steps(g, k, Head)) Take(g);
        }
        return been;
    }

    int Choke()
    {
        bool[] leaves = Leaves(), seen = new bool[floor.Length];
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
