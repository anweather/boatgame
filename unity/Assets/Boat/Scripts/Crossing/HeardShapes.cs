using System.Linq;
using UnityEngine;

// The shapes of the three cities' first signs (Goals' CitiesHeard), as building kit recipes in shared looks: on home's dock a line of fish with a white one that has no eyes, a torn net mended with a finer gold one and tied with a knot nobody at home ties, and a kite's stick with a scrap of deep blue; on the half-way islands a shed tied down to the rock with pale rope, a lamp with a lid on its post and a net like silk between two ribs, each beside its mark: a low stone and a high one in a line, or a rib that leans, z ahead being the way it points; and on the reef the three ribs that stand out of the sea. Nothing here says whose any of it was.
public static class HeardShapes
{
    public const float MarkApart = 2.6f, MarkHigh = 1.55f, RibsHigh = 5.6f;
    const float Round = 2f * Mathf.PI;

    static KitRecipe Thing(string what, int seed, out Grown g)
    {
        var r = KitRecipe.Thing("home", what, 0f, 0f, seed);
        g = new Grown(r);
        return r;
    }

    static Vector3 P(float x, float y, float z) => new(x, y, z);

    static void Fish(Grown g, Vector3 tail, float long_, float deep, string side, string belly, string fin, bool eyes)
    {
        (float down, float wide, float thick)[] rings = { (0.17f, 0.15f, 0.12f), (0.24f, 0.22f, 0.2f), (0.38f, 0.6f, 0.46f), (0.54f, 0.94f, 0.7f), (0.68f, 1f, 0.76f), (0.8f, 0.9f, 0.74f), (0.9f, 0.68f, 0.62f), (0.97f, 0.42f, 0.42f), (1f, 0.12f, 0.12f) };
        g.Sheet(16, rings.Length - 1, (i, j) => tail + P(Mathf.Sin(Round * i / 16f) * rings[j].wide * deep * 0.5f, -rings[j].down * long_, Mathf.Cos(Round * i / 16f) * rings[j].thick * deep * 0.3f), (i, _) => i is > 1 and < 6 ? belly : side, true);
        void Fin(System.Func<float, Vector3> root, System.Func<float, Vector3> edge, int rays)
        {
            foreach (bool turned in new[] { false, true })
                g.Sheet(rays, 1, (i, j) => tail + (j == 0 ? root(i / (float)rays) : edge(i / (float)rays)) + P(0f, 0f, turned ? -0.002f : 0.002f), (_, _) => fin, false, turned);
        }
        Fin(t => P((t - 0.5f) * 0.14f * deep, -0.18f * long_, 0f), t => P((t - 0.5f) * 1.25f * deep, (-0.01f - 0.09f * (1f - Mathf.Abs(2f * t - 1f))) * long_, 0f), 6);
        Fin(t => P(-deep * (0.24f + 0.24f * Mathf.Sin(Mathf.PI * t)), -long_ * (0.36f + 0.42f * t), 0f), t => P(-deep * (0.32f + 0.52f * Mathf.Sin(Mathf.PI * (0.12f + 0.8f * t))), -long_ * (0.3f + 0.42f * t), 0f), 7);
        Fin(t => P(deep * (0.2f + 0.14f * t), -long_ * (0.36f + 0.16f * t), 0f), t => P(deep * (0.42f + 0.24f * t), -long_ * (0.31f + 0.13f * t), 0f), 4);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 On(float x, float down, float out_) => tail + P(x * deep, -down * long_, s * out_ * deep);
            g.Tube(Enumerable.Range(0, 9).Select(k => On(-0.3f + 0.075f * k, 0.765f - 0.035f * Mathf.Sin(Mathf.PI * k / 8f), 0.215f - 0.13f * Mathf.Pow(Mathf.Abs(k - 4f) / 4f, 2.2f))).ToArray(), _ => 0.014f * deep + 0.001f, 5, (_, _) => eyes ? fin : CityLooks.ShipCream);
            g.Tube(new[] { On(0.02f, 0.955f, 0.13f), On(0.12f, 0.93f, 0.13f), On(0.22f, 0.92f, 0.09f) }, _ => 0.012f * deep + 0.001f, 5, (_, _) => CityLooks.ShipOakDark);
            if (!eyes) continue;
            var eye = On(-0.12f, 0.885f, 0.172f);
            g.Tube(new[] { eye, eye + P(0f, 0f, s * 0.006f) }, _ => 0.06f * deep + 0.004f, 9, (_, _) => CityLooks.LappedWhite);
            g.Tube(new[] { eye + P(0f, 0f, s * 0.005f), eye + P(0f, 0f, s * 0.011f) }, _ => 0.036f * deep + 0.002f, 9, (_, _) => CityLooks.BlackGlass);
        }
    }

    static void Poles(Grown g, float half, float high)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            RigShapes.Spar(g, P(s * half, -0.4f, 0f), P(s * (half - 0.05f), high, 0f), 0.05f, 0.038f, CityLooks.Drift, 8);
            RigShapes.Wrap(g, P(s * (half - 0.05f), high - 0.09f, 0f), Vector3.up, 0.045f, 0.012f, 3);
        }
    }

    public static KitRecipe EyelessFish(int seed)
    {
        var r = Thing("fish on a line", seed, out var g);
        const float half = 0.95f, high = 1.72f;
        Poles(g, half, high);
        RigShapes.Line(g, P(-half, high - 0.09f, 0f), P(half, high - 0.09f, 0f), 0.07f, 0.014f, 10, CityLooks.Rope);
        (float x, float long_, float deep, string side, string belly, string fin)[] others = { (-0.7f, 0.36f, 0.17f, CityLooks.Madder, CityLooks.HidePale, CityLooks.Saffron), (-0.38f, 0.42f, 0.19f, CityLooks.BlueBoard, CityLooks.HidePale, CityLooks.Saffron), (0.46f, 0.4f, 0.18f, CityLooks.Madder, CityLooks.HidePale, CityLooks.Saffron), (0.74f, 0.34f, 0.16f, CityLooks.BlueBoard, CityLooks.HidePale, CityLooks.Saffron) };
        float Hangs(float x) => high - 0.09f - 0.07f * (1f - x * x / (half * half)) - 0.05f;
        void Hung(float x) => RigShapes.Line(g, P(x, Hangs(x) + 0.06f, 0f), P(x, Hangs(x) - 0.05f, 0f), 0f, 0.01f, 2, CityLooks.Rope);
        foreach (var f in others)
        {
            Fish(g, P(f.x, Hangs(f.x), 0f), f.long_, f.deep, f.side, f.belly, f.fin, true);
            Hung(f.x);
        }
        Fish(g, P(0.04f, Hangs(0.04f), 0f), 0.72f, 0.24f, CityLooks.WhiteFeather, CityLooks.LappedWhite, CityLooks.WhiteFeather, false);
        Hung(0.04f);
        return r;
    }

    static void Bow(Grown g, Vector3 at, float size, float thick, string look)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            foreach (float up in new[] { 0.55f, -0.1f })
                g.Tube(Enumerable.Range(0, 13).Select(k => at + P(s * size * Mathf.Sin(Mathf.PI * k / 12f), size * (up * Mathf.Sin(Mathf.PI * k / 12f) + 0.42f * Mathf.Sin(Round * k / 12f)), thick * (1.5f + 1.2f * Mathf.Sin(Mathf.PI * k / 12f)))).ToArray(), _ => thick, 6, (_, _) => look);
            g.Tube(new[] { at + P(0f, 0f, thick), at + P(s * 0.22f * size, -0.6f * size, thick * 1.5f), at + P(s * 0.34f * size, -1.35f * size, thick) }, t => thick * (1f - 0.4f * t), 6, (_, _) => look);
        }
        g.Tube(new[] { at + P(0f, 0.1f * size, thick * 1.6f), at + P(0f, -0.1f * size, thick * 1.6f) }, _ => thick * 2.4f, 8, (_, _) => look);
    }

    public static KitRecipe StrangeKnot(int seed)
    {
        var r = Thing("a net somebody mended", seed, out var g);
        const float half = 1.35f, high = 1.95f;
        Poles(g, half, high);
        RigShapes.Spar(g, P(-half - 0.12f, high - 0.08f, 0f), P(half + 0.12f, high - 0.08f, 0f), 0.034f, 0.03f, CityLooks.Drift, 7);
        Vector3 On(float u, float v) => P(Mathf.Lerp(-half + 0.12f, half - 0.12f, u), high - 0.13f - v * (1.35f + 0.1f * Mathf.Sin(u * 9f)), 0.05f * Mathf.Sin(u * 14f) * (0.4f + v) + 0.03f);
        const float midU = 0.55f, midV = 0.5f, reachU = 0.2f, reachV = 0.3f;
        SmallThings.Net(g, On, 26, 15, 0.0075f, CityLooks.OldRope);
        SmallThings.Net(g, (u, v) =>
        {
            float a = (u - 0.5f) * 2f, b = (v - 0.5f) * 2f, pulls = 1f / Mathf.Max(1f, Mathf.Sqrt(a * a + b * b));
            return On(midU + a * reachU * pulls, midV + b * reachV * pulls) + P(0f, 0f, 0.022f);
        }, 18, 18, 0.0055f, CityLooks.Saffron);
        g.Tube(Enumerable.Range(0, 25).Select(k => On(midU + reachU * Mathf.Sin(Round * k / 24f), midV + reachV * Mathf.Cos(Round * k / 24f)) + P(0f, 0f, 0.026f)).ToArray(), _ => 0.011f, 6, (_, _) => CityLooks.Saffron);
        Bow(g, On(midU, midV) + P(0f, 0f, 0.03f), 0.17f, 0.014f, CityLooks.Saffron);
        for (int k = 0; k < 7; k++) SmallThings.Loaf(g, On((k + 0.5f) / 7f, 1f) - P(0f, 0.05f, 0f), P(0.075f, 0.06f, 0.06f), CityLooks.Stone);
        return r;
    }

    public static KitRecipe KiteTail(int seed)
    {
        var r = Thing("a stick with a scrap of blue", seed, out var g);
        RigShapes.Spar(g, P(-0.62f, 0.03f, -0.1f), P(0.58f, 0.05f, 0.08f), 0.011f, 0.009f, CityLooks.HoneyWax, 6);
        RigShapes.Spar(g, P(-0.2f, 0.05f, -0.42f), P(-0.06f, 0.06f, 0.36f), 0.009f, 0.007f, CityLooks.HoneyWax, 6);
        RigShapes.Wrap(g, P(-0.13f, 0.055f, -0.02f), Vector3.right, 0.016f, 0.005f, 5);
        RigShapes.Spread(g, 9, 6, (i, j) => P(-0.1f + 0.62f * i / 9f, 0.045f + 0.022f * Mathf.Sin(i * 1.7f + j), -0.02f + (0.05f + 0.36f * j / 6f) * (1f - 0.045f * i * (1f + 0.4f * Mathf.Sin(i * 2.1f)))), CityLooks.Indigo, Vector3.up);
        g.Tube(Enumerable.Range(0, 20).Select(k => P(0.55f + 0.05f * k, 0.02f, 0.08f + 0.12f * Mathf.Sin(k * 0.6f))).ToArray(), _ => 0.004f, 4, (_, _) => CityLooks.Linen);
        return r;
    }

    static void Stone(Grown g, Vector3 foot, float wide, float deep, float high, int seed, string look)
    {
        float U(int k) => Seeded.Short(seed, k);
        const int around = 11, up = 7;
        g.Sheet(around, up, (i, j) =>
        {
            float a = Round * i / around, h = j / (float)up, narrow = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(h, 3.2f))) * (1f - 0.22f * h), bumps = 1f + 0.16f * Mathf.Sin(a * 2f + 6f * U(1)) + 0.09f * Mathf.Sin(a * 5f + h * 7f + 6f * U(2));
            return foot + P(Mathf.Sin(a) * wide * 0.5f * narrow * bumps, h * high - 0.4f * (1f - h), Mathf.Cos(a) * deep * 0.5f * narrow * bumps);
        }, (_, _) => look, true, true);
    }

    static void TwoStones(Grown g, int seed)
    {
        Stone(g, P(0f, 0f, -MarkApart), 0.8f, 0.62f, 0.62f, seed, CityLooks.Stone);
        Stone(g, P(0f, 0f, 0f), 0.72f, 0.42f, MarkHigh, seed + 1, CityLooks.Stone);
    }

    static void Hand(Grown g, Vector3 at, float size)
    {
        g.Tube(new[] { at + P(0f, 0f, 0.05f), at }, _ => size * 0.46f, 12, (_, _) => CityLooks.Soot);
        for (int k = 0; k < 5; k++)
        {
            float a = (k == 0 ? -68f : -26f + 17f * (k - 1)) * Mathf.Deg2Rad, long_ = size * (k == 0 ? 0.78f : k is 1 or 4 ? 0.98f : 1.14f);
            var way = P(Mathf.Sin(a), Mathf.Cos(a), 0f);
            RigShapes.Spar(g, at + way * size * 0.25f, at + way * (long_ * 0.95f), size * 0.15f, size * 0.12f, CityLooks.Soot, 6);
        }
    }

    public static KitRecipe Mark(HeardCity city, int seed)
    {
        var r = Thing("two stones in a line", seed, out var g);
        if (city == HeardCity.UnderTheSea)
        {
            Rib(g, P(0f, -0.3f, -0.3f), Vector3.forward, 2.9f, 0.13f, 1.15f);
            Stone(g, P(0f, 0f, -0.3f), 0.95f, 0.85f, 0.42f, seed, CityLooks.Stone);
            Shells(g, P(0f, 2.36f, 0.62f), 5, 0.13f);
            return r;
        }
        TwoStones(g, seed);
        if (city == HeardCity.AboveTheClouds)
        {
            foreach (float up in new[] { 0.98f, 1.05f, 1.12f }) g.Tube(Enumerable.Range(0, 17).Select(k => P(Mathf.Sin(Round * k / 16f) * 0.365f, up + 0.02f * Mathf.Sin(k), Mathf.Cos(Round * k / 16f) * 0.225f)).ToArray(), _ => 0.026f, 6, (_, _) => CityLooks.Indigo, null, false);
            RigShapes.Spread(g, 6, 2, (i, j) => P(0.34f + 0.09f * i, 1.08f - 0.03f * i * i * 0.35f - 0.12f * j * (1f - 0.09f * i), 0.03f * Mathf.Sin(i * 1.3f + j)), CityLooks.Indigo, Vector3.back);
            return r;
        }
        foreach (bool turned in new[] { false, true })
            g.Sheet(26, 3, (i, j) =>
            {
                float a = Round * i / 26f, reach = 0.2f * (1f + 0.13f * Mathf.Sin(3f * a + 1f) + 0.09f * Mathf.Sin(7f * a)) * j / 3f;
                return P(Mathf.Sin(a) * reach, 1.02f + Mathf.Cos(a) * reach * 1.25f, -0.222f + 0.5f * reach * reach);
            }, (_, _) => CityLooks.Limewash, true, turned);
        Hand(g, P(0f, 0.95f, -0.226f), 0.155f);
        return r;
    }

    static Vector3 Bent(Vector3 foot, Vector3 lean, float high, float over, float t) => foot + Vector3.up * (high * Mathf.Sin(t * 1.35f) / Mathf.Sin(1.35f)) + lean * (over * t * t);

    static void Rib(Grown g, Vector3 foot, Vector3 lean, float high, float round, float over) =>
        g.Tube(Enumerable.Range(0, 15).Select(k => Bent(foot, lean, high, over, k / 14f)).ToArray(), t => round * (1.05f - 0.62f * t * t), 9, (_, _) => CityLooks.OldBone);

    static void Shells(Grown g, Vector3 from, int count, float apart)
    {
        RigShapes.Line(g, from, from - Vector3.up * (apart * (count + 0.5f)), 0f, 0.012f, 3, CityLooks.Saffron);
        for (int k = 0; k < count; k++) SmallThings.Loaf(g, from - Vector3.up * (apart * (k + 1)) + P(k % 2 == 0 ? 0.03f : -0.03f, 0f, 0f), P(0.13f, 0.1f, 0.07f), k % 2 == 0 ? CityLooks.EggShell : CityLooks.Coral, 40f * k);
    }

    public static KitRecipe TiedHouse(int seed)
    {
        var r = Thing("a shed tied down", seed, out var g);
        const float half = 1.35f, deep = 1.1f, eave = 1.75f, ridge = 2.75f;
        foreach (float x in new[] { -half, half })
            foreach (float z in new[] { -deep, deep }) RigShapes.Spar(g, P(x, -0.4f, z), P(x, eave + 0.05f, z), 0.07f, 0.06f, CityLooks.Drift, 8);
        for (int k = 0; k < 9; k++)
        {
            float y = 0.1f + k * 0.185f;
            foreach (float z in new[] { -deep, deep })
                if (z > 0f || k > 9) RigShapes.Beam(g, k % 3 == 0 ? CityLooks.OldPlank : CityLooks.WornPlank, P(-half, y, z), P(half, y, z), 0.03f, 0.17f);
            foreach (float x in new[] { -half, half }) RigShapes.Beam(g, k % 4 == 1 ? CityLooks.OldPlank : CityLooks.WornPlank, P(x, y, -deep), P(x, y, deep), 0.03f, 0.17f);
            RigShapes.Beam(g, k % 3 == 1 ? CityLooks.OldPlank : CityLooks.WornPlank, P(-half, y, -deep), P(-0.42f, y, -deep), 0.03f, 0.17f);
            RigShapes.Beam(g, k % 3 == 2 ? CityLooks.OldPlank : CityLooks.WornPlank, P(0.42f, y, -deep), P(half, y, -deep), 0.03f, 0.17f);
        }
        g.Sheet(1, 1, (i, j) => P(Mathf.Lerp(-half, half, i), Mathf.Lerp(0f, eave, j), deep - 0.05f), (_, _) => CityLooks.Soot, false, true);
        foreach (float s in new[] { -1f, 1f })
            RigShapes.Slab(g, CityLooks.HomeThatch, P(0f, (eave + ridge) * 0.5f - 0.06f, s * deep * 0.62f), P(half * 2f + 0.7f, 0.17f, 1.85f), Quaternion.Euler(s * 38f, 0f, 0f));
        RigShapes.Spar(g, P(-half - 0.38f, ridge - 0.02f, 0f), P(half + 0.38f, ridge - 0.02f, 0f), 0.11f, 0.11f, CityLooks.HomeGrey, 9);
        foreach (float x in new[] { -0.95f, 0.95f })
        {
            Vector3 a = P(x - 0.2f, 0.32f, -deep - 1.7f), b = P(x + 0.2f, 0.32f, deep + 1.5f);
            Stone(g, P(a.x, 0f, a.z - 0.15f), 0.95f, 0.8f, 0.75f, seed + (x > 0f ? 5 : 8), CityLooks.Stone);
            Stone(g, P(b.x, 0f, b.z + 0.15f), 0.95f, 0.8f, 0.7f, seed + (x > 0f ? 6 : 9), CityLooks.Stone);
            var over = new[] { a, P(x, eave - 0.12f, -deep - 0.62f), P(x, eave + 0.12f, -deep - 0.5f), P(x, ridge + 0.13f, 0f), P(x, eave + 0.12f, deep + 0.5f), b };
            g.Tube(over, _ => 0.05f, 9, (i, _) => i % 3 == 0 ? CityLooks.Linen : CityLooks.SailLook);
            g.Tube(Enumerable.Range(0, 61).Select(k =>
            {
                float t = k / 60f;
                var on = Vector3.Lerp(over[0], over[1], t);
                var along = (over[1] - over[0]).normalized;
                var side = Vector3.Cross(along, Vector3.right).normalized;
                return on + (Vector3.right * Mathf.Sin(t * 34f) + side * Mathf.Cos(t * 34f)) * 0.053f;
            }).ToArray(), _ => 0.021f, 5, (_, _) => CityLooks.Indigo);
            foreach (float up in new[] { 0.3f, 0.38f, 0.46f }) g.Tube(Enumerable.Range(0, 17).Select(k => P(a.x + Mathf.Sin(Round * k / 16f) * 0.46f, up, a.z - 0.15f + Mathf.Cos(Round * k / 16f) * 0.39f)).ToArray(), _ => 0.045f, 8, (_, _) => CityLooks.Linen, null, false);
        }
        SmallThings.Sack(g, P(0.05f, 0f, 0.2f), 0.6f, 0.5f, 0.6f, CityLooks.SackCloth, CityLooks.Rope, 20f, seed);
        return r;
    }

    public static KitRecipe LampWithALid(int seed)
    {
        var r = Thing("a lamp with a lid", seed, out var g);
        RigShapes.Spar(g, P(0f, -0.4f, 0f), P(0f, 1.5f, 0f), 0.075f, 0.06f, CityLooks.Drift, 9);
        RigShapes.Slab(g, CityLooks.WornPlank, P(0f, 1.51f, 0f), P(0.42f, 0.035f, 0.36f), Quaternion.identity);
        const float foot = 1.53f, round = 0.095f;
        g.Tube(new[] { P(0f, foot, 0f), P(0f, foot + 0.05f, 0f) }, t => round * (1.25f - 0.25f * t), 16, (_, _) => CityLooks.Bronze);
        g.Tube(new[] { P(0f, foot + 0.05f, 0f), P(0f, foot + 0.2f, 0f) }, _ => round * 0.92f, 16, (_, _) => CityLooks.OiledLamp);
        for (int k = 0; k < 6; k++)
        {
            var side = P(Mathf.Sin(Round * k / 6f), 0f, Mathf.Cos(Round * k / 6f)) * round;
            RigShapes.Spar(g, side + P(0f, foot + 0.04f, 0f), side + P(0f, foot + 0.21f, 0f), 0.008f, 0.008f, CityLooks.Bronze, 5);
        }
        g.Tube(new[] { P(0f, foot + 0.2f, 0f), P(0f, foot + 0.225f, 0f) }, _ => round * 1.08f, 16, (_, _) => CityLooks.Bronze);
        var hinge = P(0f, foot + 0.23f, round);
        var lid = Quaternion.Euler(62f, 0f, 0f);
        Vector3 L(float x, float y, float z) => hinge + lid * P(x, y, z);
        g.Tube(new[] { L(0f, 0f, -round), L(0f, 0.018f, -round), L(0f, 0.055f, -round), L(0f, 0.075f, -round) }, t => round * (t < 0.3f ? 1.12f : t < 0.8f ? 0.86f : 0.3f), 16, (_, _) => CityLooks.Bronze);
        g.Tube(new[] { L(0f, 0.07f, -round), L(0f, 0.115f, -round) }, t => 0.016f + 0.007f * t, 8, (_, _) => CityLooks.GoldBoard);
        g.Tube(Enumerable.Range(0, 13).Select(k => P(Mathf.Cos(Mathf.PI * k / 12f) * round * 1.35f, foot + 0.12f - 0.17f * Mathf.Sin(Mathf.PI * k / 12f) * 0.4f, -round * 1.05f - 0.02f)).ToArray(), _ => 0.006f, 5, (_, _) => CityLooks.Bronze);
        foreach (float s in new[] { -1f, 1f }) SmallThings.Loaf(g, P(s * 0.16f, 1.528f, -0.08f), P(0.075f, 0.07f, 0.075f), CityLooks.SaltWhite);
        return r;
    }

    public static KitRecipe SilkenNet(int seed)
    {
        var r = Thing("a net like silk", seed, out var g);
        Rib(g, P(-1.45f, -0.35f, 0f), Vector3.right, 2.5f, 0.11f, 0.7f);
        Rib(g, P(1.45f, -0.35f, 0f), Vector3.left, 2.5f, 0.11f, 0.7f);
        Vector3 On(float u, float v)
        {
            float t = 0.86f - 0.66f * v;
            Vector3 a = Bent(P(-1.45f, -0.35f, 0f), Vector3.right, 2.5f, 0.7f, t), b = Bent(P(1.45f, -0.35f, 0f), Vector3.left, 2.5f, 0.7f, t);
            return Vector3.Lerp(a, b, u) + P(0f, -0.28f * Mathf.Sin(Mathf.PI * u) * (1f - 0.5f * v), 0.16f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * v) + 0.02f * Mathf.Sin(u * 15f));
        }
        SmallThings.Net(g, On, 46, 26, 0.0042f, CityLooks.Saffron);
        g.Tube(Enumerable.Range(0, 25).Select(k => On(k / 24f, 0f)).ToArray(), _ => 0.014f, 6, (_, _) => CityLooks.Saffron);
        foreach (float u in new[] { 0f, 1f }) Bow(g, On(u, 0f) + P(0f, 0f, 0.1f), 0.15f, 0.013f, CityLooks.Saffron);
        return r;
    }

    public static KitRecipe Ribs(int seed)
    {
        var r = Thing("ribs in the sea", seed, out var g);
        for (int k = 0; k < 3; k++)
        {
            var foot = P((k - 1) * 0.7f, -8.2f, (k - 1) * 5.2f);
            float high = RibsHigh + 8.2f - 0.7f * Mathf.Abs(k - 1) - 0.4f * k;
            Rib(g, foot, Vector3.right, high, 0.42f, 5.2f);
            foreach (float t in new[] { 0.93f, 0.99f }) Shells(g, Bent(foot, Vector3.right, high, 5.2f, t), 6, 0.34f);
        }
        return r;
    }

    public static KitRecipe Of(HeardAs thing, int seed) => thing switch
    {
        HeardAs.KiteTail => KiteTail(seed),
        HeardAs.EyelessFish => EyelessFish(seed),
        HeardAs.StrangeKnot => StrangeKnot(seed),
        HeardAs.TiedHouse => TiedHouse(seed),
        HeardAs.LampWithALid => LampWithALid(seed),
        HeardAs.SilkenNet => SilkenNet(seed),
        HeardAs.StillSquare => Ribs(seed),
        _ => null,
    };
}
