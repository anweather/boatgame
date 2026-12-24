using System;
using System.Collections.Generic;
using UnityEngine;

// The bird cliffs' rock painted whole, each metre of the cliff and its stacks its own place on one picture: one grey stone, laid bed on bed, the hard beds paler and the soft ones dark slots, upright cracks cutting them into blocks and the pale beds of blocks gone; white only where birds sit, thick at their ledge and running down from it in streaks, none under an overhang; green and rust where water runs, a black foot the sea wets, turf hanging over the top, and the birds as white dots in rows, for where they are too far to be drawn. Where people can touch the rock it is laid with RockPaint.Close instead, the same stone close to.
public static class RookeryFacePaint
{
    public const int Width = 2048, Height = 3584, Bands = 4;
    public const float Low = -7f, High = 120f, Run = 12f;
    const float Margin = 6f / Width;

    static readonly Lazy<RookeryWall[]> walls = new(Made);

    public static RookeryWall Cliff(float s0) => walls.Value[Mathf.RoundToInt(s0 / RookeryFace.Stretch)];

    public static RookeryWall Stack(int k) => walls.Value[RookeryFace.Stretches + k];

    static readonly Lazy<bool> handed = new(() =>
    {
        KitPaintings.Hand(CityLooks.BirdRock, new KitPainting("cliff-face", Width, Height, At));
        return true;
    });

    public static bool Hand() => handed.Value;

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static float N(float x, float y, int salt) => 0.5f + 0.5f * KitNoise.Noise(x, y, salt);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    static RookeryWall[] Made()
    {
        int cliff = RookeryFace.Stretches, all = cliff + RookeryShelf.Stacks.Length;
        var runs = new float[all];
        var much = new float[all];
        float sum = 0f;
        for (int k = 0; k < all; k++)
        {
            bool stack = k >= cliff;
            var t = stack ? RookeryShelf.Stacks[k - cliff] : default;
            runs[k] = stack ? 2f * Mathf.PI * t.round : RookeryFace.StretchTo(k) - k * RookeryFace.Stretch;
            float x = stack ? 0f : RookeryCliff.Foot(k * RookeryFace.Stretch + runs[k] * 0.5f).x;
            sum += much[k] = runs[k] * (stack ? t.high < 20f ? 0.4f : 0.62f : x > 165f && x < 430f ? 1.25f : 0.55f);
        }
        var made = new RookeryWall[all];
        var place = new (int band, float left, float across)[all];
        float each = sum / Bands * 1.03f, left = 0f;
        int band = 0;
        for (int k = 0; k < all; k++)
        {
            if (left > 0f && left + much[k] > each && band < Bands - 1) (band, left) = (band + 1, 0f);
            place[k] = (band, left, much[k]);
            left += much[k];
        }
        for (int b = 0; b < Bands; b++)
        {
            float whole = 0f;
            foreach (var p in place)
                if (p.band == b) whole += p.across;
            for (int k = 0; k < all; k++)
                if (place[k].band == b) place[k] = (b, place[k].left / whole, place[k].across / whole);
        }
        LowWork.For(0, all, k =>
        {
            var (b, l, w) = place[k];
            made[k] = k < cliff ? RookeryFace.Wall(k, b, l + Margin, w - 2f * Margin) : RookeryFace.StackWall(k - cliff, b, l + Margin, w - 2f * Margin);
        });
        return made;
    }

    static readonly Lazy<Color[]> tones = new(() =>
    {
        Color stone = RockPaint.Cliff, guano = KitPaintings.Seen("rookery.guano"), turf = KitPaintings.Seen(CityLooks.CliffTurf), black = KitPaintings.Seen("rookery.basalt");
        return new[] { stone, guano, turf, black };
    });

    static Color At(float u, float v)
    {
        float up = v * Bands;
        int band = Mathf.Min(Bands - 1, (int)up);
        float y = Low + (up - band) * High;
        RookeryWall wall = null;
        foreach (var w in walls.Value)
            if (w.band == band && u >= w.left - Margin && u <= w.left + w.across + Margin) wall = w;
        return wall == null ? tones.Value[0] : Face(wall, wall.from + (wall.to - wall.from) * Mathf.Clamp01((u - wall.left) / wall.across), y);
    }

