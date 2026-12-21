// A village plan as a graph for the grown village experiment (#1495): its ways' corners, ends and meetings as nodes, each stretch between them an edge of its way's kind, each building hung on its nearest edge by where along it, which side, how far back and how turned; read from a hand-made plan or from lines, and cut into its pieces: a node with the kinds of its edges and the angles between them (an end with what it ends at), and a building with its edge's kind, side, set-back and turn.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class VNode
{
    public Vector2 at;
    public string tag = "";
    public int piece = -1;
    public float turn;

    public VNode(Vector2 at) => this.at = at;
}

public sealed class VEdge
{
    public int a, b;
    public FjordWay kind;
    public float width;

    public VEdge(int a, int b, FjordWay kind, float width)
    {
        this.a = a;
        this.b = b;
        this.kind = kind;
        this.width = width;
    }
}

public sealed class VHouse
{
    public int edge, side;
    public float t, back, facing;
    public Vector2 size, door;
    public FjordUse use;
    public string name;
}

public readonly struct HalfEdge
{
    public readonly float angle;
    public readonly FjordWay kind;

    public HalfEdge(float angle, FjordWay kind)
    {
        this.angle = angle;
        this.kind = kind;
    }
}

public sealed class Piece
{
    public readonly HalfEdge[] halves;
    public readonly string tag;
    public readonly int node;

    public Piece(HalfEdge[] halves, string tag, int node)
    {
        this.halves = halves;
        this.tag = tag;
        this.node = node;
    }

    public override string ToString()
    {
        if (halves.Length == 1) return $"end of a {halves[0].kind} at {(tag == "" ? "nothing" : tag)}";
        var s = new List<string>();
        for (int i = 0; i < halves.Length; i++) s.Add($"{halves[i].kind} {Gap(halves, i):0}");
        return string.Join(", ", s);
    }

    public static float Gap(HalfEdge[] h, int i) => h.Length == 1 ? 360f : Mathf.Repeat(h[(i + 1) % h.Length].angle - h[i].angle, 360f);

    public bool Matches(Piece o, float tolerance)
    {
        if (halves.Length != o.halves.Length || tag != o.tag) return false;
        int n = halves.Length;
        for (int shift = 0; shift < n; shift++)
        {
            bool all = true;
            for (int i = 0; i < n && all; i++)
            {
                if (halves[i].kind != o.halves[(i + shift) % n].kind) all = false;
                else if (n > 1 && Mathf.Abs(Gap(halves, i) - Gap(o.halves, (i + shift) % n)) > tolerance) all = false;
            }
            if (all) return true;
        }
        return false;
    }
}

public sealed class VPlan
{
    public readonly List<VNode> nodes = new();
    public readonly List<VEdge> edges = new();
    public readonly List<VHouse> houses = new();
    public int landing;

    public Vector2 Dir(VEdge e) => (nodes[e.b].at - nodes[e.a].at).normalized;

    public float Length(VEdge e) => Vector2.Distance(nodes[e.a].at, nodes[e.b].at);

    public static float Angle(Vector2 d) => Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

