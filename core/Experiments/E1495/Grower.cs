// Grows a new village plan from a hand-made one's pieces for the grown village experiment (#1495), Merrell's graph grammar in its simplest form: from the landing, each open end of a way takes a node whose piece is one of the example's with an edge of the same kind turned to meet it, the edge's length one of the example's for that kind, a try thrown away where it would cross or crowd what is laid; past the plan's size only ends are taken, so every way ends as the example's do; then each example building is laid again at every node of its own piece, turned with it, where it neither overlaps nor hangs differently. Every choice is a Seeded hash of the seed and the step (D2).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Grower
{
    public const float NodeApart = 2.5f, Clear = 2.5f, HouseRoom = 0.8f, Tolerance = 3f;
    public const int Candidates = 60;

    public readonly VPlan example;
    public readonly List<Piece> pieces;
    readonly Dictionary<FjordWay, List<float>> lengths = new();
    readonly Dictionary<FjordWay, float> widths = new();
    readonly List<(int node, VHouse house, Vector2 offset, float turn, Vector2 door)> anchored = new();

    public Grower(VPlan example)
    {
        this.example = example;
        pieces = example.Pieces();
        foreach (var e in example.edges)
        {
            if (!lengths.TryGetValue(e.kind, out var l)) lengths[e.kind] = l = new List<float>();
            l.Add(example.Length(e));
            widths[e.kind] = e.width;
        }
        foreach (var l in lengths.Values) l.Sort();
        foreach (var h in example.houses)
        {
            var e = example.edges[h.edge];
            int node = h.t < 0.5f ? e.a : e.b;
            var (c, turn) = example.Pose(h);
            anchored.Add((node, h, c - example.nodes[node].at, turn, example.Door(h) - example.nodes[node].at));
        }
    }

    public enum Tries { Tried, HangsElsewhere, Overlaps, OnAWay }

    public readonly Dictionary<(FjordUse use, Tries why), int> tries = new();

    void Count(FjordUse use, Tries why) => tries[(use, why)] = tries.GetValueOrDefault((use, why)) + 1;

    public Piece PieceOf(int exampleNode) => pieces.First(p => p.node == exampleNode);

    static float U(int seed, int a, int b) => Seeded.Unit(seed, a, b);

    public VPlan Grow(int seed, out string why)
    {
        var g = new VPlan();
        int start = example.landing;
        g.nodes.Add(new VNode(example.nodes[start].at) { piece = start, turn = 0f, tag = example.nodes[start].tag });
        g.landing = 0;
        var open = new List<(int node, float angle, FjordWay kind)>();
        foreach (var h in PieceOf(start).halves) open.Add((0, h.angle, h.kind));
        int target = Mathf.RoundToInt(example.nodes.Count * (0.8f + 0.6f * U(seed, 1, 0)));
        int step = 0;
        while (open.Count > 0)
        {
            int k = Mathf.Min(open.Count - 1, (int)(U(seed, 2, step) * open.Count));
            var (u, angle, kind) = open[k];
            open.RemoveAt(k);
            step++;
            bool closing = g.nodes.Count >= target;
            if (!Place(g, seed, step, u, angle, kind, closing, open) && (closing || !Place(g, seed, step, u, angle, kind, true, open)))
            {
                why = $"no piece fits the open {kind} at node {u} after {g.nodes.Count} nodes";
                return null;
            }
        }
        Houses(g, seed);
        why = "";
        return g;
    }

    bool Place(VPlan g, int seed, int step, int u, float angle, FjordWay kind, bool ends, List<(int node, float angle, FjordWay kind)> open)
    {
        var cands = new List<(int node, int half, float order)>();
        foreach (var p in pieces)
        {
            if (p.node == example.landing || (ends && p.halves.Length != 1)) continue;
            for (int i = 0; i < p.halves.Length; i++)
                if (p.halves[i].kind == kind) cands.Add((p.node, i, U(seed, 3, step * 997 + cands.Count)));
        }
        var lens = lengths[kind];
        foreach (var (node, half, _) in cands.OrderBy(c => c.order).Take(Candidates))
        {
            var piece = PieceOf(node);
            float rho = angle + 180f - piece.halves[half].angle;
            for (int t = 0; t < 3; t++)
            {
                float len = lens[Mathf.Min(lens.Count - 1, (int)(U(seed, 4, step * 31 + t + node * 7) * lens.Count))];
                var p = g.nodes[u].at + VPlan.Heading(angle) * len;
                if (!Fits(g, u, p)) continue;
                g.nodes.Add(new VNode(p) { piece = node, turn = rho, tag = example.nodes[node].tag });
                int v = g.nodes.Count - 1;
                g.edges.Add(new VEdge(u, v, kind, widths[kind]));
                for (int i = 0; i < piece.halves.Length; i++)
                    if (i != half) open.Add((v, piece.halves[i].angle + rho, piece.halves[i].kind));
                return true;
            }
        }
        return false;
    }

    public static bool Fits(VPlan g, int u, Vector2 p)
    {
        var a = g.nodes[u].at;
        for (int n = 0; n < g.nodes.Count; n++)
        {
            if (n == u) continue;
            if (Vector2.Distance(g.nodes[n].at, p) < NodeApart) return false;
            if (Vector2.Distance(g.nodes[n].at, VPlan.Closest(g.nodes[n].at, a, p)) < Clear) return false;
        }
        foreach (var e in g.edges)
        {
            if (e.a == u || e.b == u)
            {
                if (Vector2.Distance(p, VPlan.Closest(p, g.nodes[e.a].at, g.nodes[e.b].at)) < Clear) return false;
                continue;
            }
            if (VPlan.SegmentGap(a, p, g.nodes[e.a].at, g.nodes[e.b].at) < Clear) return false;
        }
        return true;
    }

    void Houses(VPlan g, int seed)
    {
        var order = Enumerable.Range(0, g.nodes.Count).OrderBy(n => U(seed, 5, n)).ToList();
        var placed = new List<Vector2[]>();
        foreach (int n in order)
        {
            var node = g.nodes[n];
            foreach (var (_, house, offset, turn, door) in anchored.Where(a => a.node == node.piece))
            {
                var c = node.at + Rotate(offset, node.turn);
                var h = g.Hang(house.name, house.use, c, house.size, turn + node.turn, node.at + Rotate(door, node.turn));
                Count(house.use, Tries.Tried);
                if (!SameHanging(g, h, house))
                {
                    Count(house.use, Tries.HangsElsewhere);
                    continue;
                }
                var corners = g.Corners(h);
                if (placed.Any(o => Overlap(o, corners, HouseRoom)))
                {
                    Count(house.use, Tries.Overlaps);
                    continue;
                }
                if (OnAWay(g, corners))
                {
                    Count(house.use, Tries.OnAWay);
                    continue;
                }
                g.houses.Add(h);
                placed.Add(corners);
            }
        }
    }

    public bool SameHanging(VPlan g, VHouse h, VHouse model) => g.edges[h.edge].kind == example.edges[model.edge].kind && h.side == model.side && Mathf.Abs(h.back - model.back) < 0.75f && Mathf.Abs(Mathf.DeltaAngle(h.facing, model.facing)) < Tolerance;

    public bool HangsAsAny(VPlan g, VHouse h, float tolerance) => example.houses.Any(m => m.use == h.use && m.size == h.size && g.edges[h.edge].kind == example.edges[m.edge].kind && h.side == m.side && Mathf.Abs(h.back - m.back) < 0.75f && Mathf.Abs(Mathf.DeltaAngle(h.facing, m.facing)) < tolerance);

    public static Vector2 Rotate(Vector2 v, float degrees)
    {
        float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    public static bool OnAWay(VPlan g, Vector2[] corners)
    {
        foreach (var e in g.edges)
        {
            var a = g.nodes[e.a].at;
            var b = g.nodes[e.b].at;
            if (Inside(corners, a) || Inside(corners, b)) return true;
            for (int i = 0; i < 4; i++)
                if (VPlan.SegmentGap(a, b, corners[i], corners[(i + 1) % 4]) < e.width * 0.5f + 0.2f) return true;
        }
        return false;
    }

    public static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) inside = !inside;
        return inside;
    }

    public static bool Overlap(Vector2[] a, Vector2[] b, float room)
    {
        foreach (var poly in new[] { a, b })
            for (int i = 0; i < 4; i++)
            {
                var edge = poly[(i + 1) % 4] - poly[i];
                var axis = new Vector2(-edge.y, edge.x).normalized;
                float amin = a.Min(p => Vector2.Dot(p, axis)), amax = a.Max(p => Vector2.Dot(p, axis));
                float bmin = b.Min(p => Vector2.Dot(p, axis)), bmax = b.Max(p => Vector2.Dot(p, axis));
                if (amax + room <= bmin || bmax + room <= amin) return false;
            }
        return true;
    }

    public (int pieces, int missed, int houses, int housesMissed, List<string> what) Check(VPlan g, float tolerance)
    {
        var lines = g.edges.Select(e => (e.kind, e.width, new[] { g.nodes[e.a].at, g.nodes[e.b].at }));
        var builds = g.houses.Select(h =>
        {
            var (c, turn) = g.Pose(h);
            return (h.name, h.use, c, h.size, turn, g.Door(h));
        });
        string Tag(Vector2 p)
        {
            var near = g.nodes.OrderBy(n => Vector2.Distance(n.at, p)).First();
            return Vector2.Distance(near.at, p) < 1.5f ? near.tag : "";
        }
        var again = VPlan.Read(lines, builds, Tag, NodeApart * 0.8f);
        var what = new List<string>();
        int missed = 0;
        var ps = again.Pieces();
        foreach (var p in ps)
            if (!pieces.Any(e => e.Matches(p, tolerance)))
            {
                missed++;
                what.Add($"node at {again.nodes[p.node].at.x:0},{again.nodes[p.node].at.y:0}: {p}");
            }
        int hm = 0;
        foreach (var h in again.houses)
            if (!HangsAsAny(again, h, tolerance))
            {
                hm++;
                what.Add($"{h.name} hangs {h.back:0.0} m off a {again.edges[h.edge].kind}, turned {h.facing:0}");
            }
        return (ps.Count, missed, again.houses.Count, hm, what);
    }
}
