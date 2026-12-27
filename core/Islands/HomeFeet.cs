// The game's own feet on the home village without the game: the solids the game lays there (HomeVillageSolids' boxes and the shapes that stop one, the round huts' walls as Village lays them) under the very rules of Play/SailorFeet (OwnWalk, SailorDeeds.Stepped, GroundUnder), a sixtieth of a second a step, and what is walked, run or jumped in and out of a house or under a roof comes out as where the body was. With asItWas the look down takes the highest thing under three metres for the ground, as it did on the evening of 24 December.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class HomeFeet
{
    public const float Dt = 1f / 60f, Looks = 3f, Cell = 1f, EyesHigh = 1.6f, Round = 0.08f, Reaches = 0.3f;

    sealed class Shape
    {
        public string what;
        public readonly List<(Vector3 a, Vector3 b, Vector3 c, Vector3 n)> faces = new();
        readonly Dictionary<Vector2Int, List<int>> cells = new();

        public void Face(Vector3 a, Vector3 b, Vector3 c)
        {
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-14f) return;
            int k = faces.Count;
            faces.Add((a, b, c, n.normalized));
            for (int x = Mathf.FloorToInt((Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 0.1f) / Cell); x <= Mathf.FloorToInt((Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + 0.1f) / Cell); x++)
                for (int z = Mathf.FloorToInt((Mathf.Min(a.z, Mathf.Min(b.z, c.z)) - 0.1f) / Cell); z <= Mathf.FloorToInt((Mathf.Max(a.z, Mathf.Max(b.z, c.z)) + 0.1f) / Cell); z++)
                {
                    if (!cells.TryGetValue(new Vector2Int(x, z), out var l)) cells[new Vector2Int(x, z)] = l = new List<int>();
                    l.Add(k);
                }
        }

        public IReadOnlyList<int> Near(Vector3 p) => cells.TryGetValue(new Vector2Int(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.z / Cell)), out var l) ? l : Array.Empty<int>();

        public IEnumerable<Vector2Int> Cells => cells.Keys;

        public float Met(Vector3 from, float far, bool up)
        {
            float best = float.NaN;
            foreach (int k in Near(from))
            {
                var (a, b, c, n) = faces[k];
                if (up ? n.y >= -1e-4f : n.y <= 1e-4f) continue;
                if (!Over(a, b, c, from.x, from.z)) continue;
                float y = a.y - (n.x * (from.x - a.x) + n.z * (from.z - a.z)) / n.y, gone = up ? y - from.y : from.y - y;
                if (gone < 0f || gone > far || !float.IsNaN(best) && (up ? y >= best : y <= best)) continue;
                best = y;
            }
            return best;
        }

        static bool Over(Vector3 a, Vector3 b, Vector3 c, float x, float z)
        {
            float d0 = (b.x - a.x) * (z - a.z) - (b.z - a.z) * (x - a.x), d1 = (c.x - b.x) * (z - b.z) - (c.z - b.z) * (x - b.x), d2 = (a.x - c.x) * (z - c.z) - (a.z - c.z) * (x - c.x);
            return d0 >= 0f && d1 >= 0f && d2 >= 0f || d0 <= 0f && d1 <= 0f && d2 <= 0f;
        }
    }

    sealed class World : GroundUnder.Solids
    {
        public readonly List<Shape> shapes = new();
        public readonly Dictionary<Vector2Int, List<Shape>> near = new();
        public Func<Vector2, float> ground;
        readonly List<(Shape s, float top)> hits = new();

        public override int Down(Vector3 from)
        {
            hits.Clear();
            hits.Add((null, ground(new Vector2(from.x, from.z))));
            foreach (var s in Near(from))
                if (s.Met(from, 80f, false) is var top && !float.IsNaN(top)) hits.Add((s, top));
            return hits.Count;
        }

        public IReadOnlyList<Shape> Near(Vector3 p) => near.TryGetValue(new Vector2Int(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.z / Cell)), out var l) ? l : Array.Empty<Shape>();

        public override float Top(int i) => hits[i].top;

        public string What(int i) => i < 0 ? "nothing" : hits[i].s?.what ?? "the ground";

        public override float Below(int i, Vector3 from) => (hits[i].s?.Met(from, 80f, false) ?? float.NaN) is var y && !float.IsNaN(y) ? y : GroundUnder.Nothing;

        public override float Overhead(Vector3 from, float far)
        {
            float least = GroundUnder.Open;
            foreach (var s in Near(from))
                if (s.Met(from, far, true) is var y && !float.IsNaN(y)) least = Mathf.Min(least, y);
            return least;
        }
    }

    readonly World world = new();
    readonly bool asItWas;
    public readonly HomeVillagePlan plan;
    public readonly BodyNumbers numbers;
    public BodyState body = new();
    public string on = "", stoppedBy = "";

    public HomeFeet(HomeVillagePlan plan, HomeVillageShapes shapes, bool asItWas = false, bool felt = false)
    {
        this.plan = plan;
        this.asItWas = asItWas;
        numbers = OneBody.Numbers(felt);
        world.ground = plan.Ground;
        foreach (var b in HomeVillageSolids.Of(plan)) Box(b);
        foreach (var h in plan.huts.Where(h => h.Round && !h.kept))
        {
            float top = h.floor - HutPlan.FloorUp, low = h.raise == HomeRaise.Platform ? top - 0.4f : h.groundLow - 0.15f;
            if (top - low >= 0.05f) Disc("hut footing", new Vector3(h.at.x, top + 0.02f, h.at.y), h.Radius + 0.25f, top - low + 0.02f);
        }
        foreach (var h in plan.huts.Where(h => h.Round)) Hut(new HutPlan.Hut(new Vector3(h.at.x, h.floor - HutPlan.FloorUp, h.at.y), h.Radius, h.wall, h.peak - h.eaves, h.eaves, h.doorTo));
        foreach (var mesh in new[] { shapes.stops, shapes.waitsAndStops })
            foreach (var k in asItWas ? mesh.skins : HomeVillageSolids.Stopping(mesh))
            {
                var s = new Shape { what = k.look };
                for (int i = 0; i + 2 < k.triangles.Count; i += 3) s.Face(k.vertices[k.triangles[i]], k.vertices[k.triangles[i + 1]], k.vertices[k.triangles[i + 2]]);
                Lay(s);
            }
    }

    void Lay(Shape s)
    {
        world.shapes.Add(s);
        foreach (var c in s.Cells)
        {
            if (!world.near.TryGetValue(c, out var l)) world.near[c] = l = new List<Shape>();
            l.Add(s);
        }
    }

    public void Box(PlaceSolids.Box b)
    {
        var s = new Shape { what = b.what };
        Vector3 P(int x, int y, int z) => b.middle + b.turn * new Vector3(b.size.x * 0.5f * x, b.size.y * 0.5f * y, b.size.z * 0.5f * z);
        void Quad(Vector3 p, Vector3 q, Vector3 r, Vector3 t)
        {
            var n = Vector3.Cross(q - p, r - p);
            if (Vector3.Dot(n, (p + r) * 0.5f - b.middle) < 0f) (q, t) = (t, q);
            s.Face(p, q, r);
            s.Face(p, r, t);
        }
        foreach (int e in new[] { -1, 1 })
        {
            Quad(P(e, -1, -1), P(e, 1, -1), P(e, 1, 1), P(e, -1, 1));
            Quad(P(-1, e, -1), P(1, e, -1), P(1, e, 1), P(-1, e, 1));
            Quad(P(-1, -1, e), P(1, -1, e), P(1, 1, e), P(-1, 1, e));
        }
        Lay(s);
    }

    void Hut(HutPlan.Hut h)
    {
        int n = HutPlan.Panels(h.r);
        float step = 360f / n, half = step * 0.5f * Mathf.Deg2Rad, chord = 2f * h.r * Mathf.Sin(half), inset = h.r * Mathf.Cos(half);
        for (int k = 0; k < n; k++)
        {
            var turn = Quaternion.Euler(0f, h.doorTo + k * step, 0f);
            var middle = h.middle + turn * Vector3.forward * inset;
            if (k > 0) Box(new PlaceSolids.Box("hut wall", middle + Vector3.up * (h.wall * 0.5f), new Vector3(chord + 0.06f, h.wall, HutPlan.WallSolid), turn));
            else
            {
                const float rise = HutPlan.FloorUp + 0.02f, run = 0.9f;
                Box(new PlaceSolids.Box("hut threshold", middle + turn * new Vector3(0f, rise * 0.5f - 0.04f, run * 0.5f - 0.12f), new Vector3(run + 0.1f, 0.04f, chord - 0.1f), turn * Quaternion.Euler(0f, 90f, Mathf.Atan2(rise, run) * Mathf.Rad2Deg)));
            }
            if (k % 2 == 0 || k == n - 1) Box(new PlaceSolids.Box("hut post", h.middle + Quaternion.Euler(0f, h.doorTo + k * step + step * 0.5f, 0f) * Vector3.forward * (h.r + 0.1f) + Vector3.up * (h.wall * 0.5f), new Vector3(0.1f, h.wall, 0.1f), turn));
        }
        Disc("hut floor", h.middle + Vector3.up * HutPlan.FloorUp, h.r - 0.02f, HutPlan.FloorUp);
    }

    void Disc(string what, Vector3 top, float round, float deep)
    {
        for (int k = 0; k < 6; k++) Box(new PlaceSolids.Box(what, top + Vector3.down * (deep * 0.5f), new Vector3(round * 2f * Mathf.Cos(Mathf.PI / 12f), deep, round * 2f * Mathf.Sin(Mathf.PI / 12f)), Quaternion.Euler(0f, 30f * k, 0f)));
    }

    float Under(Vector3 p, out float ceiling, out string what)
    {
        ceiling = GroundUnder.Open;
        if (!asItWas)
        {
            float g = GroundUnder.Of(world, p, Looks, out int i, out ceiling);
            what = world.What(i);
            return g;
        }
        int n = world.Down(p + Vector3.up * Looks);
        float best = -1000f;
        what = "";
        for (int i = 0; i < n; i++)
            if (world.Top(i) > best) (best, what) = (world.Top(i), world.What(i));
        return best;
    }

    bool Walled(Vector3 eye, Vector3 step, out string by)
    {
        by = "";
        if (step.sqrMagnitude < 1e-8f) return false;
        var way = step.normalized;
        for (float d = 0f; d <= step.magnitude + Reaches; d += 0.03f)
            foreach (var s in world.Near(eye + way * d))
                foreach (int k in s.Near(eye + way * d))
                {
                    var (a, b, c, n) = s.faces[k];
                    if (Mathf.Abs(n.y) >= 0.45f || Vector3.Dot(n, way) > -0.3f || (Closest(a, b, c, eye + way * d) - (eye + way * d)).magnitude > Round) continue;
                    by = s.what;
                    return true;
                }
        return false;
    }

    static Vector3 Closest(Vector3 a, Vector3 b, Vector3 c, Vector3 p)
    {
        Vector3 ab = b - a, ac = c - a, ap = p - a;
        float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0f && d2 <= 0f) return a;
        var bp = p - b;
        float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0f && d4 <= d3) return b;
        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0f && d1 >= 0f && d3 <= 0f) return a + ab * (d1 / (d1 - d3));
        var cp = p - c;
        float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0f && d5 <= d6) return c;
        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0f && d2 >= 0f && d6 <= 0f) return a + ac * (d2 / (d2 - d6));
        float va = d3 * d6 - d5 * d4;
        if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return b + (c - b) * ((d4 - d3) / (d4 - d3 + (d5 - d6)));
        float all = 1f / (va + vb + vc);
        return a + ab * (vb * all) + ac * (vc * all);
    }

    public void Stand(Vector2 at, float high)
    {
        body = new BodyState { at = new Vector3(at.x, high, at.y) };
        body.at.y = Under(body.at, out _, out on);
    }

    public void Step(Vector3 heading, bool runs, bool jumps)
    {
        float ground = Under(body.at, out float ceiling, out on);
        var step = OwnWalk.Strides(numbers, body, new OwnWalk.Seen { heading = heading, runs = runs, hauls = 1f, going = Going(heading, ground), crouches = 1f, depth = -5f, wearySlows = 1f }, Dt);
        var next = body.at + step;
        float nextGround = Under(next, out float nextCeiling, out string onNext);
        bool walled = Walled(body.at + Vector3.up * EyesHigh, step, out string by);
        if (!asItWas && !walled && !GroundUnder.Fits(nextGround, body.at.y, nextCeiling, ceiling)) (walled, by) = (true, "too low");
        bool ontoIt = !asItWas && !walled && OwnWalk.LowThing(numbers, body, step, ground, nextGround) && OwnWalk.Level(numbers, ground, Under(next + step.normalized * OwnWalk.FootLong, out _, out _));
        if (walled) stoppedBy = by;
        else if (!ontoIt && !SailorDeeds.Stepped(false, body.inAir, ground, nextGround, step, body.at.y, numbers.scrambleUp)) stoppedBy = $"{onNext} {nextGround - ground:0.00} up";
        nextGround = OwnWalk.Goes(numbers, body, step, next, ground, nextGround, walled, Vector2.up * heading.magnitude, Dt, ontoIt);
        if (!asItWas) GroundUnder.Stopped(world, body, body.rise * Dt);
        OwnWalk.Falls(numbers, body, nextGround, jumps, -5f, Dt);
    }

    float Going(Vector3 heading, float ground)
    {
        if (body.inAir || heading.sqrMagnitude < 1e-6f) return 1f;
        return Footing.Climb((Under(body.at + heading.normalized * Footing.Ahead, out _, out _) - ground) / Footing.Ahead);
    }

    public float Goes(Vector2 to, float seconds, bool runs, Func<float, bool> jumps = null, float turned = 0f)
    {
        for (float t = 0f; t < seconds; t += Dt)
        {
            var way = to - new Vector2(body.at.x, body.at.z);
            if (way.magnitude < 0.15f) return t;
            Step(Quaternion.Euler(0f, turned, 0f) * new Vector3(way.x, 0f, way.y).normalized, runs, jumps != null && jumps(t));
        }
        return float.PositiveInfinity;
    }
}
