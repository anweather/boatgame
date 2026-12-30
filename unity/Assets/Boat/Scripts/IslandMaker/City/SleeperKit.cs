using System;
using System.Collections.Generic;
using UnityEngine;

// What stands on the ground under a lashed city, as building kit recipes laid on a whole island (#1794, #1807): the knobs down the far end of the back and the rock stacks it ends in (its folds are the ground's own, SleepingFolds); and the great girths, ropes as thick as a man is wide that go over the whole body from water to water. The hand-made landing has the same at its own size (GiantLandingWorks); here each is as large as the island's body is (SleepingBody), in the island's own metres round a foot. Where they lie: City/Look/SleeperShown.
public sealed class SleeperKit
{
    public const float GirthRound = 0.55f, GirthPart = 12f, Hold = 6f, Coarse = 0.5f, CoarseRope = 0.62f;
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

    static readonly (Vector2 at, Vector2 lean, float high, float wide, float thick, float turn)[] Stacks =
    {
        (new(466f, 118f), new(3.4f, -1f), 11.5f, 4.2f, 2.9f, 24f),
        (new(455f, 114.5f), new(-2.2f, -1f), 7.2f, 3.9f, 3f, -14f),
        (new(461.5f, 110f), new(0.4f, -0.3f), 2.4f, 3.4f, 2.6f, 60f),
    };

    public IEnumerable<(KitRecipe recipe, Vector3 foot)> FarStacks()
    {
        for (int k = 0; k < Stacks.Length; k++) yield return Stack(k);
    }

    (KitRecipe recipe, Vector3 foot) Stack(int number)
    {
        var (at, lean, high, wide, thick, turn) = Stacks[number];
        var p = On(at);
        var foot = new Vector3(p.x, Mathf.Min(ground(p), 0.5f) - 1.5f, p.y);
        var r = Begun("a rock stack at the far point", 40 + number, out var g);
        g.thrifty = false;
        const int around = 20, rows = 24;
        Vector2 long1 = (On(at + Turned(turn)) - p).normalized, across = new(-long1.y, long1.x), leant = On(at + lean) - p;
        g.Sheet(around, rows, (i, j) =>
        {
            float up = j / (float)rows, a = Round * i / around, bed = Mathf.Floor(up * 7f + 0.35f * CapGrowth.Wave(a, number, 1, 2));
            float ledge = 1f + 0.5f * (U((int)bed, number, 8921) - 0.5f), slim = (1f - 0.34f * up) * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(up, 14f))), rough = 1f + 0.13f * CapGrowth.Wave(a, number + 3, 2, 6);
            float skirt = 1f + 0.55f * Mathf.Exp(-up * 9f), size = big * ledge * slim * rough * skirt;
            var q = long1 * (Mathf.Cos(a) * wide * size) + across * (Mathf.Sin(a) * thick * size) + leant * Mathf.Pow(up, 1.35f);
            float top = 1f + 0.07f * Mathf.Cos(a + number) * up;
            return new Vector3(q.x, big * high * up * top + (j == 0 ? -2f : 0f), q.y);
        }, (_, j) => j >= rows - 1 ? CityLooks.HidePale : j < 4 ? CityLooks.HideDark : CityLooks.Hide, true, mirrored);
        return (r, foot);
    }

    static Vector2 Turned(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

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

    public KitRecipe Seat(Vector2 at, float turn)
    {
        var low = Under(ground, at, turn);
        var r = Begun("a seat by the water", 60, out var g, Coarse);
        const float half = 0.95f, high = 0.44f;
        foreach (float x in new[] { -half + 0.2f, half - 0.2f }) CapGrowth.Boulder(g, new Vector3(x, low(x, 0f) + 0.12f, 0f), new Vector3(0.24f, 0.24f, 0.26f), 40f * x, 60, CityLooks.Stone);
        for (int k = 0; k < 4; k++) GiantGrowth.Pole(g, new Vector3(-half, high, -0.17f + 0.115f * k), new Vector3(half, high + 0.02f, -0.17f + 0.115f * k), 0.06f, 60 + k);
        foreach (float x in new[] { -0.6f, 0.62f }) GiantGrowth.Turns(g, new Vector3(x, high, 0f), Vector3.right, 0.24f, 3, 0.02f, x > 0f ? CityLooks.Dulse : null);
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
