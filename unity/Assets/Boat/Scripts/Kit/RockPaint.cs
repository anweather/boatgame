using System;
using UnityEngine;

// Rock, cut and uncut, as paintings (docs/design/studies/city-from-ground/painted/): stones laid in courses, each its own tone, dark between (Coursed, for any wall); the bird cliffs' blocks, cut from the cliff and limed thin, with their dark quoins; flags of a street in their own shapes; and bare rock as one sees it with a hand on it (Close): its thin beds in relief, lit from over, cracks that meet, grit, rust and lichen.
public static class RockPaint
{
    public const float Across = 10.24f, BlocksHigh = 2.88f, BedAcross = 20.48f, BedHigh = 5.12f, FlagRun = 0.78f, FlagsWide = 3.8f;
    public const int Blocks = 8, FlagRows = 12, FlagsAcross = 4;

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

    public static Color Cliff
    {
        get
        {
            var c = Of(CityLooks.CliffBare);
            float grey = 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;
            return new Color(Mathf.Lerp(c.r, grey, 0.6f) * 0.96f, Mathf.Lerp(c.g, grey, 0.6f) * 0.965f, Mathf.Lerp(c.b, grey, 0.6f) * 0.97f, 1f);
        }
    }

    public static KitPainting WhiteBlocks(string name)
    {
        var tones = new Lazy<Color[]>(() =>
        {
            Color white = Of(Bird("guano")), bare = Cliff;
            Color Limed(float much, float by) => Times(Color.Lerp(bare, white, much), by);
            return new[] { Limed(0.55f, 1f), Limed(0.4f, 1f), Limed(0.7f, 1f), Limed(0.5f, 0.94f), Limed(0.62f, 1f), Limed(0.3f, 1f), Limed(0.55f, 1.03f), Limed(0.45f, 0.97f) };
        });
        var deep = new Lazy<Color>(() => Times(Of(CityLooks.CliffDeep), 0.7f));
        return new KitPainting(name, 2048, 512, (u, v) =>
        {
            var c = Coursed(u, v, tones.Value, deep.Value, Blocks, 14, BlocksHigh, Across, 9851);
            float run = Weave(u, v, 120, 2, 9852), broad = Weave(u, v, 17, 3, 9853);
            return Color.Lerp(c, tones.Value[2], 0.6f * Ease(0.62f, 0.86f, 0.7f * run + 0.3f * broad));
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

    public static KitPainting Close(string name, string look = null, float much = 1f)
    {
        const float across = BedAcross, up = BedHigh;
        static (float edge, float own, float lean) Broken(float u, float v, float cell, float flat, int salt)
        {
            int around = Mathf.RoundToInt(across / cell), high = Mathf.RoundToInt(up / (cell * flat));
            float x = u * around, y = v * high, first = 9f, second = 9f, own = 0f, lean = 0f;
            int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                {
                    int a = Wrapped(ix + i, around), b = Wrapped(iy + j, high);
                    float dx = ix + i + 0.1f + 0.8f * U(a, b, salt) - x, dy = (iy + j + 0.1f + 0.8f * U(a, b, salt + 1) - y) * flat * 1.6f, d = Mathf.Abs(dx) + Mathf.Abs(dy) + 0.35f * Mathf.Sqrt(dx * dx + dy * dy);
                    if (d < first) (second, first, own, lean) = (first, d, U(a, b, salt + 2), dx * (U(a, b, salt + 3) - 0.5f) + dy * (0.2f + 0.8f * U(a, b, salt + 4)));
                    else if (d < second) second = d;
                }
            return ((second - first) * cell, own, lean);
        }
        static float Raised(float u, float v) => 0.5f * Weave(u, v, 110, 34, 9873) + 0.4f * Weave(u, v, 290, 90, 9874) + 0.3f * Weave(u, v, 700, 200, 9875);
        const int beds = 9;
        static float Edge(int k) => k + 0.7f * (U(Wrapped(k, beds), 1, 9901) - 0.5f);
        static (float high, float low, float top, float left, float right, float own, int bed) Laid(float u, float v)
        {
            float y = v * beds + 0.34f * (Weave(u, v, 17, 5, 9902) - 0.5f) + 0.1f * (Weave(u, v, 97, 31, 9903) - 0.5f);
            int bed = Mathf.FloorToInt(y);
            if (y < Edge(bed)) bed--;
            else if (y >= Edge(bed + 1)) bed++;
            int b = Wrapped(bed, beds), count = 7 + (int)(9f * U(b, 2, 9901));
            float each = across / count, x = u * count + 0.09f * (Weave(u, v, 70, 40, 9904) - 0.5f) / each * 2f + (U(b, 3, 9901) - 0.5f) * 0.3f * (y - bed);
            int block = Mathf.FloorToInt(x);
            float Side(int k) => k + 0.6f * (U(b, Wrapped(k, count), 9905) - 0.5f);
            if (x < Side(block)) block--;
            else if (x >= Side(block + 1)) block++;
            float own = U(b, Wrapped(block, count), 9906);
            return (Proud(b, own), (y - Edge(bed)) * up / beds, (Edge(bed + 1) - y) * up / beds, (x - Side(block)) * each, (Side(block + 1) - x) * each, own, b);
        }
        static float Proud(int b, float own) => 0.7f * U(b, 4, 9901) + 0.3f * own;
        Color At(float u, float v)
        {
            var stone = look == null ? Cliff : Times(Of(look), much);
            var at = Laid(u, v);
            var over = Laid(u, Mathf.Repeat(v + (at.top + 0.03f) / up, 1f));
            float shadow = 0.12f * Mathf.Max(0f, over.high - at.high), broad = Weave(u, v, 6, 3, 9876), patch = Weave(u, v, 52, 15, 9877), grit = Weave(u, v, 1000, 256, 9878);
            float bx = u + 0.004f * (Weave(u, v, 80, 24, 9870) - 0.5f), by = v + 0.022f * (Weave(u, v, 60, 20, 9871) - 0.5f);
            var small = Broken(bx, by, 0.36f, 0.6f, 9891);
            var chip = Broken(bx, by, 0.11f, 0.7f, 9893);
            float here = Raised(u, v), higher = Raised(u, Mathf.Repeat(v + 0.016f / up, 1f)), beside = Raised(Mathf.Repeat(u + 0.016f / across, 1f), v);
            float thin = Weave(u, by, 12, 74, 9879), lit = Mathf.Clamp(1f + 0.6f * (here - higher) + 0.3f * (here - beside) - 0.34f * small.lean - 0.2f * chip.lean + 0.12f * (at.own - 0.5f), 0.5f, 1.45f);
            var c = Times(stone, (0.74f + 0.1f * broad + 0.12f * patch + 0.16f * grit + 0.09f * thin + 0.2f * U(at.bed, 5, 9901) + 0.07f * small.own) * lit);
            float side = Mathf.Min(at.left, at.right), rough = 0.6f + 0.8f * patch;
            float parts = Ease(0.3f, 0.65f, Weave(u, v, 14, 9, 9907)), opens = Ease(0.42f, 0.62f, Weave(u, v, 34, 11, 9908));
            float dark = Mathf.Max((0.2f + 0.6f * parts) * Ease(0.03f + 1.1f * shadow, 0.004f, at.top * rough), Mathf.Max(0.5f * opens * Ease(0.028f * rough, 0.004f, side), 0.3f * parts * Ease(0.05f, 0.005f, at.low)));
            c = Times(c, (1f - 0.72f * dark) * (1f + 0.18f * parts * Ease(0.07f, 0.045f, at.low) * Ease(0.03f, 0.05f, at.low)));
            float rust = Ease(0.62f, 0.85f, Weave(u, v, 24, 5, 9885)) * Ease(0.4f, 0.65f, patch), lichen = Ease(0.68f, 0.82f, 0.7f * Weave(u, v, 210, 60, 9886) + 0.3f * grit) * Ease(0.45f, 0.7f, Weave(u, v, 17, 5, 9887));
            c = Color.Lerp(c, new Color(c.r * 1.02f, c.g * 0.94f, c.b * 0.84f, 1f), 0.4f * rust);
            return Color.Lerp(c, new Color(stone.r * 1.16f, stone.g * 1.19f, stone.b * 1.1f, 1f), 0.4f * lichen);
        }
        return new KitPainting(name, 2048, 512, At);
    }
}
