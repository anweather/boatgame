using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What makes the ground under a lashed city what it is, as building kit recipes laid on a whole island (#1794, #1807): the shut lid with its lashes, the long mouth, the nostril, the ear, the folds of the skin, the knobs down the far end of the back and the fluke it ends in; and the great girths, ropes as thick as a man is wide that go over the whole body from water to water. The hand-made landing has the same at its own size (GiantLandingWorks); here each is as large as the island's body is (SleepingBody), in the island's own metres round a foot. Where they lie: City/Look/SleeperShown.
public sealed class SleeperKit
{
    public const float GirthRound = 0.55f, GirthPart = 12f, Hold = 6f, FlukeHigh = 0.8f, Coarse = 0.5f, CoarseRope = 0.62f;
    const float Round = 2f * Mathf.PI;

    readonly string city;
    readonly IslandRecipe body;
    readonly Func<Vector2, float> ground;
    readonly bool mirrored;
    public readonly float big;

    public SleeperKit(string city, IslandRecipe body, Func<Vector2, float> ground)
    {
        this.city = city;
        this.body = body;
        this.ground = ground;
        big = (On(new Vector2(1f, 0f)) - On(Vector2.zero)).magnitude;
        Vector2 a = On(new Vector2(1f, 0f)) - On(Vector2.zero), b = On(new Vector2(0f, 1f)) - On(Vector2.zero);
        mirrored = a.x * b.y - a.y * b.x < 0f;
    }

    public Vector2 On(Vector2 b) => SleepingBody.OnTheIsland(body, b);

    public Vector3 Stood(Vector2 b, float up = 0f)
    {
        var p = On(b);
        return new Vector3(p.x, ground(p) + up, p.y);
    }

    static float U(int k, int n, int salt) => CapGrowth.U(k, n, salt);

    KitRecipe Begun(string what, int seed, out Grown g, float coarse = 0f)
    {
        var r = new KitRecipe(city, what, BuildingRole.Street, true, 0f, 0f, seed) { coarse = coarse };
        r.Shut("the skin of the ground itself: walked round or over");
        g = new Grown(r) { thrifty = true };
        return r;
    }

    public (KitRecipe recipe, Vector3 foot) Eye()
    {
        var lid = SleepingBody.Lid;
        var mid = lid[lid.Length / 2];
        var foot = Stood(mid);
        var r = Begun("the shut lid", 1, out var g);
        g.thrifty = false;
        Vector3 Local(Vector2 q, float up) => Stood(q, up * big) - foot;
        g.Tube(lid.Select(q => Local(q, 0.1f)).ToArray(), t => big * (0.24f + 0.8f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.04f + 0.92f * t))), 10, (_, _) => CityLooks.HideDark);
        foreach (float off in new[] { 5.4f, 7.6f })
            g.Tube(lid.Skip(2).SkipLast(2).Select(q => Local(q + new Vector2(0f, off * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((q.x - mid.x) / 21f, 2f)))), -0.08f)).ToArray(), t => big * (0.62f - 0.04f * off) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.02f + 0.96f * t)), 8, (_, _) => CityLooks.HideDark);
        for (int k = 0; k < 15; k++)
        {
            float side = (k - 7f) / 7f, length = 5f - 1.3f * Mathf.Abs(side);
            var q = Along(lid, 0.05f + 0.9f * k / 14f);
            Vector3 Lash(float t) => Local(q + new Vector2(0.9f * side, -1f) * (length * t), 0.12f + 0.34f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 0.8f)));
            g.Tube(new[] { Lash(0f), Lash(0.35f), Lash(0.7f), Lash(1f) }, t => big * 0.36f * (1f - 0.85f * t), 6, (_, _) => CityLooks.HideDark);
        }
        return (r, foot);
    }

    static Vector2 Along(Vector2[] line, float t)
    {
        float x = Mathf.Clamp01(t) * (line.Length - 1);
        int k = Mathf.Min((int)x, line.Length - 2);
        return Vector2.Lerp(line[k], line[k + 1], x - k);
    }

    (KitRecipe recipe, Vector3 foot) Folded(string what, int seed, Vector2[] line, float thick, float up, int sides = 8)
    {
        var foot = Stood(line[line.Length / 2]);
        var r = Begun(what, seed, out var g);
        g.thrifty = false;
        g.Tube(line.Select(q => Stood(q, up * big) - foot).ToArray(), t => big * thick * (0.12f + 0.88f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.05f + 0.9f * t))), sides, (_, _) => CityLooks.HideDark);
        return (r, foot);
    }

    public IEnumerable<(KitRecipe recipe, Vector3 foot)> Folds()
    {
        yield return Folded("the long mouth", 2, SleepingBody.Mouth, 0.7f, -0.08f);
        yield return Folded("the nostril", 3, SleepingBody.creases[^1].line, 0.8f, 0.02f, 9);
        for (int k = 0; k < SleepingBody.creases.Length - 1; k++) yield return Folded("a fold of the skin", 10 + k, SleepingBody.creases[k].line, 0.16f * SleepingBody.creases[k].half, -0.12f, 6);
    }

    public (KitRecipe recipe, Vector3 foot) Ear()
    {
        var root = new Vector2(166f, 246f);
        var foot = Stood(root);
        var r = Begun("the ear", 4, out var g);
        g.thrifty = false;
        Vector3 At(float u, float v, float up)
        {
            float wide = 8.5f * Mathf.Sin(Mathf.PI * (0.16f + 0.72f * v)) * (1f + 0.04f * CapGrowth.Wave(4f * v + u, 5, 2, 5));
            return Stood(root + new Vector2(17f * v + 0.2f * wide * u, 6.5f - 12f * v * v + 0.78f * wide * u), big * up) - foot;
        }
        void Edge(Func<float, Vector3> on, int parts, float thick) => g.Tube(Enumerable.Range(0, parts + 1).Select(k => on(k / (float)parts)).ToArray(), t => big * thick * (0.2f + 0.8f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.04f + 0.92f * t))), 8, (_, _) => CityLooks.HideDark);
        const float Rim = 0.42f;
        Edge(t => t < Rim ? At(-1f, t / Rim, 0f) : t < 1f - Rim ? At(-1f + 2f * (t - Rim) / (1f - 2f * Rim), 1f, 0f) : At(1f, (1f - t) / Rim, 0f), 48, 0.3f);
        Edge(t => At(-0.45f + 0.3f * Mathf.Sin(3f * t), 0.08f + 0.72f * t, -0.1f), 12, 0.3f);
        Edge(t => At(0.4f - 0.2f * Mathf.Sin(3f * t), 0.14f + 0.6f * t, -0.1f), 12, 0.26f);
        return (r, foot);
    }

    public (KitRecipe recipe, Vector3 foot) Fluke()
    {
        var root = new Vector2(464f, 121f);
        var r = Begun("the fluke", 5, out var g);
        g.thrifty = false;
        var foot = Stood(root, -2f);
        var along = new Vector2(Mathf.Sin(198f * Mathf.Deg2Rad), Mathf.Cos(198f * Mathf.Deg2Rad));
        var across = new Vector2(-along.y, along.x);
        var middle = On(root);
        Vector3 Local(Vector2 q, float up) => On(root + q) is var p ? new Vector3(p.x - middle.x, up * big * FlukeHigh, p.y - middle.y) : default;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 At(float u, float v, float proud)
            {
                float sweep = 4f + 24f * u, wide = 7.5f * Mathf.Pow(Mathf.Max(0f, 1f - u), 0.6f) + 0.4f;
                return Local(along * (sweep * 0.62f + wide * (v - 0.35f)) + across * (side * 15f * Mathf.Pow(u, 0.85f)), 2.4f + 15.5f * Mathf.Pow(u, 1.25f) - 2.2f * v * (1f - u) + 0.35f * Mathf.Sin(9f * v) * (1f - v) + 0.4f * CapGrowth.Wave(5f * u, 7, 1, 3) + proud);
            }
            foreach (bool under in new[] { false, true })
                g.Sheet(16, 7, (i, j) => At(i / 16f, j / 7f, (under ? -0.55f : 0.55f) * (1f - i / 17f) * Mathf.Sin(Mathf.PI * j / 7f)), (i, j) => j is 0 or 6 ? CityLooks.HideDark : (i + 2 * j) % 5 == 0 ? CityLooks.HidePale : CityLooks.Hide, false, side > 0f ^ under ^ mirrored);
        }
        g.Tube(new[] { Local(along * -8f, 1.2f), Local(Vector2.zero, 2.2f), Local(along * 5f, 3.2f), Local(along * 9f, 4.2f) }, t => big * (3.6f - 2.6f * t), 12, (i, _) => i % 5 == 0 ? CityLooks.HidePale : CityLooks.Hide);
        return (r, foot);
    }

    public IEnumerable<(KitRecipe recipe, Vector3 foot, float reach)> Knobs()
    {
        var spine = SleepingBody.Spine;
        for (int k = 144; k < spine.Length - 6; k += 4)
        {
            var foot = Stood(spine[k]);
            var way = (On(spine[k + 1]) - On(spine[k - 1])).normalized;
            var side = new Vector2(-way.y, way.x);
            float size = big * Mathf.Lerp(2f, 1f, k / (float)spine.Length) * (0.8f + 0.5f * U(k, 1, 8901));
            var r = Begun("a knob of the back", k, out var g);
            for (int row = 0; row < 2; row++)
                g.Sheet(12, 5, (i, j) =>
                {
                    float a = Round * i / 12f, up = j / 5f, reach = size * (1f - 0.5f * row) * (1f - Mathf.Pow(up, 1.8f) * 0.92f) * (1f + 0.08f * CapGrowth.Wave(a, k + row, 2, 5));
                    var q = way * (Mathf.Cos(a) * reach * 1.25f + 0.5f * size * up * up) + side * (Mathf.Sin(a) * reach * 0.62f);
                    return new Vector3(q.x, -0.8f + size * (0.75f + 0.35f * row) * up, q.y);
                }, (_, j) => j < 2 ? CityLooks.Hide : j < 4 ? CityLooks.HidePale : CityLooks.Stone, true);
            yield return (r, foot, size * 1.4f);
        }
    }

    public List<Vector2> Girth(float along, float lean)
    {
        var line = new List<Vector2>();
        for (float y = 150f; y <= 430f; y += 1.2f)
        {
            var p = On(new Vector2(along + lean * Mathf.Sin((y - 280f) * 0.021f), y));
            if (ground(p) > 0.15f) line.Add(p);
            else if (line.Count > 0 && y > 290f) break;
            else line.Clear();
        }
        return line;
    }

    public KitRecipe Held(IReadOnlyList<Vector3> path, float from, int seed, bool ends)
    {
        var r = Begun("a great girth", seed, out var g, CoarseRope);
        GiantGrowth.Laid(g, path, GirthRound, seed, true, from);
        float gone = 0f, next = Hold - from % Hold;
        for (int k = 1; k < path.Count; k++)
        {
            var way = path[k] - path[k - 1];
            for (; next < gone + way.magnitude; next += Hold)
            {
                var at = path[k - 1] + way.normalized * (next - gone);
                GiantGrowth.Turns(g, at, way, GirthRound, 4, 0.05f, seed % 3 == 0 ? CityLooks.Dulse : null);
                CapGrowth.Boulder(g, at - Vector3.up * (GirthRound * 0.95f), new Vector3(GirthRound + 0.55f, 0.2f, GirthRound + 0.45f), 30f * next, (int)next, GiantGrowth.Barnacle);
            }
            gone += way.magnitude;
        }
        if (ends) GiantGrowth.Knot(g, path[^1] + Vector3.up * GirthRound, GirthRound * 1.5f, seed);
        return r;
    }

    public KitRecipe Tied(float size, int seed)
    {
        var r = Begun("cords tied to the old thicket", seed, out var g, Coarse);
        float high = 1.95f * size, reach = 1.75f * size;
        const int cords = 14;
        GiantGrowth.Turns(g, Vector3.up * (0.75f * size), Vector3.up, 0.62f * size, 5, 0.05f, CityLooks.Dulse);
        GiantGrowth.Turns(g, Vector3.up * (1.05f * size), Vector3.up, 0.58f * size, 3, 0.05f);
        Vector3 At(int k) => new(Mathf.Cos(Round * k / cords) * reach, high + 0.12f * (U(seed, k % cords, 9501) - 0.5f), Mathf.Sin(Round * k / cords) * reach + 0.35f * size);
        for (int k = 0; k < cords; k++)
        {
            CapGrowth.Rope(g, At(k), At(k + 1), 0.09f, 0.04f, 4);
            if (k % 5 == 2) GiantGrowth.Lamp(r, g, At(k), 0.4f, 0.2f);
            else GiantGrowth.KnottedCord(g, At(k), 0.6f + 0.7f * U(seed, k, 9502), 3 + k % 3, seed + k, k % 3 == 0 ? null : CityLooks.GreatRope);
            if (k % 7 == 3) CapLandingKit.Cloth(g, Vector3.Lerp(At(k), At(k + 1), 0.2f), Vector3.Lerp(At(k), At(k + 1), 0.8f), 0.55f, CityLooks.DulseWeave, seed + k);
        }
        return r;
    }

    public KitRecipe Garland(Vector3 to, int seed)
    {
        var r = Begun("a garland over the market", seed, out var g, Coarse);
        const float high = 4.6f, sag = 0.4f;
        GiantGrowth.Pole(g, Vector3.zero, Vector3.up * (high + 0.2f), 0.1f, seed);
        GiantGrowth.Pad(g, Vector3.zero, 0.36f, seed);
        GiantGrowth.Turns(g, Vector3.up * high, Vector3.up, 0.11f, 5, 0.03f, seed % 3 == 0 ? CityLooks.Dulse : null);
        var from = Vector3.up * high;
        Vector3 At(float t) => Vector3.Lerp(from, to, t) - Vector3.up * (4f * sag * t * (1f - t));
        CapGrowth.Rope(g, from, to, sag, 0.05f, 10, CityLooks.GreatRope);
        for (int i = 1; i < 14; i++)
        {
            float t = i / 14f;
            if (i % 5 == 2) GiantGrowth.Lamp(r, g, At(t), 0.28f, 0.19f);
            else if ((i + seed) % 3 == 0) CapLandingKit.Cloth(g, At(t - 0.028f), At(t + 0.028f), 0.45f + 0.2f * U(seed, i, 9511), (i + seed) % 2 == 0 ? CityLooks.DulseWeave : CityLooks.Bleached, seed * 20 + i);
            else GiantGrowth.KnottedCord(g, At(t), 0.35f + 0.3f * U(seed, i, 9512), 3, seed * 20 + i, i % 2 == 0 ? null : CityLooks.GreatRope);
        }
        return r;
    }

    public KitRecipe Gate(float half, Func<float, float, float> low)
    {
        var r = Begun("the gate at the pontoon", 1, out var g);
        const float high = 6.4f;
        foreach (float s in new[] { -1f, 1f })
        {
            float at = s * half, foot = low(at, 0f), back = low(at + s * 1.5f, 0.9f);
            GiantGrowth.Pole(g, new Vector3(at, foot - 0.3f, 0f), new Vector3(at - s * 0.9f, high + 0.9f, 0f), 0.2f, 3);
            GiantGrowth.Pole(g, new Vector3(at + s * 1.5f, back - 0.3f, 0.9f), new Vector3(at - s * 0.45f, high - 1.2f, 0f), 0.13f, 5);
            GiantGrowth.Pad(g, new Vector3(at, foot, 0f), 0.6f, 2);
            GiantGrowth.Pad(g, new Vector3(at + s * 1.5f, back, 0.9f), 0.42f, 3);
            GiantGrowth.Turns(g, new Vector3(at - s * 0.75f, high - 0.2f, 0f), Vector3.up, 0.22f, 7, 0.045f);
            GiantGrowth.Turns(g, new Vector3(at - s * 0.4f, high * 0.45f, 0f), Vector3.up, 0.2f, 5, 0.04f, CityLooks.Dulse);
            GiantGrowth.Lamp(r, g, new Vector3(at - s * 1.6f, high - 0.35f, 0f), 0.5f, 0.42f);
        }
        GiantGrowth.Pole(g, new Vector3(-half - 0.5f, high, 0f), new Vector3(half + 0.5f, high, 0f), 0.16f, 7);
        CapGrowth.Rope(g, new Vector3(-half + 0.8f, high + 0.5f, 0f), new Vector3(half - 0.8f, high + 0.5f, 0f), 0.5f, 0.2f, 10, CityLooks.GreatRope);
        int many = Mathf.RoundToInt(half * 2f / 0.42f);
        for (int k = 1; k < many; k++)
        {
            float x = -half + 0.42f * k, middle = Mathf.Abs(x) / half;
            if (middle < 0.2f || middle > 0.86f || Mathf.Abs(middle - 0.6f) < 0.05f) continue;
            GiantGrowth.KnottedCord(g, new Vector3(x, high - 0.12f, 0f), 0.7f + 1.1f * middle, 4 + k % 3, k, k % 2 == 0 ? null : CityLooks.GreatRope);
        }
        GiantGrowth.Knot(g, new Vector3(0f, high - 0.7f, 0f), 0.62f, 9);
        return r;
    }

    public static KitRecipe Lamp(int number) => GiantLandingWorks.Crook(number, 0f, Coarse);

    public static Func<float, float, float> Under(Func<Vector2, float> height, Vector2 at, float turn) => GiantLandingYards.Ground(height, at, turn);

    public static KitRecipe Hung(float u, bool poor, bool high, float half, int number, Func<float, float, float> low)
    {
        if (half < 1.3f) return Small((int)(8f * U(number, 2, 9521)), number, low);
        if (u < (poor ? 0.42f : 0.14f)) return GiantLandingYards.Drying(number, half, low, u < 0.16f && poor, Coarse);
        if (u < (high ? 0.62f : 0.5f)) return GiantLandingYards.Washing(number, half, low, Coarse);
        if (u < 0.72f && half > 1.7f) return GiantLandingYards.Hammock(number, low, Coarse);
        return u < 0.88f ? GiantLandingYards.Curing(number, half, low, Coarse) : Small(6, number, low);
    }

    public static KitRecipe Small(int what, int number, Func<float, float, float> low) => what >= 8 ? GiantLandingYards.Goat(number, low, what == 9, Coarse) : GiantLandingYards.Small(what, number, low, Coarse);

    public static KitRecipe AtTheRim(int which, int number, Func<Vector2, float> height, Vector2 at, float turn)
    {
        var low = GiantLandingYards.Ground(height, at, turn);
        return (which % 6) switch
        {
            0 => GiantLandingWorks.Stall(number, height, at, turn, Coarse),
            1 => GiantLandingYards.Drying(number, 2.2f, low, true, Coarse),
            2 => GiantLandingYards.Small(5, number, low, Coarse),
            3 => GiantLandingWorks.Stall(number + 5, height, at, turn, Coarse),
            4 => GiantLandingYards.Small(4, number, low, Coarse),
            _ => GiantLandingYards.Curing(number, 1.9f, low, Coarse),
        };
    }

    public static KitRecipe Wide(float u, int number, Func<float, float, float> low) => u < 0.2f ? GiantLandingYards.Swing(number, low, Coarse) : u < 0.36f ? GiantLandingYards.Bouncing(number, low, Coarse) : null;

    public static KitRecipe Herd(float u, int which, int number, Func<float, float, float> low) => u < 0.7f ? GiantLandingYards.Goat(number + which, low, which == 1, Coarse) : which == 0 ? GiantLandingYards.Curing(number, 2.2f, low, Coarse) : GiantLandingYards.Small(which == 1 ? 3 : 4, number, low, Coarse);
}
