using System.Collections.Generic;
using UnityEngine;

// The roads that go out of one gate of a city's wall and back in by another (C70): the pieces of the streets outside that hold two crossings, each with its points, so the wall can go round them.
public static class CityWallLoops
{
    public const float LoopGatesApart = 20f;

    public static int RoadsOutAndBackIn(CityPlan plan) => plan.wall == null || !plan.wall.Stands ? 0 : OutAndBackIn(plan, plan.wall, true).Count;

    internal static List<(List<WallPoint> points, float length, List<Vector2> crossings)> OutAndBackIn(CityPlan plan, CityWall wall, bool atTheRuns)
    {
        var at = new List<Vector2>();
        var half = new List<float>();
        var end = new List<bool>();
        var crossing = new List<bool>();
        var edges = new List<List<int>>();
        int Node(Vector2 p, float h, bool isEnd)
        {
            at.Add(p);
            half.Add(h);
            end.Add(isEnd);
            crossing.Add(false);
            edges.Add(new List<int>());
            return at.Count - 1;
        }
        void Link(int a, int b)
        {
            edges[a].Add(b);
            edges[b].Add(a);
        }
        var atARun = new List<bool>();
        bool CrossesARun(Vector2 a, Vector2 b)
        {
            foreach (var run in wall.runs)
                foreach (var (p, q) in run.Segments())
                    if (CityLines.Cross(a, b, p, q, out _)) return true;
            return false;
        }
        void Crossing(int n, Vector2 a, Vector2 b)
        {
            bool run = CrossesARun(a, b);
            if (!run && atTheRuns) return;
            crossing[n] = true;
            while (atARun.Count <= n) atARun.Add(false);
            atARun[n] = run;
        }
        foreach (var s in plan.streets)
        {
            if (s.island || s.kind == CityStreetKind.Bridge || s.way.points.Count < 2) continue;
            var along = new List<Vector2>(CityWalls.Along(s.way, CityWalls.Step));
            int last = -1;
            for (int k = 0; k < along.Count; k++)
            {
                if (wall.Inside(along[k]))
                {
                    if (last >= 0) Crossing(last, along[k - 1], along[k]);
                    last = -1;
                    continue;
                }
                int n = Node(along[k], s.way.halfWidth, k == 0 || k == along.Count - 1);
                if (last >= 0) Link(last, n);
                else if (k > 0) Crossing(n, along[k - 1], along[k]);
                last = n;
            }
        }
        int streetNodes = at.Count;
        var cells = new Dictionary<long, List<int>>();
        for (int i = 0; i < streetNodes; i++)
        {
            long key = CityWallPoints.Key(at[i], CityWallPoints.Cell);
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<int>();
            l.Add(i);
        }
        for (int i = 0; i < streetNodes; i++)
        {
            if (!end[i]) continue;
            int cx = Mathf.FloorToInt(at[i].x / CityWallPoints.Cell), cy = Mathf.FloorToInt(at[i].y / CityWallPoints.Cell);
            for (int dy = -2; dy <= 2; dy++)
                for (int dx = -2; dx <= 2; dx++)
                    if (cells.TryGetValue(((long)(cx + dx) << 32) ^ (uint)(cy + dy), out var l))
                        foreach (int j in l)
                            if (j != i && !edges[i].Contains(j) && (at[j] - at[i]).magnitude <= half[i] + half[j] + CityRoads.JoinWithin) Link(i, j);
        }
        foreach (var a in plan.areas)
        {
            if (wall.Inside(a.at)) continue;
            int n = Node(a.at, 0f, false);
            var rim = a.radius > 0f ? null : new List<Vector2>(CityWallOutside.AreaPoints(a));
            for (int i = 0; i < streetNodes; i++)
            {
                if (!end[i]) continue;
                float reach = half[i] + CityRoads.JoinWithin;
                bool on = a.radius > 0f ? (at[i] - a.at).magnitude <= a.radius + reach : rim.Exists(q => (q - at[i]).magnitude <= reach + CityWalls.Step);
                if (on) Link(n, i);
            }
        }
        var gone = new bool[at.Count];
        var degree = new int[at.Count];
        var leaves = new Queue<int>();
        for (int i = 0; i < at.Count; i++)
        {
            degree[i] = edges[i].Count;
            if (degree[i] <= 1 && !crossing[i]) leaves.Enqueue(i);
        }
        while (leaves.Count > 0)
        {
            int i = leaves.Dequeue();
            if (gone[i]) continue;
            gone[i] = true;
            foreach (int j in edges[i])
                if (!gone[j] && --degree[j] <= 1 && !crossing[j]) leaves.Enqueue(j);
        }
        var loops = new List<(List<WallPoint>, float, List<Vector2>)>();
        var seen = new bool[at.Count];
        for (int i = 0; i < at.Count; i++)
        {
            if (gone[i] || seen[i]) continue;
            var part = new List<int>();
            var queue = new Queue<int>();
            queue.Enqueue(i);
            seen[i] = true;
            while (queue.Count > 0)
            {
                int c = queue.Dequeue();
                part.Add(c);
                foreach (int j in edges[c])
                    if (!gone[j] && !seen[j])
                    {
                        seen[j] = true;
                        queue.Enqueue(j);
                    }
            }
            var crossings = new List<Vector2>();
            foreach (int c in part)
                if (crossing[c] && !crossings.Exists(x => (x - at[c]).magnitude <= LoopGatesApart)) crossings.Add(at[c]);
            if (crossings.Count < 2 || !part.Exists(c => crossing[c] && atARun[c])) continue;
            var points = new List<WallPoint>();
            float length = 0f;
            foreach (int c in part)
            {
                if (c >= streetNodes) continue;
                points.Add(new WallPoint(at[c], half[c] + wall.style.Inner + CityWalls.StreetPad));
                length += CityWalls.Step;
            }
            loops.Add((points, length, crossings));
        }
        return loops;
    }

    internal static int Crossings(CityPlan plan, CityWall wall)
    {
        var crossings = new List<Vector2>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || s.way.points.Count < 2) continue;
            bool was = false;
            int k = 0;
            foreach (var p in CityWalls.Along(s.way, CityWalls.Step))
            {
                bool inside = wall.Inside(p);
                if (k++ > 0 && inside != was && !crossings.Exists(x => (x - p).magnitude <= LoopGatesApart)) crossings.Add(p);
                was = inside;
            }
        }
        return crossings.Count;
    }
}
