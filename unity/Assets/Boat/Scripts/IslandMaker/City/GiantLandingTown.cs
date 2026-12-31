using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What makes the giant landing work as a town (docs/design/studies/city-from-ground/quarters/giant/town/), as building kit recipes on the plan's places: the skin line (an endless rope on tall poles down which full water skins slide from the blowhole to the Fold, the Arm and the Palm), the rain scales and washing scales, the children's greens and their play things, the rope walk, the scale yard, the boat yard and the fish landing, the weed beds, the seats and the inn's tables out of doors, the main street's own double lamp, the stiles that keep goods out of the Fold, the Last Knot where the town ends, and the watch over the bare back. All of it hangs or is tied.
public static class GiantLandingTown
{
    const string Weed = GiantGrowth.Weed, WornWeed = GiantGrowth.WornWeed, Scale = GiantGrowth.Scale, Thicket = GiantGrowth.Thicket, WornThicket = GiantGrowth.WornThicket, Barnacle = GiantGrowth.Barnacle, Pearl = GiantGrowth.Pearl, Dulse = CityLooks.Dulse, Great = CityLooks.GreatRope;
    const float Round = 2f * Mathf.PI;

    static float U(int k, int n, int salt) => CapGrowth.U(k, n, salt);

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static KitRecipe Recipe(string what, int seed, out Grown g)
    {
        var r = new KitRecipe(GiantLandingKit.Id, what, BuildingRole.Street, true, 0f, 0f, seed);
        g = new Grown(r) { thrifty = true };
        return r;
    }

    static void Pole(Grown g, Func<float, float, float> low, float x, float z, Vector3 top, float round, int number)
    {
        float y = low(x, z);
        GiantGrowth.Pole(g, V(x, y - 0.03f, z), top, round, number);
        CapGrowth.Boulder(g, V(x, y, z), V(0.12f + 1.4f * round, 0.09f, 0.11f + 1.3f * round), 40f * number, number, Barnacle);
    }

    static void Whole(Grown g, Action draw)
    {
        var was = g.shown;
        g.shown = GrownShown.Whole;
        draw();
        g.shown = was;
    }