    static Color Face(RookeryWall wall, float s, float y)
    {
        var t = tones.Value;
        var here = new RookeryWall.Here(wall, s);
        int b = here.BedAt(y);
        float low = here.Line(b), top = here.Line(b + 1), high = Mathf.Max(0.05f, top - low), f = Mathf.Clamp01((y - low) / high), lived = Mathf.Lerp(here.Lived(b), here.Lived(b + 1), f), wild = 1f - lived;
        float broad = N(s / 11f, y / 9f, 9901), patch = N(s / 1.9f, y / 0.8f, 9902), fine = N(s / 0.33f, y / 0.16f, 9903), rag = N(s / 0.7f, y / 0.5f, 9904), bent = 0.5f * (N(s / 1.6f, y / 1.1f, 9905) - 0.5f);
        float soft = here.Soft(b), wet = Mathf.Lerp(here.Wet(b), here.Wet(b + 1), f);

        float tone = (0.92f + 0.16f * U(b, 1, 9911)) * Mathf.Lerp(1.1f, 0.72f, soft * wild) * (0.74f + 0.26f * patch + 0.24f * fine) * (0.86f + 0.28f * broad);
        var c = Times(t[0], tone);
        c = Color.Lerp(c, new Color(c.r * 1.03f, c.g * 0.94f, c.b * 0.88f, 1f), 0.8f * Ease(0.55f, 0.75f, U(b, 2, 9912)) * soft);
        float lam = Mathf.Abs(Mathf.Repeat(f * (3f + 3f * U(b, 3, 9913)) + 0.6f * bent, 1f) - 0.5f) * 2f;
        c = Times(c, 1f - 0.16f * Ease(0.75f, 1f, lam) * Ease(0.35f, 0.65f, N(s / 3.1f, b, 9914)));

        float across = 2.4f + 3.4f * U(b / 2, 4, 9915), jag = 0.5f * (N(s / 0.9f, y / 0.45f, 9918) - 0.5f), x = (s + jag + 0.3f * bent + 0.16f * (U(b / 2, 6, 9915) - 0.5f) * y) / across + 7f * U(b / 2, 5, 9915);
        int block = Mathf.FloorToInt(x);
        float side = x - block, start = 0.45f * (U(block, b / 2, 9919) - 0.5f), other = 0.45f * (U(block + 1, b / 2, 9919) - 0.5f), left = Mathf.Abs(side - start), right = Mathf.Abs(side - 1f - other);
        if (side < start) block--;
        else if (side > 1f + other) block++;
        float joint = Mathf.Min(left, right) * across, own = U(block, b / 2, 9916), opens = U(left < right ? block : block + 1, b / 2, 9917);
        c = Times(c, 0.9f + 0.2f * own);
        float gone = own > 0.84f ? wild * Ease(0f, 0.2f, joint) * Ease(0.02f, 0.15f, f) : 0f;
        c = Color.Lerp(c, Times(t[0], 1.2f), 0.55f * gone);
        float great = Mathf.Abs(N(s / 6.5f + 0.5f * jag / 6.5f, y / 60f, 9920) - 0.5f) * 13f, cleft = Ease(0.42f, 0.08f, great) * Ease(0.35f, 0.6f, N(s / 15f, y / 12f, 9926));
        float crack = Mathf.Max(0.7f * Ease(0.06f + 0.22f * opens, 0.02f, joint) * Ease(0.35f, 0.75f, opens), 0.85f * cleft * (0.3f + 0.7f * wild));
        float shade = Ease(0.18f, 0.02f, y - low) * (0.3f + 0.4f * wild) * (1f - 0.6f * here.Birds(b)) * Ease(0.3f, 0.6f, N(s / 3.7f, b * 1.7f, 9927)), juts = Mathf.Clamp01(1.3f * here.Ledge(b)), under = Ease(0.3f, 0.66f, f) * Ease(0.8f, 0.74f, f) * Mathf.Max(0.5f * soft, juts) * wild * (1f - 0.35f * here.Birds(b)) * Ease(0.2f, 0.6f, N(s / 3.3f, b * 1.9f, 9928)), lit = Ease(0.78f, 0.84f, f) * juts;
        c = Times(c, 1f - 0.62f * Mathf.Max(crack, shade) - 0.55f * under + 0.12f * lit);

        float damp = Mathf.Max(wet, 0.8f * Ease(0.62f, 0.8f, N(s / 1.4f, y / 23f, 9921)) * Ease(0.5f, 0.75f, N(s / 9f, y / 30f, 9922)) * wild);
        c = Color.Lerp(c, new Color(c.r * 0.55f, c.g * 0.62f, c.b * 0.5f, 1f), 0.5f * damp);
        float rust = Ease(0.7f, 0.86f, N(s / 0.9f, y / 13f, 9923)) * Ease(0.55f, 0.75f, N(s / 7f, y / 17f, 9924)) * wild;
        c = Color.Lerp(c, new Color(c.r * 1.0f, c.g * 0.84f, c.b * 0.66f, 1f), 0.5f * rust);

        float foot = here.Foot + 1.6f * (rag - 0.5f);
        float black = Ease(foot + 0.7f, foot - 0.5f, y), green = Ease(foot + 5f, foot + 0.5f, y) * Ease(0.35f, 0.7f, N(s / 2.3f, y / 1.7f, 9925)) * wild;
        c = Color.Lerp(c, new Color(c.r * 0.72f, c.g * 0.8f, c.b * 0.58f, 1f), 0.55f * green);
        c = Color.Lerp(c, Times(t[3], 0.8f + 0.35f * patch), black);

        float white = White(here, wall.beds, s, y, b, f, patch, fine) * (1f - black) * (1f - 0.9f * wet);
        c = Color.Lerp(c, Times(t[1], 0.84f + 0.12f * patch + 0.12f * fine), white);

        if (wall.cheek != null && wall.cheek(s, y) > 0f) c = Times(t[1], 0.86f + 0.1f * patch);
        foreach (var o in wall.fronts)
            if (s > o.from + 0.6f && s < o.to - 0.6f && y > o.low && y < o.high - 0.2f) c = Front(c, o, s, y, patch);

        if (wall.SeatNear(s, y) is { } d)
        {
            float body = Ease(1f, 0.7f, new Vector2(d.x / 0.2f, (d.y - 0.32f) / 0.34f).magnitude), back = Ease(1f, 0.6f, new Vector2((d.x + 0.1f) / 0.12f, (d.y - 0.1f) / 0.1f).magnitude);
            c = Color.Lerp(c, new Color(0.97f, 0.96f, 0.93f, 1f), body);
            c = Times(c, 1f - 0.7f * back);
        }

        float lip = here.Lip, hang = lip - 0.7f - 1.7f * Mathf.Pow(N(s / 1.1f, 3f, 9931), 2f) - 2.4f * Ease(0.55f, 0.85f, N(s / 5f, 7f, 9932));
        float earth = Ease(hang - 1.3f, hang - 0.3f, y), grass = Ease(hang - 0.15f, hang + 0.15f, y);
        float tuft = Ease(0.62f, 0.76f, N(s / 2.2f, b * 3.1f, 9933)) * Ease(0.62f, 0.85f, f) * Ease(lip - 22f, lip - 5f, y) * (1f - Mathf.Max(here.Birds(b), here.Birds(b + 1))) * wild;
        c = Color.Lerp(c, new Color(t[0].r * 0.55f, t[0].g * 0.46f, t[0].b * 0.36f, 1f), 0.8f * earth);
        return Color.Lerp(c, Times(t[2], 0.72f + 0.35f * fine + 0.2f * patch), Mathf.Max(grass, tuft));
    }

