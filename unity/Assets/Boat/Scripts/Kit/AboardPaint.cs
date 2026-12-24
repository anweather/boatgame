using System;
using UnityEngine;

// What the crew's raft is made of, as paintings (#1709), and where on each a point of her lies: a line laid of three strands that turn about each other, so many turns to its painting; wood in the round (a log gone dark, the same wet, a peeled pole), its grain, checks and knots along the painting's lower part and its sawn ends with their rings over them; the roof's dry leaves, side by side, each with its rib, veins and browned edge; and a fish split and dried, its back in the middle and its thin edges out.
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
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.DryLeaf), Of(CityLooks.HomeStraw), Of(CityLooks.HomeGrey), Of(CityLooks.OldThatch) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = u * LeafKinds;
            int k = Mathf.Min((int)x, LeafKinds - 1);
            float f = 2f * (x - k) - 1f, off = Mathf.Abs(f), veins = Weave(u, v, LeafKinds * 18, 6, 9891), long_ = Weave(u, v, LeafKinds * 5, 3, 9892), spots = Weave(u, v, LeafKinds * 7, 40, 9893), blotch = Weave(u, v, LeafKinds * 2, 9, 9894);
            var c = Color.Lerp(t[k % 3], t[(k + 1) % 3], 0.5f * U(k, 1, 9895));
            c = Times(c, (0.78f + 0.3f * U(k, 2, 9895)) * (0.6f + 0.4f * veins + 0.24f * long_));
            c = Color.Lerp(c, Times(t[3], 0.7f), 0.75f * Mathf.Max(Ease(0.62f, 0.95f, off + 0.4f * (blotch - 0.5f)), Ease(0.62f, 0.8f, spots) * Ease(0.4f, 0.6f, blotch)));
            c = Color.Lerp(c, Times(t[1], 1.05f), 0.6f * Ease(0.1f, 0.03f, off));
            c = Times(c, 1f - 0.4f * Ease(0.12f, 0.2f, off) * Ease(0.3f, 0.2f, off));
            return Times(c, (0.72f + 0.28f * Ease(0f, 0.3f, v)) * (1f - 0.35f * Ease(0.75f, 1f, v)));
        }
        return new KitPainting(name, 512, 256, At);
    }

    public static Vector2 OnLeaf(int key, float across, float along) => new(((int)(U(key, 1, 9896) * LeafKinds) % LeafKinds + 0.5f + 0.47f * across) / LeafKinds, along);

    public static KitPainting Fish(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.Stockfish), Of(CityLooks.OldRope), Of(CityLooks.OldLog), Of(CityLooks.WhiteBoard) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float off = Mathf.Abs(2f * u - 1f), side = u < 0.5f ? -1f : 1f;
            float fibre = Weave(u, v + 0.35f * off, 26, 70, 9901), fine = Weave(u, v, 90, 120, 9902), blotch = Weave(u, v, 5, 7, 9903), rib = Mathf.Repeat((v + 0.3f * off) * 26f, 1f);
            var c = Color.Lerp(t[0], t[1], 0.1f + 0.4f * blotch);
            c = Times(c, 0.84f + 0.28f * fibre + 0.24f * fine);
            c = Times(c, 1f - 0.3f * Ease(0.3f, 0.05f, Mathf.Min(rib, 1f - rib)) * Ease(0.75f, 0.35f, off) * Ease(0.08f, 0.2f, v) * Ease(0.85f, 0.6f, v));
            c = Color.Lerp(c, Times(t[3], 0.62f), 0.5f * Ease(0.07f, 0.025f, off) * (0.6f + 0.4f * Mathf.Sin(v * 230f)) * Ease(0.9f, 0.75f, v));
            c = Color.Lerp(c, Times(t[2], 0.8f + 0.3f * fine), 0.6f * Ease(0.7f + 0.2f * (blotch - 0.5f), 0.96f, off));
            c = Color.Lerp(c, Times(t[2], 0.8f + 0.3f * fibre), 0.6f * Mathf.Max(Ease(0.1f, 0.03f, v), Ease(0.84f, 0.92f, v)));
            return c;
        }
        return new KitPainting(name, 256, 512, At);
    }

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

    public static KitPainting Sack(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.DeckMat), Of(CityLooks.TanSail), Of(CityLooks.OldLog) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float warp = 0.5f + 0.5f * Mathf.Sin(u * 2f * Mathf.PI * 96f), weft = 0.5f + 0.5f * Mathf.Sin(v * 2f * Mathf.PI * 40f), slub = Weave(u, v, 96, 12, 9931), patch = Weave(u, v, 5, 4, 9932), fold = Weave(u + 0.04f * Mathf.Sin(v * 9f), v, 17, 2, 9933);
            var c = Color.Lerp(t[0], t[1], 0.3f * Ease(0.4f, 0.8f, patch));
            c = Times(c, (1.1f + 0.05f * warp + 0.05f * weft) * (0.9f + 0.26f * slub));
            c = Times(c, 1f - (0.18f + 0.45f * Ease(0.45f, 0.85f, v)) * Ease(0.45f, 0.8f, fold));
            return Color.Lerp(c, Times(t[2], 1.1f), 0.5f * Ease(0.16f, 0f, v + 0.12f * (patch - 0.5f)));
        }
        return new KitPainting(name, 512, 256, At);
    }
}
