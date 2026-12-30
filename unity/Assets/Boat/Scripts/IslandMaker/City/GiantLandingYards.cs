using System;
using System.Linq;
using UnityEngine;

// The things the giant landing's riders make, dry, mend and leave by their doors, each a building kit recipe: racks of shed scale curing, weed and fish hung to dry, stacks of trimmed scale, coils and cargo nets, water skins and sling seats on their tripods, lashing frames, hammocks, turning drums at the girths' ends, goats on the weed behind hurdles, and the Lap's swing and bouncing net; laid by each house's trade and standing, never in a way or a doorway.
public static class GiantLandingYards
{
    const string WornWeed = GiantGrowth.WornWeed, Scale = GiantGrowth.Scale, Thicket = GiantGrowth.Thicket, WornThicket = GiantGrowth.WornThicket;
    const float Round = 2f * Mathf.PI;

    static float U(int k, int n, int salt) => CapGrowth.U(k, n, salt);

    static KitRecipe Recipe(string what, int seed, float coarse) => new(GiantLandingKit.Id, what, BuildingRole.Street, true, 0f, 0f, seed) { coarse = coarse };

    public static void Coil(Grown g, Vector3 at, float reach, string look = null) => g.Handled(reach < HandWords.CoilMost ? HandWords.Rope : null, () => SmallThings.Coil(g, at, reach, 4, 0.09f, look ?? CityLooks.GreatRope));

    public static void Stack(Grown g, Vector3 at, int count, int number, float size = 0.8f)
    {
        for (int k = 0; k < count; k++)
        {
            float turn = 50f * (U(number, k, 9001) - 0.5f), up = 0.055f + 0.075f * k;
            var foot = at + new Vector3(0.06f * (U(number, k, 9002) - 0.5f), up, 0.06f * (U(number, k, 9003) - 0.5f));
            var q = Quaternion.Euler(0f, turn, 0f);
            Shed(g, (x, z) => foot + q * new Vector3(x * size, -0.12f * size * (x * x * 2.2f + z * z * 0.7f), z * size), k % 5 == 2 ? CityLooks.OldScale : k % 2 == 0 ? Scale : GiantGrowth.WornScale);
        }
    }

    static void Shed(Grown g, Func<float, float, Vector3> on, string look)
    {
        Vector3 P(int i, int j)
        {
            float a = 2f * i / 8f - 1f, b = j / 6f, narrow = b < 0.45f ? 0.8f + 0.42f * b : Mathf.Sqrt(Mathf.Max(0.02f, 1f - Mathf.Pow((b - 0.45f) / 0.58f, 2.4f)));
            return on(a * 0.5f * narrow, 1.15f * (b - 0.5f));
        }
        g.Sheet(8, 6, P, (i, j) => j == 5 || i is 0 or 7 ? CityLooks.ScaleEdge : look);
        g.Sheet(8, 6, P, (_, _) => CityLooks.ScaleInner, false, true);
    }

    public static void Basket(Grown g, Vector3 at, float reach, int number, string holds)
    {
        g.Handled(reach < HandWords.CarriedMost * 0.5f ? HandWords.Basket : null, () =>
        {
            SmallThings.Basket(g, at, reach * 2f, reach * 1.05f, CityLooks.DriedWeed, Thicket, holds, CityLooks.OldWeed);
            for (int k = 0; k < 7; k++)
            {
                float a = 2.4f * k, off = reach * 0.8f * Mathf.Sqrt(k / 7f);
                CapGrowth.Puffball(g, at + new Vector3(Mathf.Cos(a) * off, reach * (1f + 0.16f * (1f - k / 7f)), Mathf.Sin(a) * off), reach * (0.2f + 0.08f * U(number, k, 9011)), number + k, holds);
            }
        });
    }