    static Color Front(Color c, RookeryFace.Room o, float s, float y, float patch)
    {
        float up = y - o.low, across = s - (o.from + o.to) * 0.5f, wide = o.to - o.from;
        if (o.high - y < 0.9f) return Times(tones.Value[2], 0.9f + 0.2f * patch);
        bool dark = Mathf.Abs(across) < 0.55f && up < 2.1f || up > 3.4f && up < 4.3f && Mathf.Abs(Mathf.Abs(across) - wide * 0.24f) < 0.4f;
        return dark ? Times(tones.Value[3], 0.35f) : Times(Color.Lerp(tones.Value[0], tones.Value[1], 0.55f), 0.92f + 0.12f * patch);
    }

    static float White(in RookeryWall.Here here, int beds, float s, float y, int b, float f, float patch, float fine)
    {
        float bare = 1f, sheltered = 1f - 0.55f * Ease(0.25f, 0.6f, N(s / 2.9f, b * 2.3f, 9961)) * Ease(0.46f, 0.6f, f) * Ease(0.79f, 0.75f, f) * Ease(0.1f, 0.5f, here.Birds(b));
        for (int k = b; k < beds; k++)
        {
            float line = Mathf.Lerp(here.Line(k), here.Line(k + 1), 0.9f), down = line - y;
            if (down > Run) break;
            float birds = here.Birds(k);
            if (birds < 0.02f || down < -0.4f) continue;
            float thin = N(s / 0.24f, y / 9f + 3.7f * k, 9941 + k % 5), wide = N(s / 0.95f, y / 14f + 5.3f * k, 9951 + k % 5), streak = 0.45f * thin + 0.55f * wide;
            float reach = Run * birds * Ease(0.3f, 0.75f, streak) + 0.35f, runs = Ease(reach, 0.35f * reach, down) * Ease(0.3f, 0.5f, streak), crust = Ease(0.55f, 0.1f, down) * Ease(0.12f, 0.4f, birds + 0.3f * (patch - 0.5f));
            bare *= 1f - Mathf.Clamp01(Mathf.Max(runs * Mathf.Min(1f, 0.35f + birds), 0.95f * crust));
        }
        float dusted = 0.22f * Mathf.Lerp(here.Colony(b), here.Colony(b + 1), f) * Ease(0.25f, 0.75f, 0.6f * N(s / 0.5f, y / 7f, 9963) + 0.4f * patch);
        return Mathf.Max(1f - bare, dusted) * sheltered * (0.7f + 0.3f * fine) * (0.7f + 0.3f * patch);
    }
}
