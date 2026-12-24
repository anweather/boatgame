using System.Collections.Generic;
using UnityEngine;

// A door leaf hung in a building's doorway (C62, the owner: "We need doors on the houses that opens if you interact and it's unlocked"): its own kit recipe in its own frame (x from the hinge along the leaf, y up from its foot, z through it with the street side at -thick, the hinge on the inner face, or the street face when it swings out), hung at one jamb with its hinge at its inner face, turned about the hinge's upright by an angle (0 shut in the doorway), opening inward so it never swings over the street, or, where its doorway opens onto its own porch, outward over the porch (swing); it opens to the widest angle up to Most whose whole swing touches nothing the recipe draws (ClearTo); a doorway's leaf is chosen among its ways (a Choice: one leaf at either jamb, the seed's jamb first, or a pair of leaves, one at each (BoneDoors says the order), each with its top lower by a little more if none folds back flat), a way counting only where each leaf at rest stands out of every room's walking space (a body's width round it), every threshold and off the plot's edges (RestsClear); the first whose every leaf folds back flat (or, swung out, stands square to its doorway: enough), else the one whose least swing is widest, worked out once the recipe is whole, the first time its leaves are asked for; a store's never opens; with it its latch cord (moves with the leaf, hung out on its street face while it is shut and unlocked; Open draws it without; As draws it open, shut with its cord out, or shut and barred, a store's always barred) and its locked sign from outside (a bar across the doorway, the building's frame). OverTheStreet is how far its swing comes nearer the street than its doorway's face (inward) or the plot's street edge (outward). Plain sums: the Unity half swings the leaf and gives it its collider.
public sealed class KitLeaf
{
    public enum Drawn { Open, Shut, Barred }

    public const float Gap = 0.02f, Step = 2.5f, Most = 180f, Along = 0.1f, Up = 0.15f, Edge = 0.01f, Around = 0.15f;

    public readonly KitRecipe leaf;
    public readonly List<KitSolid> cord = new(), bar = new();
    public readonly Vector3 hinge;
    public readonly int side, swing;
    public readonly float wide, high, thick, face;
    public readonly bool store;
    public float opens;
    public int doorway;

    public KitLeaf(KitRecipe leaf, Vector3 hinge, int side, int swing, float wide, float high, float thick, float face, bool store)
    {
        this.leaf = leaf;
        this.hinge = hinge;
        this.side = side;
        this.swing = swing;
        this.wide = wide;
        this.high = high;
        this.thick = thick;
        this.face = face;
        this.store = store;
    }

    public KitLeaf Moved(Vector3 by)
    {
        var l = new KitLeaf(leaf, hinge + by, side, swing, wide, high, thick, face + by.z, store) { opens = opens, doorway = doorway };
        l.cord.AddRange(cord);
        foreach (var s in bar) l.bar.Add(s.Moved(Quaternion.identity, by, s.part));
        return l;
    }

    public Quaternion Turn(float degrees) => Quaternion.Euler(0f, -side * swing * degrees, 0f);

    public Vector3 Place(Vector3 local, float degrees) => hinge + Turn(degrees) * Mirrored(local);

    Vector3 Mirrored(Vector3 p) => new Vector3(side * p.x, p.y, swing > 0 ? p.z : p.z + thick);

    KitSolid Mirrored(KitSolid s)
    {
        var q = s.turn;
        if (side < 0) q = new Quaternion(q.x, -q.y, -q.z, q.w);
        return new KitSolid(s.shape, s.look, s.part, Mirrored(s.at), s.size, q, s.tris, s.course, s.bone);
    }

    public IEnumerable<KitSolid> At(float degrees, bool cordOut = true)
    {
        var by = Turn(degrees);
        foreach (var s in leaf.near) yield return Mirrored(s).Moved(by, hinge, -1);
        if (!cordOut) yield break;
        foreach (var s in cord) yield return Mirrored(s).Moved(by, hinge, -1);
    }

    public IEnumerable<KitSolid> Open => As(Drawn.Open);

    public IEnumerable<KitSolid> As(Drawn d)
    {
        if (store || d == Drawn.Barred)
        {
            foreach (var s in At(0f, false)) yield return s;
            foreach (var s in bar) yield return s;
            yield break;
        }
        foreach (var s in d == Drawn.Open ? At(opens, false) : At(0f, true)) yield return s;
    }

    public IEnumerable<KitSolid> Shut => At(0f);

