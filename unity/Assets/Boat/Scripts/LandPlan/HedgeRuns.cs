using System.Collections.Generic;
using UnityEngine;

// An island's planted hedges as what a body cannot pass (#1807): each thorn joined to those whose leaves touch its own, a gap wider than that left open, laid in cells of 4 m so only the few round a walker are looked at. Past answers where a step ends: it slides along the hedge, and a body found inside one is never pushed out, only kept from going deeper, so nobody is jolted.
public sealed class HedgeRuns
{
    public const float Joins = 2.3f, Half = 0.5f, Cell = 4f, High = 2.4f, Slack = 1e-3f;
    const int Rounds = 4;

    public readonly struct Run
    {
        public readonly Vector2 a, b;
        public readonly float bottom, top;

        public Run(PlantedPiece a, PlantedPiece b)
        {
            (this.a, this.b) = (a.Local, b.Local);
            bottom = Mathf.Min(a.at.y, b.at.y);
            top = Mathf.Max(a.at.y, b.at.y) + High;
        }

        public Vector2 Nearest(Vector2 p)
        {
            var ab = b - a;
            return a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        }

        public float Off(Vector2 p) => (Nearest(p) - p).magnitude;
    }

    public readonly List<Run> runs = new();
    readonly Dictionary<(int, int), List<int>> near = new();

    public static HedgeRuns Of(List<PlantedPiece> pieces)
    {
        var thorns = pieces.FindAll(p => p.hedge);
        if (thorns.Count == 0) return null;
        var made = new HedgeRuns();
        var before = new Dictionary<(int, int), List<PlantedPiece>>();
        foreach (var thorn in thorns)
        {
            var at = CellOf(thorn.Local);
            int laid = made.runs.Count;
            for (int n = 0; n < 9; n++)
                if (before.TryGetValue((at.x + n % 3 - 1, at.z + n / 3 - 1), out var others)) made.Join(thorn, others);
            if (made.runs.Count == laid) made.Add(new Run(thorn, thorn));
            if (!before.TryGetValue(at, out var list)) before[at] = list = new List<PlantedPiece>();
            list.Add(thorn);
        }
        return made;
    }

    void Join(PlantedPiece thorn, List<PlantedPiece> others)
    {
        foreach (var o in others)
            if ((o.Local - thorn.Local).sqrMagnitude <= Joins * Joins) Add(new Run(o, thorn));
    }

    public float Off(Vector2 p)
    {
        float least = 1f + Half;
        if (near.TryGetValue(CellOf(p), out var here))
            foreach (int k in here) least = Mathf.Min(least, runs[k].Off(p));
        return least;
    }

    static (int x, int z) CellOf(Vector2 p) => (Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell));

    void Add(Run run)
    {
        float reach = Half + 1f;
        var (x0, z0) = CellOf(Vector2.Min(run.a, run.b) - Vector2.one * reach);
        var (x1, z1) = CellOf(Vector2.Max(run.a, run.b) + Vector2.one * reach);
        for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
            {
                if (!near.TryGetValue((x, z), out var list)) near[(x, z)] = list = new List<int>();
                list.Add(runs.Count);
            }
        runs.Add(run);
    }

    public Vector3 Past(Vector3 from, Vector3 to, float room, float low, float high)
    {
        Vector2 was = new(from.x, from.z), at = new(to.x, to.z);
        if (!near.TryGetValue(CellOf(at), out var here)) return to;
        for (int round = 0; round < Rounds; round++)
        {
            bool moved = false;
            foreach (int k in here)
            {
                var r = runs[k];
                if (r.top < to.y + low || r.bottom > to.y + high) continue;
                float keeps = Mathf.Min(Half + room, r.Off(was));
                if (r.Off(at) >= keeps - Slack) continue;
                if (round == Rounds - 1) return new Vector3(from.x, to.y, from.z);
                var on = r.Nearest(at);
                var way = at - on;
                if (way.sqrMagnitude < 1e-8f) way = was - on;
                if (way.sqrMagnitude < 1e-8f) return new Vector3(from.x, to.y, from.z);
                at = on + way.normalized * keeps;
                moved = true;
            }
            if (!moved) break;
        }
        return new Vector3(at.x, to.y, at.y);
    }
}
