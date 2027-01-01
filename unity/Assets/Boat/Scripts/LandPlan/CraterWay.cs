// The cheapest ledge from a crater's floor over its rim (brief 708, laid by BrokenCliffsCrater), looked for on posts a metre apart: at each post the ledge may lie on the rock or be stone laid over it, up to as high as is asked (Fills, FillsMost where that finds none), it rises half a metre a step at most, what must be laid costs, a place shut in by rock on its sides costs, and it never comes back beside itself at another height.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class CraterWay
{
    public const float Rises = 0.5f, Fills = 14f, FillsMost = 20f;
    const float FillCosts = 0.35f, RiseCosts = 0.1f, Shoulder = 1.6f, CrampedCosts = 1f, Aslant = 1.4142f;
    const int Apart = 4, NearSteps = 5;

    public Func<float, float, bool> stoneMayLie;
    public Func<int, int, float, bool> starts, ends;

    readonly float fills;
    readonly int x0, z0, wide, deep, levels;
    readonly float[] top, cost;
    readonly int[] from;
    readonly LeastFirst todo = new();

    public CraterWay(int x0, int z0, int wide, float[] top, float fills = Fills)
    {
        (this.fills, levels) = (fills, Mathf.RoundToInt(fills / Rises));
        (this.x0, this.z0, this.wide, this.top, deep) = (x0, z0, wide, top, top.Length / wide);
        cost = new float[top.Length * levels];
        from = new int[cost.Length];
        Array.Fill(cost, float.MaxValue);
    }

    public List<Vector3> Way()
    {
        Begin();
        while (todo.Take(out float so, out int s))
        {
            if (so > cost[s]) continue;
            int c = s / levels;
            if (s % levels <= 1 && ends(x0 + c % wide, z0 + c / wide, top[c])) return Back(s);
            for (int d = 0; d < 9; d++)
                if (d != 4) Step(s, d % 3 - 1, d / 3 - 1);
        }
        return new List<Vector3>();
    }

    void Begin()
    {
        var low = new SortedSet<int>();
        for (int c = 0; c < top.Length; c++)
            if (Within(c % wide, c / wide) && starts(x0 + c % wide, z0 + c / wide, top[c])) low.Add(c);
        foreach (int c in Broadest(low))
        {
            (cost[c * levels], from[c * levels]) = (0f, -1);
            todo.Add(0f, c * levels);
        }
    }

    List<int> Broadest(SortedSet<int> left)
    {
        var most = new List<int>();
        while (left.Count > most.Count)
        {
            var some = Together(left);
            if (some.Count > most.Count) most = some;
        }
        return most;
    }

    List<int> Together(SortedSet<int> left)
    {
        var some = new List<int> { left.Min };
        left.Remove(some[0]);
        for (int at = 0; at < some.Count; at++)
            for (int d = 0; d < 9; d++)
            {
                int o = some[at] + (d / 3 - 1) * wide + d % 3 - 1;
                if (left.Remove(o)) some.Add(o);
            }
        return some;
    }

    bool Within(int i, int j) => i > 0 && j > 0 && i < wide - 1 && j < deep - 1;

    int Low(int c) => Mathf.CeilToInt(top[c] / Rises);

    int LevelOf(int s) => Low(s / levels) + s % levels;

    bool Shut(int c, int level) => top[c] > (level + 1) * Rises;

    void Step(int s, int dx, int dz)
    {
        int c = s / levels, i = c % wide + dx, j = c / wide + dz, o = j * wide + i, level = LevelOf(s);
        bool aslant = dx != 0 && dz != 0;
        if (!Within(i, j) || aslant && Shut(c + dx, level) && Shut(c + dz * wide, level)) return;
        bool mayLie = stoneMayLie(x0 + i, z0 + j);
        for (int to = level - 1; to <= level + 1; to++)
        {
            int over = to - Low(o), g = o * levels + over;
            if (over < 0 || over >= levels || over > 0 && !mayLie) continue;
            float now = cost[s] + (aslant ? Aslant : 1f) * (1f + FillCosts * Laid(o, to * Rises)) + (to == level ? 0f : RiseCosts);
            if (now >= cost[g] || BesideItself(s, i, j)) continue;
            (cost[g], from[g]) = (now, s);
            todo.Add(now, g);
        }
    }

    bool BesideItself(int s, int i, int j)
    {
        for (int back = 0; s >= 0; s = from[s], back++)
        {
            int c = s / levels, dx = c % wide - i, dz = c / wide - j;
            if (dx * dx + dz * dz < (back < NearSteps ? back + 1 : Apart * Apart)) return true;
        }
        return false;
    }

    float Laid(int c, float high)
    {
        return Mathf.Max(0f, high - top[c]) + Side(c + 1) + Side(c - 1) + Side(c + wide) + Side(c - wide);

        float Side(int o) => Mathf.Clamp(high - top[o], 0f, fills) * 0.5f + (top[o] > high + Shoulder ? CrampedCosts : 0f);
    }

    List<Vector3> Back(int s)
    {
        var way = new List<Vector3>();
        for (; s >= 0; s = from[s]) way.Add(new Vector3(x0 + s / levels % wide, LevelOf(s) * Rises, z0 + s / levels / wide));
        return way;
    }
}