    public IEnumerable<Vector3> Samples(float degrees)
    {
        for (float u = Edge; u <= wide - Edge + 1e-4f; u = u + Along > wide - Edge && u < wide - Edge - 1e-4f ? wide - Edge : u + Along)
            for (float y = Edge; y <= high - Edge + 1e-4f; y = y + Up > high - Edge && y < high - Edge - 1e-4f ? high - Edge : y + Up)
            {
                yield return Place(new Vector3(u, y, -thick + Edge), degrees);
                yield return Place(new Vector3(u, y, -Edge), degrees);
            }
    }

    public bool RestsClear(KitRecipe r)
    {
        if (opens < 0f) return false;
        Bounds(opens, out var lo, out var hi);
        float b = KitRecipe.Body;
        foreach (var q in r.rooms)
            if (hi.x > q.lo.x - b && lo.x < q.hi.x + b && hi.z > q.lo.z - b && lo.z < q.hi.z + b) return false;
        foreach (var t in r.thresholds)
            if (hi.x > t.lo.x && lo.x < t.hi.x && hi.z > t.lo.z && lo.z < t.hi.z) return false;
        return lo.x >= 0f && hi.x <= r.frontage && lo.z >= 0f && hi.z <= r.depth;
    }

    public float OverTheStreet()
    {
        float edge = swing > 0 ? face : 0f, most = 0f;
        for (float a = 0f; a <= opens + 1e-3f; a += Step)
            foreach (var p in Samples(a)) most = Mathf.Max(most, edge - p.z);
        return most;
    }

    public void Bounds(float degrees, out Vector3 lo, out Vector3 hi)
    {
        lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        hi = -lo;
        foreach (var s in At(degrees, false))
        {
            s.Bounds(out var a, out var b);
            lo = Vector3.Min(lo, a);
            hi = Vector3.Max(hi, b);
        }
    }

    public static bool Holds(KitSolid s, Vector3 p)
    {
        var local = new Quaternion(-s.turn.x, -s.turn.y, -s.turn.z, s.turn.w) * (p - s.at);
        float hx = s.size.x * 0.5f, hy = s.size.y * 0.5f, hz = s.size.z * 0.5f;
        if (Mathf.Abs(local.y) > hy) return false;
        bool round = s.shape == SolidShape.Round || s.shape == SolidShape.Smooth || s.shape == SolidShape.Cone || s.shape == SolidShape.Dome || s.shape == SolidShape.RoundThatch;
        if (!round) return Mathf.Abs(local.x) <= hx && Mathf.Abs(local.z) <= hz;
        float a = local.x / Mathf.Max(hx, 1e-4f), b = local.z / Mathf.Max(hz, 1e-4f);
        return a * a + b * b <= 1f;
    }

    public void Reached(out Vector3 lo, out Vector3 hi)
    {
        float reach = wide + Around;
        lo = new Vector3(hinge.x - reach, hinge.y, hinge.z - reach);
        hi = new Vector3(hinge.x + reach, hinge.y + high, hinge.z + reach);
    }

    public readonly struct Boxed
    {
        public readonly KitSolid solid;
        public readonly Vector3 lo, hi;

        public Boxed(KitSolid solid)
        {
            this.solid = solid;
            solid.Bounds(out lo, out hi);
        }

        public bool Holds(Vector3 p) => p.x >= lo.x && p.x <= hi.x && p.y >= lo.y && p.y <= hi.y && p.z >= lo.z && p.z <= hi.z && KitLeaf.Holds(solid, p);
    }

    public List<Boxed> Near(KitRecipe r)
    {
        Reached(out var lo, out var hi);
        return Near(r, lo, hi);
    }

    public static List<Boxed> Near(KitRecipe r, Vector3 lo, Vector3 hi)
    {
        var near = new List<Boxed>();
        foreach (var list in new[] { r.near, r.within })
            foreach (var s in list)
            {
                var b = new Boxed(s);
                if (b.hi.x > lo.x && b.lo.x < hi.x && b.hi.y > lo.y && b.lo.y < hi.y && b.hi.z > lo.z && b.lo.z < hi.z) near.Add(b);
            }
        return near;
    }

    public string FirstHit(List<Boxed> near, float degrees)
    {
        var points = new List<Vector3>(Samples(degrees));
        var lo = points[0];
        var hi = lo;
        foreach (var p in points)
        {
            lo = Vector3.Min(lo, p);
            hi = Vector3.Max(hi, p);
        }
        foreach (var s in near)
        {
            if (s.hi.x < lo.x || s.lo.x > hi.x || s.hi.y < lo.y || s.lo.y > hi.y || s.hi.z < lo.z || s.lo.z > hi.z) continue;
            foreach (var p in points)
                if (s.Holds(p)) return System.FormattableString.Invariant($"{s.solid.look} at {p.x:0.00}, {p.y:0.00}, {p.z:0.00}");
        }
        return null;
    }

