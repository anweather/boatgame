using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What lies along the crown's ways, a part of PeakWorks: the children's green, steps and flags with their lamps, gutters on posts, the derrick the page arrives by, and what lies by each door and hangs to dry.
public static partial class PeakWorks
{
    static void Swings(KitRecipe r, Grown g, Vector3 at, float yaw)
    {
        var q = Quaternion.Euler(0f, yaw, 0f);
        foreach (float x in new[] { -1.5f, 1.5f })
            foreach (float z in new[] { -0.8f, 0.8f }) CrownParts.Pole(g, at + q * new Vector3(x, -0.3f, z), at + q * new Vector3(x * 0.92f, 2.5f, 0f), 0.07f);
        CrownParts.Pole(g, at + q * new Vector3(-1.7f, 2.46f, 0f), at + q * new Vector3(1.7f, 2.46f, 0f), 0.075f);
        foreach (float x in new[] { -0.62f, 0.62f })
        {
            float swing = x < 0f ? 0.32f : -0.12f;
            foreach (float e in new[] { -0.2f, 0.2f }) CrownParts.Line(g, at + q * new Vector3(x + e, 2.44f, 0f), at + q * new Vector3(x + e, 0.5f + 0.05f * Mathf.Abs(swing), swing), 0f, 0.014f, 1);
            CrownParts.Block(r, CrownParts.Board, at + q * new Vector3(x, 0.48f + 0.05f * Mathf.Abs(swing), swing), new Vector3(0.5f, 0.045f, 0.2f), q);
        }
    }

    static void Green(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var s = p.Of(PeakCrown.Saddle);
        const float level = 57f;
        Vector3 o = new(s.at.x, level, s.at.y);
        var (r, g) = New("the children's green", 980);
        float High(Vector3 q) => PeakCrown.TopAt(p, new Vector2(o.x + q.x, o.z + q.z)) - level;
        for (float a = 214f; a < 328f; a += 3.4f)
        {
            if (a is > 262f and < 270f) continue;
            var way = s.Way(a);
            var at = new Vector3(way.x, 0f, way.y) * (s.Rim(way) - 2.6f);
            for (int row = 0; row < 5; row++)
            {
                float t = U(980 + row, (int)(a * 5f), 9651);
                CrownParts.Block(r, t < 0.25f ? CrownParts.Deep : t < 0.7f ? CrownParts.Stone : CrownParts.Pale, at + Vector3.up * (High(at) + 0.1f + 0.235f * row), new Vector3(0.88f + 0.12f * t, 0.23f, 0.56f - 0.05f * row), Quaternion.Euler(0f, a + 5f * (t - 0.5f) + (row % 2) * 1.2f, 0f));
            }
        }
        Swings(r, g, new Vector3(-7f, High(new Vector3(-7f, 0f, 4.5f)), 4.5f), 100f);
        var saw = new Vector3(5.2f, 0f, -6.4f);
        saw.y = High(saw);
        CrownParts.Boulder(g, saw + Vector3.up * 0.15f, 0.36f, 7);
        CrownParts.Between(r, CrownParts.Board, saw + new Vector3(-1.5f, 0.28f, -0.5f), saw + new Vector3(1.5f, 0.66f, 0.5f), 0.28f, 0.06f);
        for (int k = 0; k < 9; k++)
        {
            var at = new Vector3(-6.4f + 0.75f * k, 0f, -4f + 1.6f * Mathf.Sin(k * 0.8f));
            if (Mathf.Abs(at.x) < 1.6f) continue;
            g.Tube(new[] { at + Vector3.up * (High(at) - 0.2f), at + Vector3.up * (High(at) + 0.16f + 0.16f * (k % 3)) }, _ => 0.19f, 9, (_, j) => j == 2 ? CrownParts.Pale : CrownParts.Timber);
        }
        var trough = new Vector3(5.4f, 0f, 13f);
        trough.y = High(trough);
        CrownParts.Block(r, CrownParts.Pale, trough + Vector3.up * 0.26f, new Vector3(2.1f, 0.62f, 0.8f), Quaternion.Euler(0f, 20f, 0f));
        CrownParts.Block(r, CrownParts.Water, trough + Vector3.up * 0.56f, new Vector3(1.8f, 0.05f, 0.52f), Quaternion.Euler(0f, 20f, 0f));
        CrownParts.Pole(g, trough + new Vector3(0.2f, -0.2f, 1f), trough + new Vector3(0.2f, 1.7f, 1f), 0.08f);
        CrownParts.Gutter(g, trough + new Vector3(0.6f, 1.5f, 2.6f), trough + new Vector3(0.1f, 1.02f, 0.2f), 0.08f);
        CrownParts.Jar(g, trough + new Vector3(-1.5f, 0f, 0.2f), 0.6f, 981);
        CrownParts.Jar(g, trough + new Vector3(-1.4f, 0f, -0.3f), 0.46f, 982);
        foreach (var (x, z, yaw, seed, eats) in new[] { (-9f, -2.4f, 70f, 11, true), (-8.2f, -4.6f, 210f, 12, false), (8.6f, 1.6f, 130f, 13, true) })
        {
            var at = new Vector3(x, 0f, z);
            PeakLife.Goat(g, at + Vector3.up * High(at), yaw, seed, eats, seed == 12 ? 0.75f : 1f);
        }
        foreach (float a in new[] { 40f, 150f, 196f })
        {
            var way = s.Way(a);
            var at = new Vector3(way.x, 0f, way.y) * (s.round - 3.4f);
            at.y = High(at);
            CrownParts.Block(r, CrownParts.Pale, at + Vector3.up * 0.4f, new Vector3(1.7f, 0.12f, 0.46f), Quaternion.Euler(0f, a, 0f));
            foreach (float x in new[] { -0.55f, 0.55f }) CrownParts.Block(r, CrownParts.Stone, at + Quaternion.Euler(0f, a, 0f) * new Vector3(x, 0.12f, 0f), new Vector3(0.3f, 0.5f, 0.4f), Quaternion.Euler(0f, a, 0f));
        }
        all.Add((r, o));
    }

