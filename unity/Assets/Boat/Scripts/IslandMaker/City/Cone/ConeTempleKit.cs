using System.Collections.Generic;
using UnityEngine;

// The fire temple on the crater's lip and the plume tower beside it, as building kit recipes. The temple: three black courses, the lowest a seat for a hundred people, the highest a drum with a hall inside it under a stone vault, its round wall cut by tall blades of coloured glass; two stairs climb round the drum's outside to an open court where fourteen pumice horns, each higher than a house, lean out round the fire. The plume tower: a slim round tower with one stair winding up its inside to an open head, where the fire-keepers read the smoke.
public static class ConeTempleKit
{
    public const float Drum = 11.6f, Hall = 9.4f, Court = 7.4f, StairOut = 14.2f, Course = 17.4f, Horns = 25f;
    public const int Climbs = 44, HornCount = 14;
    public const float ClimbFrom = 22f, ClimbTo = 108f;

    static readonly string[] HallTones = { ConePen.Clinker, ConePen.Rust, ConePen.Clinker, CityLooks.Dulled, ConePen.Rust, ConePen.Clinker };

    static string[] Hues => ConePen.Glasses;

    public static void Temple(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        var c = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f);
        p.Moved(c, 0f, () =>
        {
            Courses(p, seed);
            Walls(p, seed);
            Climb(p, seed, 1f);
            Climb(p, seed, -1f);
            Top(p, seed);
            Inside(p, seed);
        });
        float door = h.deep * 0.5f - Drum;
        r.Door(h.wide * 0.5f, 2.6f, 3.4f, door, 0f);
        r.Threshold(new Vector3(c.x - 1.2f, 0f, door), new Vector3(c.x + 1.2f, 3f, door + 2.6f), door);
        r.Room(c + new Vector3(-6.5f, 0f, -6.5f), c + new Vector3(6.5f, 2.4f, 6.5f));
        r.Block(SolidShape.Smooth, ConePen.Lava, c + new Vector3(-Drum, 0f, -Drum), c + new Vector3(Drum, Court, Drum));
        r.Block(SolidShape.Cone, ConePen.Pumice, c + new Vector3(-Drum, Court, -Drum), c + new Vector3(Drum, Court + Horns, Drum));
    }

    static void Courses(ConePen p, int seed)
    {
        const int sides = 40;
        bool Open(int i) => Mathf.Abs(Mathf.DeltaAngle(360f * (i + 0.5f) / sides, 180f)) < 15f;
        foreach (var (reach, y0, y1, inner) in new[] { (Course, 0f, 0.45f, 16.4f), (16.4f, 0.45f, 0.9f, 15.2f) })
            p.Lathe(Vector3.zero, new[] { new Vector2(reach, y0), new Vector2(reach, y1), new Vector2(inner, y1) }, sides, (i, j) => ConePen.Pick(j == 0 ? ConePen.Lavas : ConePen.Clinkers, seed, i * 3 + j + (int)(reach * 5f), 8701), 0f, 360f, false, (i, _) => Open(i));
        p.Lathe(Vector3.zero, new[] { new Vector2(15.2f, 0.9f), new Vector2(15.2f, 0.02f) }, sides, (i, _) => ConePen.Lava, 0f, 360f, true, (i, _) => Open(i));
        p.Lathe(Vector3.zero, new[] { new Vector2(Course + 0.2f, 0.02f), new Vector2(Drum - 0.4f, 0.021f) }, 48, (i, _) => ConePen.Pick(ConePen.Lavas, seed, i, 8703));
        foreach (float s in new[] { -1f, 1f })
            for (int k = 0; k < 2; k++) p.Lamp(ConePen.Way(180f + s * (17.5f + 1f * k)) * (Course - 0.2f - 2.3f * k), 1.5f, seed + k, ConePen.Ruby);
    }

    static float DrumOut(float y) => Drum + 0.7f * (1f - y / Court);

    static void Walls(ConePen p, int seed)
    {
        const int sides = 60, rows = 14;
        bool Door(float a, float y) => Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 7.6f && y < 3.5f;
        int Blade(float a) { float d = Mathf.Repeat(a + 9f, 18f); return d is > 6f and < 12f ? Mathf.FloorToInt(Mathf.Repeat(a + 9f, 360f) / 18f) : -1; }
        float From(float a) => Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 20f ? 99f : ClimbAt(a) + 1.6f;
        bool Glass(float a, float y) => Blade(a) >= 0 && y > Mathf.Max(1.1f, From(a)) && y < 6.1f;
        void Ring(float reach, bool inside, bool whole)
        {
            int n = whole ? sides : 20, m = whole ? rows : 2;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    float a0 = 360f * i / n, a1 = 360f * (i + 1f) / n, a = (a0 + a1) * 0.5f, y0 = Court * j / m, y1 = Court * (j + 1f) / m, y = (y0 + y1) * 0.5f;
                    if (Door(a, y) || inside && y0 > 5.3f) continue;
                    bool g = Glass(a, y);
                    float r0 = inside ? reach : DrumOut(y0), r1 = inside ? reach : DrumOut(y1);
                    Vector3 P(float b, float q, float u) => ConePen.Way(b) * (q - (g ? inside ? -0.5f : 0.5f : 0f)) + Vector3.up * u;
                    string look = g ? Hues[(Blade(a) + (j % 5 == 0 ? 1 : 0)) % 5] : inside ? ConePen.Pick(j < 2 ? ConePen.Lavas : HallTones, seed, i * 17 + j, 8711) : j == m - 2 && whole ? ConePen.Rust : ConePen.Pick(ConePen.Lavas, seed, i * 17 + j, 8713);
                    p.Poly(look, ConePen.Way(a) * (inside ? -1f : 1f), P(a0, r0, y0), P(a1, r0, y0), P(a1, r1, y1), P(a0, r1, y1));
                }
        }
        p.As(GrownShown.Whole, () => Ring(0f, false, true));
        p.As(GrownShown.Plain, () => Ring(0f, false, false));
        p.In(() => Ring(Hall, true, true));
        p.In(() =>
        {
            const int arc = 12;
            for (int k = 0; k < arc; k++)
            {
                Vector3 Q(float t, float reach) { float x = -Mathf.Cos(Mathf.PI * t) * 1.45f, y = 2f + Mathf.Sin(Mathf.PI * t) * 1.45f; return new Vector3(x, y, -reach); }
                p.Poly(ConePen.Pick(ConePen.Rusts, seed, k, 8715), Vector3.down + new Vector3(0.6f * Mathf.Cos(Mathf.PI * (k + 0.5f) / arc), 0f, 0f), Q((float)k / arc, Drum + 0.5f), Q((k + 1f) / arc, Drum + 0.5f), Q((k + 1f) / arc, Hall - 0.6f), Q((float)k / arc, Hall - 0.6f));
            }
            foreach (float s in new[] { -1f, 1f }) p.Poly(ConePen.Lava, Vector3.left * s, new Vector3(1.45f * s, 0f, -Drum - 0.5f), new Vector3(1.45f * s, 2f, -Drum - 0.5f), new Vector3(1.45f * s, 2f, -Hall + 0.6f), new Vector3(1.45f * s, 0f, -Hall + 0.6f));
        });
        for (int side = 0; side < 2; side++)
            for (int k = 0; k < 12; k++)
            {
                Vector3 Q(float t, float grow) { float x = -Mathf.Cos(Mathf.PI * t) * (1.45f + grow), y = 2f + Mathf.Sin(Mathf.PI * t) * (1.45f + grow); return new Vector3(x, y, side == 0 ? -Drum - 0.85f : -Hall + 0.55f); }
                p.within = side == 1;
                p.Poly(k % 2 == 0 ? ConePen.Pumice : ConePen.Rust, side == 0 ? Vector3.back : Vector3.forward, Q(k / 12f, 0f), Q((k + 1) / 12f, 0f), Q((k + 1) / 12f, 0.65f), Q(k / 12f, 0.65f));
                if (k == 0) foreach (float s in new[] { -1f, 1f }) p.Block(ConePen.Pumice, new Vector3(s < 0f ? -2.1f : 1.45f, 0f, side == 0 ? -Drum - 0.85f : -Hall + 0.1f), new Vector3(s < 0f ? -1.45f : 2.1f, 2f, side == 0 ? -Drum - 0.35f : -Hall + 0.55f));
                p.within = false;
            }
        p.Lathe(Vector3.zero, new[] { new Vector2(Drum - 0.05f, Court - 0.1f), new Vector2(Drum + 0.35f, Court - 0.02f), new Vector2(Drum + 0.35f, Court + 0.12f), new Vector2(Drum - 0.35f, Court + 0.12f) }, sides, (i, _) => i % 3 == 0 ? ConePen.Rust : ConePen.Clinker, 0f, 360f, false, (i, _) => { float a = Mathf.Abs(Mathf.DeltaAngle(360f * (i + 0.5f) / sides, 180f)); return a > ClimbTo - 11f && a < ClimbTo + 3f; });
    }

    public static float ClimbAt(float degrees)
    {
        float a = Mathf.Abs(Mathf.DeltaAngle(degrees, 180f));
        return a < ClimbFrom || a > ClimbTo + 1f ? 0f : Court * (a - ClimbFrom) / (ClimbTo - ClimbFrom);
    }

    static void Climb(ConePen p, int seed, float side)
    {
        for (int k = 0; k < Climbs; k++)
        {
            float a0 = 180f + side * Mathf.Lerp(ClimbFrom, ClimbTo, (float)k / Climbs), a1 = 180f + side * Mathf.Lerp(ClimbFrom, ClimbTo, (k + 1f) / Climbs), y1 = Court * (k + 1f) / Climbs, y0 = Court * k / Climbs;
            float inner = Drum - 0.4f;
            Vector3 P(float a, float reach, float y) => ConePen.Way(a) * reach + Vector3.up * y;
            string look = ConePen.Pick(ConePen.Clinkers, seed, k, 8721);
            var back = ConePen.Way(a0 - side * 90f);
            p.Poly(look, back, P(a0, inner, y0), P(a0, StairOut, y0), P(a0, StairOut, y1), P(a0, inner, y1));
            p.Poly(k % 6 == 5 ? ConePen.Ash : look, Vector3.up, P(a0, inner, y1), P(a1, inner, y1), P(a1, StairOut, y1), P(a0, StairOut, y1));
            p.Poly(ConePen.Pick(ConePen.Lavas, seed, k, 8723), ConePen.Way(a0), P(a0, StairOut, 0f), P(a1, StairOut, 0f), P(a1, StairOut, y1 + 0.42f), P(a0, StairOut, y1 + 0.42f - 0.17f));
            p.Poly(ConePen.Clinker, Vector3.up, P(a0, StairOut, y1 + 0.25f), P(a1, StairOut, y1 + 0.42f), P(a1, StairOut - 0.28f, y1 + 0.42f), P(a0, StairOut - 0.28f, y1 + 0.25f));
            p.Poly(ConePen.Clinker, -ConePen.Way(a0), P(a0, StairOut - 0.28f, y1), P(a1, StairOut - 0.28f, y1), P(a1, StairOut - 0.28f, y1 + 0.42f), P(a0, StairOut - 0.28f, y1 + 0.25f));
            if (k % 7 == 3) p.Lantern(P((a0 + a1) * 0.5f, StairOut - 0.14f, y1 + 0.35f), 0.3f, ConePen.Amber);
        }
        float end = 180f + side * ClimbTo, far = 180f + side * (ClimbTo + 9f);
        Vector3 E(float a, float reach, float y) => ConePen.Way(a) * reach + Vector3.up * y;
        for (int k = 0; k < 2; k++)
        {
            float a = Mathf.Lerp(end, far, k * 0.5f), b = Mathf.Lerp(end, far, (k + 1) * 0.5f);
            p.Poly(ConePen.Ash, Vector3.up, E(a, Drum - 0.6f, Court), E(b, Drum - 0.6f, Court), E(b, StairOut, Court), E(a, StairOut, Court));
            p.Poly(ConePen.Lava, ConePen.Way(a), E(a, StairOut, 0f), E(b, StairOut, 0f), E(b, StairOut, Court + 0.8f), E(a, StairOut, Court + 0.8f));
            p.Poly(ConePen.Lava, -ConePen.Way(a), E(a, StairOut - 0.28f, Court), E(b, StairOut - 0.28f, Court), E(b, StairOut - 0.28f, Court + 0.8f), E(a, StairOut - 0.28f, Court + 0.8f));
            p.Poly(ConePen.Clinker, Vector3.up, E(a, StairOut - 0.28f, Court + 0.8f), E(b, StairOut - 0.28f, Court + 0.8f), E(b, StairOut, Court + 0.8f), E(a, StairOut, Court + 0.8f));
        }
        p.Poly(ConePen.Lava, ConePen.Way(far + side * 90f), E(far, Drum - 0.4f, 0f), E(far, StairOut, 0f), E(far, StairOut, Court + 0.8f), E(far, Drum - 0.4f, Court + 0.8f));
        p.Poly(ConePen.Lava, -ConePen.Way(far + side * 90f), E(far, Drum - 0.4f, Court), E(far, StairOut, Court), E(far, StairOut, Court + 0.8f), E(far, Drum - 0.4f, Court + 0.8f));
    }

    public static bool HornStands(int k) => Mathf.Abs(Mathf.Abs(Mathf.DeltaAngle(360f * (k + 0.5f) / HornCount, 180f)) - (ClimbTo + 2f)) > 12f;

    static void Top(ConePen p, int seed)
    {
        for (int ring = 0; ring < 5; ring++)
        {
            float a = ring * 2.25f, b = Mathf.Min(Drum - 0.3f, (ring + 1) * 2.25f + 0.02f);
            int n = 10 + ring * 8;
            p.Lathe(Vector3.zero, new[] { new Vector2(b, Court), new Vector2(Mathf.Max(0.02f, a), Court + 0.0005f) }, n, (i, _) => ring == 2 && i % 2 == 0 ? ConePen.Rust : ConePen.Pick(ring % 2 == 0 ? ConePen.Lavas : ConePen.Clinkers, seed, ring * 50 + i, 8731));
        }
        for (int k = 0; k < HornCount; k++)
        {
            float a = 360f * (k + 0.5f) / HornCount;
            if (!HornStands(k)) continue;
            float tall = Horns * (0.84f + 0.16f * Mathf.Cos((a - 0f) * Mathf.Deg2Rad)) ;
            int number = k;
            for (int pass = 0; pass < 2; pass++)
                p.As(pass == 0 ? GrownShown.Whole : GrownShown.Plain, () =>
                {
                    int parts = pass == 0 ? 11 : 4, sides = pass == 0 ? 8 : 4;
                    var path = new List<Vector3>();
                    for (int i = 0; i <= parts; i++)
                    {
                        float t = (float)i / parts;
                        path.Add(ConePen.Way(a) * (10.1f + 6.4f * Mathf.Sin(t * 2.2f) - 3f * t * t) + Vector3.up * (Court - 0.1f + tall * t));
                    }
                    new Grown(p.r) { shown = p.shown, at = p.at, turn = p.turn }.Tube(path, t => Mathf.Lerp(1.05f, 0.12f, Mathf.Pow(t, 0.85f)), sides, (_, j) => j % 4 == 3 ? ConePen.Warm : j < 2 ? ConePen.Clinker : ConePen.Pumice, (v, t) => 1f + 0.18f * Mathf.Cos(2f * v));
                });
            var hook = ConePen.Way(a) * 11.4f + Vector3.up * (Court + 2.7f);
            if (number % 2 == 0) p.Lantern(hook - ConePen.Way(a) * 0.75f - Vector3.up * 0.8f, 0.36f, number % 4 == 0 ? ConePen.Amber : ConePen.Ruby);
        }
        p.Lathe(Vector3.up * Court, new[] { new Vector2(2.6f, 0f), new Vector2(2.6f, 0.4f), new Vector2(2.05f, 0.4f), new Vector2(2.05f, 0.8f), new Vector2(1.35f, 0.8f), new Vector2(1.15f, 1.5f), new Vector2(2.1f, 2.1f), new Vector2(2.2f, 2.4f), new Vector2(1.9f, 2.4f), new Vector2(0.05f, 1.9f) }, 20, (i, j) => j > 7 ? CityLooks.Soot : j > 4 ? ConePen.Rust : ConePen.Pick(ConePen.Lavas, seed, i * 7 + j, 8733));
        Flames(p, Vector3.up * (Court + 2.05f), 1.7f, 7f, seed, 21);
        p.Lit(Vector3.up * (Court + 3.6f), 4.2f, CityLooks.HomeFlameHigh);
        for (int k = 0; k < 6; k++)
        {
            float a = 30f + 60f * k;
            if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 35f) continue;
            p.Moved(ConePen.Way(a) * 7.6f + Vector3.up * Court, a + 180f, () => p.Block(ConePen.Lava, new Vector3(-1.1f, 0f, -0.35f), new Vector3(1.1f, 0.42f, 0.35f), 0.04f, 0.04f, ConePen.Ash));
        }
    }

    public static void Flames(ConePen p, Vector3 foot, float wide, float high, int seed, int count)
    {
        var g = new Grown(p.r) { within = p.within, at = p.at, turn = p.turn };
        for (int k = 0; k < count; k++)
        {
            float a = 137.5f * k, off = wide * 0.75f * Mathf.Sqrt((float)k / count), tall = high * (1f - 0.6f * off / wide) * (0.65f + 0.45f * ConePen.U(seed, k, 8741));
            var at = foot + ConePen.Way(a) * off;
            var bend = new Vector3(0.12f * high, 0f, 0f) + ConePen.Way(a + 80f) * (0.06f * high);
            float fat = wide * 0.24f;
            g.Tube(new[] { at, at + Vector3.up * (tall * 0.3f) - bend * 0.2f, at + Vector3.up * (tall * 0.65f) + bend * 0.3f, at + Vector3.up * tall + bend }, t => fat * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.28f + 0.72f * t)) + 0.006f, 6, (_, j) => j < 3 ? ConePen.White : ConePen.Fire);
        }
    }

    static void Inside(ConePen p, int seed) => p.In(() =>
    {
        for (int ring = 0; ring < 5; ring++)
        {
            float a = ring * 2.1f, b = ring == 4 ? Hall + 0.6f : (ring + 1) * 2.1f;
            int n = 8 + ring * 8;
            p.Lathe(Vector3.zero, new[] { new Vector2(b, 0.03f), new Vector2(Mathf.Max(0.02f, a), 0.0305f) }, n, (i, _) => ring == 1 ? Hues[i % 5] : ConePen.Pick(ring % 2 == 0 ? ConePen.Lavas : ConePen.Ashes, seed, ring * 40 + i, 8751));
        }
        p.Poly(ConePen.Lava, Vector3.up, new Vector3(-1.45f, 0.025f, -Drum - 1f), new Vector3(1.45f, 0.025f, -Drum - 1f), new Vector3(1.45f, 0.025f, -Hall), new Vector3(-1.45f, 0.025f, -Hall));
        const int ribs = 20;
        for (int i = 0; i < ribs; i++)
            for (int j = 0; j < 6; j++)
            {
                Vector3 P(float a, int k) { float t = k / 6f; return ConePen.Way(a) * Mathf.Lerp(Hall, 2.2f, Mathf.Pow(t, 1.25f)) + Vector3.up * (5.28f + 1.75f * Mathf.Sin(t * 1.5708f)); }
                float a0 = 360f * i / ribs, a1 = 360f * (i + 1f) / ribs;
                p.Poly(ConePen.Pick(HallTones, seed, i * 7 + j, 8753), new Vector3(0f, -1f, 0f) - ConePen.Way((a0 + a1) * 0.5f) * 0.4f, P(a0, j), P(a1, j), P(a1, j + 1), P(a0, j + 1));
                if (i % 2 == 0) p.Bar(ConePen.Pumice, P(a0, j) + Vector3.down * 0.08f, P(a0, j + 1) + Vector3.down * 0.08f, 0.28f);
            }
        p.Lathe(Vector3.zero, new[] { new Vector2(0.95f, 0f), new Vector2(0.8f, 1.2f), new Vector2(0.78f, 5.4f), new Vector2(2.4f, 7.1f) }, 14, (i, j) => j == 1 ? ConePen.Pick(ConePen.Rusts, seed, i, 8755) : ConePen.Lava);
        for (int k = 0; k < 7; k++) p.Lathe(Vector3.up * (1.5f + 0.52f * k), new[] { new Vector2(0.82f, 0f), new Vector2(0.86f, 0.06f), new Vector2(0.82f, 0.12f) }, 14, (i, _) => ConePen.Obsidian);
        const int seats = 24;
        for (int i = 0; i < seats; i++)
        {
            float a0 = 360f * i / seats, a1 = 360f * (i + 1f) / seats, a = (a0 + a1) * 0.5f;
            if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 23f) continue;
            foreach (var (reach, up, deep) in new[] { (Hall, 0.9f, 0.75f), (Hall - 0.75f, 0.45f, 0.75f) })
            {
                Vector3 P(float b, float q, float y) => ConePen.Way(b) * q + Vector3.up * y;
                p.Poly(ConePen.Pick(ConePen.Lavas, seed, i + (int)(up * 90f), 8757), Vector3.up, P(a0, reach, up), P(a1, reach, up), P(a1, reach - deep, up), P(a0, reach - deep, up));
                p.Poly(ConePen.Clinker, -ConePen.Way(a), P(a0, reach - deep, 0f), P(a1, reach - deep, 0f), P(a1, reach - deep, up), P(a0, reach - deep, up));
            }
            if (i % 2 == 0) p.Solid(SolidShape.Box, ConePen.Pick(new[] { CityLooks.FlameDeep, CityLooks.Saffron, CityLooks.Madder }, seed, i), ConePen.Way(a) * (Hall - 1.1f) + Vector3.up * 0.47f, new Vector3(0.8f, 0.05f, 0.5f), a);
        }
        for (int k = 0; k < 6; k++)
        {
            float a = 60f * k + 30f;
            var at = ConePen.Way(a) * 4.7f;
            p.Lantern(at + Vector3.up * 3.3f, 0.5f, k % 3 == 0 ? ConePen.Ruby : k % 3 == 1 ? ConePen.Amber : ConePen.Blue);
            p.Bar(CityLooks.Rope, at + Vector3.up * 4f, at + Vector3.up * 6.4f, 0.04f);
        }
        for (int k = 0; k < 4; k++)
        {
            float a = 90f * k + 45f;
            p.Moved(ConePen.Way(a) * 2.5f, a, () =>
            {
                p.Block(ConePen.Sheen, new Vector3(-0.55f, 0f, -0.3f), new Vector3(0.55f, 0.8f, 0.3f), 0.06f, 0.04f, ConePen.Obsidian);
                for (int i = 0; i < 4; i++) p.Bottle(new Vector3(-0.36f + 0.24f * i, 0.8f, 0f), 0.14f, 0.26f + 0.12f * ConePen.U(seed, k * 4 + i, 8759), ConePen.Glasses[(k + i) % 5]);
            });
        }
        p.Moved(new Vector3(0f, 0f, 5.9f), 0f, () =>
        {
            p.Block(ConePen.Obsidian, new Vector3(-1.7f, 0f, -0.2f), new Vector3(1.7f, 2.7f, 0.25f), 0.1f, 0.05f);
            for (int k = 0; k < 26; k++) p.Solid(SolidShape.Box, ConePen.Pumice, new Vector3(-1.35f + 0.33f * (k % 9), 0.9f + 0.55f * (k / 9), -0.23f + 0.02f * (k / 9)), new Vector3(0.03f, 0.34f, 0.02f), 0f, 0f, -12f - 40f * ConePen.U(seed, k, 8761));
        });
        foreach (float a in new[] { 0f, 90f, 180f, 270f }) p.Lit(ConePen.Way(a) * 5.4f + Vector3.up * 3.4f, 1.9f, CityLooks.HomeFlameHigh);
        for (int k = 0; k < 10; k++) p.Lit(ConePen.Way(36f * k + 18f) * (Hall - 1.3f) + Vector3.up * 3.6f, 0.8f, Hues[k * 2 % 5]);
    });

    public const float TowerWall = 2.35f, TowerIn = 1.95f, TowerHigh = 11.55f;
    public const int TowerTreads = 56;
    public const float TowerTurns = 1250f;

    public static void Tower(KitRecipe r, ConeHome h, int seed)
    {
        var p = new ConePen(r);
        var c = new Vector3(h.wide * 0.5f, 0f, h.deep * 0.5f);
        const int sides = 24;
        p.Moved(c, 0f, () =>
        {
            bool Door(float a, float y) => Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 15.5f && y < 2.3f;
            int rows = 21;
            float Out(float y) => TowerWall + 0.45f * (1f - Mathf.Min(1f, y / 7f)) + (y > TowerHigh - 1.4f ? 0.32f * (y - TowerHigh + 1.4f) / 1.4f : 0f);
            bool Slit(int i, int j) => (i * 5 + j * 7) % 23 == 0 && j > 4 && j < rows - 3;
            for (int pass = 0; pass < 3; pass++)
            {
                bool inside = pass == 2;
                int n = pass == 1 ? 8 : sides, m = pass == 1 ? 3 : rows;
                void Ring()
                {
                    for (int i = 0; i < n; i++)
                        for (int j = 0; j < m; j++)
                        {
                            float a0 = 360f * i / n - 7.5f, a1 = 360f * (i + 1f) / n - 7.5f, y0 = TowerHigh * j / m, y1 = TowerHigh * (j + 1f) / m;
                            if (Door((a0 + a1) * 0.5f, (y0 + y1) * 0.5f)) continue;
                            float r0 = inside ? TowerIn : Out(y0), r1 = inside ? TowerIn : Out(y1);
                            string look = pass != 1 && Slit(i, j) ? ConePen.Pick(ConePen.Glasses, seed, i + j, 8771) : inside ? ConePen.Warm : y0 < 2.4f ? ConePen.Pick(ConePen.Lavas, seed, i * 5 + j, 8773) : ConePen.Pick(ConePen.Pumices, seed, i * 5 + j, 8775);
                            p.Poly(look, ConePen.Way((a0 + a1) * 0.5f) * (inside ? -1f : 1f), ConePen.Way(a0) * r0 + Vector3.up * y0, ConePen.Way(a1) * r0 + Vector3.up * y0, ConePen.Way(a1) * r1 + Vector3.up * y1, ConePen.Way(a0) * r1 + Vector3.up * y1);
                        }
                }
                if (inside) p.In(Ring);
                else p.As(pass == 0 ? GrownShown.Whole : GrownShown.Plain, Ring);
            }
            foreach (float s in new[] { -1f, 1f }) p.Block(ConePen.Pumice, new Vector3(s < 0f ? -0.95f : 0.58f, 0f, -2.95f), new Vector3(s < 0f ? -0.58f : 0.95f, 2.25f, -1.85f));
            p.Block(ConePen.Rust, new Vector3(-1.05f, 2.2f, -2.98f), new Vector3(1.05f, 2.6f, -1.85f));
            TowerStair(p, sides, seed);
            TowerFloor(p, seed);
            TowerCap(p, sides, seed);
            p.Lantern(new Vector3(0f, TowerHigh + 2.3f, -1.4f), 0.4f, ConePen.Ruby);
        });
        r.Door(c.x, 1.16f, 2.2f, c.z - 2.9f, 0f);
        r.Threshold(new Vector3(c.x - 0.5f, 0f, c.z - 2.9f), new Vector3(c.x + 0.5f, 2.1f, c.z - 1.6f), c.z - 2.9f);
        r.Room(c + new Vector3(-1.3f, 0f, -1.3f), c + new Vector3(1.3f, 2.2f, 1.3f));
        r.Block(SolidShape.Smooth, ConePen.Pumice, c + new Vector3(-2.5f, 0f, -2.5f), c + new Vector3(2.5f, TowerHigh + 3f, 2.5f));
    }

    static void TowerStair(ConePen p, int sides, int seed)
    {
        p.In(() =>
        {
            p.Lathe(Vector3.zero, new[] { new Vector2(TowerIn, 0.02f), new Vector2(0.02f, 0.021f) }, sides, (i, _) => ConePen.Pick(ConePen.Ashes, seed, i, 8777));
            p.Poly(ConePen.Ash, Vector3.up, new Vector3(-0.58f, 0.02f, -2.95f), new Vector3(0.58f, 0.02f, -2.95f), new Vector3(0.58f, 0.02f, -1.7f), new Vector3(-0.58f, 0.02f, -1.7f));
            p.Lathe(Vector3.zero, new[] { new Vector2(0.24f, 0f), new Vector2(0.22f, TowerHigh + 0.9f), new Vector2(0.02f, TowerHigh + 1f) }, 10, (_, j) => ConePen.Ohia);
            Vector3 P(float a, float reach, float y) => ConePen.Way(a) * reach + Vector3.up * y;
            for (int k = 0; k < TowerTreads; k++)
            {
                float a0 = 232f + TowerTurns * k / TowerTreads, a1 = 232f + TowerTurns * (k + 1f) / TowerTreads, y1 = 0.02f + (TowerHigh - 0.02f) * (k + 1f) / TowerTreads;
                string look = k % 2 == 0 ? ConePen.Ohia : CityLooks.TreeBark;
                p.Poly(look, Vector3.up, P(a0, 0.2f, y1), P(a1, 0.2f, y1), P(a1, TowerIn, y1), P(a0, TowerIn, y1));
                p.Poly(look, Vector3.down, P(a0, 0.2f, y1 - 0.14f), P(a1, 0.2f, y1 - 0.14f), P(a1, TowerIn, y1 - 0.14f), P(a0, TowerIn, y1 - 0.14f));
                p.Poly(look, ConePen.Way(a0 - 90f), P(a0, 0.2f, y1 - 0.14f), P(a0, TowerIn, y1 - 0.14f), P(a0, TowerIn, y1), P(a0, 0.2f, y1));
                p.Poly(look, ConePen.Way(a1 + 90f), P(a1, 0.2f, y1 - 0.14f), P(a1, TowerIn, y1 - 0.14f), P(a1, TowerIn, y1), P(a1, 0.2f, y1));
            }
        });
    }

    static void TowerFloor(ConePen p, int seed)
    {
        float last = 232f + TowerTurns;
        for (int i = 0; i < 24; i++)
        {
            float a0 = last + 15f * i, a1 = a0 + 15f;
            bool hole = 15f * i + 7.5f > 360f - 225f;
            Vector3 P(float a, float reach, float y) => ConePen.Way(a) * reach + Vector3.up * y;
            if (!hole) p.Poly(ConePen.Pick(ConePen.Ashes, seed, i, 8779), Vector3.up, P(a0, 0.2f, TowerHigh), P(a1, 0.2f, TowerHigh), P(a1, TowerIn + 0.1f, TowerHigh), P(a0, TowerIn + 0.1f, TowerHigh));
            if (!hole) p.In(() => p.Poly(ConePen.Ohia, Vector3.down, P(a0, 0.2f, TowerHigh - 0.12f), P(a1, 0.2f, TowerHigh - 0.12f), P(a1, TowerIn, TowerHigh - 0.12f), P(a0, TowerIn, TowerHigh - 0.12f)));
        }
    }

    static void TowerCap(ConePen p, int sides, int seed)
    {
        p.Lathe(Vector3.zero, new[] { new Vector2(2.7f, TowerHigh - 0.05f), new Vector2(2.7f, TowerHigh + 0.95f), new Vector2(2.32f, TowerHigh + 0.95f), new Vector2(2.32f, TowerHigh) }, sides, (i, j) => j == 0 ? ConePen.Pick(ConePen.Rusts, seed, i, 8781) : ConePen.Clinker);
        for (int k = 0; k < 6; k++) p.Bar(ConePen.Ohia, ConePen.Way(60f * k + 15f) * 2.5f + Vector3.up * (TowerHigh + 0.9f), ConePen.Way(60f * k + 15f) * 2.35f + Vector3.up * (TowerHigh + 3.1f), 0.13f, SolidShape.Round);
        p.Lathe(Vector3.zero, new[] { new Vector2(3.2f, TowerHigh + 2.85f), new Vector2(2.2f, TowerHigh + 3.5f), new Vector2(1f, TowerHigh + 4.5f), new Vector2(0.06f, TowerHigh + 6.3f) }, 14, (i, j) => (i + j) % 3 == 0 ? ConePen.Rust : ConePen.Clinker);
        p.In(() => p.Lathe(Vector3.zero, new[] { new Vector2(3.15f, TowerHigh + 2.85f), new Vector2(0.06f, TowerHigh + 3.6f) }, 14, (i, _) => ConePen.Ohia, 0f, 360f, true));
    }
}