    public float ClearTo(KitRecipe r) => ClearTo(Near(r));

    public float ClearTo(List<Boxed> near)
    {
        if (FirstHit(near, 0f) != null) return -1f;
        float clear = 0f;
        for (float a = Step; a <= Most + 1e-3f; a += Step)
        {
            if (FirstHit(near, a) != null) break;
            clear = a;
        }
        return clear;
    }

    public const float Bites = 5f, FrameTo = 10f;
    public static readonly float[] Heights = { 0.12f, 0.35f, 0.7f, 1.1f, 1.45f, 1.8f };

    public static List<Vector3> GrownNear(KitRecipe r, Vector3 lo, Vector3 hi)
    {
        var near = new List<Vector3>();
        foreach (var g in r.grown)
        {
            if (g.shown == GrownShown.Plain) continue;
            for (int i = 0; i < g.triangles.Count; i += 3)
            {
                Vector3 a = g.vertices[g.triangles[i]], b = g.vertices[g.triangles[i + 1]], c = g.vertices[g.triangles[i + 2]], p = Vector3.Min(a, Vector3.Min(b, c)), q = Vector3.Max(a, Vector3.Max(b, c));
                if (p.x > hi.x || q.x < lo.x || p.y > hi.y || q.y < lo.y || p.z > hi.z || q.z < lo.z) continue;
                near.Add(a);
                near.Add(b);
                near.Add(c);
            }
        }
        return near;
    }

    public float GrownClearTo(List<Vector3> near)
    {
        if (near.Count == 0) return Most;
        for (float a = FrameTo; a <= Most + 1e-3f; a += Step)
            foreach (float y in Heights)
                if (y < high && Crossed(near, Place(new Vector3(Along, y, -thick * 0.5f), a), Place(new Vector3(wide, y, -thick * 0.5f), a))) return a - Bites;
        return Most;
    }

    static bool Crossed(List<Vector3> near, Vector3 from, Vector3 to)
    {
        var way = to - from;
        for (int i = 0; i < near.Count; i += 3)
        {
            Vector3 a = near[i], e = near[i + 1] - a, f = near[i + 2] - a, h = Vector3.Cross(way, f);
            float d = Vector3.Dot(e, h);
            if (Mathf.Abs(d) < 1e-9f) continue;
            var s = from - a;
            float u = Vector3.Dot(s, h) / d;
            if (u < 0f || u > 1f) continue;
            var q = Vector3.Cross(s, e);
            float v = Vector3.Dot(way, q) / d, t = Vector3.Dot(f, q) / d;
            if (v >= 0f && u + v <= 1f && t >= 0f && t <= 1f) return true;
        }
        return false;
    }

    public sealed class Choice
    {
        public readonly List<KitLeaf[]> ways = new();
        public float enough = Most, widest = Most;

        public KitLeaf[] Settle(KitRecipe r)
        {
            KitLeaf[] best = null;
            float bestOpens = float.MinValue;
            var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var hi = -lo;
            foreach (var way in ways)
                foreach (var l in way)
                {
                    l.Reached(out var a, out var b);
                    lo = Vector3.Min(lo, a);
                    hi = Vector3.Max(hi, b);
                }
            var near = Near(r, lo, hi);
            var grown = GrownNear(r, lo, hi);
            foreach (var way in ways)
            {
                float least = float.MaxValue;
                foreach (var l in way)
                {
                    l.opens = l.store ? 0f : l.ClearTo(near);
                    if (!l.store && !l.RestsClear(r)) l.opens = -1f;
                    if (!l.store && l.opens > 0f) l.opens = Mathf.Min(Mathf.Min(l.opens, widest), l.GrownClearTo(grown));
                    least = Mathf.Min(least, l.store ? Most : l.opens);
                    if (least <= bestOpens) break;
                }
                if (least >= enough - 1e-3f) return way;
                if (least > bestOpens)
                {
                    bestOpens = least;
                    best = way;
                }
            }
            return best;
        }
    }

    public KitLeaf Looked(System.Func<string, string> look)
    {
        var l = new KitLeaf(leaf.Restyled(look), hinge, side, swing, wide, high, thick, face, store) { opens = opens, doorway = doorway };
        foreach (var s in cord) l.cord.Add(s.Looked(look(s.look)));
        foreach (var s in bar) l.bar.Add(s.Looked(look(s.look)));
        return l;
    }
}
