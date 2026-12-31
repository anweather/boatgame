using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What lies and hangs between the giant landing's houses, as building kit recipes placed on the plan's ground: the giant's own shut eye, ear and tail fin, the great ropes on their pads with the fist knots they end in, the ladders of poles between them, the boards over them where a way crosses, each house's four lashings, the pontoon and its gangway, the boats made of one shed scale, the stalls hung round the blowhole, the pearl lamps on their crooks, and what the riders dry, mend, sell and leave lying, each by a plain rule that keeps it off every way and doorway.
public static class GiantLandingWorks
{
    const string Weed = GiantGrowth.Weed, WornWeed = GiantGrowth.WornWeed, Scale = GiantGrowth.Scale, Thicket = GiantGrowth.Thicket, WornThicket = GiantGrowth.WornThicket;
    const float Round = 2f * Mathf.PI;
    public const float RungsFrom = 0.13f, RungRise = 0.19f;

    static float U(int k, int n, int salt) => CapGrowth.U(k, n, salt);

    static KitRecipe Recipe(string what, int seed, float coarse = 0f) => new(GiantLandingKit.Id, what, BuildingRole.Street, true, 0f, 0f, seed) { coarse = coarse };

    static Vector2 Toward(float a) => new(Mathf.Cos(a), Mathf.Sin(a));

    sealed class Site
    {
        public GiantLandingPlan p;
        public Func<Vector2, float> height;
        public readonly List<(KitRecipe, Vector3, float)> all = new();
        public readonly List<(Vector2 at, float room)> taken = new();

        public Vector3 On(Vector2 at, float up = 0f) => new(at.x, height(at) + up, at.y);

        public void Put(KitRecipe r, Vector2 at, float turn = 0f) => all.Add((r, On(at), turn));

        public void PutAt(KitRecipe r, Vector3 at, float turn = 0f) => all.Add((r, at, turn));

        public bool Free(Vector2 at, float room) => p.Off(at) > room && p.OffWalls(at) > 0.75f * room && p.OffRopes(at) > 0.6f * room && taken.All(o => Vector2.Distance(o.at, at) > room + o.room) && p.places.All(o => o.use is not (GiantUse.Green or GiantUse.Garden) || Vector2.Distance(o.at, at) > o.reach + 0.3f * room) && p.stalls.All(s => Vector2.Distance(s.at, at) > room + 1.1f);

        public bool Lay(KitRecipe r, Vector2 at, float turn, float room)
        {
            if (!Free(at, room)) return false;
            taken.Add((at, room));
            Put(r, at, turn);
            return true;
        }
    }

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces(GiantLandingPlan p, Func<Vector2, float> height)
    {
        var s = new Site { p = p, height = height };
        Beast(s);
        Ropes(s);
        Rungs(s);
        Crossings(s);
        Lashings(s);
        Knots(s);
        Quay(s);
        int n = 0;
        foreach (var (at, turn, up, sails) in p.boats) s.PutAt(Boat(n++, up, sails, height, at), new Vector3(at.x, up ? height(at) + 0.12f : -0.22f, at.y), turn);
        foreach (var (at, turn) in p.stalls) s.Put(Stall(n++, height, at, 90f - turn), at, 90f - turn);
        GiantLandingTown.Lay(p, height, (r, at, turn, room) =>
        {
            s.taken.Add((at, room));
            s.Put(r, at, turn);
        }, (r, at, turn) => s.PutAt(r, at, turn));
        Lamps(s);
        Hung(s);
        Garlands(s);
        GiantLandingYards.Lay(p, height, (r, at, turn, room) => s.Lay(r, at, turn, room), (r, at, turn) => s.PutAt(r, at, turn));
        Crust(s);
        return s.all;
    }