    public static Vector2 Heading(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    public HalfEdge[] Halves(int n)
    {
        var list = new List<HalfEdge>();
        foreach (var e in edges)
        {
            if (e.a == n) list.Add(new HalfEdge(Angle(nodes[e.b].at - nodes[e.a].at), e.kind));
            else if (e.b == n) list.Add(new HalfEdge(Angle(nodes[e.a].at - nodes[e.b].at), e.kind));
        }
        return list.OrderBy(h => Mathf.Repeat(h.angle, 360f)).ToArray();
    }

    public (Vector2 centre, float turn) Pose(VHouse h)
    {
        var e = edges[h.edge];
        var a = nodes[e.a].at;
        var d = Dir(e);
        var left = new Vector2(-d.y, d.x);
        var centre = a + d * (h.t * Length(e)) + left * (h.side * h.back);
        return (centre, Angle(d) + h.facing);
    }

    public Vector2 Door(VHouse h)
    {
        var (c, turn) = Pose(h);
        var along = Heading(turn);
        return c + along * h.door.x + new Vector2(-along.y, along.x) * h.door.y;
    }

    public Vector2[] Corners(VHouse h)
    {
        var (c, turn) = Pose(h);
        var along = Heading(turn);
        var across = new Vector2(-along.y, along.x);
        Vector2 a = along * (h.size.x * 0.5f), b = across * (h.size.y * 0.5f);
        return new[] { c - a - b, c + a - b, c + a + b, c - a + b };
    }

    public int Loops()
    {
        var parent = Enumerable.Range(0, nodes.Count).ToArray();
        int Find(int x) => parent[x] == x ? x : parent[x] = Find(parent[x]);
        int loops = 0;
        foreach (var e in edges)
        {
            int ra = Find(e.a), rb = Find(e.b);
            if (ra == rb) loops++;
            else parent[ra] = rb;
        }
        return loops;
    }

    public List<Piece> Pieces()
    {
        var list = new List<Piece>();
        for (int n = 0; n < nodes.Count; n++)
        {
            var h = Halves(n);
            if (h.Length == 0) continue;
            list.Add(new Piece(h, h.Length == 1 ? nodes[n].tag : "", n));
        }
        return list;
    }

    public static VPlan Read(IEnumerable<(FjordWay kind, float width, Vector2[] line)> ways, IEnumerable<(string name, FjordUse use, Vector2 centre, Vector2 size, float turn, Vector2 door)> buildings, Func<Vector2, string> endTag, float snap)
    {
        var plan = new VPlan();
        var lines = ways.Select(w => (w.kind, w.width, line: w.line.ToList())).ToList();
        int NodeAt(Vector2 p)
        {
            for (int i = 0; i < plan.nodes.Count; i++)
                if (Vector2.Distance(plan.nodes[i].at, p) < 1.5f) return i;
            plan.nodes.Add(new VNode(p));
            return plan.nodes.Count - 1;
        }
        for (int li = 0; li < lines.Count; li++)
            foreach (int end in new[] { 0, lines[li].line.Count - 1 })
            {
                var p = lines[li].line[end];
                float best = snap;
                int bestLine = -1, bestSeg = -1;
                Vector2 bestAt = p;
                for (int lj = 0; lj < lines.Count; lj++)
                {
                    if (lj == li) continue;
                    var l = lines[lj].line;
                    for (int s = 1; s < l.Count; s++)
                    {
                        var q = Closest(p, l[s - 1], l[s]);
                        float d = Vector2.Distance(p, q);
                        if (d < best)
                        {
                            best = d;
                            bestLine = lj;
                            bestSeg = s;
                            bestAt = q;
                        }
                    }
                }
                if (bestLine < 0) continue;
                var target = lines[bestLine].line;
                if (Vector2.Distance(bestAt, target[bestSeg - 1]) < 1.5f) bestAt = target[bestSeg - 1];
                else if (Vector2.Distance(bestAt, target[bestSeg]) < 1.5f) bestAt = target[bestSeg];
                else target.Insert(bestSeg, bestAt);
                lines[li].line[end] = bestAt;
            }
        foreach (var (kind, width, line) in lines)
        {
            int prev = NodeAt(line[0]);
            for (int i = 1; i < line.Count; i++)
            {
                int next = NodeAt(line[i]);
                if (next == prev) continue;
                if (!plan.edges.Any(e => (e.a == prev && e.b == next) || (e.a == next && e.b == prev))) plan.edges.Add(new VEdge(prev, next, kind, width));
                prev = next;
            }
        }
        for (int n = 0; n < plan.nodes.Count; n++)
            if (plan.Halves(n).Length == 1) plan.nodes[n].tag = endTag(plan.nodes[n].at);
        foreach (var b in buildings) plan.houses.Add(plan.Hang(b.name, b.use, b.centre, b.size, b.turn, b.door));
        return plan;
    }

    public VHouse Hang(string name, FjordUse use, Vector2 centre, Vector2 size, float turn, Vector2 door)
    {
        int best = -1;
        float bestD = float.MaxValue;
        for (int i = 0; i < edges.Count; i++)
        {
            var e = edges[i];
            float d = Vector2.Distance(door, Closest(door, nodes[e.a].at, nodes[e.b].at)) + 0.25f * Vector2.Distance(centre, Closest(centre, nodes[e.a].at, nodes[e.b].at));
            if (d < bestD)
            {
                bestD = d;
                best = i;
            }
        }
        var edge = edges[best];
        var a = nodes[edge.a].at;
        var dir = Dir(edge);
        var left = new Vector2(-dir.y, dir.x);
        float t = Mathf.Clamp01(Vector2.Dot(centre - a, dir) / Length(edge));
        var foot = a + dir * (t * Length(edge));
        float off = Vector2.Dot(centre - foot, left);
        var along = Heading(turn);
        var across = new Vector2(-along.y, along.x);
        return new VHouse { name = name, use = use, edge = best, t = t, side = off >= 0f ? 1 : -1, back = Mathf.Abs(off), facing = Mathf.DeltaAngle(Angle(dir), turn), size = size, door = new Vector2(Vector2.Dot(door - centre, along), Vector2.Dot(door - centre, across)) };
    }

    public static Vector2 Closest(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        return a + ab * t;
    }

    public static bool Cross(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        float D(Vector2 p, Vector2 q, Vector2 r) => (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x);
        float d1 = D(c, d, a), d2 = D(c, d, b), d3 = D(a, b, c), d4 = D(a, b, d);
        return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
    }

    public static float SegmentGap(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        if (Cross(a, b, c, d)) return 0f;
        return Mathf.Min(Mathf.Min(Vector2.Distance(a, Closest(a, c, d)), Vector2.Distance(b, Closest(b, c, d))), Mathf.Min(Vector2.Distance(c, Closest(c, a, b)), Vector2.Distance(d, Closest(d, a, b))));
    }
}
