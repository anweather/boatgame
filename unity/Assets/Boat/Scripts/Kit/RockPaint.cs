using System;
using UnityEngine;

// Rock, cut and uncut, as paintings (docs/design/studies/city-from-ground/painted/): stones laid in courses, each its own tone, dark between (Coursed, for any wall); the bird cliffs' white blocks with their dark quoins gone grey and streaked; flags of a street in their own shapes; and the cliff itself in its beds, one drawing for every tone it is laid in (Bedded), so the joints and beds run on from bare rock into white, and the white drifts over the bare and the bare shows through the white on both sides of a line.
public static class RockPaint
{
    public const float Across = 10.24f, BlocksHigh = 2.88f, BedAcross = 20.48f, BedHigh = 10.24f, FlagRun = 0.78f, FlagsWide = 3.8f;
    public const int Blocks = 8, FlagRows = 12, FlagsAcross = 4, Beds = 7, Joints = 9;

    public static readonly KitLaying Walled = new(Across, BlocksHigh, 32);

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static Color Of(string look) => KitPaintings.Seen(look);

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static float Weave(float x, float y, int around, int up, int salt) => HullPaint.Woven(x * around, y * up, around, up, salt);

    static int Wrapped(int k, int n) => (k % n + n) % n;

    public static Color Coursed(float u, float v, Color[] stones, Color deep, int rows, int across, float high, float wide, int salt, float wavy = 1f, float grain = 0f)
    {
        float y = v * rows + 0.24f * wavy * (Weave(u, v, 23, rows, salt) - 0.5f);
        int row = Mathf.FloorToInt(y), r = Wrapped(row, rows);
        float f = y - row, x = Mathf.Repeat(u + U(r, 0, salt + 1), 1f) * across + 0.12f * wavy * (Weave(u, v, across * 2, rows * 2, salt + 2) - 0.5f);
        int k = Mathf.FloorToInt(x);
        float Edge(int i) => i + 0.66f * (U(r, Wrapped(i, across), salt + 3) - 0.5f);
        if (x < Edge(k)) k--;
        else if (x >= Edge(k + 1)) k++;
        int own = Wrapped(k, across);
        float left = (x - Edge(k)) * wide / across, right = (Edge(k + 1) - x) * wide / across, low = f * high / rows, top = (1f - f) * high / rows;
        float beside = Mathf.Min(left, right), under = Mathf.Min(low, top), corner = 0.045f, edge = beside < corner && under < corner ? corner - Mathf.Sqrt((corner - beside) * (corner - beside) + (corner - under) * (corner - under)) : Mathf.Min(beside, under);
        float fine = grain > 0f ? Weave(u, v, Mathf.RoundToInt(wide / grain), Mathf.RoundToInt(high / grain), salt + 4) : Weave(u, v, 300, 72, salt + 4), patch = grain > 0f ? Weave(u, v, Mathf.RoundToInt(wide / grain / 5f), Mathf.RoundToInt(high / grain / 5f), salt + 5) : Weave(u, v, 80, 20, salt + 5), joint = 0.009f + 0.01f * U(r, own, salt + 6);
        var c = Times(stones[Mathf.Min(stones.Length - 1, (int)(stones.Length * U(r, own, salt + 7)))], (0.82f + 0.34f * U(r, own, salt + 8)) * (0.86f + 0.16f * fine + 0.14f * patch));
        c = Times(c, 1f + 0.14f * Ease(0.05f, 0.015f, top) - 0.26f * Ease(0.07f, 0.01f, low) - 0.1f * Ease(0.04f, 0.01f, beside));
        return Color.Lerp(c, deep, Ease(joint + 0.006f, joint - 0.006f, edge));
    }

    static string Bird(string name) => CityLooks.In("birdmount", name);

    public static KitPainting WhiteBlocks(string name)
    {
        var tones = new Lazy<Color[]>(() =>
        {
            Color white = Of(Bird("guano")), streak = Of(CityLooks.CliffStreak), bare = Of(CityLooks.CliffBare);
            return new[] { white, Times(white, 0.96f), white, streak, white, Times(white, 0.92f), Color.Lerp(white, bare, 0.35f), white };
        });
        var deep = new Lazy<Color>(() => Times(Of(CityLooks.CliffDeep), 0.7f));
        return new KitPainting(name, 2048, 512, (u, v) =>
        {
            var c = Coursed(u, v, tones.Value, deep.Value, Blocks, 14, BlocksHigh, Across, 9851);
            float run = Weave(u, v, 120, 2, 9852), broad = Weave(u, v, 17, 3, 9853);
            return Color.Lerp(c, tones.Value[3], 0.5f * Ease(0.62f, 0.86f, 0.7f * run + 0.3f * broad));
        }, laying: Walled);
    }

