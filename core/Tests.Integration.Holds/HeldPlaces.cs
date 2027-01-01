// Whether any place holds a player (brief 601), asked of the columns the player's body is sent over (WalkedColumns): what one drops through, which water has no way out near by, and what a place's rim and its columns are, in words.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class HeldPlaces : WalkedColumns
{
    public const float FarFromOut = 40f;

    public readonly List<Vector3> through = new();

    public HeldPlaces(Asked asked) : base(SideBySide(asked)) => Dropped();

    static Asked SideBySide(Asked asked)
    {
        asked.each = (many, one) => Parallel.For(0, many, one);
        return asked;
    }

    void Dropped()
    {
        for (int k = 0; k < floor.Length; k++)
        {
            if (!into[k] || swims[k]) continue;
            int c = cellOf[k], x = c % wide, z = c / wide;
            if (x < 2 || z < 2 || x > wide - 3 || z > deep - 3 || WalledIn(c, floor[k] + WallFrom, floor[k] + Head)) continue;
            foreach (int o in new[] { c - 1, c + 1, c - wide, c + wide })
            {
                int beyond = o + o - c, across = Mathf.Abs(o - c) == 1 ? wide : 1;
                if (!Nothing(o, k) || !Nothing(beyond, k) || !(Nothing(o + across, k) && Nothing(beyond + across, k)) && !(Nothing(o - across, k) && Nothing(beyond - across, k))) continue;
                through.Add(new Vector3(X(o), floor[k], Z(o)));
            }
        }
    }

    bool Nothing(int cell, int from) => first[cell] == first[cell + 1] && !WalledIn(cell, Dry, floor[from] + Head);

    public bool ComeTo(Vector3 p)
    {
        for (int d = 0; d < 9; d++)
        {
            int c = CellAt(p.x + (d % 3 - 1) * asked.cell, p.z + (d / 3 - 1) * asked.cell);
            if (c < 0) continue;
            for (int k = first[c]; k < first[c + 1]; k++) if (into[k] && Mathf.Abs(High(k) - p.y) < 1f) return true;
        }
        return false;
    }

    public bool LeftNear(Vector3 p, float within)
    {
        foreach (int c in CellsRound(p, within))
            for (int k = first[c]; k < first[c + 1]; k++) if (outOf[k] && fits[k] && Mathf.Abs(High(k) - p.y) < within) return true;
        return false;
    }

    const float SameSpot = 0.2f, SameHeight = 0.3f;

    public bool LetsOut(Held h) => h.cells.Exists(p =>
    {
        foreach (int c in CellsRound(p, SameSpot))
            for (int k = first[c]; k < first[c + 1]; k++)
                if (into[k] && outOf[k] && fits[k] && Mathf.Abs(High(k) - p.y) < SameHeight && new Vector2(X(c) - p.x, Z(c) - p.z).magnitude < SameSpot) return true;
        return false;
    });

    public List<(Vector3 at, float away, int cells)> NoWayUp(float most = FarFromOut)
    {
        var far = new float[floor.Length];
        Array.Fill(far, float.MaxValue);
        var todo = new PriorityQueue<int, float>();
        IEnumerable<int> Round(int k)
        {
            int c = cellOf[k], x = c % wide, z = c / wide;
            for (int d = 0; d < 9; d++)
            {
                int i = x + d % 3 - 1, j = z + d / 3 - 1;
                if (d == 4 || i < 0 || j < 0 || i >= wide || j >= deep) continue;
                for (int g = first[j * wide + i]; g < first[j * wide + i + 1]; g++) yield return g;
            }
        }
        for (int k = 0; k < floor.Length; k++)
        {
            if (!swims[k] || !into[k] || !(Round(k).Any(g => !swims[g] && outOf[g] && Goes(k, g)) || up.ContainsKey(k) || down.ContainsKey(k))) continue;
            far[k] = 0f;
            todo.Enqueue(k, 0f);
        }
        while (todo.TryDequeue(out int k, out float so))
        {
            if (so > far[k]) continue;
            foreach (int g in Round(k))
            {
                float now = so + (cellOf[g] / wide != cellOf[k] / wide && cellOf[g] % wide != cellOf[k] % wide ? 1.4142f : 1f) * asked.cell;
                if (!swims[g] || !Goes(g, k) || now >= far[g]) continue;
                far[g] = now;
                todo.Enqueue(g, now);
            }
        }
        var bad = Enumerable.Range(0, floor.Length).Where(k => swims[k] && into[k] && far[k] > most && Round(k).Any(g => !swims[g] && into[g] && Goes(g, k))).ToHashSet();
        var list = new List<(Vector3, float, int)>();
        while (bad.Count > 0)
        {
            var some = new List<int> { bad.OrderByDescending(k => far[k]).First() };
            bad.Remove(some[0]);
            for (int at = 0; at < some.Count; at++)
            {
                var near = new List<int>();
                int c = cellOf[some[at]];
                for (int j = -8; j <= 8; j++)
                    for (int i = -8; i <= 8; i++)
                        if (c % wide + i >= 0 && c % wide + i < wide && c / wide + j >= 0 && c / wide + j < deep)
                            for (int g = first[c + j * wide + i]; g < first[c + j * wide + i + 1]; g++) if (bad.Remove(g)) near.Add(g);
                some.AddRange(near);
            }
            int w = some[0];
            list.Add((new Vector3(X(cellOf[w]), High(w), Z(cellOf[w])), far[w], some.Count));
        }
        return list;
    }

    public string Rim(int most = 1)
    {
        var said = new System.Text.StringBuilder();
        var rims = new List<(float rise, int held, int leaves)>();
        for (int k = 0; k < floor.Length; k++)
        {
            if (!into[k] || outOf[k]) continue;
            int c = cellOf[k], x = c % wide, z = c / wide;
            for (int d = 0; d < 9; d++)
            {
                int i = x + d % 3 - 1, j = z + d / 3 - 1;
                if (i < 0 || j < 0 || i >= wide || j >= deep) continue;
                for (int g = first[j * wide + i]; g < first[j * wide + i + 1]; g++) if (outOf[g]) rims.Add((High(g) - High(k), k, g));
            }
        }
        foreach (var (rise, held, leaves) in rims.OrderBy(r => r.rise).Take(most))
        {
            int c = cellOf[held], y0 = Mathf.RoundToInt(High(held));
            said.Append($"  rim {rise:0.00}: held ({X(c):0.0}, {High(held):0.00}, {Z(c):0.0}) under {roof[held]:0.00}, leaves {High(leaves):0.00} under {roof[leaves]:0.00}\n");
            for (int j = -5; j <= 5; j++)
            {
                for (int i = -7; i <= 7; i++)
                {
                    int o = c + j * wide + i, best = -1;
                    for (int g = first[o]; g < first[o + 1]; g++) if (best < 0 || Mathf.Abs(High(g) - High(held)) < Mathf.Abs(High(best) - High(held))) best = g;
                    said.Append(best < 0 ? "      ." : $"{High(best) - High(held),6:0.0}{(!fits[best] ? "x" : !into[best] ? "?" : outOf[best] ? "+" : "-")}");
                }
                said.Append('\n');
            }
        }
        return said.ToString();
    }

    public string Column(float x, float z)
    {
        int c = CellAt(x, z);
        if (c < 0) return "outside";
        string all = $"({x:0.0}, {z:0.0}) water {water[c]:0.0}:";
        for (int k = first[c]; k < first[c + 1]; k++) all += $" {floor[k]:0.00}{(roof[k] < Open ? $" under {roof[k]:0.00}" : "")} {Name(on[k])}{(fits[k] ? "" : " no room")}{(swims[k] ? " swims" : "")}{(into[k] ? " in" : "")}{(outOf[k] ? " out" : "")};";
        for (int w = wallFirst[c]; w < wallFirst[c + 1]; w++) all += $" wall {wallLo[w]:0.00}-{wallHi[w]:0.00}";
        return all;
    }

    public string Said()
    {
        int been = into.Count(b => b);
        return $"{asked.name}: {wide * asked.cell:0} x {deep * asked.cell:0} m, {floor.Length} floors, {been * asked.cell * asked.cell:0} m2 come to, {fits.Count(f => f) * asked.cell * asked.cell:0} m2 in all";
    }

    public string WayOut(Vector3 from)
    {
        int start = Enumerable.Range(0, floor.Length).Where(k => fits[k]).OrderBy(k => (Spot(k) - from).sqrMagnitude).First();
        var came = new Dictionary<int, int> { [start] = -1 };
        var todo = new Queue<int>();
        todo.Enqueue(start);
        while (todo.TryDequeue(out int k))
        {
            if (AtTheEdge(cellOf[k])) return Walked(came, k);
            foreach (int g in Goings(k)) if (came.TryAdd(g, k)) todo.Enqueue(g);
        }
        return "no way out";
    }

    string Walked(Dictionary<int, int> came, int k)
    {
        var way = new List<Vector3>();
        for (; k >= 0; k = came[k]) way.Add(Spot(k));
        way.Reverse();
        return string.Join("\n", way.Select((p, i) => $"    ({p.x:0.00}, {p.y:0.00}, {p.z:0.00}){(i > 0 && p.y - way[i - 1].y > 0.4f ? $" up {p.y - way[i - 1].y:0.00}" : "")} {Name(on[CellAt(p.x, p.z) is var c ? Enumerable.Range(first[c], first[c + 1] - first[c]).OrderBy(g => Mathf.Abs(High(g) - p.y)).First() : 0])}"));
    }

    public bool Edge(int c) => AtTheEdge(c);

    public Vector3 MiddleOf(int c) => new(X(c), water[c], Z(c));

    public bool FreeAfloat(int c, float lifted, float draws, float stands)
    {
        float level = water[c] + lifted;
        for (int k = first[c]; k < first[c + 1]; k++) if (floor[k] > level - draws && floor[k] < level + stands || floor[k] <= level - draws && roof[k] < level + stands && roof[k] > level - draws) return false;
        return !WalledIn(c, level - draws, level + stands) && first[c + 1] > first[c] && floor[first[c]] <= level - draws;
    }
}