    static void Stepped(KitRecipe r, CrownWay w, int i, int seed)
    {
        Vector3 a = w.line[i - 1], b = w.line[i], flat = new(b.x - a.x, 0f, b.z - a.z), o = a;
        float l = flat.magnitude, rise = b.y - a.y;
        var q = Quaternion.LookRotation(flat / l, Vector3.up);
        int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(rise) / 0.19f));
        for (int k = 0; k < n; k++)
        {
            float u0 = k / (float)n, u1 = (k + 1f) / n, y = a.y + rise * (rise > 0f ? u1 : u0), t = U(seed, k + i * 40, 9661);
            var c = Vector3.Lerp(a, b, (u0 + u1) * 0.5f);
            r.Add(SolidShape.Box, t < 0.2f ? CrownParts.Stone : CrownParts.Pale, new Vector3(c.x, y - 0.2f + 0.02f, c.z) - o, new Vector3(w.half * 2f + 0.24f * t, 0.4f, l / n + 0.07f), q * Quaternion.Euler(0f, 4f * (t - 0.5f), 0f));
        }
    }

    static void Flagged(KitRecipe r, CrownWay w, int i, int seed)
    {
        Vector3 a = w.line[i - 1], b = w.line[i], flat = new(b.x - a.x, 0f, b.z - a.z), o = a;
        float l = flat.magnitude;
        var q = Quaternion.LookRotation(flat / l, Vector3.up);
        int n = Mathf.RoundToInt(l / 0.62f), across = Mathf.Max(1, Mathf.RoundToInt(w.half * 2f / 0.72f));
        var side = q * Vector3.right;
        for (int k = 0; k < n; k++)
            for (int c = 0; c < across; c++)
            {
                float t = U(seed + c * 7, k + i * 40, 9662);
                if (t < (w.door ? 0.3f : 0.16f)) continue;
                var at = Vector3.Lerp(a, b, (k + 0.5f) / n) + side * ((c + 0.5f) / across - 0.5f) * (w.half * 2f) + side * 0.1f * (t - 0.5f);
                r.Add(SolidShape.Box, t < 0.35f ? CrownParts.Stone : t > 0.93f ? CrownParts.Deep : CrownParts.Pale, new Vector3(at.x, at.y - 0.075f + 0.025f * t, at.z) - o, new Vector3(w.half * 2f / across * (0.7f + 0.24f * t), 0.13f, l / n * (0.74f + 0.2f * t)), q * Quaternion.Euler(0f, 16f * (t - 0.5f), 0f));
            }
    }

    static void Lit(KitRecipe r, Grown g, CrownPlan p, List<Vector2> lamps, int seed, Vector3 on, Quaternion q, float half, Vector3 o)
    {
        float s = seed % 2 == 0 ? 1f : -1f;
        var at = on + q * Vector3.right * (s * (half + 0.42f));
        var flatAt = new Vector2(at.x, at.z);
        float top = PeakCrown.TopAt(p, flatAt);
        if (Mathf.Abs(top - at.y) > 1.3f || lamps.Any(x => Vector2.Distance(x, flatAt) < 8f) || Close(p, flatAt)) return;
        lamps.Add(flatAt);
        var foot = new Vector3(at.x, top, at.z) - o;
        CrownParts.Pole(g, foot - Vector3.up * 0.4f, foot + Vector3.up * 2.55f, 0.07f);
        CrownParts.Pole(g, foot + Vector3.up * 2.4f, foot + Vector3.up * 2.62f - q * Vector3.right * (s * 0.55f), 0.035f);
        CrownParts.Boulder(g, foot + new Vector3(0.12f, 0.06f, 0.1f), 0.26f, seed);
        CrownParts.Lamp(r, g, foot + Vector3.up * 2.2f - q * Vector3.right * (s * 0.5f), 0.29f, 0.24f);
    }

    static void Streets(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        int seed = 1000;
        var lamps = new List<Vector2>();
        foreach (var w in p.ways)
        {
            seed++;
            float run = 0f;
            for (int i = 1; i < w.line.Length; i++)
            {
                var o = w.line[i - 1];
                var (r, g) = New("steps and flags", seed);
                Vector3 a = w.line[i - 1], b = w.line[i], flat = new(b.x - a.x, 0f, b.z - a.z);
                float l = flat.magnitude, rise = b.y - a.y;
                if (l < 0.05f) continue;
                var way = flat / l;
                var q = Quaternion.LookRotation(way, Vector3.up);
                if (Mathf.Abs(rise) / l > 0.09f) Stepped(r, w, i, seed);
                else Flagged(r, w, i, seed);
                for (; !w.door && run < l; run += 11.5f) Lit(r, g, p, lamps, seed, Vector3.Lerp(a, b, run / l), q, w.half, o);
                run = Mathf.Max(0f, run - l);
                all.Add((r, o));
            }
        }
        Guttered(all, p);
    }

    static void Guttered(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        foreach (string name in new[] { "the looms' street", "round the bowl", "the combs", "the kites" })
        {
            var w = p.ways.First(x => x.name == name);
            Vector3 was = default;
            var stands = new List<(Vector3 at, Vector3 way)>();
            for (int i = 1; i < w.line.Length; i++)
            {
                float l = Vector3.Distance(w.line[i - 1], w.line[i]);
                int n = Mathf.Max(1, Mathf.RoundToInt(l / 5f));
                for (int k = 0; k < n; k++) stands.Add((Vector3.Lerp(w.line[i - 1], w.line[i], (k + 0.5f) / n), new Vector3(w.line[i].x - w.line[i - 1].x, 0f, w.line[i].z - w.line[i - 1].z).normalized));
            }
            foreach (var (stand, way) in stands)
            {
                var side = Quaternion.Euler(0f, 90f, 0f) * way;
                var at = stand + side * (w.half + 0.45f);
                float top = PeakCrown.TopAt(p, new Vector2(at.x, at.z));
                if (Mathf.Abs(top - at.y) > 2f || Close(p, new Vector2(at.x, at.z)))
                {
                    was = default;
                    continue;
                }
                var o = new Vector3(at.x, top, at.z);
                var (r, g) = New("a gutter on its posts", 1090);
                var head = Vector3.up * (Mathf.Max(top, at.y) + 2.35f - top);
                CrownParts.Pole(g, Vector3.down * 0.4f, head + Vector3.up * 0.05f, 0.055f, CrownParts.Cane);
                foreach (float s in new[] { -1f, 1f }) CrownParts.Pole(g, head - Vector3.up * 0.2f, head + side * (s * 0.16f) + Vector3.up * 0.12f, 0.025f, CrownParts.Cane, 5);
                if (was != default && Vector3.Distance(was, o + head) < 9f) CrownParts.Gutter(g, was - o, head, 0.07f);
                was = o + head;
                all.Add((r, o));
            }
        }
    }

    static bool Close(CrownPlan p, Vector2 at)
    {
        foreach (var h in p.houses)
        {
            if (Vector2.Distance(h.at, at) < Mathf.Max(h.wide, h.deep) * 0.5f + 0.5f) return true;
            if (Vector2.Distance(h.Door + h.front * 0.7f, at) < 1.1f) return true;
        }
        return false;
    }

    static void Arrival(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var s = p.Of(PeakCrown.Sill);
        var (r, g) = New("the way from below", 1100);
        var o = new Vector3(s.On(176f, -0.6f).x, 4f, s.On(176f, -0.6f).y);
        Vector3 out_ = new(s.Way(176f).x, 0f, s.Way(176f).y), side = new(out_.z, 0f, -out_.x);
        for (int k = 0; k < 12; k++) CrownParts.Block(r, k % 3 == 1 ? CrownParts.OldBoard : CrownParts.Board, side * (-1.65f + 0.3f * k) + out_ * 0.9f - Vector3.up * 0.04f, new Vector3(0.27f, 0.07f, 3.6f), Quaternion.LookRotation(out_, Vector3.up));
        foreach (float e in new[] { -1f, 1f })
        {
            CrownParts.Pole(g, side * (e * 1.9f) + out_ * 0.2f - Vector3.up * 0.6f, side * (e * 0.6f) + out_ * 2.2f + Vector3.up * 4.4f, 0.16f, CrownParts.Timber, 9);
            CrownParts.Pole(g, side * (e * 1.9f) - out_ * 2.2f - Vector3.up * 0.4f, side * (e * 0.55f) + out_ * 2.1f + Vector3.up * 4.2f, 0.12f);
            CrownParts.Pole(g, side * (e * 1.5f) + out_ * 2.3f - Vector3.up * 0.1f, side * (e * 1f) - out_ * 0.6f - Vector3.up * 4f, 0.13f);
        }
        CrownParts.Pole(g, -side * 1f + out_ * 2.15f + Vector3.up * 4.3f, side * 1f + out_ * 2.15f + Vector3.up * 4.3f, 0.14f);
        g.Tube(new[] { -side * 0.1f + out_ * 2.2f + Vector3.up * 4f, side * 0.1f + out_ * 2.2f + Vector3.up * 4f }, _ => 0.36f, 14, (i, _) => i % 3 == 0 ? CrownParts.Timber : CrownParts.Board);
        CrownParts.Line(g, out_ * 2.55f + Vector3.up * 4f, out_ * 2.55f - Vector3.up * 55f, 0f, 0.035f, 2);
        CrownParts.Line(g, out_ * 1.85f + Vector3.up * 4f, new Vector3(0f, 1f, 0f) - out_ * 2.2f, 0f, 0.035f, 2);
        g.Tube(new[] { -side * 0.8f - out_ * 2.2f + Vector3.up * 1f, side * 0.8f - out_ * 2.2f + Vector3.up * 1f }, _ => 0.34f, 12, (_, _) => CrownParts.Rope);
        foreach (float e in new[] { -1f, 1f })
        {
            CrownParts.Pole(g, side * (e * 0.95f) - out_ * 2.2f - Vector3.up * 0.3f, side * (e * 0.95f) - out_ * 2.2f + Vector3.up * 1.35f, 0.1f);
            for (int k = 0; k < 4; k++) CrownParts.Pole(g, side * (e * 1.1f) - out_ * 2.2f + Vector3.up * 1f, side * (e * 1.1f) - out_ * 2.2f + Vector3.up * 1f + Quaternion.AngleAxis(90f * k + 20f, side) * Vector3.up * 0.8f, 0.03f);
        }
        for (int k = 0; k < 5; k++) CrownParts.Basket(g, side * (2.5f + 0.7f * (k % 2)) - out_ * (0.8f + 0.62f * k), 0.32f, 0.5f, k, k % 2 == 0 ? CrownParts.Wool : CrownParts.Horn);
        for (int k = 0; k < 4; k++) CrownParts.Jar(g, -side * (2.6f + 0.3f * k) - out_ * (1f + 0.4f * k), 0.75f, 1100 + k);
        CrownParts.Lamp(r, g, side * 1f + out_ * 2.15f + Vector3.up * 3.8f, 0.3f, 0.3f);
        all.Add((r, o));
    }

    static bool FreeOf(CrownPlan p, Vector2 at, float need)
    {
        foreach (var w in p.ways)
            for (int i = 1; i < w.line.Length; i++)
            {
                Vector2 a = new(w.line[i - 1].x, w.line[i - 1].z), ab = new Vector2(w.line[i].x, w.line[i].z) - a;
                if (Vector2.Distance(at, a + ab * Mathf.Clamp01(Vector2.Dot(at - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude))) < w.half + need) return false;
            }
        return p.houses.All(x => Vector2.Distance(x.at, at) > Mathf.Max(x.wide, x.deep) * 0.5f + need * 0.6f);
    }

    static void Firewood(Grown g, Vector3 q, Vector3 side, Vector3 front)
    {
        for (int k = 0; k < 12; k++) CrownParts.Pole(g, q + side * (0.14f * (k % 4)) + Vector3.up * (0.08f + 0.15f * (k / 4)) - front * 0.4f, q + side * (0.14f * (k % 4)) + Vector3.up * (0.08f + 0.15f * (k / 4)) + front * 0.4f, 0.07f, k % 3 == 0 ? CrownParts.Timber : CityLooks.TreeBark, 6);
    }

    static void Yards(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        int n = 0;
        foreach (var h in p.houses)
        {
            n++;
            var o = new Vector3(h.at.x, h.floor, h.at.y);
            Vector3 front = new(h.front.x, 0f, h.front.y), side = new(h.Across.x, 0f, h.Across.y);
            var (r, g) = New("what lies by a door", 1200 + n);
            float High(Vector3 q)
            {
                float t = PeakCrown.TopAt(p, new Vector2(o.x + q.x, o.z + q.z)) - o.y;
                return float.IsNegativeInfinity(t) ? -99f : t;
            }
            bool Free(Vector3 q, float need) => Mathf.Abs(High(q)) <= 0.7f && FreeOf(p, new Vector2(o.x + q.x, o.z + q.z), need);
            void Put(float x, float z, float need, Action<Vector3> draw)
            {
                var q = side * x + front * (h.deep * 0.5f + z);
                if (!Free(q, need)) return;
                q.y = High(q);
                draw(q);
            }
            float e = U(n, 1, 9671) < 0.5f ? -1f : 1f;
            Put(e * 1.5f, 0.45f, 0.28f, q => CrownParts.Jar(g, q, 0.85f, n));
            Put(e * 2f, 0.3f, 0.24f, q => CrownParts.Jar(g, q, 0.6f, n + 1));
            Put(e * 1.95f, 0.85f, 0.2f, q => CrownParts.Jar(g, q, 0.42f, n + 2, CrownParts.Brown));
            Put(-e * 1.6f, 0.4f, 0.3f, q =>
            {
                CrownParts.Block(r, CrownParts.Board, q + Vector3.up * 0.42f, new Vector3(1.1f, 0.07f, 0.34f), Quaternion.LookRotation(front, Vector3.up));
                foreach (float x in new[] { -0.42f, 0.42f }) CrownParts.Block(r, CrownParts.Stone, q + side * x + Vector3.up * 0.18f, new Vector3(0.2f, 0.42f, 0.3f), Quaternion.LookRotation(front, Vector3.up));
            });
            Put(-e * 2.6f, 1f, 0.35f, q =>
            {
                if (n % 3 == 0) Firewood(g, q, side, front);
                else CrownParts.Basket(g, q, 0.3f, 0.42f, n, n % 3 == 1 ? CrownParts.Wool : CrownParts.Horn);
            });
            for (int k = 0; k < 5; k++)
            {
                float x = 5f * (U(n, k, 9672) - 0.5f), z = 0.6f + 2.6f * U(n, k, 9673);
                Put(x, z, 0.3f, q => CrownParts.Boulder(g, q, 0.12f + 0.2f * U(n, k, 9674), n + k));
            }
            all.Add((r, o));
            if (h.kit == PeakKit.Nest && n % 2 == 0)
            {
                Vector3 a = o - front * (h.deep * 0.42f) + side * (h.wide * 0.62f) + Vector3.up * 1.9f, b = a + side * 0.1f - front * 2.6f + Vector3.up * 0.1f;
                Pennon(all, $"{Stirs}washing {n}", a - side * (h.wide * 0.4f) , b, n);
            }
        }
        Dried(all, p);
    }

    static void Dried(List<(KitRecipe, Vector3)> all, CrownPlan p)
    {
        var dyer = p.houses.First(x => x.use == "dyer");
        var loom = p.houses.First(x => x.name == "the long loom");
        foreach (var (h, many, long_) in new[] { (dyer, 6, 7.5f), (loom, 5, 6f) })
        {
            Vector3 o = new(h.at.x, h.floor, h.at.y), front = new(h.front.x, 0f, h.front.y), side = new(h.Across.x, 0f, h.Across.y);
            for (int k = 0; k < many; k++)
            {
                string name = $"{Stirs}{h.name} {k}";
                var (c, g) = New(name, 1300 + k);
                float x = (-0.5f + (k + 0.5f) / many) * h.wide, drop = long_ * (0.72f + 0.5f * U(k, 3, 9681));
                Vector3 at = o + side * x - front * (h.deep * 0.5f + 0.62f) - Vector3.up * 0.3f, half = side * (h.wide / many * 0.38f);
                CrownParts.Hung(g, -half, half, drop, h == dyer ? k % 3 == 2 ? CrownParts.Cloth : CrownParts.Blue : k % 4 == 1 ? CrownParts.Brown : CrownParts.Cloth, k, 0.06f, CrownParts.Cane);
                c.soft = true;
                all.Add((c, at));
                Moves(name, "cloth", at - half, at + half, 0.9f, drop);
            }
            var (r, b) = New("a drying beam", 1320);
            CrownParts.Pole(b, side * (-h.wide * 0.54f), side * (h.wide * 0.54f), 0.06f, CrownParts.Cane);
            for (int k = 0; k < 4; k++) CrownParts.Pole(b, side * ((-0.45f + 0.3f * k) * h.wide), side * ((-0.45f + 0.3f * k) * h.wide) + front * 0.7f + Vector3.up * 0.1f, 0.05f);
            all.Add((r, o - front * (h.deep * 0.5f + 0.62f) - Vector3.up * 0.26f));
        }
    }
}