    public static KitPainting DarkBlocks(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(Bird("basalt")), Of(CityLooks.CliffDeep), Times(Of(Bird("basalt")), 0.92f), Of(CityLooks.CliffDeep) });
        var deep = new Lazy<Color>(() => Times(Of(CityLooks.Soot), 0.8f));
        return new KitPainting(name, 2048, 512, (u, v) => Coursed(u, v, tones.Value, deep.Value, 5, 9, BlocksHigh, Across, 9891), laying: Walled);
    }

    public static KitPainting Flagged(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.CliffDeep), Of(Bird("basalt")), Of(CityLooks.CliffBare), Of(CityLooks.CliffDeep), Of(CityLooks.CliffDeep), Of(CityLooks.CliffDeep), Of(CityLooks.CliffBare) });
        var deep = new Lazy<Color>(() => Times(Of(CityLooks.CliffTurf), 0.45f));
        return new KitPainting(name, 2048, 768, (u, v) =>
        {
            var c = Coursed(v, u, tones.Value, deep.Value, FlagRows, FlagsAcross, FlagRows * FlagRun, FlagsWide, 9861, 0.35f, 0.045f);
            float worn = Weave(u, v, 9, 3, 9862);
            return Times(c, 0.8f + 0.14f * worn);
        });
    }

    public static KitPainting Bedded(string name, string look, float stain)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(look), Of(CityLooks.CliffDeep), Of(CityLooks.CliffStreak), Of(CityLooks.CliffBare), Of(Bird("guano")) });
        bool white = look == Bird("guano") || look == CityLooks.CliffStreak;
        Color At(float u, float v)
        {
            var t = tones.Value;
            float broad = Weave(u, v, 7, 5, 9871), patch = Weave(u, v, 37, 19, 9872), fine = Weave(u, v, 280, 150, 9873), grain = Weave(u, v, 60, 240, 9874);
            float y = v * Beds + 0.9f * (broad - 0.5f) + 0.2f * (patch - 0.5f);
            int bed = Mathf.FloorToInt(y), own = Wrapped(bed, Beds);
            float f = y - bed, x = u * Joints + U(own, 1, 9875) * 5f + 0.7f * (Weave(u, v, 29, 23, 9876) - 0.5f) + (U(own, 3, 9875) - 0.5f) * f;
            int joint = Mathf.FloorToInt(x);
            float g = x - joint, cut = (0.5f + 0.3f * U(own, Wrapped(joint, Joints), 9877)), beside = Mathf.Min(g, 1f - g) * BedAcross / Joints, second = Mathf.Abs(g - cut) * BedAcross / Joints;
            float low = f * BedHigh / Beds, top = (1f - f) * BedHigh / Beds, half = Mathf.Abs(f - 0.36f - 0.2f * U(own, 2, 9875)) * BedHigh / Beds;
            var c = Times(t[0], (0.9f + 0.18f * U(own, Wrapped(joint, Joints), 9878)) * (0.86f + 0.18f * patch + 0.05f * fine + 0.04f * grain));
            float drift = 0.55f * Weave(u, v, 13, 9, 9882) + 0.3f * Weave(u, v, 31, 27, 9883) + 0.15f * patch, bared = white ? Ease(0.42f, 0.3f, drift) : 0f, whitened = white ? 0f : Ease(0.56f, 0.68f, drift);
            c = Color.Lerp(c, Times(t[3], 0.95f), 0.7f * bared);
            c = Color.Lerp(c, t[4], 0.6f * whitened * Mathf.Min(1f, 3f * stain));
            float run = Weave(u, v, 190, 3, 9879);
            c = Color.Lerp(c, t[2], stain * Ease(0.6f, 0.85f, 0.75f * run + 0.25f * broad));
            c = Times(c, 1f + 0.1f * Ease(0.16f, 0.03f, top) - 0.24f * Ease(0.3f, 0.03f, low));
            float crack = Mathf.Max(Ease(0.05f, 0.015f, low), Mathf.Max(0.6f * Ease(0.03f, 0.008f, beside) * Ease(0.42f, 0.56f, Weave(u, v, 21, 9, 9880)), Mathf.Max(0.5f * Ease(0.022f, 0.008f, second) * Ease(0.4f, 0.6f, patch), 0.45f * Ease(0.03f, 0.01f, half) * Ease(0.45f, 0.62f, broad))));
            return Color.Lerp(c, Times(t[1], 0.6f), 0.6f * crack);
        }
        return new KitPainting(name, 2048, 1024, At, KitPainting.MetredTo, like: look);
    }
}
