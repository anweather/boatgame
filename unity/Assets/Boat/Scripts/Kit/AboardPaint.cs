using System;
using UnityEngine;

// What the crew's raft is made of, as paintings (#1709), and where on each a point of her lies: a line laid of three strands that turn about each other, so many turns to its painting; wood in the round (a log gone dark, the same wet, a peeled pole), its grain, checks and knots along the painting's lower part and its sawn ends with their rings over them; the roof's dry leaves, side by side, each with its rib, veins and browned edge; and a fish split and dried, its back in the middle and its thin edges out; the roof seen from outside, a course of leaflets laid many deep, and from below, tied over its battens; and sackcloth, thread over thread with its seam.
public static class AboardPaint
{
    public const int Strands = 3, Lays = 4, LeafKinds = 8, Rounds = 2;
    public const float LayLong = 3.4f, WoodLong = 5f, WoodWide = 1f, EndsFrom = 0.82f, SideTo = 0.8f, EndShare = 0.17f, FishTo = 0.5f;

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static Color Of(string look) => KitPaintings.Seen(look);

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static float Weave(float u, float v, int around, int up, int salt) => HullPaint.Woven(u * around, v * up, around, up, salt);

    public static Vector2 OnLine(float angle, float along, float thick) => new(along / (thick * LayLong * Lays), angle / (2f * Mathf.PI));

    public static Vector2 OnWood(float angle, float round, float along, float length, int key)
    {
        float turned = Mathf.Abs(Mathf.Repeat(angle / Mathf.PI + 1f, 2f) - 1f) * Mathf.PI * round / WoodWide, free = Mathf.Max(0f, WoodLong - length);
        return new Vector2(U(key, 1, 9851) + turned, SideTo * Mathf.Clamp01((U(key, 2, 9851) * free + along) / WoodLong));
    }

    public static Vector2 OnEnd(float across, float up, int key) => new((key % Rounds + 0.5f) / Rounds + across * EndShare, 0.5f * (EndsFrom + 1f) + up * 0.5f * (1f - EndsFrom) * 0.96f);

