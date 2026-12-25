// Fits a grown village plan to a ground by a cost for the grown village experiment (#1495), the steering Merrell says his method lacks: the cost is the slope under each building's footprint, each way's grade past its kind's steepest, anything in the water, and the landing and the shore ends away from the water's edge; the whole plan is first turned and moved over the ground's landable shore, then each node is nudged a step at a time, a step taken only if it lowers the cost and every piece and building still hangs as one of the example's.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class GroundFit
{
    public const float Sample = 2f, InWater = 25f, Shore = 0.3f, ShoreHigh = 2.5f, NudgeTolerance = 10f;

    readonly InletGround ground;
    readonly Grower grower;

    public GroundFit(InletGround ground, Grower grower)
    {
        this.ground = ground;
        this.grower = grower;
    }

    public static float Steepest(FjordWay kind) => kind switch
    {
        FjordWay.Lane or FjordWay.Track => FjordVillage.LaneSteepest,
        FjordWay.Alley => FjordVillage.AlleySteepest,
        _ => FjordVillage.PathSteepest,
    };

    public float Cost(VPlan g) => Cost(g, out _, out _, out _);

    public float Cost(VPlan g, out float slope, out float grade, out float shore)
    {
        slope = grade = shore = 0f;
        foreach (var h in g.houses)
        {
            var c = g.Corners(h);
            float lo = float.MaxValue, hi = float.MinValue;
            for (int i = 0; i <= 3; i++)
                for (int j = 0; j <= 3; j++)
                {
                    var p = Vector2.Lerp(Vector2.Lerp(c[0], c[1], i / 3f), Vector2.Lerp(c[3], c[2], i / 3f), j / 3f);
                    if (!ground.Inside(p, 2f)) slope += 1000f;
                    else if (ground.Water(p.x, p.y)) slope += InWater;
                    float y = ground.Height(p.x, p.y);
                    lo = Mathf.Min(lo, y);
                    hi = Mathf.Max(hi, y);
                }
            slope += (hi - lo) * (hi - lo);
        }
        foreach (var e in g.edges)
        {
            var a = g.nodes[e.a].at;
            var b = g.nodes[e.b].at;
            float len = Vector2.Distance(a, b), most = Steepest(e.kind);
            int n = Mathf.Max(1, Mathf.CeilToInt(len / Sample));
            float prev = ground.Height(a.x, a.y);
            for (int i = 1; i <= n; i++)
            {
                var p = Vector2.Lerp(a, b, i / (float)n);
                if (!ground.Inside(p, 2f)) grade += 1000f;
                else if (ground.Water(p.x, p.y)) grade += InWater * 0.4f;
                float y = ground.Height(p.x, p.y);
                float over = Mathf.Abs(y - prev) / (len / n) - most;
                if (over > 0f) grade += 20f * over * (len / n);
                prev = y;
            }
        }
        var l = g.nodes[g.landing].at;
        float lh = ground.Height(l.x, l.y);
        float band = lh < Shore ? Shore - lh : lh > ShoreHigh ? lh - ShoreHigh : 0f;
        shore += 20f * band * band + Sq(ground.ToWater(l.x, l.y) / 5f);
        foreach (var n in g.nodes)
            if (n.tag == "shore") shore += Sq(ground.ToWater(n.at.x, n.at.y) / 10f);
        return slope + grade + shore;
    }

    static float Sq(float v) => v * v;

    public static VPlan Moved(VPlan g, Vector2 from, Vector2 to, float turn)
    {
        var m = new VPlan { landing = g.landing };
        foreach (var n in g.nodes) m.nodes.Add(new VNode(to + Grower.Rotate(n.at - from, turn)) { tag = n.tag, piece = n.piece, turn = n.turn + turn });
        foreach (var e in g.edges) m.edges.Add(new VEdge(e.a, e.b, e.kind, e.width));
        foreach (var h in g.houses) m.houses.Add(new VHouse { edge = h.edge, side = h.side, t = h.t, back = h.back, facing = h.facing, size = h.size, door = h.door, use = h.use, name = h.name });
        return m;
    }

    public (VPlan rigid, VPlan nudged, float rigidCost, float nudgedCost, int moves) Fit(VPlan g)
    {
        var from = g.nodes[g.landing].at;
        var spots = new List<Vector2>();
        for (float z = ground.from.y + 20f; z < ground.to.y - 20f; z += 4f)
            for (float x = ground.from.x + 20f; x < ground.to.x - 20f; x += 4f)
            {
                float y = ground.Height(x, z);
                if (y >= Shore && y <= ShoreHigh && ground.ToWater(x, z) <= 8f) spots.Add(new Vector2(x, z));
            }
        var best = new (float cost, Vector2 at, float turn)[spots.Count];
        Parallel.For(0, spots.Count, i =>
        {
            best[i] = (float.MaxValue, spots[i], 0f);
            for (float turn = 0f; turn < 360f; turn += 10f)
            {
                float c = Cost(Moved(g, from, spots[i], turn));
                if (c < best[i].cost) best[i] = (c, spots[i], turn);
            }
        });
        var pick = best.OrderBy(b => b.cost).ThenBy(b => b.at.x).ThenBy(b => b.at.y).First();
        Vector2 at = pick.at;
        float rot = pick.turn, cost = pick.cost;
        foreach (float step in new[] { 4f, 2f, 1f, 0.5f })
        {
            bool better = true;
            while (better)
            {
                better = false;
                foreach (var (dx, dz, dr) in new[] { (step, 0f, 0f), (-step, 0f, 0f), (0f, step, 0f), (0f, -step, 0f), (0f, 0f, step), (0f, 0f, -step) })
                {
                    float c = Cost(Moved(g, from, at + new Vector2(dx, dz), rot + dr));
                    if (c < cost - 1e-3f)
                    {
                        cost = c;
                        at += new Vector2(dx, dz);
                        rot += dr;
                        better = true;
                    }
                }
            }
        }
        var rigid = Moved(g, from, at, rot);
        var nudged = Moved(rigid, at, at, 0f);
        float now = cost;
        int moves = 0;
        for (int pass = 0; pass < 8; pass++)
        {
            int before = moves;
            for (int n = 0; n < nudged.nodes.Count; n++)
                foreach (float step in new[] { 1f, 0.5f })
                    for (int k = 0; k < 8; k++)
                    {
                        var d = VPlan.Heading(k * 45f) * step;
                        var old = nudged.nodes[n].at;
                        nudged.nodes[n].at = old + d;
                        if (!Sound(nudged, n))
                        {
                            nudged.nodes[n].at = old;
                            continue;
                        }
                        float c = Cost(nudged);
                        if (c < now - 1e-3f)
                        {
                            now = c;
                            moves++;
                        }
                        else nudged.nodes[n].at = old;
                    }
            if (moves == before) break;
        }
        return (rigid, nudged, cost, now, moves);
    }

    bool Sound(VPlan g, int moved)
    {
        var touched = new HashSet<int> { moved };
        foreach (var e in g.edges)
            if (e.a == moved || e.b == moved)
            {
                touched.Add(e.a);
                touched.Add(e.b);
            }
        foreach (int n in touched)
        {
            var h = g.Halves(n);
            var p = new Piece(h, h.Length == 1 ? g.nodes[n].tag : "", n);
            if (!grower.pieces.Any(e => e.Matches(p, NudgeTolerance))) return false;
        }
        foreach (var e in g.edges)
        {
            if (e.a != moved && e.b != moved) continue;
            var a = g.nodes[e.a].at;
            var b = g.nodes[e.b].at;
            for (int n = 0; n < g.nodes.Count; n++)
                if (n != e.a && n != e.b && Vector2.Distance(g.nodes[n].at, VPlan.Closest(g.nodes[n].at, a, b)) < Grower.Clear) return false;
            foreach (var f in g.edges)
                if (f.a != e.a && f.a != e.b && f.b != e.a && f.b != e.b && VPlan.SegmentGap(a, b, g.nodes[f.a].at, g.nodes[f.b].at) < Grower.Clear) return false;
        }
        var corners = g.houses.Select(g.Corners).ToList();
        for (int i = 0; i < corners.Count; i++)
        {
            var e = g.edges[g.houses[i].edge];
            if (!touched.Contains(e.a) && !touched.Contains(e.b)) continue;
            if (Grower.OnAWay(g, corners[i])) return false;
            for (int j = 0; j < corners.Count; j++)
                if (j != i && Grower.Overlap(corners[i], corners[j], 0.3f)) return false;
        }
        return true;
    }
}
