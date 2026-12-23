using System;
using System.Collections.Generic;
using UnityEngine;

// The way somebody walks from one thing to another in a farmstead, a hamlet or a small village (HomesWalks.Line): round the houses, the beds and what stands about, up no steep bank, through no water, by the worn ways where they serve, found on a half metre grid only as far as it must look and then pulled straight. A place up a path from its shore is walked down to by that path. The same place always gives the same way.
public sealed class HomesWalks
{
    public const float Cell = 0.5f, OnAWay = 0.62f, ClimbCost = 2.5f, SteepMost = 1.1f, Leaves = 1.3f, FromAWall = 0.3f, NearRoad = 24f;
    public const int LooksMost = 60000;

    readonly HomesLaid laid;
    readonly Dictionary<long, float> going = new();

    public HomesWalks(HomesLaid laid)
    {
        this.laid = laid;
        laid.Plan();
    }

    static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

    float Up(Vector2 p) => laid.level(p);

    public bool Free(Vector2 p)
    {
        if (Up(p) < 0.15f || laid.ground.Wet(p.x, p.y) && laid.Plan().DeckAt(p) < 0.15f) return false;
        foreach (var h in laid.houses)
            if (h.Outside(p) < FromAWall) return false;
        foreach (var b in laid.beds)
            if (b.Outside(p) < 0f) return false;
        foreach (var s in laid.spots)
            if ((s.at - p).sqrMagnitude < s.reach * s.reach * 0.64f) return false;
        return true;
    }

    float Going(int x, int z)
    {
        long key = Key(x, z);
        if (going.TryGetValue(key, out float known)) return known;
        var p = new Vector2(x, z) * Cell;
        return going[key] = !Free(p) ? -1f : laid.ToWays(p) < 0.2f ? OnAWay : 1f;
    }

    public List<Vector2> Line(Vector2 a, Vector2 b)
    {
        if (laid.road == null) return Found(a, b);
        int from = Nearest(a, out float offA), to = Nearest(b, out float offB);
        if (Mathf.Abs(from - to) < 2 || offA > NearRoad || offB > NearRoad || (a - b).magnitude < 60f) return Found(a, b);
        var line = Found(a, laid.road[from]);
        for (int k = from; k != to; k += to > from ? 1 : -1) line.Add(laid.road[k]);
        line.AddRange(Found(laid.road[to], b));
        return line;
    }

    int Nearest(Vector2 p, out float off)
    {
        int best = 0;
        off = float.MaxValue;
        for (int k = 0; k < laid.road.Length; k++)
            if ((laid.road[k] - p).magnitude is var d && d < off)
            {
                off = d;
                best = k;
            }
        return best;
    }

    List<Vector2> Found(Vector2 a, Vector2 b)
    {
        (int x, int z) from = (Mathf.RoundToInt(a.x / Cell), Mathf.RoundToInt(a.y / Cell)), to = (Mathf.RoundToInt(b.x / Cell), Mathf.RoundToInt(b.y / Cell));
        var cost = new Dictionary<long, float> { [Key(from.x, from.z)] = 0f };
        var back = new Dictionary<long, long>();
        var cells = new Dictionary<long, (int x, int z)> { [Key(from.x, from.z)] = from };
        var open = new SortedSet<(float f, long key)> { (0f, Key(from.x, from.z)) };
        var shut = new HashSet<long>();
        long goal = Key(to.x, to.z);
        bool Ends(Vector2 p) => (p - a).sqrMagnitude < Leaves * Leaves || (p - b).sqrMagnitude < Leaves * Leaves;
        while (open.Count > 0 && shut.Count < LooksMost)
        {
            var (_, key) = open.Min;
            open.Remove(open.Min);
            if (!shut.Add(key)) continue;
            if (key == goal) break;
            var (x, z) = cells[key];
            float here = Up(new Vector2(x, z) * Cell);
            for (int d = 0; d < 8; d++)
            {
                int dx = d < 4 ? (d == 0 ? 1 : d == 1 ? -1 : 0) : d < 6 ? 1 : -1, dz = d < 4 ? (d == 2 ? 1 : d == 3 ? -1 : 0) : d % 2 == 0 ? 1 : -1;
                long next = Key(x + dx, z + dz);
                if (shut.Contains(next)) continue;
                var p = new Vector2(x + dx, z + dz) * Cell;
                float g = Going(x + dx, z + dz), far = d < 4 ? Cell : Cell * 1.4142f, climb = Mathf.Abs(Up(p) - here) / far;
                if (g < 0f || climb > SteepMost)
                {
                    if (!Ends(p)) continue;
                    g = 2f;
                }
                float c = cost[key] + far * g * (1f + ClimbCost * Mathf.Min(climb, SteepMost));
                if (cost.TryGetValue(next, out float had) && had <= c) continue;
                cost[next] = c;
                back[next] = key;
                cells[next] = (x + dx, z + dz);
                open.Add((c + OnAWay * (p - b).magnitude, next));
            }
        }
        if (!shut.Contains(goal)) return new List<Vector2> { a, b };
        var found = new List<Vector2> { b };
        for (long k = goal; back.TryGetValue(k, out long was); k = was)
            if (was != Key(from.x, from.z)) found.Add(new Vector2(cells[was].x, cells[was].z) * Cell);
        found.Add(a);
        found.Reverse();
        return Pulled(found);
    }

    List<Vector2> Pulled(List<Vector2> line)
    {
        var kept = new List<Vector2> { line[0] };
        int at = 0;
        while (at < line.Count - 1)
        {
            int next = at + 1;
            for (int k = Mathf.Min(line.Count - 1, at + 14); k > next; k--)
                if (Clear(line[at], line[k]))
                {
                    next = k;
                    break;
                }
            kept.Add(line[next]);
            at = next;
        }
        return kept;
    }

    bool Clear(Vector2 a, Vector2 b)
    {
        int n = Mathf.CeilToInt((b - a).magnitude / (Cell * 0.5f));
        for (int k = 0; k <= n; k++)
            if (!Free(Vector2.Lerp(a, b, (float)k / n))) return false;
        return true;
    }
}