    public static KitPainting Line(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.Rope), Of(CityLooks.OldRope), Of(CityLooks.OldLog) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = v * Strands + u * Strands * Lays, f = x - Mathf.Floor(x), round = Mathf.Sin(Mathf.PI * f), off = Mathf.Min(f, 1f - f);
            int own = ((int)Mathf.Floor(x) % Strands + Strands) % Strands;
            float yarn = Mathf.Repeat(f * 3.2f - u * Lays * 9f + v * 3f, 1f), hair = Weave(u, v, 190, 34, 9861), dirt = Weave(u, v, 7, 3, 9862);
            var c = Color.Lerp(t[0], t[1], 0.08f + 0.12f * own / Strands + 0.3f * dirt);
            c = Times(c, (0.72f + 0.42f * round) * (0.86f + 0.2f * Mathf.Sin(Mathf.PI * yarn)) * (0.82f + 0.36f * hair));
            return Color.Lerp(c, Times(t[1], 0.42f), 0.75f * Ease(0.09f, 0.01f, off));
        }
        return new KitPainting(name, 512, 128, At, KitPainting.MetredTo);
    }

    public static KitPainting Wood(string name, string body, string dark, string pale, float bleached, float cracked, string like = null, float share = 1f)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(body), Of(dark), Of(pale) });
        Color Side(float u, float up)
        {
            var t = tones.Value;
            float swirl = 0.012f * (Weave(u, up, 6, 9, 9870) - 0.5f), x = u + swirl;
            float fine = Weave(x, up, 260, 26, 9871), grain = Weave(x, up, 96, 9, 9872), broad = Weave(x, up, 17, 5, 9873), patch = Weave(x, up, 5, 8, 9874);
            var c = Color.Lerp(t[0], t[2], bleached * Ease(0.35f, 0.8f, 0.6f * patch + 0.4f * broad));
            c = Color.Lerp(c, t[1], 0.32f * Ease(0.6f, 0.95f, broad));
            c = Times(c, 0.74f + 0.2f * grain + 0.28f * fine + 0.12f * broad);
            const int columns = 30, rows = 5;
            float across = Mathf.Repeat(x, 1f) * columns;
            int column = Mathf.Min((int)across, columns - 1);
            for (int row = 0; row < rows; row++)
            {
                int key = column * rows + row;
                if (U(key, 1, 9875) > cracked) continue;
                float middle = (row + 0.2f + 0.6f * U(key, 2, 9875)) / rows, half = (0.25f + 0.75f * U(key, 3, 9875)) * 0.5f / rows, down = Mathf.Abs(up - middle) / half;
                if (down >= 1f) continue;
                float line = 0.5f + 0.24f * (U(key, 4, 9875) - 0.5f) + 0.2f * (Weave(u, up, 12, 40, 9876) - 0.5f), wide = 0.13f * Mathf.Sqrt(1f - down);
                c = Color.Lerp(c, Times(t[1], 0.28f), 0.9f * Ease(wide, wide * 0.35f, Mathf.Abs(across - column - line)));
            }
            for (int k = 0; k < 9; k++)
            {
                float kx = (k + 0.2f + 0.6f * U(k, 1, 9877)) / 9f, ky = 0.05f + 0.9f * U(k, 2, 9877), dx = (Mathf.Repeat(u - kx + 0.5f, 1f) - 0.5f) * WoodWide, dy = (up - ky) * WoodLong * 0.42f, off = Mathf.Sqrt(dx * dx + dy * dy) / (0.009f + 0.012f * U(k, 3, 9877));
                if (off > 2.4f) continue;
                c = Times(c, 1f - 0.22f * (0.5f + 0.5f * Mathf.Sin(off * 11f)) * Ease(2.4f, 1f, off));
                c = Color.Lerp(c, Times(t[1], 0.75f + 0.25f * Mathf.Sin(off * 14f)), 0.8f * Ease(1f, 0.6f, off));
            }
            return c;
        }
        Color End(float u, float v)
        {
            var t = tones.Value;
            float x = u * Rounds;
            int k = Mathf.Min((int)x, Rounds - 1);
            float dx = (x - k - 0.5f) / (Rounds * EndShare), dy = (v - 0.5f * (EndsFrom + 1f)) / (0.5f * (1f - EndsFrom) * 0.96f), a = Mathf.Atan2(dy, dx), wobble = 0.05f * Mathf.Sin(a * 3f + k) + 0.03f * Mathf.Sin(a * 7f + 2f * k), off = Mathf.Sqrt(dx * dx + dy * dy) * (1f + wobble);
            float fine = Weave(u, v, 240, 240, 9881), rings = 0.5f + 0.5f * Mathf.Sin(off * 62f + 4f * Weave(u, v, 9, 9, 9882));
            var c = Times(Color.Lerp(t[2], t[0], 0.35f + 0.45f * off), 0.7f + 0.2f * rings + 0.22f * fine);
            for (int s = 0; s < 6; s++)
            {
                float way = (s + 0.7f * U(s, k, 9883)) * Mathf.PI / 3f, turned = Mathf.Abs(Mathf.Repeat(a - way + Mathf.PI, 2f * Mathf.PI) - Mathf.PI) * off;
                c = Color.Lerp(c, Times(t[1], 0.3f), 0.85f * Ease(0.045f, 0.01f, turned) * Ease(0.12f, 0.3f, off) * Ease(0.35f + 0.65f * U(s, k, 9884), 0.25f, off * 0.8f));
            }
            return Color.Lerp(c, Times(t[1], 0.75f), Ease(0.86f, 0.97f, off));
        }
        return new KitPainting(name, 1024, 1024, (u, v) => v < 0.5f * (SideTo + EndsFrom) ? Side(u, Mathf.Clamp01(v / SideTo)) : End(u, v), like: like, share: share);
    }

    public static KitPainting Leaves(string name)
    {
        var tones = new Lazy<Color[]>(DryTones);
        Color At(float u, float v)
        {
            float x = u * LeafKinds;
            int k = Mathf.Min((int)x, LeafKinds - 1);
            float f = 2f * (x - k) - 1f, vein = Weave(u, v, LeafKinds * 14, 4, 9891), browned = Weave(u, v, LeafKinds * 2, 5, 9894);
            return Leaflet(tones.Value, k * 7, f, v, vein, browned);
        }
        return new KitPainting(name, 256, 256, At);
    }

    static Color[] DryTones() => new[] { Of(CityLooks.HomeStraw), Of(CityLooks.HomeGrey), Of(CityLooks.DryLeaf), Of(CityLooks.OldThatch) };

    static Color Leaflet(Color[] t, int key, float across, float along, float vein, float browned)
    {
        float pick = U(key, 1, 9895), off = Mathf.Abs(across);
        var c = pick < 0.42f ? t[0] : pick < 0.74f ? t[1] : pick < 0.92f ? t[2] : t[3];
        c = Color.Lerp(c, t[1], 0.35f * U(key, 2, 9895));
        c = Times(c, (0.7f + 0.36f * U(key, 3, 9895)) * (0.8f + 0.3f * vein));
        c = Times(c, across < 0f ? 0.86f : 1.06f);
        c = Color.Lerp(c, Times(t[0], 1.08f), 0.5f * Ease(0.16f, 0.05f, off));
        c = Color.Lerp(c, Times(t[3], 0.62f), 0.6f * Ease(0.55f, 1f, along + 0.5f * (browned - 0.5f)));
        return Times(c, 1f - 0.34f * Ease(0.72f, 1f, off));
    }

    public const int Leaflets = 58, ThatchLayers = 4;
    public const float ThatchWide = 0.9f;

    public static Vector2 OnThatch(float along, int course, float down) => new(along / ThatchWide + U(course, 5, 9896), 0.002f + 0.8f * down);

    public static KitPainting Thatch(string name)
    {
        var tones = new Lazy<Color[]>(DryTones);
        Color At(float u, float v)
        {
            var t = tones.Value;
            float vein = Weave(u, v, 230, 4, 9951), browned = Weave(u, v, 40, 4, 9952), gone = 0f;
            for (int layer = 0; layer < ThatchLayers; layer++)
            {
                float x = u * Leaflets + 0.37f * layer;
                for (int near = -1; near <= 2; near++)
                {
                    int k = Mathf.FloorToInt(x) + near, own = ((k % Leaflets + Leaflets) % Leaflets) * ThatchLayers + layer;
                    float middle = k + 0.5f + 0.5f * (U(own, 1, 9953) - 0.5f) + 1.9f * (U(own, 2, 9953) - 0.5f) * v + 0.5f * Mathf.Sin(3f * v + 6f * U(own, 5, 9953)) * v;
                    float tip = 0.62f + 0.13f * layer + 0.4f * U(own, 3, 9953), half = (0.3f + 0.3f * U(own, 4, 9953)) * Mathf.Sqrt(Mathf.Clamp01((tip - v) * 3.2f)), across = (x - middle) / Mathf.Max(half, 1e-3f);
                    if (Mathf.Abs(across) >= 1f) continue;
                    var c = Leaflet(t, own, across, v / tip, vein, browned);
                    return Times(c, (1f - 0.17f * layer) * (1f - gone) * (0.62f + 0.38f * Ease(0f, 0.4f, v)));
                }
                gone += 0.09f;
            }
            return Times(t[3], 0.2f + 0.14f * vein);
        }
        return new KitPainting(name, 1024, 512, At, KitPainting.MetredTo);
    }

    public const int Battens = 3, UnderLeaflets = 70;
    public const float UnderLong = 0.66f;

    public static Vector2 OnUnder(float along, float across) => new(along / ThatchWide, across / UnderLong);

    public static KitPainting Under(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.HomeStraw), Of(CityLooks.HomeGrey), Of(CityLooks.DryLeaf), Of(CityLooks.OldThatch), Of(CityLooks.Pole), Of(CityLooks.OldRope) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float row = v * Battens, vein = Weave(u, v, 230, 7, 9961), browned = Weave(u, v, 30, 11, 9962);
            int r = Mathf.Min((int)row, Battens - 1);
            float up = row - r, stick = Mathf.Abs(up - 0.5f + 0.05f * (Weave(u, v, 7, 1, 9963) - 0.5f)) / 0.05f;
            if (stick < 1f)
            {
                float tie = Mathf.Repeat(u * 11f + 0.37f * r, 1f), round = Mathf.Sqrt(1f - stick * stick);
                var c = Times(tie < 0.12f ? Times(t[5], 0.7f + 0.3f * Mathf.Sin(tie * 160f)) : t[4], (0.55f + 0.45f * round) * (0.85f + 0.3f * Weave(u, v, 24, 40, 9964)));
                return c;
            }
            for (int layer = 0; layer < 3; layer++)
            {
                float x = u * UnderLeaflets + 0.43f * layer + (layer - 1) * 0.5f * Mathf.Sin(6.283f * v);
                for (int near = -1; near <= 1; near++)
                {
                    int k = Mathf.FloorToInt(x) + near, own = (((k % UnderLeaflets + UnderLeaflets) % UnderLeaflets) * 3 + layer);
                    float middle = k + 0.5f + 0.5f * (U(own, 1, 9965) - 0.5f), half = 0.34f + 0.2f * U(own, 2, 9965), across = (x - middle) / half;
                    if (Mathf.Abs(across) >= 1f) continue;
                    float shade = (1f - 0.24f * layer) * (stick < 1.9f ? 0.55f + 0.45f * (stick - 1f) / 0.9f : 1f);
                    return Times(Color.Lerp(Leaflet(t, own, across, 0.3f, vein, browned), Times(t[2], 0.8f), 0.35f), 0.85f * shade);
                }
            }
            return U((int)(u * 320f), (int)(v * 24f), 9966) > 0.72f ? Times(t[0], 1.5f) : Times(t[3], 0.22f);
        }
        return new KitPainting(name, 1024, 768, At, KitPainting.MetredTo);
    }

    public static Vector2 OnLeaf(int key, float across, float along) => new(((int)(U(key, 1, 9896) * LeafKinds) % LeafKinds + 0.5f + 0.47f * across) / LeafKinds, along);

    public static KitPainting Fish(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.Stockfish), Of(CityLooks.Clay), Of(CityLooks.OldLog), Of(CityLooks.Linen), Of(CityLooks.OldRope) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float off = Mathf.Abs(2f * u - 1f), down = 1f - v;
            float flake = Weave(u, v + 0.3f * off, 14, 34, 9901), fine = Weave(u, v, 120, 90, 9902), blotch = Weave(u, v, 5, 6, 9903);
            if (down < FinTo)
            {
                float ray = 0.5f + 0.5f * Mathf.Sin(off * 40f / (0.35f + 2.2f * (FinTo - down)));
                return Times(Color.Lerp(t[2], t[4], 0.45f + 0.35f * ray), 0.75f + 0.4f * ray * fine);
            }
            var flesh = Times(Color.Lerp(t[0], t[1], 0.22f), 1.3f);
            var c = Color.Lerp(flesh, t[3], 0.2f + 0.35f * Ease(0.35f, 0.75f, flake));
            c = Times(c, 0.9f + 0.16f * fine);
            float bone = Mathf.Repeat(down * 24f, 1f), belly = Ease(0.24f, 0.32f, down) * Ease(0.66f, 0.56f, down);
            c = Color.Lerp(c, Times(t[1], 1.1f), 0.45f * Ease(0.3f, 0.6f, off) * Ease(0.95f, 0.7f, off));
            c = Color.Lerp(c, Times(t[1], 0.6f), 0.6f * Ease(0.1f, 0.05f, off));
            c = Color.Lerp(c, Times(t[3], 0.95f), 0.7f * Ease(0.24f, 0.1f, Mathf.Abs(bone - 0.5f)) * Ease(0.3f + 0.1f * blotch, 0.2f, off) * belly);
            c = Color.Lerp(c, Times(t[3], 1f), 0.8f * Ease(0.045f, 0.02f, off) * Ease(0.76f, 0.7f, down));
            float jaw = down - (HeadFrom + 0.07f * off * off), ex = (off - 0.56f) / 0.12f, ey = (down - 0.86f) / 0.024f, eye = Mathf.Sqrt(ex * ex + ey * ey);
            c = Color.Lerp(c, Times(Color.Lerp(t[4], t[0], 0.3f + 0.4f * blotch), 0.75f + 0.35f * fine), 0.8f * Ease(0f, 0.03f, jaw));
            c = Color.Lerp(c, Times(t[2], 0.5f), 0.7f * Ease(0.014f, 0.004f, Mathf.Abs(jaw)));
            c = Color.Lerp(c, Times(t[2], 0.25f), 0.9f * Ease(1f, 0.75f, eye));
            return Color.Lerp(c, Times(t[2], 0.75f + 0.3f * fine), 0.6f * Ease(0.88f, 0.96f, off));
        }
        return new KitPainting(name, 256, 512, At);
    }

    public const float FinTo = 0.15f, HeadFrom = 0.71f;

    public const int MatAcross = 28, MatUp = 80;
    public const float MatWide = 0.66f, MatLong = 1.886f;

    public static KitPainting Mat(string name, float worn)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.Pandanus), Of(CityLooks.Plait), Of(CityLooks.OldPlait), Of(CityLooks.OldRope) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = u * MatAcross + v * MatUp, y = v * MatUp - u * MatAcross;
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), a = ((i % (MatAcross + MatUp)) + MatAcross + MatUp) % (MatAcross + MatUp), b = ((j % MatUp) + MatUp) % MatUp;
            bool level = ((i / 2 + j) % 2 + 2) % 2 == 0;
            float fx = x - i, fy = y - j, over = level ? fx : fy, side = level ? fy : fx;
            float fibre = Weave(u, v, 210, 620, 9911), broad = Weave(u, v, 5, 13, 9912), middle = Weave(u, v, 13, 39, 9913), own = U(level ? b : a, level ? 3 : 7, 9914);
            var c = Color.Lerp(t[0], t[1], 0.1f + 0.8f * own);
            c = Times(c, (0.76f + 0.26f * Mathf.Sin(Mathf.PI * over)) * (0.82f + 0.3f * fibre) * (0.92f + 0.14f * middle));
            c = Times(c, 1f - 0.36f * Ease(0.16f, 0.03f, Mathf.Min(side, 1f - side)));
            float trod = worn * Ease(0.34f, 0.72f, 0.62f * broad + 0.38f * middle + 0.35f * Ease(0.5f, 0.15f, Mathf.Abs(u - 0.5f)) - 0.12f);
            c = Color.Lerp(c, Times(t[2], 0.72f + 0.3f * fibre), 0.62f * trod);
            return Color.Lerp(c, Times(t[3], 0.7f + 0.3f * fibre), 0.5f * trod * Ease(0.6f, 0.85f, fibre));
        }
        return new KitPainting(name, 512, 1536, At, KitPainting.MetredTo);
    }

    public static Vector2 OnMat(float across, float along) => new(across / MatWide, along / MatLong);

    public static KitPainting Cask(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.WornPlank), Of(CityLooks.OldPlank), Of(CityLooks.OldLog), Of(CityLooks.GreyLog) });
        const int staves = 14;
        Color At(float u, float v)
        {
            var t = tones.Value;
            bool head = v >= SideTo;
            float x = head ? (u - 0.3f) / 0.4f * 5f : u * staves, up = v / SideTo;
            int k = Mathf.FloorToInt(x);
            float f = x - k, seam = Mathf.Min(f, 1f - f);
            float grain = Weave(u, v, 210, head ? 90 : 7, 9941), fine = Weave(u, v, 128, 60, 9942), stain = Weave(u, v, 11, 5, 9943);
            var c = Color.Lerp(t[k % 3 == 0 ? 1 : 0], t[3], 0.35f * U(k, 1, 9944));
            c = Times(c, (0.84f + 0.24f * U(k, 2, 9944)) * (0.66f + 0.4f * grain + 0.18f * fine));
            c = Color.Lerp(c, Times(t[2], 0.75f), 0.55f * Ease(0.5f, 0.85f, stain));
            if (!head) foreach (float at in StreetPaint.Hoops) c = Color.Lerp(c, Times(t[2], 0.6f), 0.7f * Ease(0.06f, 0.02f, Mathf.Abs(up - at)));
            return Color.Lerp(c, Times(t[2], 0.35f), 0.9f * Ease(0.06f, 0.015f, seam));
        }
        return new KitPainting(name, 512, 512, At);
    }

    public static KitPainting Thrown(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.Clay), Of(CityLooks.OldLog), Of(CityLooks.OldSail) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float wheel = Weave(u, v, 2, 46, 9921), fine = Weave(u, v, 110, 90, 9922), smoke = Weave(u, v, 3, 3, 9923), chalk = Weave(u, v, 9, 6, 9924);
            var c = Times(t[0], 0.74f + 0.2f * wheel + 0.2f * fine);
            c = Color.Lerp(c, Times(t[1], 0.9f), 0.65f * Ease(0.62f, 0.95f, smoke));
            c = Color.Lerp(c, t[2], 0.45f * Ease(0.6f, 0.85f, chalk) * (0.4f + 0.6f * fine));
            return Times(c, 1f - 0.35f * Ease(0.14f, 0f, v));
        }
        return new KitPainting(name, 256, 256, At);
    }

    public const int Threads = 220;

    public static KitPainting Sack(string name) => Sack(name, CityLooks.OldSail, CityLooks.TanSail);

    public static KitPainting Sack(string name, string warp, string weft)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(warp), Of(weft), Of(CityLooks.OldLog), Of(CityLooks.OldRope) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = u * Threads, y = v * Threads * 0.6f;
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
            bool over = (i + j) % 2 == 0;
            float fx = Mathf.Sin(Mathf.PI * (x - i)), fy = Mathf.Sin(Mathf.PI * (y - j)), thick = over ? U(i, 0, 9931) : U(j, 1, 9931), slub = over ? Weave(u, v, Threads, 9, 9932) : Weave(u, v, 9, Threads, 9933), patch = Weave(u, v, 4, 3, 9934);
            var c = Color.Lerp(t[0], t[1], 0.35f + 0.4f * thick);
            c = Times(c, (0.62f + 0.46f * (over ? fx : fy)) * (0.82f + 0.32f * slub));
            float seam = Mathf.Abs(u - 0.5f + 0.004f * Mathf.Sin(v * 21f)), stitch = Mathf.Repeat(v * 26f + (u - 0.5f) * 60f, 1f);
            c = Times(c, 1f - 0.45f * Ease(0.01f, 0.004f, Mathf.Abs(seam - 0.006f)));
            if (seam < 0.011f && stitch < 0.3f) c = Color.Lerp(c, Times(t[3], 1.1f), 0.8f);
            c = Color.Lerp(c, Times(t[2], 1f), 0.42f * Ease(0.22f, 0f, v + 0.2f * (patch - 0.5f)));
            float drawn = Weave(u + 0.03f * Mathf.Sin(v * 11f), v, 23, 2, 9935), sagged = Weave(u, v + 0.05f * Mathf.Sin(u * 12.57f), 5, 11, 9936);
            c = Times(c, 1f - 0.5f * Ease(0.55f, 0.85f, drawn) * Ease(0.36f, 0.62f, v));
            c = Times(c, 1f - 0.28f * Ease(0.62f, 0.82f, sagged) * Ease(0.55f, 0.35f, v));
            return Times(c, 0.92f + 0.16f * patch);
        }
        return new KitPainting(name, 1024, 512, At);
    }
}
