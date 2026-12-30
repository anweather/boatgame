// The lines an island's brooks run along (#1819): down the lowest line of the ground as it is drawn (BrookFlow), never farther than Aside from where the island maker let its stream run, and left out where the lowest line goes elsewhere; settled into the true ground's own dip between the drawn points. On a beach it takes the shortest way to the shore once that is near, and where the land lies no higher than the sea for long it ends. Each dot a metre from the one before it, told how much ground drains through it. A line that ends in a lake may be shorter and rise from less ground, for a lake wants its water.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct BrookDot
{
    public Vector2 at;
    public float area;
}

public static class BrookLines
{
    public const float FeedsFrom = 140f, Aside = 15f, Every = 1f, LeastArea = 700f, Settles = 2.4f, LiesLow = 0.6f, ToTheShore = 13f, MostAtTheSea = 100f;
    public const int Shortest = 5, ShortestFeed = 4;

    public static List<List<BrookDot>> Along(IReadOnlyList<List<Vector2>> hints, BrookFlow flow, Func<Vector2, float> ground, Func<Vector2, bool> lake = null)
    {
        var traced = new List<List<BrookDot>>();
        var taken = new HashSet<int>();
        foreach (var hint in hints) traced.AddRange(Traced(hint, flow, taken, lake != null && lake(hint[^1])));
        var made = new List<BrookDot>[traced.Count];
        LowWork.For(0, made.Length, k => made[k] = Settled(Even(Rounded(traced[k])), ground));
        return new List<List<BrookDot>>(made);
    }

    static List<List<BrookDot>> Traced(List<Vector2> hint, BrookFlow flow, HashSet<int> taken, bool feeds)
    {
        var by = Corridor(hint, flow);
        var found = new List<List<BrookDot>>();
        for (int from = 0; from < hint.Count;)
        {
            int at = Begins(hint, flow, by, taken, from, feeds ? FeedsFrom : LeastArea);
            if (at < 0) return found;
            var line = new List<BrookDot>();
            int reached = from;
            while (at >= 0 && by.TryGetValue(at, out int beside))
            {
                line.Add(new BrookDot { at = flow.At(at), area = flow.area[at] });
                reached = Mathf.Max(reached, beside);
                if (!taken.Add(at)) break;
                at = flow.down[at];
                if (at >= 0 && flow.sea[at])
                {
                    line.Add(new BrookDot { at = flow.At(at), area = flow.area[at] });
                    break;
                }
            }
            Straight(line, flow);
            if (line.Count >= (feeds ? ShortestFeed : Shortest)) found.Add(line);
            from = reached + 1;
        }
        return found;
    }

    static float High(BrookDot d, BrookFlow flow) => flow.high[Mathf.RoundToInt((d.at.y + flow.half) / flow.step) * flow.n + Mathf.RoundToInt((d.at.x + flow.half) / flow.step)];

    static void Straight(List<BrookDot> line, BrookFlow flow)
    {
        int low = line.FindIndex(d => High(d, flow) < LiesLow);
        if (low < 0) return;
        for (int k = low; k < line.Count; k++)
        {
            int shore = Shore(line[k].at, flow);
            if (shore < 0) continue;
            var ends = new BrookDot { at = flow.At(shore), area = line[k].area };
            line.RemoveRange(k + 1, line.Count - k - 1);
            line.Add(ends);
            break;
        }
        if ((line.Count - low) * flow.step > MostAtTheSea) line.RemoveRange(low + 1, line.Count - low - 1);
    }

    static int Shore(Vector2 at, BrookFlow flow)
    {
        int reach = Mathf.CeilToInt(ToTheShore / flow.step), wide = 2 * reach + 1, i = Mathf.RoundToInt((at.x + flow.half) / flow.step) - reach, j = Mathf.RoundToInt((at.y + flow.half) / flow.step) - reach, best = -1;
        float least = ToTheShore;
        for (int o = 0; o < wide * wide; o++)
        {
            int x = i + o % wide, y = j + o / wide;
            if (x < 0 || y < 0 || x >= flow.n || y >= flow.n || !flow.sea[y * flow.n + x]) continue;
            float far = (flow.At(y * flow.n + x) - at).magnitude;
            if (far < least) (least, best) = (far, y * flow.n + x);
        }
        return best;
    }

