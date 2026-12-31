using System;
using UnityEngine;

// What the kit's plain stuffs look like close to, as tones about one (KitGrain lays them on a look's own colour): timber, a row a plank, each its own age, with its grain, knots and drying cracks and a dark joint between rows; bark in furrows; rough stone with its mottling, pits, cracks and lichen; lava full of holes; chalk with its tool marks and streaks of rain; salt in its layers with grains that catch the light; plaster and trodden earth in broad blotches with hair cracks; lime plaster rubbed smooth, a little yellower where it is worn; bone with fine pores along it, stains and splits; straw in courses down a roof; turf in tufts; woven cloth, gone paler and darker with use; hide with its creases; a flame, white at its root and red at its tip; flint laid in rows in its pale mortar; leaves over leaves; blown glass, brightest low down where the light gathers, with its swirl and bubbles; and a mushroom's skin, faintly mottled. Every one meets itself at its edges.
public static class GrainPaint
{
    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static float W(float u, float v, int around, int up, int salt) => HullPaint.Woven(u * around, v * up, around, up, salt);

    internal static float Mottle(float u, float v, int around, int up, int salt) => 0.5f * W(u, v, around, up, salt) + 0.3f * W(u, v, around * 2 + 1, up * 2 + 1, salt + 1) + 0.2f * W(u, v, around * 5, up * 5, salt + 2);