    static void Skin(Grown g, Vector3 hook, float size, int number)
    {
        CapGrowth.Rope(g, hook, hook - Vector3.up * 0.25f, 0f, 0.03f, 1);
        g.Tube(new[] { hook - Vector3.up * 0.2f, hook - Vector3.up * (0.2f + 0.35f * size), hook - Vector3.up * (0.2f + 0.8f * size), hook - Vector3.up * (0.2f + 1.15f * size) }, t => size * (0.1f + 0.3f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.12f + 0.8f * t))), 9, (_, _) => number % 3 == 0 ? CityLooks.OldLog : CityLooks.OldWeed);
        Whole(g, () => GiantGrowth.Turns(g, hook - Vector3.up * 0.24f, Vector3.up, 0.1f * size, 2, 0.018f, number % 4 == 0 ? Dulse : null));
    }

    static void Dish(Grown g, Vector3 at, float reach, float deep, bool full, int number)
    {
        Vector3 On(int i, int j, float under)
        {
            float a = Round * i / 18f, v = j / 5f, wave = 1f + 0.05f * CapGrowth.Wave(a, number, 2, 4) + 0.1f * Mathf.Cos(a);
            return at + V(Mathf.Cos(a) * reach * v * wave, deep * (v * v - 1f) - under, Mathf.Sin(a) * reach * v * wave * 0.86f);
        }
        g.Sheet(18, 5, (i, j) => On(i, j, 0f), (_, j) => j == 4 ? CityLooks.ScaleEdge : CityLooks.ScaleInner, true, true);
        g.Sheet(18, 5, (i, j) => On(i, j, 0.05f), (i, j) => j == 4 ? CityLooks.ScaleEdge : i % 5 == 0 ? CityLooks.OldScale : Scale, true);
        if (full) g.Sheet(18, 1, (i, j) => at + V(Mathf.Cos(Round * i / 18f), 0f, Mathf.Sin(Round * i / 18f) * 0.86f) * (j * reach * 0.8f) - Vector3.up * deep * 0.34f, (_, _) => CityLooks.Slate, true, true);
    }

    static KitRecipe RainScale(int seed, Func<float, float, float> low, bool washing)
    {
        var r = Recipe(washing ? "a washing scale" : "a rain scale", seed, out var g);
        float up = Mathf.Max(low(1f, 0f), low(-1f, 0f), low(0f, 1f), low(0f, -1f)), rim = up + (washing ? 0.78f : 2.15f), reach = washing ? 1.35f : 1.5f;
        for (int k = 0; k < 4; k++)
        {
            float a = Round * (k + 0.5f) / 4f;
            var hook = V(Mathf.Cos(a) * reach * 0.98f, rim + 0.42f, Mathf.Sin(a) * reach * 0.86f);
            Pole(g, low, Mathf.Cos(a) * (reach + 0.35f), Mathf.Sin(a) * (reach + 0.2f), hook + Vector3.up * 0.22f, 0.065f, seed + k);
            CapGrowth.Rope(g, hook, V(Mathf.Cos(a) * reach * 0.94f, rim, Mathf.Sin(a) * reach * 0.8f), 0f, 0.035f, 1, Great);
            Whole(g, () => GiantGrowth.Turns(g, hook, Vector3.up, 0.08f, 3, 0.022f, k % 2 == 0 ? Dulse : null));
        }
        Dish(g, Vector3.up * rim, reach, washing ? 0.34f : 0.5f, true, seed);
        if (washing)
        {
            for (int k = 0; k < 3; k++)
            {
                float a = -0.5f + 0.9f * k, x = Mathf.Cos(a) * 1.05f, z = Mathf.Sin(a) * 0.95f;
                CapLandingKit.Cloth(g, V(x - 0.2f, rim + 0.06f, z - 0.2f), V(x + 0.22f, rim + 0.05f, z + 0.18f), 0.5f, k == 1 ? CityLooks.DulseWeave : CityLooks.Bleached, seed + k);
            }
            Post(g, low, -2f, -1.4f, 2.1f, seed);
            Post(g, low, 2f, -1.5f, 2.1f, seed + 1);
            CapGrowth.Rope(g, V(-2f, up + 2f, -1.4f), V(2f, up + 2f, -1.5f), 0.12f, 0.03f, 6);
            for (int k = 0; k < 4; k++) CapLandingKit.Cloth(g, V(-1.6f + 0.85f * k, up + 1.9f, -1.42f), V(-0.95f + 0.85f * k, up + 1.89f, -1.44f), 0.7f + 0.2f * (k % 2), k % 3 == 1 ? CityLooks.DulseWeave : k % 2 == 0 ? CityLooks.Bleached : CityLooks.DriedWeed, seed + 9 + k);
            return r;
        }
        g.Tube(new[] { V(0f, rim - 0.5f, 0.2f), V(0f, rim - 0.72f, 0.75f), V(0f, rim - 0.95f, 1.35f), V(0f, rim - 1.15f, 1.42f) }, _ => 0.045f, 6, (_, _) => Thicket);
        Skin(g, V(0f, rim - 0.72f, 1.42f), 0.62f, seed);
        foreach (float s in new[] { -0.55f, 0.55f }) GiantLandingYards.Basket(g, V(s, low(s, 1.55f), 1.55f), 0.24f, seed, CityLooks.Slate);
        return r;
    }

    static void Post(Grown g, Func<float, float, float> low, float x, float z, float high, int number, float round = 0.06f) => Pole(g, low, x, z, V(x, low(x, z) + high, z), round, number);

    static KitRecipe Station(int seed, Func<float, float, float> low)
    {
        var r = Recipe("a water spout", seed, out var g);
        float high = Mathf.Max(low(-1.3f, 0f), low(1.3f, 0f)) + 2.25f;
        foreach (float x in new[] { -1.3f, 1.3f })
            foreach (float z in new[] { -0.5f, 0.5f }) Pole(g, low, x + 0.1f * Mathf.Sign(x), z, V(x, high + 0.35f, -0.12f * Mathf.Sign(z)), 0.06f, seed + (int)(x + z * 4f));
        GiantGrowth.Pole(g, V(-1.75f, high, 0f), V(1.75f, high, 0f), 0.07f, seed);
        for (int k = 0; k < 4; k++) Skin(g, V(-0.95f + 0.62f * k, high - 0.03f, 0f), 0.95f - 0.12f * (k % 2), seed + k);
        g.Tube(new[] { V(-1f, low(0f, 0.95f) + 0.34f, 0.95f), V(1f, low(0f, 0.95f) + 0.34f, 0.95f) }, _ => 0.3f, 9, (i, _) => i % 3 == 0 ? CityLooks.OldLog : WornThicket);
        g.Sheet(1, 1, (i, j) => V(-0.86f + 1.72f * i, low(0f, 0.95f) + 0.655f, 0.78f + 0.34f * j), (_, _) => CityLooks.Slate);
        foreach (float x in new[] { -0.85f, 0.85f }) CapGrowth.Boulder(g, V(x, low(x, 0.95f), 0.95f), V(0.2f, 0.13f, 0.34f), 0f, seed, Barnacle);
        GiantGrowth.Lamp(r, g, V(1.6f, high, 0f), 0.35f, 0.18f);
        for (int k = 0; k < 3; k++) GiantGrowth.KnottedCord(g, V(-1.65f, high, -0.05f + 0.06f * k), 0.5f + 0.15f * k, 3, seed + k);
        return r;
    }

    static void SkinLine(Vector2[] line, Func<Vector2, float> height, Action<KitRecipe, Vector3, float> put)
    {
        var tops = line.Select(q => V(q.x, height(q) + 5.2f, q.y)).ToArray();
        tops[0].y = height(line[0]) + 4.6f;
        for (int k = 1; k < tops.Length; k++) tops[k].y = Mathf.Min(tops[k].y, tops[k - 1].y - 0.4f);
        for (int k = 0; k < line.Length; k++)
        {
            var r = Recipe("the skin line", 900 + k, out var g);
            var foot = V(line[k].x, height(line[k]), line[k].y);
            Vector3 top = tops[k] - foot, next = (k + 1 < line.Length ? tops[k + 1] : tops[k]) - foot;
            var way = (next - top).normalized;
            var side = V(-way.z, 0f, way.x);
            if (k > 0)
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    var q = side * (s * 1.1f);
                    float low = height(line[k] + new Vector2(q.x, q.z)) - foot.y;
                    GiantGrowth.Pole(g, q + Vector3.up * (low - 0.05f), top - q * 0.32f + Vector3.up * 0.4f, 0.1f, k * 2 + (int)s);
                    CapGrowth.Boulder(g, q + Vector3.up * low, V(0.32f, 0.14f, 0.3f), 0f, k, Barnacle);
                }
                GiantGrowth.Turns(g, top + Vector3.up * 0.05f, Vector3.up, 0.16f, 4, 0.035f, Dulse);
            }
            if (side.sqrMagnitude < 0.01f) side = Vector3.right;
            GiantGrowth.Pole(g, top - side * 0.75f, top + side * 0.75f, 0.06f, k);
            if (k + 1 < line.Length)
            {
                float far = (next - top).magnitude, sag = 0.02f * far;
                foreach (float s in new[] { -0.55f, 0.55f }) CapGrowth.Rope(g, top + side * s, next + side * s, sag, 0.07f, 12, Great);
                for (float d = 3f; d < far - 2f; d += 6.5f)
                {
                    float t = d / far, s = (int)(d / 6.5f) % 3 == 2 ? 0.55f : -0.55f;
                    Skin(g, Vector3.Lerp(top, next, t) + side * s - Vector3.up * (4f * sag * t * (1f - t)), s < 0f ? 0.8f : 0.5f, k * 7 + (int)d);
                }
            }
            put(r, foot, 0f);
        }
    }

    static KitRecipe Slide(int seed, Func<float, float, float> low)
    {
        var r = Recipe("a play thing: slide", seed, out var g);
        float top = low(0f, -1.6f) + 1.55f;
        foreach (float x in new[] { -0.55f, 0.55f }) foreach (float z in new[] { -2f, -1.1f }) Pole(g, low, x, z, V(x * 0.9f, top + 0.75f, z), 0.06f, seed + (int)(z * 3f));
        for (int k = 0; k < 6; k++) GiantGrowth.Pole(g, V(-0.6f, top - 0.05f, -2f + 0.17f * k), V(0.6f, top - 0.05f, -2f + 0.17f * k), 0.07f, k);
        for (int k = 1; k < 6; k++) GiantGrowth.Pole(g, V(-0.5f, Mathf.Lerp(low(0f, -2.7f), top, k / 6f), -2.75f + 0.12f * k), V(0.5f, Mathf.Lerp(low(0f, -2.7f), top, k / 6f), -2.75f + 0.12f * k), 0.045f, k);
        foreach (float x in new[] { -0.5f, 0.5f }) GiantGrowth.Pole(g, V(x, low(x, -2.85f), -2.85f), V(x, top + 0.1f, -2.05f), 0.05f, 3);
        Vector3 Chute(float u, float v)
        {
            float z = Mathf.Lerp(-1.1f, 3.2f, v), foot = low(0f, z) + 0.28f, y = Mathf.Max(foot, Mathf.Lerp(top, low(0f, 3.2f) + 0.3f, Mathf.Pow(v, 0.8f)));
            return V(0.62f * u * (1f + 0.15f * v), y + 0.3f * u * u, z);
        }
        foreach (bool under in new[] { false, true }) g.Sheet(6, 10, (i, j) => Chute(-1f + i / 3f, j / 10f) - Vector3.up * (under ? 0.05f : 0f), (i, j) => under ? j % 3 == 0 ? CityLooks.OldScale : Scale : i is 0 or 5 ? CityLooks.ScaleEdge : CityLooks.ScaleInner, false, under);
        foreach (float v in new[] { 0.35f, 0.7f }) foreach (float x in new[] { -0.6f, 0.6f }) Pole(g, low, x, Chute(0f, v).z, Chute(Mathf.Sign(x), v), 0.05f, seed);
        return r;
    }

    static KitRecipe ClimbKnot(int seed, Func<float, float, float> low)
    {
        var r = Recipe("a play thing: climb", seed, out var g);
        GiantGrowth.Knot(g, Vector3.up * (low(0f, 0f) + 0.82f), 0.88f, seed);
        CapGrowth.Boulder(g, Vector3.up * low(0f, 0f), V(1.05f, 0.2f, 1f), 0f, seed, Barnacle);
        return r;
    }

    static KitRecipe Rocker(int seed, Func<float, float, float> low)
    {
        var r = Recipe("a play thing: ladder", seed, out var g);
        float up = Mathf.Max(low(0f, 0f), low(0f, 1.8f), low(0f, -1.8f)) + 0.6f;
        foreach (float z in new[] { -2f, 2f }) foreach (float x in new[] { -0.6f, 0.6f }) Pole(g, low, x, z, V(x * 0.5f, up + 0.7f, z), 0.06f, seed + (int)(x * 2f + z));
        foreach (float x in new[] { -0.3f, 0.3f }) CapGrowth.Rope(g, V(x, up + 0.3f, -2f), V(x, up + 0.3f, 2f), 0.4f, 0.05f, 8, Great);
        for (int k = 1; k < 10; k++)
        {
            float t = k / 10f, y = up + 0.3f - 1.6f * t * (1f - t);
            GiantGrowth.Pole(g, V(-0.42f, y, -2f + 4f * t), V(0.42f, y, -2f + 4f * t), 0.045f, k);
        }
        return r;
    }

    static KitRecipe Seat(int seed, Func<float, float, float> low)
    {
        var r = Recipe("a seat", seed, out var g);
        float y = low(0f, 0f);
        foreach (float x in new[] { -0.75f, 0.75f })
        {
            Pole(g, low, x * 1.1f, 0.5f, V(x, y + 1.75f, 0f), 0.05f, seed);
            Pole(g, low, x * 1.1f, -0.45f, V(x, y + 1.75f, 0f), 0.05f, seed + 1);
        }
        GiantGrowth.Pole(g, V(-1f, y + 1.68f, 0f), V(1f, y + 1.68f, 0f), 0.05f, seed);
        foreach (float x in new[] { -0.48f, 0.48f }) CapGrowth.Rope(g, V(x, y + 1.66f, 0f), V(x, y + 0.46f, 0f), 0f, 0.035f, 1);
        for (int k = 0; k < 3; k++) GiantGrowth.Pole(g, V(-0.6f, y + 0.44f, -0.12f + 0.12f * k), V(0.6f, y + 0.44f, -0.12f + 0.12f * k), 0.055f, k);
        r.Rest(V(0f, y + 0.49f, 0f), 180f, RestPose.Seat, 2);
        return r;
    }

    static KitRecipe Hem(int seed, Vector2 mid, float reach, Func<Vector2, float> height, Func<Vector2, bool> shut)
    {
        var r = Recipe("the hem of a green", seed, out var g);
        float up = height(mid);
        int n = Mathf.RoundToInt(Round * reach / 1.9f);
        Vector3 On(int k) => V(Mathf.Cos(Round * k / n) * reach, height(mid + new Vector2(Mathf.Cos(Round * k / n), Mathf.Sin(Round * k / n)) * reach) - up, Mathf.Sin(Round * k / n) * reach);
        bool Off(int k) => shut(mid + new Vector2(On(k).x, On(k).z));
        for (int k = 0; k < n; k++)
        {
            if (!Off(k)) continue;
            GiantGrowth.Pole(g, On(k) - Vector3.up * 0.04f, On(k) + Vector3.up * 0.72f, 0.05f, k);
            CapGrowth.Boulder(g, On(k), V(0.17f, 0.08f, 0.16f), 0f, k, Barnacle);
            if (!Off((k + 1) % n)) continue;
            CapGrowth.Rope(g, On(k) + Vector3.up * 0.62f, On((k + 1) % n) + Vector3.up * 0.62f, 0.12f, 0.06f, 5, k % 4 == 0 ? Dulse : Great);
        }
        return r;
    }

    static KitRecipe WeedBed(int seed, Func<float, float, float> low)
    {
        var r = Recipe("a weed bed", seed, out var g);
        for (int row = 0; row < 3; row++)
        {
            float z = -1.5f + 1.5f * row;
            g.Tube(Enumerable.Range(0, 7).Select(k => V(-2.3f + 0.77f * k, low(-2.3f + 0.77f * k, z) + 0.12f, z)).ToArray(), _ => 0.3f, 8, (i, j) => (i + j) % 3 == 0 ? CityLooks.OldWeed : WornWeed);
            Whole(g, () =>
            {
                for (int k = 0; k < 8; k++) GiantGrowth.Turns(g, V(-2.1f + 0.6f * k, low(-2.1f + 0.6f * k, z) + 0.12f, z), Vector3.right, 0.31f, 1, 0.02f);
                for (int k = 0; k < 13; k++)
                {
                    float x = -2.15f + 0.36f * k, y = low(x, z) + 0.38f;
                    for (int b = 0; b < 4; b++)
                    {
                        float a = 1.57f * b + k, tall = 0.24f + 0.2f * U(seed + row, k, 9402);
                        g.Leaf(1, 2, (i, j) => V(x + Mathf.Cos(a) * (0.1f + 0.11f * j) + (i - 0.5f) * 0.12f * Mathf.Sin(a), y + tall * (j == 0 ? -0.4f : j == 1 ? 0.7f : 0.62f), z + Mathf.Sin(a) * (0.1f + 0.11f * j) - (i - 0.5f) * 0.12f * Mathf.Cos(a)), row == 1 ? Dulse : b % 2 == 0 ? Weed : CityLooks.DriedWeed);
                    }
                }
            });
            g.shown = GrownShown.Plain;
            g.Leaf(1, 1, (i, j) => V(-2.2f + 4.4f * i, low(0f, z) + 0.35f + 0.3f * j, z), row == 1 ? Dulse : Weed);
            g.shown = GrownShown.Always;
        }
        return r;
    }

    public const float WalkLong = 43f;

    static KitRecipe RopeWalk(Func<float, float, float> low)
    {
        var r = Recipe("the rope walk", 951, out var g);
        const int frames = 8;
        float High(float z) => low(0f, z) + 1.02f;
        for (int k = 0; k < frames; k++)
        {
            float z = 1.2f + (WalkLong - 2.4f) * k / (frames - 1f), y = low(0f, z);
            foreach (float x in new[] { -0.8f, 0.8f }) Pole(g, low, x, z, V(x * 0.94f, y + (k % 2 == 0 ? 1.5f : 1.2f), z), 0.065f, k);
            GiantGrowth.Pole(g, V(-0.95f, y + 0.94f, z), V(0.95f, y + 0.94f, z), 0.05f, k);
            Whole(g, () =>
            {
                for (int p = 0; p < 4; p++) GiantGrowth.Pole(g, V(-0.6f + 0.4f * p, y + 0.94f, z), V(-0.6f + 0.4f * p, y + 1.2f, z), 0.02f, p);
            });
        }
        for (int s = 0; s < 3; s++)
        {
            float x = -0.4f + 0.4f * s;
            g.Tube(Enumerable.Range(0, 30).Select(k => 1f + (WalkLong - 2.2f) * k / 29f).Select(z => V(x * (z > WalkLong * 0.62f ? Mathf.Clamp01((WalkLong * 0.62f + 6f - z) / 6f) : 1f), High(z) - 0.05f * Mathf.Sin(z * 1.1f), z)).ToArray(), t => t > 0.7f ? 0.09f : 0.055f, 6, (i, _) => i % 3 == 0 ? CityLooks.RopeLay : Great);
        }
        float end = WalkLong - 0.3f, foot = low(0f, end);
        foreach (float x in new[] { -0.55f, 0.55f }) Pole(g, low, x, end, V(x, foot + 1.9f, end), 0.09f, 5);
        g.Tube(new[] { V(-0.75f, foot + 1f, end), V(0.75f, foot + 1f, end) }, _ => 0.24f, 10, (i, _) => i % 3 == 0 ? CityLooks.RopeLay : CityLooks.OldLog);
        for (int k = 0; k < 4; k++) GiantGrowth.Pole(g, V(0.8f, foot + 1f, end), V(0.8f, foot + 1f + 0.6f * Mathf.Cos(1.57f * k + 0.4f), end + 0.6f * Mathf.Sin(1.57f * k + 0.4f)), 0.035f, k);
        foreach (float x in new[] { -0.5f, 0f, 0.5f })
        {
            Pole(g, low, x * 1.6f, 0.3f, V(x * 1.4f, low(0f, 0.3f) + 1.5f, 0.3f), 0.07f, 2);
            g.Sheet(12, 1, (i, j) => V(x * 0.8f + 0.2f * j * Mathf.Cos(Round * i / 12f), High(1f) + 0.2f * j * Mathf.Sin(Round * i / 12f), 0.42f), (i, _) => i % 3 == 0 ? Dulse : Thicket, true, true);
        }
        foreach (var (x, z) in new[] { (-1.7f, 4f), (-1.75f, 5.2f), (1.8f, 18f), (-1.8f, 31f), (1.75f, 38f), (1.8f, 39.2f) }) GiantLandingYards.Coil(g, V(x, low(x, z), z), 0.55f, x < 0f ? CityLooks.OldWeed : null);
        for (int k = 0; k < 3; k++)
        {
            float z = 9f + 13f * k;
            foreach (float s in new[] { -1f, 1f }) Pole(g, low, 1.9f, z + 1.5f * s, V(1.7f, low(0f, z) + 2f, z + 1.5f * s), 0.06f, k);
            GiantGrowth.Pole(g, V(1.7f, low(0f, z) + 1.95f, z - 1.7f), V(1.7f, low(0f, z) + 1.95f, z + 1.7f), 0.045f, k);
            Whole(g, () => { for (int h = 0; h < 14; h++) GiantLandingWorks.WeedHung(g, V(1.7f, low(0f, z) + 1.93f, z - 1.4f + 0.21f * h), 0.8f + 0.4f * U(k, h, 9403), k * 20 + h); });
        }
        return r;
    }

    static KitRecipe ScaleBench(int seed, Func<float, float, float> low)
    {
        var r = Recipe("the scale bench", seed, out var g);
        float y = low(0f, 0f);
        foreach (float x in new[] { -1.35f, 1.35f }) foreach (float z in new[] { -0.7f, 0.7f }) Pole(g, low, x, z, V(x * 0.93f, y + 2.2f, -0.1f * z), 0.06f, seed + (int)(x * 2f + z * 3f));
        GiantGrowth.Pole(g, V(-1.7f, y + 2.1f, 0f), V(1.7f, y + 2.1f, 0f), 0.07f, seed);
        foreach (float x in new[] { -0.9f, 0.9f }) foreach (float z in new[] { -0.32f, 0.32f }) CapGrowth.Rope(g, V(x, y + 2.1f, 0f), V(x, y + 0.8f, z), 0f, 0.03f, 1);
        for (int k = 0; k < 6; k++) GiantGrowth.Pole(g, V(-1.1f, y + 0.78f, -0.35f + 0.14f * k), V(1.1f, y + 0.78f, -0.35f + 0.14f * k), 0.06f, k);
        GiantLandingYards.Stack(g, V(-0.45f, y + 0.84f, 0f), 2, seed, 0.75f);
        GiantLandingYards.Stack(g, V(1.95f, low(1.95f, 0.6f), 0.6f), 9, seed + 1, 0.95f);
        GiantLandingYards.Stack(g, V(-2f, low(-2f, -0.3f), -0.3f), 6, seed + 2, 1.05f);
        GiantGrowth.Pole(g, V(0.35f, y + 0.9f, 0.1f), V(0.8f, y + 0.92f, -0.05f), 0.022f, 2);
        Whole(g, () => { for (int k = 0; k < 6; k++) CapGrowth.Rope(g, V(-1.5f + 0.12f * k, y + 2.08f, 0.02f), V(-1.5f + 0.12f * k, y + 1.7f - 0.05f * (k % 3), 0.02f), 0f, 0.04f, 1, k % 2 == 0 ? CityLooks.OldLog : Pearl); });
        return r;
    }

    static KitRecipe BoatYard(int seed, Func<float, float, float> low)
    {
        var r = Recipe("the boat in the yard", seed, out var g);
        const float along = 2.9f, across = 1.05f, deep = 0.85f;
        float y = Mathf.Max(low(0f, 0f), low(0f, 2f), low(0f, -2f)) + 0.75f;
        Vector3 Hull(float u, float v, float inset)
        {
            float a = Mathf.PI * u, full = Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(v), 2.4f)), 0.62f);
            return V(-Mathf.Cos(a) * (across * full - inset), y + deep * (1f - Mathf.Pow(Mathf.Max(0f, Mathf.Sin(a)), 0.62f) * Mathf.Lerp(0.35f, 1f, full)) + 0.42f * Mathf.Pow(Mathf.Abs(v), 2.6f) + inset * Mathf.Sin(a), v * along);
        }
        g.Sheet(12, 14, (i, j) => Hull(i / 12f, -1f + j / 7f, 0f), (i, j) => j % 4 == 0 ? CityLooks.OldScale : Scale, false, true, (i, j) => i > 6 && j is 8 or 9 && i < 10);
        g.Sheet(12, 14, (i, j) => Hull(i / 12f, -1f + j / 7f, 0.05f), (_, _) => CityLooks.ScaleInner, false, false, (i, j) => i > 6 && j is 8 or 9 && i < 10);
        for (int k = 0; k < 7; k++) g.Tube(Enumerable.Range(0, 9).Select(i => Hull(0.03f + 0.94f * i / 8f, -0.75f + 0.25f * k, 0.09f)).ToArray(), _ => 0.035f, 5, (_, _) => WornThicket);
        foreach (float z in new[] { -1.7f, 1.7f })
        {
            foreach (float x in new[] { -1.5f, 1.5f }) Pole(g, low, x, z, V(x * 0.85f, y + 2.1f, z), 0.09f, seed + (int)(x + z));
            GiantGrowth.Pole(g, V(-1.7f, y + 1.95f, z), V(1.7f, y + 1.95f, z), 0.08f, seed);
            foreach (float x in new[] { -1f, 1f }) CapGrowth.Rope(g, V(x, y + 1.95f, z), V(x * 0.4f, y + 0.12f, z), 0f, 0.06f, 2, Great);
            Whole(g, () => GiantGrowth.Turns(g, V(0f, y + 1.95f, z), Vector3.right, 0.1f, 4, 0.03f, Dulse));
        }
        GiantLandingYards.Stack(g, V(2.5f, low(2.5f, -1f), -1f), 5, seed, 1f);
        GiantLandingYards.Coil(g, V(-2.4f, low(-2.4f, 0.8f), 0.8f), 0.4f);
        return r;
    }

    static KitRecipe FishTable(int seed, Func<float, float, float> low)
    {
        var r = Recipe("the fish table", seed, out var g);
        float y = low(0f, 0f);
        foreach (float x in new[] { -1.2f, 1.2f }) foreach (float z in new[] { -0.6f, 0.6f }) Pole(g, low, x, z, V(x, y + 2.15f, 0f), 0.055f, seed + (int)(x * 2f + z * 3f));
        GiantGrowth.Pole(g, V(-1.5f, y + 2.05f, 0f), V(1.5f, y + 2.05f, 0f), 0.06f, seed);
        foreach (float x in new[] { -0.85f, 0.85f }) foreach (float z in new[] { -0.32f, 0.32f }) CapGrowth.Rope(g, V(x, y + 2.05f, 0f), V(x, y + 0.84f, z), 0f, 0.03f, 1);
        Dish(g, Vector3.up * (y + 1.05f), 1.05f, 0.22f, false, seed);
        Whole(g, () => { for (int k = 0; k < 9; k++) GiantLandingWorks.Fish(g, V(-1f + 0.25f * k, y + 2.04f, 0f), 0.4f + 0.12f * (k % 3), k); });
        for (int k = 0; k < 3; k++) GiantLandingYards.Basket(g, V(-1.6f + 0.6f * k, low(-1.6f + 0.6f * k, -1.1f), -1.1f), 0.3f, k, CityLooks.Stockfish);
        return r;
    }

    static KitRecipe InnTable(int seed, Func<float, float, float> low)
    {
        var r = Recipe("an inn table", seed, out var g);
        float y = low(0f, 0f);
        foreach (float x in new[] { -1.25f, 1.25f }) foreach (float z in new[] { -0.85f, 0.85f }) Pole(g, low, x, z, V(x * 0.96f, y + 2.15f, 0.06f * z), 0.055f, seed + (int)(x * 2f + z * 3f));
        GiantGrowth.Pole(g, V(-1.5f, y + 2.05f, 0f), V(1.5f, y + 2.05f, 0f), 0.06f, seed);
        foreach (float x in new[] { -0.8f, 0.8f }) foreach (float z in new[] { -0.26f, 0.26f }) CapGrowth.Rope(g, V(x, y + 2.05f, 0f), V(x, y + 0.72f, z), 0f, 0.028f, 1);
        for (int k = 0; k < 5; k++) GiantGrowth.Pole(g, V(-0.95f, y + 0.7f, -0.26f + 0.13f * k), V(0.95f, y + 0.7f, -0.26f + 0.13f * k), 0.055f, k);
        foreach (float z in new[] { -0.62f, 0.62f })
        {
            foreach (float x in new[] { -1f, 1f }) CapGrowth.Rope(g, V(x, y + 2.05f, 0f), V(x, y + 0.42f, z), 0f, 0.028f, 1);
            foreach (float o in new[] { -0.09f, 0.05f }) GiantGrowth.Pole(g, V(-1.15f, y + 0.4f, z + o), V(1.15f, y + 0.4f, z + o), 0.06f, seed);
            r.Rest(V(0f, y + 0.46f, z), z < 0f ? 0f : 180f, RestPose.Seat, 2);
        }
        Whole(g, () => { for (int k = 0; k < 4; k++) g.Tube(new[] { V(-0.6f + 0.4f * k, y + 0.75f, 0.1f * (k % 2)), V(-0.6f + 0.4f * k, y + 0.88f, 0.1f * (k % 2)) }, t => 0.045f + 0.02f * t, 8, (_, _) => Pearl); });
        GiantGrowth.Lamp(r, g, V(0f, y + 2.05f, 0f), 0.35f, 0.2f);
        return r;
    }

    public static KitRecipe StreetLamp(int number)
    {
        var r = Recipe("a street lamp", 700 + number, out var g);
        float high = 3.5f + 0.2f * U(number, 1, 9404);
        g.Tube(new[] { V(0f, -0.05f, 0f), V(-0.05f, high * 0.5f, 0f), V(0.03f, high, 0f) }, t => 0.1f - 0.03f * t, 7, (_, j) => j % 3 == 0 ? WornThicket : Thicket);
        GiantGrowth.Pad(g, Vector3.zero, 0.34f, number);
        g.Tube(new[] { V(-0.62f, high - 0.42f, 0f), V(-0.4f, high - 0.12f, 0f), V(0.03f, high - 0.04f, 0f), V(0.55f, high - 0.12f, 0f), V(0.85f, high - 0.42f, 0f) }, _ => 0.045f, 6, (_, _) => Thicket);
        for (int k = 0; k < 3; k++) GiantGrowth.Turns(g, V(0f, high * (0.35f + 0.25f * k), 0f), Vector3.up, 0.1f, 5, 0.025f, Dulse);
        GiantGrowth.Lamp(r, g, V(0.85f, high - 0.42f, 0f), 0.34f, 0.25f);
        GiantGrowth.Lamp(r, g, V(-0.62f, high - 0.42f, 0f), 0.3f, 0.17f);
        GiantGrowth.KnottedCord(g, V(0.4f, high - 0.1f, 0f), 0.6f, 3, number);
        return r;
    }

    static KitRecipe Stile(int seed, Func<float, float, float> low)
    {
        var r = Recipe("a stile of the Fold", seed, out var g);
        foreach (float x in new[] { -0.42f, 0.42f })
        {
            Post(g, low, x, 0f, 1.15f, seed, 0.1f);
            Whole(g, () => GiantGrowth.Fist(g, V(x, low(x, 0f) + 1.2f, 0f), 0.2f, seed, false));
        }
        foreach (float s in new[] { -1f, 1f })
        {
            Post(g, low, s * 1.5f, 0.15f, 1f, seed + 2, 0.07f);
            foreach (float y in new[] { 0.45f, 0.85f }) CapGrowth.Rope(g, V(s * 0.42f, low(s * 0.42f, 0f) + y, 0f), V(s * 1.5f, low(s * 1.5f, 0.15f) + y, 0.15f), 0.05f, 0.06f, 3, y > 0.6f ? Dulse : Great);
        }
        return r;
    }

    static KitRecipe LastKnot(Func<float, float, float> low)
    {
        var r = Recipe("the Last Knot", 961, out var g);
        const float half = 2.9f;
        foreach (float s in new[] { -1f, 1f })
        {
            Pole(g, low, s * half, 0f, V(s * (half - 0.4f), low(s * half, 0f) + 5.2f, 0f), 0.15f, 3);
            Pole(g, low, s * (half + 1.3f), 0f, V(s * (half - 0.35f), low(s * half, 0f) + 3.6f, 0f), 0.09f, 4);
            GiantGrowth.Knot(g, V(s * half, low(s * half, 0f) + 0.75f, 0f), 0.75f, 5 + (int)s);
            GiantGrowth.Lamp(r, g, V(s * 1.9f, low(0f, 0f) + 4.6f, 0f), 0.5f, 0.26f);
        }
        float up = low(0f, 0f);
        GiantGrowth.Pole(g, V(-half - 0.2f, up + 4.75f, 0f), V(half + 0.2f, up + 4.75f, 0f), 0.1f, 2);
        CapGrowth.Rope(g, V(-half, up + 5f, 0f), V(half, up + 5f, 0f), 0.35f, 0.16f, 8, Great);
        for (int k = 0; k < 11; k++) if (k is < 3 or > 7) GiantGrowth.KnottedCord(g, V(-2.1f + 0.42f * k, up + 4.65f, 0f), 1.1f + 0.4f * U(k, 1, 9405), 5, k);
            else GiantGrowth.KnottedCord(g, V(-2.1f + 0.42f * k, up + 4.65f, 0f), 0.7f, 3, k, Great);
        return r;
    }

    static KitRecipe BackWatch(Func<float, float, float> low)
    {
        var r = Recipe("the back's watch", 962, out var g);
        const float floor = 4.1f;
        for (int k = 0; k < 3; k++)
        {
            float a = Round * (k + 0.25f) / 3f;
            Pole(g, low, Mathf.Cos(a) * 1.9f, Mathf.Sin(a) * 1.9f, V(-Mathf.Cos(a) * 0.35f, floor + 3.6f, -Mathf.Sin(a) * 0.35f), 0.12f, k);
        }
        GiantGrowth.Turns(g, Vector3.up * (floor + 3f), Vector3.up, 0.24f, 5, 0.045f, Dulse);
        for (int k = 0; k < 6; k++)
        {
            float a = Round * k / 6f;
            CapGrowth.Rope(g, Vector3.up * (floor + 2.9f), V(Mathf.Cos(a) * 1.05f, floor + 1f, Mathf.Sin(a) * 1.05f), 0f, 0.05f, 1, Great);
        }
        g.Sheet(16, 5, (i, j) => V(Mathf.Cos(Round * i / 16f), 0f, Mathf.Sin(Round * i / 16f)) * (j == 0 ? 0.01f : 0.78f + 0.08f * j) + Vector3.up * (floor + 0.25f * Mathf.Max(0, j - 1)), (i, j) => (i + j) % 2 == 0 ? CityLooks.DriedWeed : CityLooks.OldWeed, true, false, (i, j) => j > 1 && i is 8 or 9 && j > 1);
        g.Sheet(16, 5, (i, j) => V(Mathf.Cos(Round * i / 16f), 0f, Mathf.Sin(Round * i / 16f)) * (j == 0 ? 0.01f : 0.74f + 0.08f * j) + Vector3.up * (floor + 0.03f + 0.25f * Mathf.Max(0, j - 1)), (i, j) => (i + j) % 2 == 0 ? CityLooks.OldWeed : WornWeed, true, true, (i, j) => j > 1 && i is 8 or 9 && j > 1);
        foreach (float z in new[] { -0.22f, 0.22f }) GiantGrowth.Pole(g, V(-1.75f, low(-1.75f, z), z), V(-0.85f, floor + 1.1f, z), 0.05f, 3);
        for (int k = 1; k < 16; k++) GiantGrowth.Pole(g, Vector3.Lerp(V(-1.75f, low(-1.75f, 0f), -0.27f), V(-0.9f, floor + 0.9f, -0.27f), k / 16f), Vector3.Lerp(V(-1.75f, low(-1.75f, 0f), 0.27f), V(-0.9f, floor + 0.9f, 0.27f), k / 16f), 0.035f, k);
        GiantGrowth.Lamp(r, g, Vector3.up * (floor + 2.9f), 0.5f, 0.3f);
        GiantLandingKit.Drum(g, V(2.6f, low(2.6f, 0.6f), 0.6f), 1.1f);
        return r;
    }

    public static void Lay(GiantLandingPlan p, Func<Vector2, float> height, Action<KitRecipe, Vector2, float, float> lay, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        void At(Vector2 at, float turn, float room, Func<int, Func<float, float, float>, KitRecipe> made)
        {
            n++;
            lay(made(3000 + n, GiantLandingYards.Ground(height, at, turn)), at, turn, room);
        }
        float Facing(Vector2 at)
        {
            var best = p.ways.Where(w => w.kind != GiantWay.Door).SelectMany(w => Enumerable.Range(0, 60).Select(k => CapLanding.At(w.line, CapLanding.LengthOf(w.line) * k / 59f, out _))).OrderBy(q => Vector2.Distance(q, at)).First() - at;
            return Mathf.Atan2(best.x, best.y) * Mathf.Rad2Deg;
        }
        foreach (var o in p.places)
            switch (o.use)
            {
                case GiantUse.Water when o.name.EndsWith("skins"): At(o.at, Facing(o.at), 1.8f, Station); break;
                case GiantUse.Water when o.name.EndsWith("scale"): At(o.at, Facing(o.at), 2f, (k, low) => RainScale(k, low, false)); break;
                case GiantUse.Washing: At(o.at, Facing(o.at), 2.2f, (k, low) => RainScale(k, low, true)); break;
                case GiantUse.Garden: At(o.at, 0f, 2.6f, WeedBed); break;
                case GiantUse.Green: Green(p, o, height, At, lay, ref n); break;
            }
        if (p.pipe.Length > 0) SkinLine(p.pipe, height, put);
        Vector2 Of(string name) => p.places.Find(o => o.name == name).at;
        At(Of("the rope walk") - new Vector2(20f, 0f), 90f, 1f, (_, low) => RopeWalk(low));
        At(Of("the scale yard") + new Vector2(0f, 3.4f), 5f, 2.4f, ScaleBench);
        At(Of("the scale yard") + new Vector2(5f, -4.6f), 184f, 2.4f, ScaleBench);
        At(Of("the boat yard"), 8f, 3f, BoatYard);
        At(Of("the fish landing"), 60f, 1.8f, FishTable);
        At(new Vector2(278.6f, 166.8f), 100f, 1.4f, InnTable);
        At(new Vector2(273.6f, 167.8f), 80f, 1.4f, InnTable);
        At(new Vector2(293.6f, 151.6f), 10f, 1.4f, InnTable);
        foreach (var (x, z, turn) in new[] { (270.6f, 266.4f, 225f), (261.6f, 270.6f, 150f), (279.6f, 149.8f, 130f), (314f, 296f, 315f), (315f, 304.4f, 215f), (154.6f, 272.6f, 180f), (217f, 304f, 200f), (274.8f, 226f, 280f) }) At(new Vector2(x, z), turn, 0.9f, Seat);
        At(new Vector2(301f, 304.4f), 180f, 1.1f, (k, _) => GiantLandingYards.Drummed(k));
        At(new Vector2(272.6f, 262.6f), 270f, 1f, (k, _) => GiantLandingYards.Drummed(k));
        var fold = p.Way(GiantLanding.FoldName).line;
        foreach (float along in new[] { 4.2f, CapLanding.LengthOf(fold) - 10f })
        {
            var at = CapLanding.At(fold, along, out var way);
            At(at, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 0.6f, Stile);
        }
        At(Of("the Last Knot"), 90f, 2f, (_, low) => LastKnot(low));
        At(Of("the back's watch"), 0f, 2.2f, (_, low) => BackWatch(low));
    }

    static void Green(GiantLandingPlan p, GiantPlace o, Func<Vector2, float> height, Action<Vector2, float, float, Func<int, Func<float, float, float>, KitRecipe>> at, Action<KitRecipe, Vector2, float, float> lay, ref int n)
    {
        lay(Hem(3500 + ++n, o.at, o.reach, height, q => p.Off(q) > 0.35f && p.OffWalls(q) > 0.9f && p.OffRopes(q) > 0.5f), o.at, 0f, 0.1f);
        var down = new Vector2(height(o.at + Vector2.right * 3f) - height(o.at - Vector2.right * 3f), height(o.at + Vector2.up * 3f) - height(o.at - Vector2.up * 3f)) * -1f;
        float turn = Mathf.Atan2(down.x, down.y) * Mathf.Rad2Deg;
        Vector2 On(float a, float reach) => o.at + new Vector2(Mathf.Sin((turn + a) * Mathf.Deg2Rad), Mathf.Cos((turn + a) * Mathf.Deg2Rad)) * reach;
        switch (o.name)
        {
            case "the Lap":
                at(On(190f, 3.4f), turn + 90f, 1.6f, (s, low) => GiantLandingYards.Swing(s, low));
                at(On(35f, 3.7f), turn, 2f, (s, low) => GiantLandingYards.Bouncing(s, low));
                break;
            case "the Slide":
                at(On(0f, 0.6f), turn, 2.4f, Slide);
                at(On(95f, 3.7f), turn, 1.3f, ClimbKnot);
                break;
            case "the Wrist green":
                at(On(70f, 2.9f), turn + 30f, 2f, Rocker);
                at(On(250f, 2.8f), turn, 1.6f, (s, low) => GiantLandingYards.Swing(s, low));
                break;
            default:
                at(On(100f, 3.2f), turn, 1.3f, ClimbKnot);
                at(On(330f, 2.8f), turn + 60f, 2f, Rocker);
                at(On(215f, 3.2f), turn, 1.6f, (s, low) => GiantLandingYards.Swing(s, low));
                break;
        }
        at(On(178f, 4.6f), turn, 0.8f, Seat);
        at(On(205f, 4.9f), turn + 20f, 0.8f, Seat);
        var post = On(150f, 5.2f);
        lay(StreetLamp(60 + n), post, turn, 0.4f);
    }
}