    public static Func<float, float, float> Ground(Func<Vector2, float> height, Vector2 at, float turn)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        float up = height(at);
        return (x, z) =>
        {
            var q = by * new Vector3(x, 0f, z);
            return height(at + new Vector2(q.x, q.z)) - up;
        };
    }

    public static void Post(Grown g, Func<float, float, float> low, float x, float z, float high, int number, float round = 0.055f)
    {
        float y = low(x, z);
        GiantGrowth.Pole(g, new Vector3(x, y, z), new Vector3(x, high, z), round, number);
        CapGrowth.Boulder(g, new Vector3(x, y, z), new Vector3(0.17f, 0.08f, 0.16f), 40f * number, number, GiantGrowth.Barnacle);
    }

    public static KitRecipe Curing(int seed, float half, Func<float, float, float> low, float coarse = 0f)
    {
        var r = Recipe("a curing rack", seed, coarse);
        var g = new Grown(r) { thrifty = true };
        float high = Mathf.Max(low(-half, 0f), low(half, 0f)) + 2f;
        foreach (float x in new[] { -half, half })
            foreach (float z in new[] { -0.45f, 0.45f })
            {
                float y = low(x, z);
                GiantGrowth.Pole(g, new Vector3(x, y, z), new Vector3(x + 0.02f * z, high + 0.22f, -z * 0.18f), 0.05f, seed + (int)(x * 3f + z * 5f));
                CapGrowth.Boulder(g, new Vector3(x, y, z), new Vector3(0.16f, 0.07f, 0.15f), 0f, seed, GiantGrowth.Barnacle);
            }
        foreach (float y in new[] { high, high - 0.95f }) GiantGrowth.Pole(g, new Vector3(-half - 0.25f, y, 0f), new Vector3(half + 0.25f, y, 0f), 0.045f, seed + (int)y);
        int n = Mathf.RoundToInt(half * 2f / 0.62f);
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < n; k++)
            {
                if (U(seed, k + 20 * row, 9021) < 0.14f) continue;
                float x = -half + half * 2f * (k + 0.5f) / n, top = high - 0.95f * row - 0.08f, sway = 14f * (U(seed, k + 20 * row, 9022) - 0.5f), size = 0.62f + 0.14f * U(seed, k, 9023);
                var by = Quaternion.Euler(sway * 0.4f, sway, 0f);
                Shed(g, (a, b) => new Vector3(x, top - 0.42f, 0f) + by * new Vector3(a * size, -b * size, 0.16f * size * (1f - 3f * a * a)), k % 4 == 1 ? CityLooks.OldScale : k % 3 == 0 ? GiantGrowth.WornScale : Scale);
                CapGrowth.Rope(g, new Vector3(x, top + 0.08f, 0f), new Vector3(x, top - 0.1f, 0.1f), 0f, 0.016f, 1);
            }
        return r;
    }

    public static KitRecipe Drying(int seed, float half, Func<float, float, float> low, bool fish, float coarse = 0f)
    {
        var r = Recipe(fish ? "a fish line" : "a weed line", seed, coarse);
        var g = new Grown(r) { thrifty = true };
        float high = Mathf.Max(low(-half, 0f), low(half, 0f)) + 2.05f;
        foreach (float x in new[] { -half, half }) Post(g, low, x, 0f, high + 0.25f, seed + (int)x, 0.06f);
        Vector3 At(float t) => new(Mathf.Lerp(-half, half, t), high - 0.5f * t * (1f - t), 0f);
        CapGrowth.Rope(g, At(0f), At(1f), 0.125f, 0.035f, 8);
        int n = Mathf.RoundToInt(half * 2f / (fish ? 0.21f : 0.19f));
        for (int k = 1; k < n; k++)
            if (U(seed, k, 9031) > 0.12f)
            {
                if (fish) GiantLandingWorks.Fish(g, At(k / (float)n), 0.36f + 0.22f * U(seed, k, 9032), seed + k);
                else GiantLandingWorks.WeedHung(g, At(k / (float)n), 0.8f + 0.7f * U(seed, k, 9032), seed + k);
            }
        return r;
    }

    public static KitRecipe Washing(int seed, float half, Func<float, float, float> low, float coarse = 0f)
    {
        var r = Recipe("a washing line", seed, coarse);
        var g = new Grown(r) { thrifty = true };
        float high = Mathf.Max(low(-half, 0f), low(half, 0f)) + 2.1f;
        foreach (float x in new[] { -half, half }) Post(g, low, x, 0f, high + 0.2f, seed + (int)x, 0.055f);
        Vector3 At(float t) => new(Mathf.Lerp(-half, half, t), high - 0.6f * t * (1f - t), 0f);
        CapGrowth.Rope(g, At(0f), At(1f), 0.15f, 0.03f, 8);
        int n = Mathf.FloorToInt(half * 2f / 0.95f);
        for (int k = 0; k < n; k++) CapLandingKit.Cloth(g, At((k + 0.14f) / n), At((k + 0.84f) / n), 0.6f + 0.55f * U(seed, k, 9041), (seed + k) % 5 == 1 ? CityLooks.DulseWeave : k % 2 == 0 ? CityLooks.Bleached : CityLooks.DriedWeed, seed + k);
        return r;
    }

    public static void Tripod(Grown g, Func<float, float, float> low, float reach, float high, int seed)
    {
        for (int k = 0; k < 3; k++)
        {
            float a = Round * k / 3f + seed;
            var foot = new Vector3(Mathf.Cos(a) * reach, 0f, Mathf.Sin(a) * reach);
            foot.y = low(foot.x, foot.z);
            GiantGrowth.Pole(g, foot, new Vector3(-foot.x * 0.22f, high + 0.2f, -foot.z * 0.22f), 0.045f, seed + k);
            CapGrowth.Boulder(g, foot, new Vector3(0.14f, 0.06f, 0.14f), 0f, k, GiantGrowth.Barnacle);
        }
        GiantGrowth.Turns(g, Vector3.up * high, Vector3.up, 0.075f, 4, 0.02f);
    }

    public static KitRecipe Small(int what, int seed, Func<float, float, float> low, float coarse = 0f)
    {
        var r = Recipe("a yard thing", seed, coarse);
        var g = new Grown(r) { shown = GrownShown.Whole };
        switch (what)
        {
            case 0:
                Tripod(g, low, 0.55f, 1.65f, seed);
                CapGrowth.Rope(g, Vector3.up * 1.6f, Vector3.up * 1.2f, 0f, 0.025f, 1);
                g.Sheet(12, 7, (i, j) => new Vector3(Mathf.Cos(Round * i / 12f), 0f, Mathf.Sin(Round * i / 12f)) * (0.24f * Mathf.Sin(Mathf.PI * (0.06f + 0.86f * Mathf.Pow(j / 7f, 1.3f)))) + Vector3.up * (1.25f - 0.72f * j / 7f), (_, j) => j == 0 ? CityLooks.Rope : CityLooks.OldWeed, true, true);
                break;
            case 1:
                Tripod(g, low, 0.8f, 1.9f, seed);
                foreach (float s in new[] { -0.24f, 0.24f }) CapGrowth.Rope(g, new Vector3(0f, 1.85f, 0f), new Vector3(s, 0.48f, 0f), 0f, 0.025f, 1);
                r.Box(Thicket, new Vector3(-0.3f, 0.44f, -0.14f), new Vector3(0.3f, 0.48f, 0.14f));
                break;
            case 2:
                Coil(g, Vector3.up * low(0f, 0f), 0.42f);
                Coil(g, new Vector3(0.1f, low(0f, 0f) + 0.3f, 0.05f), 0.3f, seed % 3 == 0 ? CityLooks.Dulse : CityLooks.Rope);
                break;
            case 3:
                Stack(g, new Vector3(0f, low(0f, 0f) + 0.04f, 0f), 5 + seed % 5, seed, 0.72f);
                break;
            case 4:
                for (int k = 0; k < 4; k++) CapGrowth.Boulder(g, new Vector3(0.32f * (k % 2) - 0.16f, low(0f, 0f) + 0.2f + 0.26f * (k / 2), 0.2f * (k / 2) - 0.1f), new Vector3(0.36f, 0.26f, 0.3f), 40f * k, seed + k, k % 2 == 0 ? CityLooks.DriedWeed : CityLooks.OldWeed);
                GiantGrowth.Net(g, (u, v) => new Vector3(-0.62f + 1.24f * u, low(0f, 0f) + 0.02f + 0.88f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * v)), 0.6f) * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (0.12f + 0.76f * u))), 0.5f), -0.58f + 1.16f * v), 7, 7, 0.016f);
                break;
            case 5:
                Basket(g, new Vector3(0f, low(0f, 0f), 0f), 0.34f, seed, seed % 2 == 0 ? GiantGrowth.Pearl : CityLooks.Dulse);
                Basket(g, new Vector3(0.56f, low(0.56f, 0.2f), 0.2f), 0.25f, seed + 1, WornWeed);
                break;
            case 6:
                foreach (float x in new[] { -1f, 1f }) foreach (float z in new[] { -0.4f, 0.4f }) Post(g, low, x, z, 0.95f, seed + (int)x);
                foreach (float z in new[] { -0.4f, 0.4f }) foreach (float y in new[] { 0.45f, 0.85f }) GiantGrowth.Pole(g, new Vector3(-1.2f, y, z), new Vector3(1.2f, y, z), 0.04f, seed + (int)(y * 9f));
                CapGrowth.Boulder(g, new Vector3(-0.35f, 0.62f, 0f), new Vector3(0.45f, 0.24f, 0.34f), 0f, seed, CityLooks.DriedWeed);
                foreach (float x in new[] { -0.6f, -0.1f }) GiantGrowth.Turns(g, new Vector3(x, 0.62f, 0f), Vector3.right, 0.34f, 2, 0.022f, CityLooks.Dulse);
                break;
            default:
                float from = low(-0.9f, 0f), to = low(1f, 0f);
                for (int k = 0; k < 7; k++) GiantGrowth.Pole(g, new Vector3(-0.9f, from + 0.03f + 0.1f * (k / 3), -0.13f + 0.12f * (k % 3)), new Vector3(1f, to + 0.03f + 0.1f * (k / 3), -0.13f + 0.12f * (k % 3) + 0.03f), 0.055f, seed + k);
                foreach (float t in new[] { 0.2f, 0.8f }) GiantGrowth.Turns(g, new Vector3(Mathf.Lerp(-0.9f, 1f, t), Mathf.Lerp(from, to, t) + 0.1f, 0f), new Vector3(1.9f, to - from, 0f), 0.17f, 2, 0.022f);
                break;
        }
        return r;
    }

    public static KitRecipe Hammock(int seed, Func<float, float, float> low, float coarse = 0f)
    {
        var r = Recipe("a hammock", seed, coarse);
        var g = new Grown(r) { thrifty = true };
        foreach (float x in new[] { -1.5f, 1.5f }) Post(g, low, x, 0f, 1.75f, seed + (int)x, 0.07f);
        g.Leaf(12, 4, (i, j) =>
        {
            float t = i / 12f, v = j / 4f - 0.5f, wide = 0.75f * Mathf.Sin(Mathf.PI * (0.1f + 0.8f * t));
            return new Vector3(-1.45f + 2.9f * t, 1.5f - 0.85f * Mathf.Sin(Mathf.PI * t) + 0.5f * v * v, wide * v);
        }, seed % 2 == 0 ? CityLooks.Bleached : CityLooks.DriedWeed);
        r.Rest(new Vector3(0f, 0.68f, 0f), 90f, RestPose.Lying);
        return r;
    }

    public static KitRecipe Goat(int seed, Func<float, float, float> low, bool lying, float coarse = 0f)
    {
        var r = Recipe("a back goat", seed, coarse);
        var g = new Grown(r) { thrifty = true };
        float up = low(0f, 0f) + (lying ? 0.28f : 0.62f);
        string coat = seed % 3 == 0 ? CityLooks.HidePale : seed % 3 == 1 ? CityLooks.Bleached : CityLooks.OldLog;
        g.Tube(new[] { new Vector3(-0.5f, up + 0.06f, 0f), new Vector3(-0.28f, up, 0f), new Vector3(0.12f, up - 0.03f, 0f), new Vector3(0.42f, up + 0.07f, 0f), new Vector3(0.55f, up + 0.22f, 0f) }, t => 0.23f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (0.12f + 0.74f * t))), 0.55f), 10, (_, _) => coat, (a, t) => 1f + 0.05f * CapGrowth.Wave(a + 9f * t, seed, 4, 9));
        var head = new Vector3(0.7f, up + 0.46f + 0.06f * U(seed, 1, 9071), 0.1f * (U(seed, 2, 9071) - 0.5f));
        g.Tube(new[] { new Vector3(0.36f, up + 0.02f, 0f), new Vector3(0.5f, up + 0.2f, 0f), head + new Vector3(-0.07f, -0.02f, 0f) }, t => 0.155f - 0.07f * t, 8, (_, _) => coat);
        g.Tube(new[] { head + new Vector3(-0.12f, 0.04f, 0f), head + new Vector3(0f, 0.02f, 0f), head + new Vector3(0.12f, -0.05f, 0f), head + new Vector3(0.2f, -0.1f, 0f) }, t => 0.1f - 0.05f * t, 8, (_, j) => j > 3 ? CityLooks.HideDark : coat);
        g.Tube(new[] { head + new Vector3(0.1f, -0.1f, 0f), head + new Vector3(0.07f, -0.27f, 0f) }, t => 0.035f * (1.05f - t), 5, (_, _) => coat);
        g.Tube(new[] { new Vector3(-0.5f, up + 0.12f, 0f), new Vector3(-0.6f, up + 0.22f, 0f) }, t => 0.04f * (1.2f - t), 5, (_, _) => coat);
        foreach (float s in new[] { -1f, 1f })
        {
            g.Tube(new[] { head + new Vector3(-0.05f, 0.08f, 0.035f * s), head + new Vector3(-0.12f, 0.27f, 0.07f * s), head + new Vector3(-0.29f, 0.34f, 0.12f * s), head + new Vector3(-0.38f, 0.26f, 0.15f * s) }, t => 0.032f * (1.1f - 0.9f * t), 5, (_, _) => CityLooks.OldLog);
            g.Leaf(1, 2, (i, j) => head + new Vector3(-0.1f + 0.07f * i, 0.05f - 0.05f * j, s * (0.05f + 0.08f * j)), coat);
        }
        if (lying) return r;
        foreach (float x in new[] { -0.36f, 0.34f }) foreach (float z in new[] { -0.1f, 0.1f }) g.Tube(new[] { new Vector3(x, up - 0.08f, z), new Vector3(x + 0.03f, up - 0.32f, z), new Vector3(x, low(x, z), z) }, t => 0.058f - 0.028f * t, 6, (_, j) => j > 2 ? CityLooks.HideDark : coat);
        return r;
    }

    public static KitRecipe Hurdle(int seed, float length, Func<float, float, float> low, float coarse = 0f)
    {
        var r = Recipe("a goat hurdle", seed, coarse);
        var g = new Grown(r) { thrifty = true };
        foreach (float x in new[] { -length * 0.5f, length * 0.5f }) Post(g, low, x, 0f, low(x, 0f) + 1.2f, seed + (int)x);
        GiantGrowth.Woven(g, (u, v) => new Vector3((u - 0.5f) * length, Mathf.Lerp(low(-length * 0.5f, 0f), low(length * 0.5f, 0f), u) + 0.16f + 0.85f * v, 0f), 14, 8, 0.03f, CityLooks.OldWeed, WornThicket);
        return r;
    }

    public static KitRecipe Drummed(int seed, float coarse = 0f)
    {
        var r = Recipe("a turning drum", seed, coarse);
        GiantLandingCommons.Drum(new Grown(r) { thrifty = true }, Vector3.zero, 1.05f);
        return r;
    }

    public static KitRecipe Swing(int seed, Func<float, float, float> low, float coarse = 0f)
    {
        var r = Recipe("a play thing: swing", seed, coarse);
        var g = new Grown(r) { thrifty = true };
        Tripod(g, low, 1.5f, 3.3f, 1);
        foreach (float s in new[] { -0.28f, 0.28f }) CapGrowth.Rope(g, Vector3.up * 3.2f, new Vector3(s, 0.6f, 0.1f), 0f, 0.035f, 2, CityLooks.GreatRope);
        r.Box(Thicket, new Vector3(-0.36f, 0.55f, -0.08f), new Vector3(0.36f, 0.6f, 0.26f));
        for (int k = 0; k < 4; k++) GiantGrowth.KnottedCord(g, new Vector3(0.1f * (k - 1.5f), 3.2f, 0.08f), 0.7f, 3, k);
        return r;
    }

    public static KitRecipe Bouncing(int seed, Func<float, float, float> low, float coarse = 0f)
    {
        var r = Recipe("a play thing: net", seed, coarse);
        var g = new Grown(r) { thrifty = true };
        float high = 0f;
        foreach (float x in new[] { -1.9f, 1.9f }) foreach (float z in new[] { -1.6f, 1.6f }) high = Mathf.Max(high, low(x, z));
        high += 0.75f;
        foreach (float x in new[] { -1.9f, 1.9f })
            foreach (float z in new[] { -1.6f, 1.6f }) Post(g, low, x, z, high + 0.45f, (int)(x * 3f + z), 0.08f);
        foreach (float z in new[] { -1.6f, 1.6f }) GiantGrowth.Pole(g, new Vector3(-2f, high, z), new Vector3(2f, high, z), 0.055f, 2);
        foreach (float x in new[] { -1.9f, 1.9f }) GiantGrowth.Pole(g, new Vector3(x, high, -1.7f), new Vector3(x, high, 1.7f), 0.055f, 3);
        GiantGrowth.Net(g, (u, v) => new Vector3(-1.85f + 3.7f * u, high - 0.5f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * v), -1.55f + 3.1f * v), 12, 11, 0.02f, CityLooks.GreatRope);
        return r;
    }

    static readonly (float x, float z, float turn, float half)[] Racks =
    {
        (318f, 239.6f, 4f, 2.2f), (324.6f, 239f, 176f, 2.2f), (339.6f, 243f, 6f, 2.4f), (346.6f, 249f, 10f, 2.2f), (277f, 246.4f, 8f, 1.8f), (300.4f, 133f, 74f, 2f), (306.6f, 134f, 80f, 2f), (321f, 262.6f, 0f, 1.7f),
    };

    static readonly (float x, float z, float turn, float half, int what)[] Lines =
    {
        (276f, 132f, 70f, 2.4f, 1), (281.4f, 126.6f, 76f, 2.4f, 1), (271.6f, 133f, 66f, 1.8f, 0), (283.6f, 116f, 84f, 2.2f, 1), (306f, 249f, 86f, 1.8f, 2), (293.6f, 262.6f, 8f, 1.9f, 2), (304.4f, 261.6f, 172f, 1.7f, 2), (281.6f, 259.6f, 6f, 1.9f, 0),
        (263.6f, 209.6f, 80f, 2f, 0), (290.4f, 204f, 84f, 2.2f, 2), (326f, 245f, 88f, 1.9f, 0), (299f, 276f, 88f, 1.8f, 2), (321f, 275.6f, 88f, 1.9f, 0), (343f, 270.6f, 4f, 2.2f, 0),
    };

    public static void Lay(GiantLandingPlan p, Func<Vector2, float> height, Func<KitRecipe, Vector2, float, float, bool> lay, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        bool Whole(Vector2 at, float turn, float half)
        {
            var way = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));
            for (float d = -half - 0.2f; d <= half + 0.2f; d += 0.4f)
                if (p.Off(at + way * d) < 0.25f || p.OffWalls(at + way * d) < 0.3f || p.OffRopes(at + way * d) < 0.1f || p.buildings.Any(b => GiantLandingShell.OffSteps(b, at + way * d, height) < 0.85f)) return false;
            return true;
        }
        foreach (var (x, z, turn, half) in Racks)
        {
            var at = new Vector2(x, z);
            if (Whole(at, turn, half)) lay(Curing(n++, half, Ground(height, at, turn)), at, turn, 0.6f);
        }
        foreach (var (x, z, turn, half, what) in Lines)
        {
            var way = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));
            var tries = Enumerable.Range(0, 17).Select(k => new Vector2(x, z) + way * (0.4f * (k / 2 + k % 2) * (k % 2 == 0 ? 1f : -1f))).Where(q => Whole(q, turn, half)).ToList();
            if (tries.Count == 0) continue;
            var at = tries[0];
            var low = Ground(height, at, turn);
            lay(what == 2 ? Washing(40 + n++, half, low) : Drying(40 + n++, half, low, what == 1), at, turn, 0.6f);
        }
        BesideTheHouses(p, height, lay, n);
    }

    static void BesideTheHouses(GiantLandingPlan p, Func<Vector2, float> height, Func<KitRecipe, Vector2, float, float, bool> lay, int n)
    {
        foreach (var b in p.buildings)
        {
            if (b.kit is GiantLandingKit.WellHouse or GiantLandingKit.BrowHouse) continue;
            float half = b.wide * 0.5f, face = b.deep * 0.5f;
            var spots = new[] { (half + 0.95f, face - 1.4f), (-half - 0.95f, face - 1.4f), (half + 1f, face - 3.4f), (-half - 1f, face - 3.4f), (0.6f, face + 0.75f), (-0.9f, face + 0.75f), (half + 1.1f, -face + 0.8f), (-half - 1.1f, -face + 0.8f), (0.4f, -face - 1.3f), (half + 1.9f, face - 2.4f), (-half - 1.9f, face - 2.4f) };
            foreach (var (x, z) in spots)
            {
                n++;
                if (U(b.seed, n, 9051) > (b.household.standing == Standing.Low ? 0.92f : 0.75f)) continue;
                var at = b.at + b.Across * x + b.front * z;
                int what = b.household.trade switch { CottageTrade.Fisher => (int)(U(b.seed, n, 9052) * 3f) switch { 0 => 5, 1 => 4, _ => 2 }, CottageTrade.Forester => 3, CottageTrade.Woodman => 7, _ => (int)(U(b.seed, n, 9053) * 8f) };
                float turn = b.Turn + 30f * (U(b.seed, n, 9054) - 0.5f), room = what switch { 6 => 1f, 7 => 0.8f, 1 => 0.75f, _ => 0.55f };
                lay(Small(what, Mathf.Abs(b.seed + n), Ground(height, at, turn)), at, turn, room);
            }
        }
        foreach (var (x, z, turn) in new[] { (304.6f, 252f, 30f), (276.6f, 262f, 80f) }) lay(Hammock((int)x, Ground(height, new Vector2(x, z), turn)), new Vector2(x, z), turn, 1f);
        foreach (var (at, turn) in p.stalls)
        {
            var back = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
            foreach (var (x, z, what) in new[] { (1.9f, -0.6f, 5), (-1.9f, -0.7f, 4), (0.4f, -1.9f, 3), (-0.8f, -2f, 2), (1.6f, -1.9f, 0) })
            {
                n++;
                var q = at + back * z + new Vector2(-back.y, back.x) * x;
                if (U(n, 1, 9061) < 0.6f) lay(Small(what, n, Ground(height, q, 60f * U(n, 2, 9061))), q, 60f * U(n, 2, 9061), 0.4f);
            }
        }
        foreach (var w in p.ways.Where(w => w.kind == GiantWay.Girth))
        {
            var end = w.line[0] + new Vector2(3.4f, 3.4f);
            lay(Drummed(n++), end, 200f, 0.7f);
        }
        var fold = new Vector2(333.5f, 316f);
        for (int k = 0; k < 10; k++)
        {
            float a = Round * k / 10f;
            if (k is 7) continue;
            var at = fold + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 5.6f;
            lay(Hurdle(n++, 3.2f, Ground(height, at, 90f - a * Mathf.Rad2Deg)), at, 90f - a * Mathf.Rad2Deg, 0.4f);
        }
        foreach (var (x, z, turn, lying) in new[]
        {
            (331f, 316f, 20f, false), (335f, 318f, 200f, true), (334f, 313.6f, 120f, false), (330.6f, 319f, 280f, true), (281f, 240f, 40f, false), (283.4f, 238f, 190f, false), (299.6f, 243.6f, 320f, true), (253f, 282.6f, 150f, false), (250f, 285f, 30f, true),
            (225f, 277f, 200f, false), (228f, 305f, 60f, false), (222f, 308f, 350f, true), (290f, 176f, 100f, false), (293f, 179f, 240f, true), (262f, 187f, 60f, false), (173f, 270f, 45f, false),
        }) lay(Goat(n++, Ground(height, new Vector2(x, z), turn), lying), new Vector2(x, z), turn, 0.5f);
    }
}
