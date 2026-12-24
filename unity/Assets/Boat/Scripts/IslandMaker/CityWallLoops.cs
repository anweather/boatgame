using System.Collections.Generic;
using UnityEngine;

// The roads that go out of one gate of a city's wall and back in by another (C138): the streets outside as a net of points, joined where they meet or share a square, their dead ends taken off, and what is left in one piece with two crossings or more, one of them on a run.
public sealed class CityWallLoops
{
    public const float LoopGatesApart = 20f;
    const float Step = CityWalls.Step;

    sealed class Node
    {
        public Vector2 at;
        public float half;
        public bool street, end, crossing, atARun, gone, seen;
        public int degree;
        public readonly List<Node> links = new();
    }

    readonly CityPlan plan;
    readonly CityWall wall;
    readonly bool atTheRuns;
    readonly List<Node> nodes = new();

    CityWallLoops(CityPlan plan, CityWall wall, bool atTheRuns)
    {
        this.plan = plan;
        this.wall = wall;
        this.atTheRuns = atTheRuns;
    }

    public static int RoadsOutAndBackIn(CityPlan plan) => plan.wall == null || !plan.wall.Stands ? 0 : OutAndBackIn(plan, plan.wall, true).Count;

    internal static List<(List<WallPoint> points, float length)> OutAndBackIn(CityPlan plan, CityWall wall, bool atTheRuns)
    {
        var net = new CityWallLoops(plan, wall, atTheRuns);
        foreach (var s in plan.streets)
            if (!s.island && s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2) net.Street(s);
        net.JoinEnds();
        net.JoinAtTheSquares();
        net.DropDeadEnds();
        return net.Loops();
    }

    Node Add(Vector2 at, float half, bool street, bool end)
    {
        var n = new Node { at = at, half = half, street = street, end = end };
        nodes.Add(n);
        return n;
    }

    static void Link(Node a, Node b)
    {
        a.links.Add(b);
        b.links.Add(a);
    }

    void Street(CityStreet s)
    {
        var along = new List<Vector2>(CityWalls.Along(s.way, Step));
        Node last = null;
        for (int k = 0; k < along.Count; k++)
        {
            if (wall.Inside(along[k]))
            {
                if (last != null) Crossing(last, along[k - 1], along[k]);
                last = null;
                continue;
            }
            var n = Add(along[k], s.way.halfWidth, true, k == 0 || k == along.Count - 1);
            if (last != null) Link(last, n);
            else if (k > 0) Crossing(n, along[k - 1], along[k]);
            last = n;
        }
    }

    void Crossing(Node n, Vector2 a, Vector2 b)
    {
        bool run = CrossesARun(wall, a, b);
        if (!run && atTheRuns) return;
        n.crossing = true;
        n.atARun = run;
    }

    internal static bool CrossesARun(CityWall wall, Vector2 a, Vector2 b)
    {
        foreach (var run in wall.runs)
            foreach (var (p, q) in run.Segments())
                if (CityLines.Cross(a, b, p, q, out _)) return true;
        return false;
    }

    void JoinEnds()
    {
        var cells = new Dictionary<long, List<Node>>();
        foreach (var n in nodes)
        {
            long key = CityWallPoints.Key(n.at, CityWallPoints.Cell);
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<Node>();
            l.Add(n);
        }
        foreach (var n in nodes)
            if (n.end)
                foreach (var l in CityWallPoints.Round(cells, n.at, CityWallPoints.Cell, 2))
                    foreach (var o in l)
                        if (o != n && !n.links.Contains(o) && (o.at - n.at).magnitude <= n.half + o.half + CityRoads.JoinWithin) Link(n, o);
    }

    void JoinAtTheSquares()
    {
        var ends = nodes.FindAll(n => n.end);
        foreach (var a in plan.areas)
        {
            if (wall.Inside(a.at)) continue;
            var square = Add(a.at, 0f, false, false);
            var rim = a.radius > 0f ? null : new List<Vector2>(CityWallOutside.AreaPoints(a));
            foreach (var n in ends)
            {
                float reach = n.half + CityRoads.JoinWithin;
                if (a.radius > 0f ? (n.at - a.at).magnitude <= a.radius + reach : rim.Exists(q => (q - n.at).magnitude <= reach + Step)) Link(square, n);
            }
        }
    }

    void DropDeadEnds()
    {
        var leaves = new Queue<Node>();
        foreach (var n in nodes)
        {
            n.degree = n.links.Count;
            if (n.degree <= 1 && !n.crossing) leaves.Enqueue(n);
        }
        while (leaves.Count > 0)
        {
            var n = leaves.Dequeue();
            if (n.gone) continue;
            n.gone = true;
            foreach (var o in n.links)
                if (!o.gone && --o.degree <= 1 && !o.crossing) leaves.Enqueue(o);
        }
    }

    List<(List<WallPoint>, float)> Loops()
    {
        var loops = new List<(List<WallPoint>, float)>();
        foreach (var n in nodes)
        {
            if (n.gone || n.seen) continue;
            var part = Part(n);
            var crossings = new List<Vector2>();
            foreach (var c in part)
                if (c.crossing && !crossings.Exists(x => (x - c.at).magnitude <= LoopGatesApart)) crossings.Add(c.at);
            if (crossings.Count < 2 || !part.Exists(c => c.crossing && c.atARun)) continue;
            var points = new List<WallPoint>();
            foreach (var c in part)
                if (c.street) points.Add(new WallPoint(c.at, c.half + wall.style.Inner + CityWalls.StreetPad));
            loops.Add((points, points.Count * Step));
        }
        return loops;
    }

    static List<Node> Part(Node from)
    {
        var part = new List<Node> { from };
        from.seen = true;
        for (int k = 0; k < part.Count; k++)
            foreach (var o in part[k].links)
                if (!o.gone && !o.seen)
                {
                    o.seen = true;
                    part.Add(o);
                }
        return part;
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