    public static KitRecipe Eye(Func<Vector2, float> height, float open = 0f, float looks = 0f)
    {
        var lid = SleepingBody.Lid;
        var mid = lid[lid.Length / 2];
        var r = Recipe("the shut eye", 1);
        var g = new Grown(r) { thrifty = open <= 0f };
        Vector3 Local(Vector2 q, float up) => new(q.x - mid.x, height(q) - height(mid) + up, q.y - mid.y);
        float Along(Vector2 q) => Mathf.Clamp01((q.x - lid[0].x) / (lid[^1].x - lid[0].x));
        Vector2 Raised(Vector2 q) => q + new Vector2(0f, 6.6f * open * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Along(q))), 0.75f));
        g.Tube(lid.Select(q => Local(Raised(q), 0.15f + 0.55f * open)).ToArray(), t => 0.2f + 0.62f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.04f + 0.92f * t)), 10, (_, _) => CityLooks.HideDark);
        foreach (float off in new[] { 5.6f, 7.6f })
            g.Tube(lid.Skip(2).SkipLast(2).Select(q => Local(q + new Vector2(0f, (off + 2.6f * open) * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((q.x - mid.x) / 21f, 2f)))), -0.1f)).ToArray(), t => (0.62f - 0.04f * off) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.02f + 0.96f * t)), 8, (_, _) => CityLooks.HideDark);
        for (int k = 0; k < 13; k++)
        {
            var q = Raised(CapLanding.At(lid, CapLanding.LengthOf(lid) * (0.06f + 0.88f * k / 12f), out _));
            float side = (k - 6f) / 6f, long_ = 3.4f - 0.9f * Mathf.Abs(side);
            var foot = Local(q, 0.1f + 0.55f * open);
            g.Tube(new[] { foot, foot + new Vector3(0.45f * side * long_, (-0.42f + 0.62f * open) * long_, -0.55f * long_), foot + new Vector3(0.9f * side * long_, (-0.55f + 1.1f * open) * long_, -1f * long_) }, t => 0.27f * (1f - 0.85f * t), 6, (_, _) => CityLooks.HideDark);
        }
        if (open <= 0f) return r;
        g.Tube(lid.Select(q => Local(q, 0.1f)).ToArray(), t => 0.12f + 0.36f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => CityLooks.HideDark);
        float wide = lid[^1].x - lid[0].x;
        const int across = 150, up = 34;
        Vector3 Ball(int i, int j)
        {
            float u = i / (float)across, v = j / (float)up;
            var q = CapLanding.At(lid, CapLanding.LengthOf(lid) * u, out _);
            Vector3 low = Local(q, 0.05f), high = Local(Raised(q), 0.1f + 0.5f * open);
            float bulge = Mathf.Sin(Mathf.PI * u) * open;
            return Vector3.Lerp(low, high, v) + new Vector3(0f, 0.55f, -1f) * (1.1f * bulge * Mathf.Sin(Mathf.PI * (0.12f + 0.76f * v))) + Vector3.up * 0.25f * open;
        }
        string Look(int i, int j)
        {
            var p = Ball(i, j);
            float x = p.x - looks * wide * 0.5f, y = (j + 0.5f) / up - 0.52f, off = new Vector2(x, y * 6.6f * EyeTall(open)).magnitude;
            return Mathf.Abs(x) < 0.75f && Mathf.Abs(y) < 0.46f ? CityLooks.HideDark : off < 3.1f ? CityLooks.OchreBoard : off < 3.7f ? CityLooks.RedBoard : CityLooks.ScaleInner;
        }
        foreach (bool turned in new[] { false, true }) g.Sheet(across, up, Ball, Look, false, turned);
        return r;
    }

    static float EyeTall(float open) => 0.55f + 0.45f * open;

    static void Beast(Site s)
    {
        s.PutAt(Eye(s.height), s.On(SleepingBody.Lid[SleepingBody.Lid.Length / 2]));
        Ear(s, new Vector2(166f, 246f));
        Fin(s);
        var nose = new Vector2(31.5f, 243f);
        var n = Recipe("the nostril", 2);
        var ng = new Grown(n) { thrifty = true };
        ng.Tube(new[] { new Vector2(34f, 238.5f), new Vector2(30.6f, 240.5f), new Vector2(30f, 244f), new Vector2(32.6f, 247.5f) }.Select(q => new Vector3(q.x - nose.x, s.height(q) - s.height(nose) + 0.05f, q.y - nose.y)).ToArray(), t => 0.25f + 0.7f * Mathf.Sin(Mathf.PI * t), 9, (_, _) => CityLooks.HideDark);
        s.PutAt(n, s.On(nose));
        var spine = SleepingBody.Spine;
        for (int k = 144; k < spine.Length - 6; k += 5)
        {
            var at = spine[k];
            if (s.height(at) < 2f || s.p.Off(at) < 1f || s.p.OffWalls(at) < 1.5f) continue;
            var plate = Recipe("a knob of the spine", k);
            var pg = new Grown(plate) { thrifty = true };
            var way = (spine[k + 1] - spine[k - 1]).normalized;
            float size = Mathf.Lerp(2.6f, 1.2f, k / (float)spine.Length) * (0.8f + 0.5f * U(k, 1, 8901));
            for (int row = 0; row < 2; row++)
                pg.Sheet(12, 5, (i, j) =>
                {
                    float a = Round * i / 12f, up = j / 5f, reach = size * (1f - 0.5f * row) * (1f - Mathf.Pow(up, 1.8f) * 0.92f) * (1f + 0.08f * CapGrowth.Wave(a, k + row, 2, 5));
                    return new Vector3(Mathf.Cos(a) * reach * 1.25f + 0.5f * size * up * up, -0.5f + size * (0.75f + 0.35f * row) * up, Mathf.Sin(a) * reach * 0.62f);
                }, (_, j) => j < 2 ? CityLooks.Hide : j < 4 ? CityLooks.HidePale : CityLooks.Stone, true);
            s.PutAt(plate, s.On(at), -Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
        }
    }

    static void Ear(Site s, Vector2 root)
    {
        var r = Recipe("the ear", 3);
        var g = new Grown(r) { thrifty = true };
        float foot = s.height(root);
        Vector3 On(float u, float v, float proud)
        {
            float wide = 8.5f * Mathf.Sin(Mathf.PI * (0.16f + 0.72f * v)) * (1f + 0.04f * CapGrowth.Wave(4f * v + u, 5, 2, 5));
            var q = root + new Vector2(17f * v + 0.2f * wide * u, 6.5f - 12f * v * v + 0.78f * wide * u);
            return new Vector3(q.x - root.x, Mathf.Max(s.height(q) - foot, -30f) + 0.25f + 2f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(v * 0.9f)) * (0.35f + 0.65f * u * u) + 0.3f * CapGrowth.Wave(3f * u + 5f * v, 6, 2, 4) * v + proud, q.y - root.y);
        }
        float Edge(int i, int j) => i is 0 or 16 || j is 0 or 14 ? 0f : 1f;
        g.Sheet(16, 14, (i, j) => On(-1f + i / 8f, j / 14f, 0.24f * Edge(i, j)), (i, j) => i is 0 or 15 || j == 13 ? CityLooks.HidePale : (i + j) % 7 == 0 ? CityLooks.HidePale : CityLooks.Hide, false, true);
        g.Sheet(16, 14, (i, j) => On(-1f + i / 8f, j / 14f, -0.2f * Edge(i, j)), (_, _) => CityLooks.Hide);
        s.PutAt(r, s.On(root));
    }

    static void Fin(Site s)
    {
        var root = new Vector2(464f, 121f);
        var r = Recipe("the tail's fin", 4);
        var g = new Grown(r) { thrifty = true };
        const float bearing = 198f;
        var along = Toward(bearing * Mathf.Deg2Rad);
        var across = new Vector2(-along.y, along.x);
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 On(float u, float v)
            {
                float sweep = 4f + 24f * u, wide = 7.5f * Mathf.Pow(Mathf.Max(0f, 1f - u), 0.6f) + 0.4f;
                var q = along * (sweep * 0.62f + wide * (v - 0.35f)) + across * (side * 15f * Mathf.Pow(u, 0.85f));
                return new Vector3(q.x, 2.4f + 15.5f * Mathf.Pow(u, 1.25f) - 2.2f * v * (1f - u) + 0.35f * Mathf.Sin(9f * v) * (1f - v) + 0.4f * CapGrowth.Wave(5f * u, 7, 1, 3), q.y);
            }
            foreach (bool under in new[] { false, true })
                g.Sheet(16, 7, (i, j) => On(i / 16f, j / 7f) + Vector3.up * (under ? -0.55f * (1f - i / 17f) * Mathf.Sin(Mathf.PI * j / 7f) : 0.55f * (1f - i / 17f) * Mathf.Sin(Mathf.PI * j / 7f)), (i, j) => j is 0 or 6 ? CityLooks.HideDark : (i + 2 * j) % 5 == 0 ? CityLooks.HidePale : CityLooks.Hide, false, under == side > 0f);
        }
        g.Tube(new[] { new Vector3(-along.x * 8f, 1.2f, -along.y * 8f), new Vector3(0f, 2.2f, 0f), new Vector3(along.x * 5f, 3.2f, along.y * 5f), new Vector3(along.x * 9f, 4.2f, along.y * 9f) }, t => 3.6f - 2.6f * t, 12, (i, _) => i % 5 == 0 ? CityLooks.HidePale : CityLooks.Hide);
        s.PutAt(r, new Vector3(root.x, s.height(root) - 2f, root.y));
    }

    static void Ropes(Site s)
    {
        int n = 0;
        foreach (var rope in s.p.ropes)
        {
            float length = CapLanding.LengthOf(rope.line), every = 12f;
            int parts = Mathf.Max(1, Mathf.RoundToInt(length / every));
            for (int k = 0; k < parts; k++, n++)
            {
                float a = length * k / parts, b = length * (k + 1) / parts;
                var mid = CapLanding.At(rope.line, 0.5f * (a + b), out _);
                var foot = s.On(mid);
                var r = Recipe("a great rope", n);
                var g = new Grown(r) { thrifty = true };
                int steps = Mathf.Max(3, Mathf.CeilToInt((b - a) / 0.9f));
                Vector3 On(float d)
                {
                    var q = CapLanding.At(rope.line, Mathf.Clamp(d, 0f, length), out _);
                    return s.On(q, rope.round * 0.92f + 0.1f) - foot;
                }
                var path = Enumerable.Range(0, steps + 1).Select(i => On(Mathf.Lerp(a, b, i / (float)steps))).ToArray();
                bool near = rope.kind != GiantRopeKind.Bare;
                g.shown = near ? GrownShown.Whole : GrownShown.Always;
                GiantGrowth.Laid(g, path, rope.round, n, near, a);
                g.shown = near ? GrownShown.Plain : GrownShown.Always;
                if (near) GiantGrowth.Laid(g, path, rope.round, n, false);
                g.shown = GrownShown.Whole;
                for (float d = Mathf.Ceil(a / 3f) * 3f; d < b; d += 3f)
                {
                    var q = CapLanding.At(rope.line, d, out _);
                    if (s.height(q) < 0.2f) continue;
                    var at = s.On(q, 0.02f) - foot;
                    CapGrowth.Boulder(g, at, new Vector3(rope.round + 0.26f, 0.12f, rope.round + 0.2f), 30f * d, (int)d, (int)(d / 3f) % 3 == 0 ? GiantGrowth.Barnacle : CityLooks.OldWeed);
                }
                g.shown = GrownShown.Always;
                s.PutAt(r, foot);
            }
        }
    }

    static void Rungs(Site s)
    {
        foreach (var w in s.p.ways.Where(w => w.kind is GiantWay.Arm or GiantWay.Girth or GiantWay.Climb or GiantWay.Fold or GiantWay.Ledge or GiantWay.Nape))
        {
            float length = CapLanding.LengthOf(w.line), d = 0.5f;
            bool ladder = w.kind is GiantWay.Arm or GiantWay.Girth;
            float past = ladder ? GiantLanding.RopeOff + 0.12f : w.kind == GiantWay.Climb ? 0.42f : 0f;
            KitRecipe r = null;
            Grown g = null;
            Vector3 foot = default;
            int n = 0, held = 0;
            for (; d < length - 0.4f; n++)
            {
                var on = CapLanding.At(w.line, d, out var way);
                float grade = Mathf.Abs(s.height(on + way * 0.8f) - s.height(on - way * 0.8f)) / 1.6f;
                if (grade < RungsFrom && !(ladder && n % 1 == 0))
                {
                    d += 0.4f;
                    continue;
                }
                float every = grade < RungsFrom ? 1.9f : Mathf.Clamp(RungRise / grade, 0.32f, 1.3f);
                if (r == null || held > 11)
                {
                    r = Recipe("a run of rungs", n);
                    g = new Grown(r) { thrifty = true };
                    foot = s.On(on);
                    s.PutAt(r, foot);
                    held = 0;
                }
                held++;
                var side = new Vector2(way.y, -way.x);
                float half = w.half + past;
                int poles = 2;
                for (int k = 0; k < poles; k++)
                {
                    float off = 0.14f * (k - (poles - 1) * 0.5f), jog = 0.12f * (U(n, k, 8911) - 0.5f);
                    Vector3 P(float across) => s.On(on + way * off + side * (across * half + jog), 0.075f) - foot;
                    g.Tube(new[] { P(-1f), P(-0.33f), P(0.33f), P(1f) }, _ => 0.075f, 6, (_, _) => U(n, k, 8912) < 0.4f ? WornThicket : Thicket);
                }
                if (ladder)
                {
                    g.shown = GrownShown.Whole;
                    foreach (float e in new[] { -1f, 1f }) GiantGrowth.Turns(g, s.On(on + side * (e * (w.half + GiantLanding.RopeOff)), GiantLanding.GreatRound * 0.92f + 0.1f) - foot, new Vector3(way.x, 0f, way.y), GiantLanding.GreatRound * 1.02f, 3, 0.026f);
                    g.shown = GrownShown.Always;
                }
                d += every;
            }
        }
        foreach (var name in new[] { GiantLanding.ClimbName, GiantLanding.FoldName, "the Watch" })
        {
            var w = s.p.Way(name);
            bool climb = name == GiantLanding.ClimbName, watch = name == "the Watch";
            float length = CapLanding.LengthOf(w.line);
            foreach (float e in climb ? new[] { -1f, 1f } : new[] { watch ? -1f : 1f })
                for (float d = climb ? 1.5f : watch ? 0.5f : 4f; d < length - 4.2f; d += 4f)
                {
                    var a = CapLanding.At(w.line, d, out var wa);
                    var b = CapLanding.At(w.line, d + 4f, out var wb);
                    a += new Vector2(wa.y, -wa.x) * (e * (w.half + 0.22f));
                    b += new Vector2(wb.y, -wb.x) * (e * (w.half + 0.22f));
                    var r = Recipe("a hand line", (int)(d * 7f));
                    var g = new Grown(r) { thrifty = true };
                    var foot = s.On(a);
                    GiantGrowth.Pole(g, Vector3.down * 0.05f, Vector3.up * 1.12f, 0.07f, (int)d);
                    GiantGrowth.Pad(g, Vector3.zero, 0.24f, (int)d);
                    GiantGrowth.Turns(g, Vector3.up * 0.95f, Vector3.up, 0.08f, 4, 0.024f);
                    Vector3 from = Vector3.up * 0.95f, to = s.On(b, 0.95f) - foot;
                    r.Rail(from - Vector3.up * 0.95f, to - Vector3.up * 0.95f);
                    CapGrowth.Rope(g, from, to, 0.14f, 0.055f, 8, CityLooks.GreatRope);
                    g.shown = GrownShown.Whole;
                    for (int k = 1; k < 5; k++)
                    {
                        float t = k / 5f;
                        CapGrowth.Puffball(g, Vector3.Lerp(from, to, t) - Vector3.up * (0.56f * t * (1f - t)), 0.06f, k, CityLooks.GreatRope);
                    }
                    s.PutAt(r, foot);
                }
        }
    }

    static void Crossings(Site s)
    {
        var seen = new List<Vector2>();
        foreach (var w in s.p.ways.Where(w => w.kind is GiantWay.Ledge or GiantWay.Spine or GiantWay.Nape or GiantWay.Fold or GiantWay.Hand or GiantWay.Climb))
            foreach (var rope in s.p.ropes)
                for (int i = 1; i < w.line.Length; i++)
                    for (int k = 1; k < rope.line.Length; k++)
                    {
                        if (!WaysThroughWalls.Crosses(w.line[i - 1], w.line[i], rope.line[k - 1], rope.line[k], out var on) || seen.Any(q => Vector2.Distance(q, on) < 0.6f)) continue;
                        seen.Add(on);
                        var way = (w.line[i] - w.line[i - 1]).normalized;
                        var side = new Vector2(way.y, -way.x);
                        var r = Recipe("boards over a rope", seen.Count);
                        var g = new Grown(r) { thrifty = true };
                        var foot = s.On(on);
                        float high = 2f * rope.round + 0.2f, reach = 0.5f + 2.6f * rope.round, half = Mathf.Min(1.5f, w.half);
                        int boards = Mathf.RoundToInt(2f * reach / 0.17f);
                        for (int b = 0; b < boards; b++)
                        {
                            float t = -1f + 2f * (b + 0.5f) / boards, up = high * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(t * 1.45f)), 0.8f) + 0.04f;
                            Vector3 P(float across) => s.On(on + way * (t * reach) + side * (across * half), up) - foot;
                            g.Tube(new[] { P(-1f), P(1f) }, _ => 0.085f, 6, (_, _) => b % 3 == 0 ? WornThicket : Thicket);
                        }
                        foreach (float e in new[] { -0.8f, 0.8f }) g.Tube(Enumerable.Range(0, 7).Select(q => s.On(on + way * ((-1f + q / 3f) * reach) + side * (e * half), high * Mathf.Pow(Mathf.Max(0f, Mathf.Cos((-1f + q / 3f) * 1.45f)), 0.8f) - 0.09f) - foot).ToArray(), _ => 0.07f, 6, (_, _) => WornThicket);
                        s.PutAt(r, foot);
                    }
    }

    public static (Vector2 at, float up) Tie(GiantLandingPlan p, Func<Vector2, float> height, Vector2 from)
    {
        var best = Vector2.zero;
        float near = float.MaxValue, round = 0f;
        foreach (var rope in p.ropes)
            for (int i = 1; i < rope.line.Length; i++)
            {
                var d = rope.line[i] - rope.line[i - 1];
                var q = rope.line[i - 1] + d * Mathf.Clamp01(Vector2.Dot(from - rope.line[i - 1], d) / Mathf.Max(1e-6f, d.sqrMagnitude));
                if (Vector2.Distance(from, q) < near) (near, best, round) = (Vector2.Distance(from, q), q, rope.round);
            }
        return (best, height(best) + round);
    }

    static void Lashings(Site s)
    {
        foreach (var b in s.p.buildings)
        {
            if (b.kit == GiantLandingKit.WellHouse) continue;
            bool great = b.kit is GiantLandingKit.BrowHouse or GiantLandingKit.Store;
            var r = Recipe("a house's lashings", b.seed);
            var g = new Grown(r) { thrifty = true };
            var foot = new Vector3(b.at.x, b.floor, b.at.y);
            foreach (float x in new[] { -1f, 1f })
                foreach (float z in new[] { 1f, -1f })
                {
                    var corner = b.at + b.Across * (x * (b.wide * 0.5f - 0.05f)) + b.front * (z * (b.deep * 0.5f - (z > 0f ? 0.85f : 1.4f)));
                    float high = great ? b.eaves * 0.75f : z > 0f ? b.eaves * 0.92f : 0f;
                    var aim = corner + b.Across * (x * (z > 0f ? 1.5f : 2.4f)) + b.front * (z > 0f ? 2.5f : 0f);
                    var (tie, up) = Tie(s.p, s.height, aim);
                    if (Vector2.Distance(tie, corner) > 11f)
                    {
                        tie = corner + b.Across * (x * 1.6f);
                        up = s.height(tie) + 0.12f;
                        GiantGrowth.Pad(g, s.On(tie) - foot, 0.4f, b.seed + (int)x);
                        g.Tube(Enumerable.Range(0, 9).Select(k => s.On(tie, 0.12f) - foot + new Vector3(0.2f * Mathf.Cos(Mathf.PI * k / 8f), 0.26f * Mathf.Sin(Mathf.PI * k / 8f), 0f)).ToArray(), _ => 0.04f, 6, (_, _) => CityLooks.GreatRope);
                    }
                    Vector3 from = new Vector3(corner.x, b.floor + high, corner.y) - foot, to = new Vector3(tie.x, up + 0.05f, tie.y) - foot;
                    float thick = great ? 0.05f : 0.032f;
                    CapGrowth.Rope(g, from, to, 0.05f, thick * 2f, 5, CityLooks.GreatRope);
                    CapGrowth.Rope(g, from + Vector3.down * 0.12f, to + new Vector3(0.12f, 0f, 0.1f), 0.09f, thick * 1.7f, 5, CityLooks.Rope);
                    var (next, nextUp) = Tie(s.p, s.height, tie + new Vector2(0.4f, 0.4f));
                    var axis = new Vector3(next.x - tie.x, nextUp - up, next.y - tie.y);
                    if (axis.sqrMagnitude < 1e-4f) axis = Vector3.forward;
                    float round = Mathf.Max(0.12f, up - s.height(tie));
                    g.shown = GrownShown.Whole;
                    GiantGrowth.Turns(g, to, axis, round, 5, thick * 0.95f);
                    GiantGrowth.Turns(g, from, Vector3.up, 0.09f, 4, 0.025f);
                    var mid = Vector3.Lerp(from, to, 0.5f) - Vector3.up * 0.06f;
                    GiantGrowth.Pole(g, mid - (to - from).normalized * 0.22f, mid + (to - from).normalized * 0.22f + Vector3.up * 0.03f, 0.035f, 2);
                    GiantGrowth.Turns(g, mid, to - from, 0.045f, 3, 0.018f, CityLooks.Dulse);
                    g.shown = GrownShown.Always;
                }
            s.PutAt(r, foot);
        }
    }

    static void Knots(Site s)
    {
        void Fist(Vector2 at, float reach, int number, float up)
        {
            var r = Recipe("a great knot", number);
            var g = new Grown(r) { shown = GrownShown.Whole };
            GiantGrowth.Knot(g, Vector3.up * up, reach, number);
            g.shown = GrownShown.Always;
            CapGrowth.Boulder(g, Vector3.zero, new Vector3(reach * 1.15f, 0.25f, reach * 1.1f), 30f * number, number, GiantGrowth.Barnacle);
            for (int k = 0; k < 5; k++) GiantGrowth.KnottedCord(g, new Vector3(Mathf.Cos(1.3f * k) * reach * 0.95f, up + 0.1f, Mathf.Sin(1.3f * k) * reach * 0.95f), 0.5f + 0.2f * (k % 3), 3, number + k);
            s.Put(r, at);
        }
        int n = 0;
        foreach (var rope in s.p.ropes.Where(r => r.kind == GiantRopeKind.Great)) if (rope.name == GiantLanding.ArmName) Fist(rope.line[^1], 1.05f, n++, 1f);
        var arm = s.p.Way(GiantLanding.ArmName).line;
        var way = (arm[^1] - arm[^3]).normalized;
        foreach (float side in new[] { -1f, 1f }) Fist(GiantLanding.Knot + new Vector2(way.y, -way.x) * (side * 3.1f) - way * 1.2f, 1.45f, 10 + n++, 1.4f);
        foreach (float side in new[] { -1f, 1f }) Fist(s.p.Way(GiantLanding.ClimbName).line[0] + new Vector2(-1.5f, side * 2.3f), 0.8f, 20 + n++, 0.8f);
        foreach (var rope in s.p.ropes.Where(r => r.kind == GiantRopeKind.Great && r.name == "Sumun Girth")) Fist(rope.line[^1], 0.75f, 30 + n++, 0.75f);
        foreach (var rope in s.p.ropes.Where(r => r.name is "a brow girth")) Fist(rope.line[^1] + new Vector2(0f, -0.2f), 0.5f, 40 + n++, 0.45f);
    }

    static void Quay(Site s)
    {
        var r = Recipe("the pontoon", 91);
        var g = new Grown(r) { thrifty = true };
        const float top = GiantLanding.DeckHigh, half = 2.5f;
        float end = GiantLanding.QuayFoot.y - GiantLanding.QuayHead.y;
        void Deck(float x0, float x1, float z0, float z1)
        {
            int k = 0;
            for (float z = z0; z < z1 - 0.05f; z += 0.3f, k++)
                g.Tube(new[] { new Vector3(x0 - 0.16f * U(k, 1, 8921), top - 0.13f, z + 0.15f), new Vector3((x0 + x1) * 0.5f, top - 0.13f + 0.02f * (U(k, 3, 8921) - 0.5f), z + 0.15f), new Vector3(x1 + 0.16f * U(k, 2, 8921), top - 0.13f, z + 0.15f) }, _ => 0.142f, 7, (_, _) => U(k, 4, 8921) < 0.4f ? WornThicket : Thicket);
        }
        Deck(-half, half, 5f, end);
        Deck(-7.5f, 7.5f, 0f, 5f);
        foreach (float x in new[] { -1.9f, 0f, 1.9f })
            for (float z = 5.4f; z < end - 3f; z += 7.2f)
            {
                g.Tube(new[] { new Vector3(x, 0.32f, z), new Vector3(x, 0.32f, z + 6.8f) }, _ => 0.52f, 10, (i, _) => i % 5 < 2 ? CityLooks.OldLog : WornThicket);
                foreach (float o in new[] { 0.9f, 5.9f }) GiantGrowth.Turns(g, new Vector3(x, 0.32f, z + o), Vector3.forward, 0.52f, 3, 0.04f);
            }
        foreach (float z in new[] { 0.9f, 2.5f, 4.1f }) g.Tube(new[] { new Vector3(-7.6f, 0.32f, z), new Vector3(7.6f, 0.32f, z) }, _ => 0.52f, 10, (i, _) => i % 5 < 2 ? CityLooks.OldLog : WornThicket);
        foreach (float x in new[] { -half - 0.02f, half + 0.02f })
            for (float z = 8f; z < end - 1f; z += 5.6f)
            {
                GiantGrowth.Pole(g, new Vector3(x, -0.6f, z), new Vector3(x, top + 0.75f, z), 0.12f, (int)z);
                GiantGrowth.Turns(g, new Vector3(x, top + 0.3f, z), Vector3.up, 0.13f, 4, 0.035f);
                CapGrowth.Boulder(g, new Vector3(x + Mathf.Sign(x) * 0.3f, 0.35f, z + 1.6f), new Vector3(0.26f, 0.42f, 0.36f), 0f, (int)z, z % 2f < 1f ? GiantGrowth.Barnacle : CityLooks.OldWeed);
            }
        foreach (var (x, z) in new[] { (-6.9f, 0.6f), (6.9f, 0.6f), (-6.9f, 4.4f), (6.9f, 4.4f) })
        {
            GiantGrowth.Pole(g, new Vector3(x, -0.6f, z), new Vector3(x, top + 0.95f, z), 0.15f, (int)(x + z));
            GiantGrowth.Fist(g, new Vector3(x, top + 1.05f, z), 0.28f, (int)(x * 3f + z), false);
        }
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Pole(g, new Vector3(side * 2.1f, top - 0.2f, 6.1f), new Vector3(side * 1.7f, 6.2f, 5.9f), 0.13f, 3 + (int)side);
        foreach (float y in new[] { 5.75f, 5.1f }) GiantGrowth.Pole(g, new Vector3(-2.5f, y, 6f), new Vector3(2.5f, y, 6f), 0.09f, (int)(y * 3f));
        GiantGrowth.Fist(g, new Vector3(0f, 5.45f, 5.95f), 0.5f, 2);
        for (int k = 0; k < 8; k++) if (k is not (3 or 4)) GiantGrowth.KnottedCord(g, new Vector3(-1.45f + 0.415f * k, 5.05f, 5.95f), 0.75f + 0.35f * Mathf.Sin(1.7f * k), 4, k);
        foreach (float side in new[] { -1f, 1f }) GiantGrowth.Lamp(r, g, new Vector3(side * 2.25f, 5.05f, 5.95f), 0.5f, 0.27f);
        for (int k = 0; k < 5; k++) CapGrowth.Boulder(g, new Vector3(-5.6f + 0.95f * (k % 3), top + 0.28f + (k > 2 ? 0.5f : 0f), 2.4f + 0.7f * (k % 2)), new Vector3(0.48f, 0.4f, 0.4f), 30f * k, k, k % 2 == 0 ? CityLooks.DriedWeed : CityLooks.OldWeed);
        GiantGrowth.Net(g, (u, v) => new Vector3(-6.2f + 2.9f * u, top + 0.08f + 1.15f * Mathf.Sin(Mathf.PI * v) * (0.7f + 0.3f * Mathf.Sin(Mathf.PI * u)), 1.7f + 2f * v), 9, 8, 0.02f);
        GiantLandingYards.Stack(g, new Vector3(5.4f, top, 2.8f), 9, 3);
        GiantLandingYards.Stack(g, new Vector3(4.1f, top, 3.4f), 5, 4);
        GiantLandingYards.Coil(g, new Vector3(2.8f, top, 1f), 0.5f);
        GiantLandingYards.Coil(g, new Vector3(-1.5f, top, 17f), 0.42f);
        GiantLandingYards.Basket(g, new Vector3(1.7f, top, 30f), 0.34f, 3, GiantGrowth.Pearl);
        GiantLandingYards.Basket(g, new Vector3(1.6f, top, 31f), 0.3f, 4, CityLooks.Stockfish);
        GiantLandingYards.Basket(g, new Vector3(-1.75f, top, 41f), 0.36f, 5, CityLooks.Stockfish);
        s.PutAt(r, new Vector3(GiantLanding.QuayHead.x, 0f, GiantLanding.QuayHead.y));
        foreach (var (x, z) in new[] { (-2.05f, 20f), (2.05f, 33f), (-2.05f, 46f), (2.05f, 58f), (-2.05f, 63f) }) s.PutAt(Crook((int)z, 0f), new Vector3(GiantLanding.QuayHead.x + x, top, GiantLanding.QuayHead.y + z), x > 0f ? 180f : 0f);
        var gang = Recipe("the gangway", 92);
        var b = new Grown(gang) { thrifty = true };
        float far = GiantLanding.GangwayFoot.x + 1.2f - GiantLanding.QuayFoot.x - half, land = s.height(GiantLanding.GangwayFoot + new Vector2(1.2f, 0f)) + 0.14f;
        Vector3 G(float t, float z) => new(half - 0.4f + (far + 0.4f) * t, Mathf.Lerp(top + 0.02f, land, t) + 0.35f * Mathf.Sin(Mathf.PI * t), z);
        int logs = Mathf.RoundToInt(far / 0.24f);
        for (int k = 0; k <= logs; k++) b.Tube(new[] { G(k / (float)logs, -1.5f - 0.1f * U(k, 5, 8921)), G(k / (float)logs, 1.5f + 0.1f * U(k, 6, 8921)) }, _ => 0.115f, 6, (_, _) => k % 4 == 1 ? WornThicket : Thicket);
        foreach (float z in new[] { -1.2f, 0f, 1.2f }) b.Tube(Enumerable.Range(0, 9).Select(k => G(k / 8f, z) - Vector3.up * 0.22f).ToArray(), _ => 0.14f, 7, (_, _) => WornThicket);
        foreach (float z in new[] { -1.6f, 1.6f })
        {
            for (int k = 0; k < 6; k++)
            {
                GiantGrowth.Pole(b, G(k / 5f, z) - Vector3.up * 0.3f, G(k / 5f, z) + Vector3.up * 1.05f, 0.06f, k);
                if (k > 0) foreach (float y in new[] { 0.95f, 0.5f }) CapGrowth.Rope(b, G((k - 1) / 5f, z) + Vector3.up * y, G(k / 5f, z) + Vector3.up * y, 0.09f, y > 0.6f ? 0.055f : 0.03f, 5, y > 0.6f ? CityLooks.GreatRope : null);
            }
        }
        foreach (float t in new[] { 0.36f, 0.68f }) b.Tube(new[] { G(t, -1.8f) + new Vector3(0f, -G(t, 0f).y + 0.2f, 0f), G(t, 1.8f) + new Vector3(0f, -G(t, 0f).y + 0.2f, 0f) }, _ => 0.5f, 10, (_, _) => CityLooks.OldLog);
        foreach (float t in new[] { 0.36f, 0.68f }) foreach (float z in new[] { -1.1f, 1.1f }) GiantGrowth.Pole(b, G(t, z) + new Vector3(0f, -G(t, 0f).y + 0.3f, 0f), G(t, z) - Vector3.up * 0.2f, 0.1f, 2);
        s.PutAt(gang, new Vector3(GiantLanding.QuayFoot.x, 0f, 143f));
    }

    public static KitRecipe Boat(int number, bool up, bool sails, Func<Vector2, float> height, Vector2 at)
    {
        var r = Recipe(sails ? "a two-scale boat" : "a scale boat", 300 + number);
        var g = new Grown(r) { thrifty = true };
        float across = sails ? 1.15f : 0.85f + 0.15f * U(number, 1, 8931), along = sails ? 4.1f : 2.2f + 0.6f * U(number, 2, 8931), deep = sails ? 0.95f : 0.72f;
        bool over = up && number % 2 == 0;
        if (over)
        {
            g.at = Vector3.up * (deep + 0.05f);
            g.turn = Quaternion.Euler(3f, 0f, 174f);
        }
        else if (up) g.turn = Quaternion.Euler(0f, 0f, 9f);
        Vector3 Hull(float u, float v, float inset)
        {
            float a = Mathf.PI * u, sheer = 0.42f * Mathf.Pow(Mathf.Abs(v), 2.6f), full = Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(v), 2.4f)), 0.62f);
            float x = -Mathf.Cos(a) * (across * full - inset * Mathf.Min(1f, full * 2f)), y = deep * (1f - Mathf.Pow(Mathf.Max(0f, Mathf.Sin(a)), 0.62f) * Mathf.Lerp(0.35f, 1f, full)) + sheer + inset * Mathf.Sin(a);
            return new Vector3(x, y, v * along);
        }
        g.Sheet(14, 18, (i, j) => Hull(i / 14f, -1f + j / 9f, 0f), (i, j) => (j + (i is 6 or 7 ? 1 : 0)) % 4 == 0 ? GiantGrowth.WornScale : i is 0 or 13 ? CityLooks.ScaleEdge : Scale, false, true);
        g.Sheet(14, 18, (i, j) => Hull(i / 14f, -1f + j / 9f, 0.05f), (_, j) => j % 3 == 0 ? CityLooks.HidePale : CityLooks.ScaleInner);
        foreach (float side in new[] { 0f, 1f })
        {
            g.Tube(Enumerable.Range(0, 17).Select(k => Hull(side, -0.99f + 1.98f * k / 16f, 0f) + Vector3.up * 0.03f).ToArray(), _ => 0.045f, 6, (_, _) => Thicket);
            g.shown = GrownShown.Whole;
            for (int k = 1; k < 12; k++) GiantGrowth.Turns(g, Hull(side, -0.95f + 1.9f * k / 12f, 0f) + Vector3.up * 0.02f, Vector3.forward, 0.05f, 2, 0.013f);
            g.shown = GrownShown.Always;
        }
        for (int k = 0; k < 5; k++) g.Tube(Enumerable.Range(0, 9).Select(i => Hull(0.03f + 0.94f * i / 8f, -0.66f + 0.33f * k, 0.085f)).ToArray(), _ => 0.032f, 5, (_, _) => WornThicket);
        foreach (float v in sails ? new[] { -0.6f, 0.1f, 0.55f } : new[] { -0.4f, 0.25f }) g.Sheet(1, 1, (i, j) => { var q = Hull(i == 0 ? 0.13f : 0.87f, v, 0.05f); return new Vector3(q.x, deep * 0.62f, q.z + 0.24f * j); }, (_, _) => Thicket);
        if (over) return r;
        GiantGrowth.Pole(g, new Vector3(-0.3f, deep * 0.7f, -along * 0.7f), new Vector3(0.35f, deep * 0.9f, along * 0.5f), 0.03f, number);
        g.Leaf(2, 3, (i, j) => new Vector3(0.35f + 0.13f * (i - 1f) * Mathf.Sin(Mathf.PI * (0.2f + 0.7f * j / 3f)), deep * 0.9f, along * 0.5f + 0.62f * j / 3f), Thicket);
        GiantLandingYards.Coil(g, new Vector3(0.1f, 0.2f, along * 0.6f), 0.24f);
        if (number % 3 != 1) GiantLandingYards.Basket(g, new Vector3(0.05f, 0.16f, -along * 0.12f), 0.27f, number, number % 2 == 0 ? CityLooks.Stockfish : GiantGrowth.Pearl);
        if (!sails) return r;
        GiantGrowth.Pole(g, new Vector3(0f, 0.1f, 0.6f), new Vector3(0.05f, 6.2f, 0.45f), 0.085f, 2);
        Vector3 yardA = new(0.1f, 2.1f, 2.2f), yardB = new(0.1f, 6.5f, -1.3f);
        GiantGrowth.Pole(g, yardA, yardB, 0.055f, 4);
        var hung = new Vector3(0.12f, -0.1f, 0f);
        g.Tube(Enumerable.Range(0, 15).Select(k => Vector3.Lerp(yardA, yardB, 0.02f + 0.066f * k) + hung).ToArray(), t => 0.19f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (0.06f + 0.88f * t))), 0.4f), 9, (i, _) => i % 3 == 0 ? CityLooks.OldWeed : CityLooks.DriedWeed, (a, t) => 1f + 0.1f * CapGrowth.Wave(a + 14f * t, number, 2, 5));
        for (int k = 0; k < 6; k++) GiantGrowth.Turns(g, Vector3.Lerp(yardA, yardB, 0.1f + 0.16f * k) + new Vector3(0.09f, -0.07f, 0f), yardB - yardA, 0.19f, 3, 0.02f, k % 2 == 0 ? CityLooks.Dulse : null);
        CapGrowth.Rope(g, new Vector3(0.05f, 6.1f, 0.45f), Hull(0.5f, 0.97f, 0f) + Vector3.up * 0.5f, 0f, 0.028f, 2);
        foreach (float side in new[] { 0f, 1f }) CapGrowth.Rope(g, new Vector3(0.05f, 6f, 0.45f), Hull(side, -0.25f, 0f), 0f, 0.025f, 2);
        GiantGrowth.KnottedCord(g, new Vector3(0.05f, 6.15f, 0.4f), 0.9f, 4, number);
        return r;
    }

    public static KitRecipe Stall(int number, Func<Vector2, float> height, Vector2 at, float turn, float coarse = 0f)
    {
        var r = Recipe("a hung stall", 500 + number, coarse);
        var g = new Grown(r) { thrifty = true };
        var by = Quaternion.Euler(0f, turn, 0f);
        float up = height(at);
        float Low(float x, float z)
        {
            var q = by * new Vector3(x, 0f, z);
            return height(at + new Vector2(q.x, q.z)) - up;
        }
        const float half = 1.12f, high = 2.05f;
        foreach (float side in new[] { -1f, 1f })
        {
            var top = new Vector3(side * half, high, 0f);
            foreach (var (x, z) in new[] { (0.42f, -0.5f), (0.42f, 0.5f), (-0.3f, 0.05f) })
            {
                float fx = side * (half + x), low = Low(fx, z);
                GiantGrowth.Pole(g, new Vector3(fx, low, z), top + new Vector3(-side * 0.1f * x, 0.32f, -z * 0.25f), 0.05f, number + (int)(x * 9f));
                CapGrowth.Boulder(g, new Vector3(fx, low, z), new Vector3(0.16f, 0.07f, 0.15f), 0f, number, GiantGrowth.Barnacle);
            }
            GiantGrowth.Turns(g, top + Vector3.up * 0.1f, Vector3.up, 0.12f, 4, 0.024f, number % 3 == 0 ? CityLooks.Dulse : null);
        }
        GiantGrowth.Pole(g, new Vector3(-half - 0.4f, high + 0.03f, 0f), new Vector3(half + 0.4f, high + 0.05f, 0f), 0.06f, number);
        const float board = 0.86f;
        foreach (float x in new[] { -0.92f, 0.92f }) foreach (float z in new[] { -0.36f, 0.36f }) CapGrowth.Rope(g, new Vector3(x, high, 0f), new Vector3(x, board, z), 0f, 0.024f, 1);
        for (int k = 0; k < 7; k++) g.Tube(new[] { new Vector3(-1.08f, board - 0.03f, -0.39f + 0.13f * k), new Vector3(1.08f, board - 0.03f, -0.39f + 0.13f * k) }, _ => 0.055f, 5, (_, _) => k % 3 == 1 ? WornThicket : Thicket);
        Vector3 Shade(float u, float v)
        {
            float x = Mathf.Lerp(-1.5f, 1.5f, u), z = Mathf.Lerp(-1.05f, 1.05f, v);
            return new Vector3(x, high + 0.52f - 0.5f * Mathf.Abs(z) * Mathf.Abs(z) - 0.13f * Mathf.Sin(Mathf.PI * u) + 0.03f * CapGrowth.Wave(4f * u + 3f * v, number, 1, 4), z);
        }
        if (number % 4 != 2)
        {
            g.shown = GrownShown.Whole;
            GiantGrowth.Woven(g, Shade, 18, 14, 0.03f, number % 2 == 0 ? CityLooks.DriedWeed : CityLooks.OldWeed, number % 2 == 0 ? CityLooks.OldWeed : CityLooks.DriedWeed);
            g.shown = GrownShown.Plain;
            g.Leaf(2, 2, (i, j) => Shade(i / 2f, j / 2f), CityLooks.DriedWeed);
            g.shown = GrownShown.Always;
        }
        else for (int k = 0; k < 9; k++) GiantGrowth.ScaleOn(g, Shade, 0.08f + 0.105f * k, 0.12f + 0.42f * (k % 2), 0.2f, 0.42f, 0.04f, k % 4 == 1 ? CityLooks.OldScale : Scale, CityLooks.ScaleEdge);
        GiantGrowth.Lamp(r, g, new Vector3(number % 2 == 0 ? 0.55f : -0.55f, high, 0f), 0.42f, 0.13f);
        switch (number % 5)
        {
            case 0:
                for (int k = 0; k < 3; k++) GiantLandingYards.Basket(g, new Vector3(-0.68f + 0.66f * k, board, 0.02f), 0.24f, number + k, k == 1 ? CityLooks.Dulse : GiantGrowth.Pearl);
                break;
            case 1:
                for (int k = 0; k < 8; k++) Fish(g, new Vector3(-0.95f + 0.27f * k, high - 0.05f, 0.03f), 0.42f + 0.1f * (k % 2), k);
                GiantLandingYards.Basket(g, new Vector3(0.3f, board, 0f), 0.26f, number, CityLooks.Stockfish);
                break;
            case 2:
                GiantLandingYards.Stack(g, new Vector3(-0.55f, board, 0f), 6, number, 0.5f);
                GiantLandingYards.Stack(g, new Vector3(0.5f, board, 0f), 3, number + 1, 0.6f);
                break;
            case 3:
                for (int k = 0; k < 3; k++) GiantLandingYards.Coil(g, new Vector3(-0.7f + 0.7f * k, board, 0f), 0.24f, k == 1 ? CityLooks.Dulse : null);
                for (int k = 0; k < 6; k++) GiantGrowth.KnottedCord(g, new Vector3(-0.8f + 0.3f * k, high, 0f), 0.4f + 0.1f * (k % 3), 3, k, k % 2 == 0 ? null : CityLooks.GreatRope);
                break;
            default:
                for (int k = 0; k < 4; k++) CapGrowth.Boulder(g, new Vector3(-0.75f + 0.5f * k, board + 0.12f, 0.1f * (k % 2)), new Vector3(0.22f, 0.15f, 0.26f), 30f * k, k, k % 2 == 0 ? CityLooks.Bleached : CityLooks.DriedWeed);
                break;
        }
        return r;
    }

    public static void Fish(Grown g, Vector3 hook, float size, int number)
    {
        g.Handled(HandWords.Caught, () =>
        {
            CapGrowth.Rope(g, hook, hook - Vector3.up * 0.12f, 0f, 0.015f, 1);
            g.Sheet(8, 6, (i, j) =>
            {
                float a = Round * i / 8f, v = j / 6f, fat = v < 0.8f ? Mathf.Sin(Mathf.PI * (0.1f + 0.98f * v)) : 0.35f + 1.4f * (v - 0.8f);
                return hook + new Vector3(Mathf.Cos(a) * 0.05f * Mathf.Min(1f, fat), -0.1f - size * v, Mathf.Sin(a) * size * 0.15f * Mathf.Max(0.12f, fat));
            }, (_, j) => j == 5 ? CityLooks.Slate : number % 3 == 0 ? CityLooks.Slate : CityLooks.Stockfish, true, true);
        });
    }

    public static KitRecipe Crook(int number, float lean, float coarse = 0f)
    {
        var r = Recipe("a pearl lamp", 700 + number, coarse);
        var g = new Grown(r) { thrifty = true };
        float high = 2.75f + 0.35f * U(number, 1, 8941);
        g.Tube(new[] { new Vector3(0f, -0.05f, 0f), new Vector3(-0.08f, high * 0.45f, 0f), new Vector3(0.02f, high * 0.85f, 0f), new Vector3(0.3f, high, 0f), new Vector3(0.62f, high - 0.05f, 0f), new Vector3(0.74f, high - 0.24f, 0f) }, t => 0.075f - 0.035f * t, 7, (_, j) => j % 3 == 0 ? WornThicket : Thicket);
        GiantGrowth.Pad(g, Vector3.zero, 0.3f, number);
        GiantGrowth.Turns(g, Vector3.up * 0.35f, Vector3.up, 0.08f, 5, 0.022f);
        GiantGrowth.Turns(g, new Vector3(0.02f, high * 0.85f, 0f), Vector3.up, 0.06f, 3, 0.02f, CityLooks.Dulse);
        GiantGrowth.Lamp(r, g, new Vector3(0.72f, high - 0.22f, 0f), 0.3f, 0.2f);
        return r;
    }

    static void Lamps(Site s)
    {
        int n = 0;
        var set = new List<Vector2>();
        foreach (var w in s.p.ways)
        {
            float every = w.kind switch { GiantWay.Arm => 12f, GiantWay.Girth => 16f, GiantWay.Spine => 12f, GiantWay.Nape => 12f, GiantWay.Climb => 11f, GiantWay.Ledge => 12f, GiantWay.Fold => 14f, GiantWay.Hand => 16f, _ => 0f };
            if (every <= 0f) continue;
            float length = CapLanding.LengthOf(w.line);
            for (float d = every * 0.45f; d < length; d += every, n++)
                foreach (float side in new[] { n % 2 == 0 ? 1f : -1f, n % 2 == 0 ? -1f : 1f })
                {
                    var on = CapLanding.At(w.line, d, out var way);
                    var out_ = new Vector2(way.y, -way.x) * side;
                    var at = on + out_ * (w.half + (w.kind is GiantWay.Arm or GiantWay.Girth ? 1.1f : 0.75f));
                    if (s.p.Off(at) < 0.3f || s.p.OffWalls(at) < 0.3f || s.p.OffRopes(at) < 0.12f || set.Any(o => Vector2.Distance(o, at) < 6.5f) || s.p.stalls.Any(o => Vector2.Distance(o.at, at) < 1.7f)) continue;
                    s.Put(GiantTown.Main(w) ? GiantLandingTown.StreetLamp(n) : Crook(n, 0f), at, Mathf.Atan2(out_.y, -out_.x) * Mathf.Rad2Deg);
                    s.taken.Add((at, 0.3f));
                    set.Add(at);
                    break;
                }
        }
    }

    static void Garlands(Site s)
    {
        var mid = s.p.Market;
        const int lines = 9;
        float well = s.p.buildings.Find(b => b.kit == GiantLandingKit.WellHouse).floor + 3.55f;
        for (int k = 0; k < lines; k++)
        {
            float a = Round * (k + 0.5f) / lines;
            var post = mid + Toward(a) * 13.7f;
            for (int step = 1; step < 8 && (s.p.Off(post) < 0.35f || s.p.stalls.Any(o => Vector2.Distance(o.at, post) < 1.5f)); step++) post = mid + Toward(a + 0.07f * (step % 2 == 0 ? step : -step)) * 13.7f;
            var r = Recipe("a garland over the market", 1500 + k);
            var g = new Grown(r) { thrifty = true };
            var foot = s.On(post);
            GiantGrowth.Pole(g, Vector3.zero, Vector3.up * 3.5f, 0.09f, k);
            GiantGrowth.Pad(g, Vector3.zero, 0.34f, k);
            GiantGrowth.Turns(g, Vector3.up * 3.3f, Vector3.up, 0.1f, 5, 0.028f, k % 3 == 0 ? CityLooks.Dulse : null);
            var at = mid + Toward(a) * 3.9f;
            Vector3 from = Vector3.up * 3.35f, to = new Vector3(at.x, well, at.y) - foot;
            const float sag = 0.32f;
            Vector3 On(float t) => Vector3.Lerp(from, to, t) - Vector3.up * (4f * sag * t * (1f - t));
            CapGrowth.Rope(g, from, to, sag, 0.05f, 12, CityLooks.GreatRope);
            for (int i = 1; i < 14; i++)
            {
                float t = i / 14f;
                if (i % 5 == 2) GiantGrowth.Lamp(r, g, On(t), 0.28f, 0.16f);
                else if ((i + k) % 3 == 0) CapLandingKit.Cloth(g, On(t - 0.025f), On(t + 0.025f), 0.5f + 0.2f * U(k, i, 8957), (i + k) % 2 == 0 ? CityLooks.DulseWeave : CityLooks.Bleached, k * 20 + i);
                else GiantGrowth.KnottedCord(g, On(t), 0.35f + 0.3f * U(k, i, 8958), 3, k * 20 + i, i % 2 == 0 ? null : CityLooks.GreatRope);
            }
            s.taken.Add((post, 0.4f));
            s.PutAt(r, foot);
        }
    }

    static void Hung(Site s)
    {
        var line = s.p.Way(GiantLanding.FoldName).line;
        int n = 0;
        bool Within(Vector2 from, Vector2 to) => Enumerable.Range(0, 13).Any(k => Vector2.Lerp(from, to, k / 12f) is var q && (s.p.OffWalls(q) < 0.3f || s.p.buildings.Any(o => GiantLandingKit.OffSteps(o, q, s.height) < 0.85f)));
        for (float d = 9f; d < 62f; d += 4.3f, n++)
        {
            float along = d;
            for (int k = 1; k < 9 && s.p.buildings.Any(o => GiantLandingKit.OffSteps(o, CapLanding.At(line, along, out _), s.height) < 1.4f); k++) along = d + 0.6f * (k / 2 + k % 2) * (k % 2 == 0 ? 1f : -1f);
            var on = CapLanding.At(line, along, out var way);
            var side = new Vector2(way.y, -way.x);
            Vector2 a = on + side * (4.4f + 0.8f * U(n, 1, 8951)), b = on - side * (4.4f + 0.8f * U(n, 2, 8951)) + way * (1.4f * (U(n, 3, 8951) - 0.5f));
            for (int pulled = 0; pulled < 14 && (Within(on, a) || Within(on, b)); pulled++)
            {
                if (Within(on, a)) a = Vector2.Lerp(a, on, 0.09f);
                if (Within(on, b)) b = Vector2.Lerp(b, on, 0.09f);
            }
            var r = Recipe("a line over the Fold", 1200 + n);
            var g = new Grown(r) { thrifty = true };
            var foot = s.On(on);
            float up = Mathf.Max(s.height(a), s.height(b)) - foot.y + 1.9f;
            up = Mathf.Max(up, 3.5f);
            Vector3 L(Vector2 q) => new(q.x - on.x, up + 0.15f * Mathf.Sin(3f * n), q.y - on.y);
            foreach (var q in new[] { a, b })
                if (s.p.OffWalls(q) > 0.15f)
                {
                    GiantGrowth.Pole(g, s.On(q) - foot, L(q) + Vector3.up * 0.2f, 0.06f, n);
                    GiantGrowth.Pad(g, s.On(q) - foot, 0.24f, n);
                }
            const float sag = 0.25f;
            Vector3 At(float t) => Vector3.Lerp(L(a), L(b), t) - Vector3.up * (4f * sag * t * (1f - t));
            CapGrowth.Rope(g, L(a), L(b), sag, 0.04f, 10);
            if (n % 3 == 1)
            {
                GiantGrowth.Lamp(r, g, At(0.5f), 0.35f, 0.21f);
                for (int k = 0; k < 6; k++) if (k is not (2 or 3)) GiantGrowth.KnottedCord(g, At(0.15f + 0.14f * k), 0.55f, 3, n + k, k % 2 == 0 ? null : CityLooks.GreatRope);
            }
            else if (n % 3 == 0)
                for (int k = 0; k < 4; k++)
                {
                    float t = 0.12f + 0.2f * k;
                    CapLandingKit.Cloth(g, At(t), At(t + 0.15f), 0.6f + 0.5f * U(n, 4 + k, 8951), k % 4 == 1 ? CityLooks.DulseWeave : k % 2 == 0 ? CityLooks.Bleached : CityLooks.DriedWeed, n * 5 + k);
                }
            else
                for (int k = 0; k < 11; k++) WeedHung(g, At(0.1f + 0.08f * k), 0.7f + 0.5f * U(n, k, 8952), n * 11 + k);
            s.PutAt(r, foot);
        }
    }

    public static void WeedHung(Grown g, Vector3 at, float drop, int number)
    {
        float turn = 3f * U(number, 1, 8953);
        g.Leaf(2, 5, (i, j) =>
        {
            float v = j / 5f, wide = 0.13f * Mathf.Sin(Mathf.PI * (0.25f + 0.7f * v)), x = (i - 1f) * wide, sway = 0.05f * CapGrowth.Wave(4f * v, number, 1, 3) * v;
            return at + new Vector3(x * Mathf.Cos(turn) + sway, -drop * v, x * Mathf.Sin(turn) + sway);
        }, number % 4 == 0 ? CityLooks.OldWeed : number % 3 == 0 ? WornWeed : Weed);
    }

    static void Crust(Site s)
    {
        int n = 0;
        for (int i = 0; i < 150; i++)
            for (int j = 0; j < 90; j++)
            {
                var at = new Vector2(230f + 0.85f * (i + 0.8f * U(i * 91 + j, 1, 8961)), 82f + 0.85f * (j + 0.8f * U(i * 91 + j, 2, 8961)));
                float h = s.height(at);
                if (h < -0.35f || h > 1.7f || U(i * 91 + j, 3, 8961) > 0.3f - 0.12f * h || s.p.Off(at) < 0.4f) continue;
                n++;
                var r = Recipe("a crust of barnacles", n);
                var g = new Grown(r) { shown = GrownShown.Whole };
                float dx = s.height(at + Vector2.right * 0.6f) - s.height(at - Vector2.right * 0.6f), dz = s.height(at + Vector2.up * 0.6f) - s.height(at - Vector2.up * 0.6f);
                var up = new Vector3(-dx, 1.2f, -dz).normalized;
                int count = 3 + (int)(5f * U(n, 4, 8961));
                for (int k = 0; k < count; k++)
                {
                    float a = Round * U(n, 5 + k, 8961), off = 0.45f * Mathf.Sqrt(U(n, 25 + k, 8961));
                    var q = at + Toward(a) * off;
                    GiantGrowth.BarnacleOn(g, new Vector3(q.x - at.x, s.height(q) - h, q.y - at.y), up, 0.05f + 0.14f * Mathf.Pow(U(n, 45 + k, 8961), 2f), n * 9 + k);
                }
                s.Put(r, at);
            }
    }
}