    static Dictionary<int, int> Corridor(List<Vector2> hint, BrookFlow flow)
    {
        var by = new Dictionary<int, (float far, int station)>();
        int reach = Mathf.CeilToInt(Aside / flow.step);
        for (int s = 0; s < hint.Count; s++)
        {
            int i = Mathf.RoundToInt((hint[s].x + flow.half) / flow.step), j = Mathf.RoundToInt((hint[s].y + flow.half) / flow.step);
            for (int o = 0; o < (2 * reach + 1) * (2 * reach + 1); o++)
            {
                int x = i + o % (2 * reach + 1) - reach, y = j + o / (2 * reach + 1) - reach;
                if (x < 0 || y < 0 || x >= flow.n || y >= flow.n) continue;
                float far = (flow.At(y * flow.n + x) - hint[s]).magnitude;
                if (far <= Aside && (!by.TryGetValue(y * flow.n + x, out var known) || far < known.far)) by[y * flow.n + x] = (far, s);
            }
        }
        var beside = new Dictionary<int, int>();
        foreach (var (node, said) in by) beside[node] = said.station;
        return beside;
    }

    static int Begins(List<Vector2> hint, BrookFlow flow, Dictionary<int, int> by, HashSet<int> taken, int from, float least)
    {
        const int Together = 6;
        int first = int.MaxValue, best = -1;
        foreach (var (node, s) in by)
            if (s >= from && flow.area[node] >= least && flow.high[node] > 2f && !taken.Contains(node)) first = Mathf.Min(first, s);
        foreach (var (node, s) in by)
            if (s >= first && s <= first + Together && flow.area[node] >= least && flow.high[node] > 2f && !taken.Contains(node) && (best < 0 || flow.area[node] > flow.area[best] || flow.area[node] == flow.area[best] && node < best)) best = node;
        return best;
    }

    static BrookDot Between(BrookDot a, BrookDot b, float t) => new() { at = Vector2.Lerp(a.at, b.at, t), area = Mathf.Lerp(a.area, b.area, t) };

    static List<BrookDot> Rounded(List<BrookDot> line)
    {
        for (int round = 0; round < 3; round++)
        {
            var next = new List<BrookDot> { line[0] };
            for (int k = 1; k < line.Count; k++)
            {
                next.Add(Between(line[k - 1], line[k], 0.25f));
                next.Add(Between(line[k - 1], line[k], 0.75f));
            }
            next.Add(line[^1]);
            line = next;
        }
        return line;
    }

    static List<BrookDot> Even(List<BrookDot> line)
    {
        var to = new List<BrookDot> { line[0] };
        float left = Every;
        for (int k = 1; k < line.Count; k++)
        {
            float length = (line[k].at - line[k - 1].at).magnitude, on = 0f;
            while (length - on >= left)
            {
                on += left;
                to.Add(Between(line[k - 1], line[k], on / length));
                left = Every;
            }
            left -= length - on;
        }
        return to;
    }

    static List<BrookDot> Settled(List<BrookDot> line, Func<Vector2, float> ground)
    {
        const int Rounds = 4;
        var began = line.ConvertAll(d => d.at);
        for (int round = 0; round < Rounds; round++)
        {
            var moved = new Vector2[line.Count];
            for (int k = 0; k < line.Count; k++) moved[k] = k == 0 || k == line.Count - 1 ? line[k].at : Lowest(line, k, began[k], ground);
            for (int k = 1; k < line.Count - 1; k++)
            {
                var d = line[k];
                d.at = moved[k] * 0.5f + (moved[k - 1] + moved[k + 1]) * 0.25f;
                line[k] = d;
            }
        }
        return Even(line);
    }

    static Vector2 Lowest(List<BrookDot> line, int k, Vector2 began, Func<Vector2, float> ground)
    {
        const int Looks = 6;
        var way = (line[k + 1].at - line[k - 1].at).normalized;
        var (side, best) = (new Vector2(-way.y, way.x), line[k].at);
        float least = float.MaxValue;
        for (int o = -Looks; o <= Looks; o++)
        {
            var p = line[k].at + side * (o * 0.25f);
            float h = ground(p) + 0.012f * o * o * 0.0625f + 0.05f * Mathf.Max((p - began).magnitude - Settles, 0f);
            if (h < least - 1e-4f) (least, best) = (h, p);
        }
        return best;
    }
}