    internal static float Crack(float u, float v, int around, int up, int salt, float thin)
    {
        float shown = Ease(0.66f, 0.8f, W(u, v, around + 2, up + 1, salt + 2));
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

    internal static float Spots(float u, float v, int around, int up, int salt, float share, float least, float most, float soft)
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

    public static readonly KitStuff Timber = new("timber", GrainWay.Along, 2.56f, 1.28f, 6, 1024, 512, (u, v) =>
    {
        const int rows = 6;
        int r = Mathf.Min((int)(v * rows), rows - 1);
        float f = v * rows - r, off = Mathf.Min(f, 1f - f) * 1.28f / rows;
        float du = (Mathf.Repeat(u - U(r, 1, 9201) + 0.5f, 1f) - 0.5f) * 2.56f, dv = (f - 0.3f - 0.4f * U(r, 2, 9201)) * 1.28f / rows, knot = Mathf.Sqrt(du * du * 0.45f + dv * dv) + (U(r, 5, 9201) < 0.5f ? 0f : 1f);
        float bend = v + 0.014f * (W(u, v, 4, rows * 2, 9202) - 0.5f) + 0.012f * Mathf.Sign(dv) * Ease(0.09f, 0.015f, knot);
        bend -= Mathf.Floor(bend);
        float ring = W(u, bend, 3, rows * 9, 9203), fine = W(u, bend, 13, rows * 30, 9204), hair = W(u, bend, 34, 256, 9208), patch = W(u, v, 5, rows, 9205);
        float c = (0.88f + 0.24f * U(r, 3, 9201)) * (0.74f + 0.2f * ring + 0.17f * fine + 0.1f * hair + 0.12f * patch);
        c *= 1f - 0.4f * Ease(0.17f, 0.09f, W(u, bend, 6, rows * 24, 9207)) * Ease(0.5f, 0.7f, W(u, v, 4, rows * 2, 9206));
        c *= 1f - 0.45f * Ease(0.024f, 0.01f, knot);
        c *= 1f - 0.62f * Ease(0.006f, 0.0015f, off);
        return Tone(c, 0.05f * (U(r, 4, 9201) - 0.5f) + 0.05f * (ring - 0.5f));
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

    public static readonly KitStuff Stone = new("stone", GrainWay.Own, 3.84f, 1.92f, 0, 1024, 512, (u, v) => Rough(u, v, 9221, 0.62f, 0.32f, 0.25f));

    public static readonly KitStuff Flint = new("flint", GrainWay.Standing, 2.56f, 1.28f, 0, 1024, 512, (u, v) =>
    {
        const int rows = 9, across = 13;
        float y = v * rows + 0.75f * (W(u, v, 11, rows, 9401) - 0.5f), row = Mathf.Floor(y);
        int r = ((int)row % rows + rows) % rows;
        float x = Mathf.Repeat(u + U(r, 0, 9402), 1f) * across + 0.8f * (W(u, v, across, rows, 9403) - 0.5f);
        int k = (Mathf.FloorToInt(x) % across + across) % across;
        float fx = x - Mathf.Floor(x) - 0.5f - 0.12f * (U(r, k, 9404) - 0.5f), fy = y - row - 0.5f, wide = 0.36f + 0.18f * U(r, k, 9405), high = 0.34f + 0.17f * U(r, k, 9406);
        float round = Mathf.Sqrt(fx * fx / (wide * wide) + fy * fy / (high * high)) + 0.42f * (W(u, v, across * 3, rows * 3, 9407) - 0.5f), stone = Ease(1.06f, 0.94f, round);
        float chip = W(u + 0.3f * v, v, across * 4, rows * 3, 9408), grain = W(u, v, 256, 200, 9409);
        float dark = (0.5f + 0.55f * U(r, k, 9410) * U(r, k, 9410)) * (0.72f + 0.6f * Ease(0.45f, 0.75f, chip)) + 0.6f * Ease(0.8f, 0.97f, round);
        float lime = 1.45f + 0.45f * grain + 0.3f * chip;
        return Color.Lerp(new Color(lime * 1.05f, lime, lime * 0.86f, 1f), new Color(dark * 0.98f, dark, dark * 1.06f, 1f), stone);
    });

    public static readonly KitStuff Laid = new("laid", GrainWay.Standing, 2.56f, 1.28f, 0, 1024, 512, (u, v) =>
    {
        const int rows = 9, across = 8;
        float y = v * rows + 0.5f * (W(u, v, 9, rows, 9441) - 0.5f), row = Mathf.Floor(y);
        int r = ((int)row % rows + rows) % rows;
        float x = Mathf.Repeat(u + U(r, 0, 9442), 1f) * across + 0.7f * (W(u, v, across, rows, 9443) - 0.5f);
        int k = (Mathf.FloorToInt(x) % across + across) % across;
        float aside = 0.32f * (0.5f - Mathf.Abs(x - Mathf.Floor(x) - 0.5f)), over = 0.142f * (0.5f - Mathf.Abs(y - row - 0.5f)), corner = 0.012f * W(u, v, across * 5, rows * 4, 9444);
        float stone = Ease(0.003f, 0.013f, Mathf.Min(aside, over) - corner * 0.5f), grain = W(u, v, 256, 200, 9445), worn = W(u, v, across * 3, rows * 2, 9446);
        float tone = (0.84f + 0.3f * U(r, k, 9447)) * (0.86f + 0.2f * worn + 0.12f * grain), warm = 0.05f * (U(r, k, 9448) - 0.5f);
        return Color.Lerp(new Color(0.64f, 0.62f, 0.58f, 1f) * (0.9f + 0.2f * grain), new Color(tone * (1f + warm), tone, tone * (1f - warm), 1f), stone);
    });

    public static readonly KitStuff Foliage = new("foliage", GrainWay.Own, 1.28f, 1.28f, 0, 256, 256, (u, v) =>
    {
        float top = Spots(u, v, 13, 13, 9421, 0.9f, 0.3f, 0.62f, 0.55f), under = Spots(u, v, 9, 9, 9431, 0.9f, 0.3f, 0.6f, 0.4f), broad = Mottle(u, v, 3, 3, 9441), vein = W(u, v, 70, 70, 9444);
        float c = 0.38f + 0.3f * under + 0.55f * top * (0.7f + 0.5f * broad) + 0.12f * vein;
        return new Color(c * (0.9f + 0.35f * top * broad), c, c * (0.95f - 0.15f * top), 1f);
    });

    public static readonly KitStuff Glass = new("glass", GrainWay.Rising, 0.35f, 1f, 0, 128, 160, (u, v) =>
    {
        float swirl = W(u, Mathf.Repeat(v + 0.2f * W(u, v, 3, 3, 9451), 1f), 4, 9, 9452), low = Ease(0.62f, 0.12f, v), rim = Ease(0.86f, 0.98f, v) + Ease(0.1f, 0.02f, v);
        float c = 0.55f + 1.15f * low + 0.3f * swirl + 0.9f * Ease(0.13f, 0.05f, Mathf.Abs(v - 0.72f)) * Ease(0.6f, 0.75f, W(u, v, 2, 1, 9453)) + 1.1f * Spots(u, v, 14, 14, 9454, 0.35f, 0.04f, 0.16f, 0.6f);
        c *= 1f - 0.45f * Mathf.Clamp01(rim);
        return new Color(c + 0.16f * low, c + 0.16f * low, c + 0.16f * low, 1f);
    });

    public static readonly KitStuff Fungus = new("fungus", GrainWay.Standing, 5.12f, 5.12f, 0, 512, 512, (u, v) =>
    {
        float broad = Mottle(u, v, 5, 5, 9461), fine = W(u, v, 90, 90, 9464), fibre = W(u, v, 160, 14, 9465);
        float c = 0.86f + 0.16f * broad + 0.06f * fine + 0.08f * fibre;
        c *= 1f - 0.1f * Spots(u, v, 26, 26, 9466, 0.35f, 0.06f, 0.4f, 0.8f);
        return Tone(c, 0.05f * (0.5f - broad));
    });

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
        c *= 1f - 0.13f * Spots(u, v, 56, 28, 9490, 0.35f, 0.05f, 0.3f, 0.95f);
        c *= 1f - 0.2f * Crack(u, v, 5, 3, 9279, 0.012f);
        float rose = 0.06f * Ease(0.5f, 0.8f, layer) + 0.04f * (1f - broad);
        return new Color(c * (1f + 0.15f * rose), c * (1f - 0.4f * rose), c * (1f - 0.25f * rose), 1f);
    });

    public static readonly KitStuff Plaster = new("plaster", GrainWay.Standing, 5.12f, 2.56f, 0, 1024, 512, (u, v) =>
    {
        float broad = Mottle(u, v, 4, 2, 9281), mid = W(u, v, 21, 11, 9284), trowel = W(u + 0.25f * v, v, 14, 40, 9285), grain = W(u, v, 256, 128, 9286);
        float c = 0.74f + 0.24f * broad + 0.1f * mid + 0.12f * trowel + 0.08f * grain;
        c *= 1f - 0.26f * Crack(u, v, 5, 3, 9287, 0.008f);
        c *= 1f - 0.2f * Spots(u, v, 64, 32, 9500, 0.25f, 0.04f, 0.2f, 0.7f);
        return Tone(c, 0.05f * (0.5f - broad));
    });

    public static readonly KitStuff Lime = new("lime", GrainWay.Standing, 5.12f, 2.56f, 0, 1024, 512, (u, v) =>
    {
        float broad = Mottle(u, v, 3, 2, 9511), trowel = W(u + 0.3f * v, v, 9, 26, 9514), fine = W(u, v, 128, 64, 9515), worn = Ease(0.6f, 0.82f, Mottle(u, v, 7, 4, 9516));
        float c = 0.88f + 0.13f * broad + 0.05f * trowel + 0.025f * fine;
        return Tone(c * (1f - 0.16f * worn), 0.03f * (0.5f - broad) + 0.05f * worn);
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
        const int threads = 160;
        float x = u * threads, y = v * threads;
        int i = Mathf.FloorToInt(x) % threads, j = Mathf.FloorToInt(y) % threads;
        float across = Mathf.Abs(x - Mathf.Floor(x) - 0.5f), along = Mathf.Abs(y - Mathf.Floor(y) - 0.5f);
        bool over = (i + j) % 2 == 0;
        float round = over ? 1f - 0.5f * across : 1f - 0.5f * along, own = over ? U(i, 0, 9351) : U(j, 1, 9351), worn = Mottle(u, v, 3, 3, 9352), fold = W(u, v, 2, 9, 9355);
        return Tone((0.74f + 0.2f * round) * (0.92f + 0.16f * own) * (0.8f + 0.24f * worn + 0.2f * fold), 0.04f * (worn - 0.5f));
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
