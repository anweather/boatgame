// A made island's streams as a branching network (#1118): every cell that drains more than StreamFrom is a stream, traced from its head down the flood's ways to where it meets a larger one or the sea, each point as wide as the ground it drains makes it, cut as the game cuts its one river.
using System.Collections.Generic;
using UnityEngine;

public sealed class Brook
{
    public readonly List<int> cells = new();
    public bool joins;
    public int order;
}

public sealed class Streams
{
    public readonly List<Brook> all = new();
    public readonly int[] strahler;
    public readonly Flood flood;
    public readonly float from;

    public Streams(Flood flood, float from)
    {
        this.flood = flood;
        this.from = from;
        int n = flood.w * flood.h;
        strahler = new int[n];
        var isStream = new bool[n];
        for (int c = 0; c < n; c++) isStream[c] = flood.ground[c] > 0f && flood.area[c] >= from;
        var upstream = new int[n];
        for (int c = 0; c < n; c++)
            if (isStream[c] && flood.flow[c] >= 0) upstream[flood.flow[c]]++;
        var top = new int[n];
        var tops = new int[n];
        for (int k = flood.order.Count - 1; k >= 0; k--)
        {
            int c = flood.order[k];
            if (!isStream[c]) continue;
            strahler[c] = top[c] == 0 ? 1 : tops[c] >= 2 ? top[c] + 1 : top[c];
            int f = flood.flow[c];
            if (f < 0) continue;
            if (strahler[c] > top[f])
            {
                top[f] = strahler[c];
                tops[f] = 1;
            }
            else if (strahler[c] == top[f]) tops[f]++;
        }
        var traced = new bool[n];
        for (int k = flood.order.Count - 1; k >= 0; k--)
        {
            int c = flood.order[k];
            if (!isStream[c] || upstream[c] > 0 || traced[c]) continue;
            var s = new Brook();
            for (int at = c; at >= 0; at = flood.flow[at])
            {
                s.cells.Add(at);
                if (flood.ground[at] <= 0f) break;
                if (traced[at])
                {
                    s.joins = true;
                    break;
                }
                traced[at] = true;
            }
            s.order = strahler[c];
            all.Add(s);
        }
        foreach (var s in all)
        {
            int most = 0;
            foreach (int c in s.cells) most = Mathf.Max(most, strahler[c]);
            s.order = most;
        }
    }

    public float HalfWidth(int c, float atHead, float most) => Mathf.Min(most, atHead * Mathf.Sqrt(Mathf.Max(flood.area[c], from) / from));

    public List<RiverWork> Works(IslandShape shape, Vector2 origin, float atHead, float most)
    {
        var works = new List<RiverWork>();
        var bedAt = new Dictionary<int, float>();
        var ordered = new List<Brook>(all);
        ordered.Sort((a, b) => flood.area[b.cells[^1]].CompareTo(flood.area[a.cells[^1]]));
        foreach (var s in ordered)
        {
            if (s.cells.Count < 3) continue;
            var path = new List<Vector2>();
            foreach (int c in s.cells) path.Add(flood.At(c, origin));
            for (int pass = 0; pass < 3; pass++)
                for (int k = 1; k < path.Count - 1; k++) path[k] = (path[k - 1] + path[k] * 2f + path[k + 1]) * 0.25f;
            var plan = new GorgePlan();
            float lowest = float.MaxValue;
            for (int k = 0; k < path.Count; k++)
            {
                int c = s.cells[k];
                float ground = Mathf.Max(shape.Natural(path[k]), 0f);
                lowest = Mathf.Min(lowest, ground - Gorge.StreamCut);
                plan.river.Add(new RiverPoint { at = path[k], ground = ground, bed = Mathf.Max(lowest, 0f), halfWidth = HalfWidth(c, atHead, most), wall = Gorge.StreamBank });
            }
            works.Add(new RiverWork(plan));
        }
        return works;
    }
}
