using System;
using UnityEngine;

// What the kit's plain stuffs look like close to, as tones about one (KitGrain lays them on a look's own colour): timber, a row a plank, each its own age, with its grain, knots and drying cracks and a dark joint between rows; bark in furrows; rough stone with its mottling, pits, cracks and lichen; lava full of holes; chalk with its tool marks and streaks of rain; salt in its layers with grains that catch the light; plaster and trodden earth in broad blotches with hair cracks; bone with fine pores along it, stains and splits; straw in courses down a roof; turf in tufts; woven cloth, gone paler and darker with use; hide with its creases; a flame, white at its root and red at its tip. Every one meets itself at its edges.
public static class GrainPaint
{
    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static float W(float u, float v, int around, int up, int salt) => HullPaint.Woven(u * around, v * up, around, up, salt);

    static float Mottle(float u, float v, int around, int up, int salt) => 0.5f * W(u, v, around, up, salt) + 0.3f * W(u, v, around * 2 + 1, up * 2 + 1, salt + 1) + 0.2f * W(u, v, around * 5, up * 5, salt + 2);

    static float Crack(float u, float v, int around, int up, int salt, float thin)
    {
        float shown = Ease(0.56f, 0.7f, W(u, v, around + 2, up + 1, salt + 2));
        if (shown <= 0f) return 0f;
        float x = u * around + 0.22f * (W(u, v, around * 9, up * 9, salt) - 0.5f) + 0.1f * (W(u, v, around * 25, up * 25, salt + 1) - 0.5f), y = v * up + 0.22f * (W(u, v, around * 9, up * 9, salt + 3) - 0.5f) + 0.1f * (W(u, v, around * 25, up * 25, salt + 4) - 0.5f);
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
        float near = 9f, next = 9f;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                int a = ((ix + i) % around + around) % around, b = ((iy + j) % up + up) % up;
                float dx = ix + i + U(a, b, salt + 5) - x, dy = iy + j + U(a, b, salt + 6) - y, off = Mathf.Sqrt(dx * dx + dy * dy);
                if (off < near) (near, next) = (off, near);
                else if (off < next) next = off;
            }
        return shown * Ease(thin, 0.2f * thin, next - near);
    }

    static float Spots(float u, float v, int around, int up, int salt, float share, float least, float most, float soft)
    {
        float x = u * around, y = v * up, deep = 0f, bent = 0.35f * (W(u, v, around * 3, up * 3, salt + 1) - 0.5f);
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                int a = ((ix + i) % around + around) % around, b = ((iy + j) % up + up) % up;
                if (U(a, b, salt + 2) > share) continue;
                float size = U(a, b, salt + 3), dx = x - ix - i - 0.2f - 0.6f * U(a, b, salt + 4), dy = y - iy - j - 0.2f - 0.6f * U(a, b, salt + 5), long_ = 1f + 0.8f * (U(a, b, salt + 6) - 0.5f);
                float off = Mathf.Sqrt(dx * dx * long_ + dy * dy / long_) * (1f + bent), wide = Mathf.Lerp(least, most, size * size);
                deep = Mathf.Max(deep, Ease(wide, wide * (1f - soft), off));
            }
        return deep;
    }

    static Color Tone(float by, float warm = 0f) => new(by * (1f + warm), by, by * (1f - warm), 1f);

    public static readonly KitStuff Timber = new("timber", GrainWay.Along, 4f, 1.92f, 8, 1024, 384, (u, v) =>
    {
        const int rows = 8;
        int r = Mathf.Min((int)(v * rows), rows - 1);
        float f = v * rows - r, off = Mathf.Min(f, 1f - f) * 0.24f;
        float knotAt = U(r, 1, 9201), du = Mathf.Repeat(u - knotAt + 0.5f, 1f) - 0.5f, dv = (f - 0.3f - 0.4f * U(r, 2, 9201)) * 0.24f, knot = Mathf.Sqrt(du * du * 5f + dv * dv) + (U(r, 5, 9201) < 0.5f ? 0f : 1f);
        float bend = v + 0.012f * (W(u, v, 5, rows * 2, 9202) - 0.5f) + 0.01f * Mathf.Sign(dv) * Ease(0.12f, 0.02f, knot);
        bend -= Mathf.Floor(bend);
        float coarse = W(u, bend, 5, rows * 9, 9203), fine = W(u, bend, 26, rows * 24, 9204), patch = W(u, v, 7, rows, 9205);
        float c = (0.86f + 0.28f * U(r, 3, 9201)) * (0.74f + 0.26f * coarse + 0.18f * fine + 0.12f * patch);
        c *= 1f - 0.42f * Ease(0.2f, 0.12f, W(u, bend, 9, rows * 20, 9207)) * Ease(0.5f, 0.7f, W(u, v, 5, rows * 2, 9206));
        c *= 1f - 0.5f * Ease(0.028f, 0.012f, knot);
        c *= 1f - 0.62f * Ease(0.008f, 0.002f, off);
        return Tone(c, 0.05f * (U(r, 4, 9201) - 0.5f) + 0.05f * (coarse - 0.5f));
    });

    public static readonly KitStuff Bark = new("bark", GrainWay.Along, 2.56f, 1.28f, 0, 512, 256, (u, v) =>
    {
        float swayed = v + 0.03f * (W(u, v, 6, 6, 9211) - 0.5f);
        swayed -= Mathf.Floor(swayed);
        float ridge = W(u, swayed, 7, 46, 9212), fine = W(u, swayed, 40, 90, 9213), patch = Mottle(u, v, 4, 3, 9214);
        float c = 0.76f + 0.22f * Ease(0.2f, 0.75f, ridge) + 0.14f * fine + 0.14f * patch;
        return Tone(c * (1f - 0.3f * Ease(0.26f, 0.14f, ridge)), 0.06f * (patch - 0.5f));
    });

    static Color Rough(float u, float v, int salt, float deep, float pits, float lichen)
    {
        float broad = Mottle(u, v, 5, 3, salt), fine = W(u, v, 150, 75, salt + 5), grain = W(u, v, 256, 128, salt + 6), mid = W(u, v, 37, 19, salt + 7);
        float c = 1f - deep * 0.5f + deep * (0.45f * broad + 0.25f * mid + 0.3f * fine) + 0.1f * (grain - 0.5f);
        c *= 1f - pits * Spots(u, v, 64, 32, salt + 20, 0.45f, 0.05f, 0.34f, 0.8f);
        c *= 1f - 0.5f * Crack(u, v, 6, 3, salt + 9, 0.02f);
        float spot = lichen * Spots(u, v, 12, 6, salt + 30, 0.4f, 0.12f, 0.5f, 0.45f) * (0.35f + 0.65f * fine);
        return new Color(c * (1f + 0.22f * spot) + 0.03f * (broad - 0.5f), c * (1f + 0.24f * spot), c * (1f + 0.06f * spot) - 0.03f * (broad - 0.5f), 1f);
    }

    public static readonly KitStuff Stone = new("stone", GrainWay.Own, 3.84f, 1.92f, 0, 1024, 512, (u, v) => Rough(u, v, 9221, 0.62f, 0.35f, 0.45f));

    public static readonly KitStuff Lava = new("lava", GrainWay.Own, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        var c = Rough(u, v, 9241, 0.6f, 0.45f, 0f);
        float hole = Spots(u, v, 110, 55, 9259, 0.6f, 0.08f, 0.42f, 0.5f), rust = Ease(0.55f, 0.8f, W(u, v, 11, 6, 9260));
        return new Color(c.r * (1f - 0.5f * hole) * (1f + 0.14f * rust), c.g * (1f - 0.5f * hole), c.b * (1f - 0.5f * hole) * (1f - 0.08f * rust), 1f);
    });

    public static readonly KitStuff Chalk = new("chalk", GrainWay.Own, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        float broad = Mottle(u, v, 6, 3, 9261), fine = W(u, v, 170, 85, 9264), tool = W(u + 0.4f * v, v, 60, 9, 9265), stain = W(u, v, 28, 3, 9266);
        float c = 0.8f + 0.16f * broad + 0.1f * fine + 0.1f * tool;
        c *= 1f - 0.16f * Ease(0.55f, 0.8f, stain) * Ease(0.3f, 0.7f, broad);
        c *= 1f - 0.3f * Spots(u, v, 48, 24, 9480, 0.3f, 0.05f, 0.24f, 0.8f);
        c *= 1f - 0.4f * Crack(u, v, 5, 3, 9268, 0.014f);
        return Tone(c, 0.03f * (1f - broad));
    });

    public static readonly KitStuff Salt = new("salt", GrainWay.Own, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        float sway = v + 0.02f * (W(u, v, 5, 4, 9271) - 0.5f);
        sway -= Mathf.Floor(sway);
        float layer = W(u, sway, 3, 30, 9272), broad = Mottle(u, v, 6, 3, 9273), grain = W(u, v, 256, 128, 9276), bright = Ease(0.8f, 0.92f, W(u, v, 200, 100, 9277));
        float c = 0.8f + 0.12f * layer + 0.14f * broad + 0.1f * grain + 0.1f * bright;
        c *= 1f - 0.24f * Spots(u, v, 56, 28, 9490, 0.35f, 0.05f, 0.3f, 0.9f);
        c *= 1f - 0.34f * Crack(u, v, 5, 3, 9279, 0.016f);
        float rose = 0.06f * Ease(0.5f, 0.8f, layer) + 0.04f * (1f - broad);
        return new Color(c * (1f + 0.4f * rose), c * (1f - rose), c * (1f - 0.5f * rose), 1f);
    });

    public static readonly KitStuff Plaster = new("plaster", GrainWay.Standing, 5.12f, 2.56f, 0, 1024, 512, (u, v) =>
    {
        float broad = Mottle(u, v, 4, 2, 9281), mid = W(u, v, 21, 11, 9284), trowel = W(u + 0.25f * v, v, 14, 40, 9285), grain = W(u, v, 256, 128, 9286);
        float c = 0.74f + 0.24f * broad + 0.1f * mid + 0.12f * trowel + 0.08f * grain;
        c *= 1f - 0.42f * Crack(u, v, 5, 3, 9287, 0.011f);
        c *= 1f - 0.2f * Spots(u, v, 64, 32, 9500, 0.25f, 0.04f, 0.2f, 0.7f);
        return Tone(c, 0.05f * (0.5f - broad));
    });

    public static readonly KitStuff Bone = new("bone", GrainWay.Along, 2.56f, 1.28f, 0, 512, 256, (u, v) =>
    {
        float broad = Mottle(u, v, 5, 3, 9301), fibre = W(u, v, 40, 90, 9304), fine = W(u, v, 128, 128, 9305);
        float c = 0.78f + 0.26f * broad + 0.08f * fibre + 0.1f * fine;
        c *= 1f - 0.4f * Spots(u, v, 100, 50, 9510, 0.6f, 0.08f, 0.36f, 0.7f) * Ease(0.6f, 0.4f, broad);
        c *= 1f - 0.45f * Crack(u, v, 4, 6, 9307, 0.02f);
        return Tone(c, 0.09f * (0.55f - broad));
    });

    static Color Strands(float u, float v, int courses, int across, int salt, float deep, float torn)
    {
        float edge = torn * (W(u, v, courses, across, salt) - 0.5f) + 0.3f * torn * (W(u, v, courses, across / 4, salt + 1) - 0.5f);
        float y = Mathf.Repeat(u * courses + edge, courses), f = y - Mathf.Floor(y);
        int course = Mathf.Min((int)y, courses - 1);
        float strand = W(u, v, courses * 3, across, salt + 2), thin = W(u, v, courses * 5, across + 56, salt + 3), patch = Mottle(u, v, 4, 3, salt + 4);
        float c = (0.68f + 0.3f * strand + 0.2f * thin + 0.2f * patch) * (0.92f + 0.16f * U(course, 1, salt + 7));
        c *= 1f - deep * Ease(0.22f, 0f, f) - 0.4f * deep * Ease(0.93f, 1f, f);
        c *= 1f - 0.2f * Ease(0.24f, 0.12f, strand);
        return Tone(c, 0.12f * (patch - 0.5f) + 0.06f * (strand - 0.5f));
    }

    public static readonly KitStuff Straw = new("straw", GrainWay.Down, 2.56f, 2.56f, 0, 512, 512, (u, v) => Strands(u, v, 6, 220, 9311, 0.32f, 0.4f));

    public static readonly KitStuff Turf = new("turf", GrainWay.Down, 2.56f, 2.56f, 0, 512, 512, (u, v) =>
    {
        var c = Strands(u, v, 14, 96, 9331, 0.5f, 1.4f);
        float dry = Ease(0.45f, 0.75f, Mottle(u, v, 7, 7, 9341)), bare = Ease(0.7f, 0.82f, W(u, v, 13, 13, 9344));
        return new Color(c.r * (0.88f + 0.42f * dry - 0.2f * bare), c.g * (0.98f + 0.12f * dry - 0.32f * bare), c.b * (0.95f + 0.2f * dry - 0.3f * bare), 1f);
    });

    public static readonly KitStuff Cloth = new("cloth", GrainWay.Along, 1.28f, 1.28f, 0, 512, 512, (u, v) =>
    {
        const int threads = 100;
        float x = u * threads, y = v * threads;
        int i = Mathf.FloorToInt(x) % threads, j = Mathf.FloorToInt(y) % threads;
        float across = Mathf.Abs(x - Mathf.Floor(x) - 0.5f), along = Mathf.Abs(y - Mathf.Floor(y) - 0.5f);
        bool over = (i + j) % 2 == 0;
        float round = over ? 1f - 0.5f * across : 1f - 0.5f * along, own = over ? U(i, 0, 9351) : U(j, 1, 9351), worn = Mottle(u, v, 3, 3, 9352), fold = W(u, v, 2, 9, 9355);
        return Tone((0.62f + 0.3f * round) * (0.88f + 0.24f * own) * (0.84f + 0.2f * worn + 0.14f * fold), 0.04f * (worn - 0.5f));
    });

    public static readonly KitStuff Flame = new("flame", GrainWay.Rising, 0.6f, 1f, 0, 128, 160, (u, v) =>
    {
        float lick = W(u, v, 5, 4, 9371) - 0.5f, high = Mathf.Clamp01(v + 0.3f * lick), hot = Ease(0.55f, 0.05f, high), tip = Ease(0.5f, 1f, high);
        return new Color(1f + 0.5f * hot - 0.35f * tip, 0.72f + 0.95f * hot - 0.42f * tip, 0.55f + 1.6f * hot - 0.4f * tip, 1f);
    });

    public static readonly KitStuff Hide = new("hide", GrainWay.Own, 2.56f, 2.56f, 0, 512, 512, (u, v) =>
    {
        float broad = Mottle(u, v, 3, 3, 9361), fine = W(u, v, 128, 128, 9364), crease = Crack(u, v, 6, 6, 9365, 0.03f);
        return Tone((0.7f + 0.42f * broad + 0.16f * fine) * (1f - 0.35f * crease), 0.1f * (0.5f - broad));
    });
}
