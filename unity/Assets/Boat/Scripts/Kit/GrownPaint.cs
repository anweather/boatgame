using System;
using UnityEngine;

// What is grown, laid and woven in the towns on living things, as paintings (docs/design/studies/city-from-ground/painted/): the gills under a great cap, long and short by turns, pale at their lips and black between; soft tuff cut in courses; the scales on a house of the giant's back, each row lying over the foot of the next, with its pale rim and the shadow it throws; dried weed woven two strands over and two under; and the great ropes, three strands laid round each other with their yarns, the weed and salt in their lays.
public static class GrownPaint
{
    public const int Gills = 96, GillsWide = 1024, TuffRows = 9, ScalesAcross = 16, ScaleRows = 8, WeaveAcross = 32, WeaveUp = 16, Strands = 3, Lays = 6;
    public const float TuffAcross = 10.24f, TuffHigh = 2.34f, GillsReach = 0.49f, RopeLong = 6f, ScaleLong = 1.55f, Strand = 0.17f;

    public static readonly KitLaying Cut = new(TuffAcross, TuffHigh, 24);

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static Color Of(string look) => KitPaintings.Seen(look);

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static float Weave(float x, float y, int around, int up, int salt) => HullPaint.Woven(x * around, y * up, around, up, salt);

    static int Wrapped(int k, int n) => (k % n + n) % n;

    public static Vector2 UnderCap(float angle, float share) => new(0.5f + GillsReach * share * Mathf.Cos(angle), 0.5f + GillsReach * share * Mathf.Sin(angle));

    public static KitPainting Gilled(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.CapGill), Of(CityLooks.CapFoot), Of(CityLooks.CapRim) });
        Color At(float across, float up)
        {
            var t = tones.Value;
            float u = Mathf.Repeat(Mathf.Atan2(up - 0.5f, across - 0.5f) / (2f * Mathf.PI), 1f), v = Mathf.Min(1f, new Vector2(across - 0.5f, up - 0.5f).magnitude / GillsReach);
            float x = u * Gills + 0.24f * (Weave(u, v, Gills / 2, 3, 9801) - 0.5f);
            int k = Mathf.FloorToInt(x), own = Wrapped(k, Gills);
            float from = own % 4 == 0 ? -0.1f : own % 2 == 0 ? 0.16f + 0.12f * U(own, 1, 9802) : own % 4 == 1 ? 0.38f + 0.14f * U(own, 1, 9802) : 0.58f + 0.14f * U(own, 1, 9802);
            float f = x - k, off = Mathf.Abs(f - 0.5f), there = Ease(from, from + 0.1f, v), wide = 0.3f + 0.08f * there;
            float fine = Weave(u, v, Gills * 8, 14, 9803), patch = Weave(u, v, 13, 7, 9804);
            float blade = Ease(wide + 0.08f, wide - 0.14f, off) * there, lip = Ease(0.16f, 0.03f, off) * there;
            var deep = Times(t[0], 0.34f + 0.12f * patch + 0.12f * v);
            var c = Color.Lerp(deep, Times(t[0], (0.74f + 0.2f * fine) * (0.86f + 0.24f * U(own, 2, 9802))), blade);
            c = Color.Lerp(c, Times(own % 3 == 0 ? t[1] : t[2], 0.8f + 0.14f * fine), 0.34f * lip);
            return Times(c, 1f - 0.4f * Ease(0.16f, 0f, v) - 0.3f * Ease(0.8f, 1f, v));
        }
        return new KitPainting(name, GillsWide, GillsWide, At, like: CityLooks.CapGill);
    }

    public const float CrownWide = 9.6f, CrownDeep = 4.8f, CrownCell = 0.4f;

    public static KitPainting Crowned(string name, float inFlower, int salt, string like = null)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.Flame), Of(CityLooks.FlameDeep), Of(CityLooks.FlameGold), Of(CityLooks.LeafLight), Of(CityLooks.Leaf), Of(CityLooks.LeafDeep) });
        int across = Mathf.RoundToInt(CrownWide / CrownCell), up = Mathf.RoundToInt(CrownDeep / CrownCell);
        Color At(float u, float v)
        {
            float x = u * across, y = v * up, over = -1f;
            var c = Times(tones.Value[5], 0.4f);
            for (int i = (int)x - 1; i <= (int)x + 1; i++)
                for (int j = (int)y - 1; j <= (int)y + 1; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        int own = Wrapped(i, across) + across * Wrapped(j, up) + across * up * k;
                        float lies = U(own, 1, salt), turn = 6.283f * U(own, 2, salt), dx = x - i - U(own, 3, salt), dy = y - j - U(own, 4, salt);
                        float along = Mathf.Abs(dx * Mathf.Cos(turn) + dy * Mathf.Sin(turn)), beside = Mathf.Abs(dy * Mathf.Cos(turn) - dx * Mathf.Sin(turn)), off = along / 0.78f + beside / 0.52f;
                        if (off > 1f || lies < over) continue;
                        over = lies;
                        float pick = U(own, 6, salt);
                        var t = U(own, 5, salt) < inFlower ? tones.Value[pick < 0.58f ? 0 : pick < 0.86f ? 1 : 2] : tones.Value[pick < 0.5f ? 3 : pick < 0.88f ? 4 : 5];
                        c = Times(t, (0.55f + 0.5f * lies) * (1f - 0.2f * Ease(0.12f, 0f, beside)));
                    }
            return c;
        }
        return new KitPainting(name, 1024, 512, At, KitPainting.MetredTo, like: like);
    }

    public static KitPainting Tuff(string name)
    {
        string soft = CityLooks.In("fungus", "tuff");
        var tones = new Lazy<Color[]>(() => new[] { Of(soft), Of(soft + KitMesh.Worn), Of(soft), Times(Of(CityLooks.In("fungus", "lilac")), 0.98f), Of(soft) });
        var deep = new Lazy<Color>(() => Times(Of(soft + KitMesh.Worn), 0.32f));
        return new KitPainting(name, 2048, 512, (u, v) =>
        {
            var c = RockPaint.Coursed(u, v, tones.Value, deep.Value, TuffRows, 16, TuffHigh, TuffAcross, 9811);
            float pit = Weave(u, v, 420, 100, 9812), pore = Weave(u, v, 170, 41, 9813);
            return Times(c, 1f - 0.3f * Ease(0.84f, 0.93f, pit) * Ease(0.4f, 0.7f, pore));
        }, laying: Cut, like: soft);
    }

    public static KitPainting Scaled(string name)
    {
        string scale = CityLooks.In("giant", "scale");
        var tones = new Lazy<Color[]>(() => new[] { Of(scale), Of(scale + KitMesh.Worn), Of(CityLooks.OldScale), Of(CityLooks.ScaleEdge), Of(CityLooks.HideDark), Of(CityLooks.ScaleInner) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float y = v * ScaleRows, x = u * ScalesAcross;
            int row = Mathf.FloorToInt(y);
            for (int back = 1; back >= 0; back--)
            {
                int r = row - back, rr = Wrapped(r, ScaleRows);
                float over = x - (rr % 2 == 0 ? 0f : 0.5f);
                int k = Mathf.FloorToInt(over), own = Wrapped(k, ScalesAcross);
                float b = (y - r + 0.08f * (U(rr, own, 9821) - 0.5f)) / ScaleLong, a = 2f * (over - k) - 1f;
                if (back == 1 && b >= 1f) continue;
                float narrow = b < 0.45f ? 1.02f : 1.02f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((b - 0.45f) / 0.56f, 2.4f))), in_ = narrow - Mathf.Abs(a);
                if (back == 1 && in_ <= 0f) continue;
                float roll = U(rr, own, 9822), fine = Weave(u, v, 260, 130, 9823), patch = Weave(u, v, 50, 26, 9824);
                float ring = 0.5f + 0.5f * Mathf.Sin(46f * Mathf.Sqrt(a * a * 0.3f + (b - 0.05f) * (b - 0.05f)) + 3f * roll), ray = Mathf.Abs(a) / Mathf.Max(0.1f, b);
                var c = Times(roll < 0.07f ? t[2] : roll < 0.24f ? t[1] : t[0], (0.84f + 0.26f * U(rr, own, 9825)) * (0.88f + 0.1f * ring + 0.1f * fine + 0.1f * patch));
                c = Times(c, (1f + 0.22f * Ease(0.12f, 0.02f, Mathf.Abs(a))) * (0.62f + 0.46f * Ease(0.3f, 0.8f, b)) * (1f - 0.12f * Mathf.Abs(a)));
                float edge = Mathf.Min(in_ * 0.8f, (1f - b) * 1.7f);
                if (back == 1)
                {
                    c = Color.Lerp(c, Times(roll < 0.07f ? t[4] : t[3], 0.94f + 0.12f * fine), 0.85f * Ease(0.13f, 0.05f, edge));
                    return Color.Lerp(c, t[5], 0.7f * Ease(0.035f, 0.012f, edge));
                }
                float ahead = 9f;
                for (int side = -1; side <= 1; side++)
                {
                    int rb = Wrapped(r - 1, ScaleRows);
                    float o2 = x - (rb % 2 == 0 ? 0f : 0.5f), a2 = 2f * (o2 - Mathf.Floor(o2) - side) - 1f, b2 = (y - r + 1f) / ScaleLong;
                    float tip = 0.45f + 0.56f * Mathf.Pow(Mathf.Max(0f, 1f - a2 * a2), 1f / 2.4f);
                    if (Mathf.Abs(a2) < 1f) ahead = Mathf.Min(ahead, b2 - tip);
                }
                return Times(c, 1f - 0.66f * Ease(0.16f, 0f, ahead));
            }
            return t[0];
        }
        return new KitPainting(name, 2048, 1024, At, KitPainting.MetredTo);
    }

    public static KitPainting Woven(string name, string one, string two, string dark)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(one), Of(two), Times(Of(dark), 0.62f) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = u * WeaveAcross, y = v * WeaveUp;
            int i = (int)x, j = Mathf.Min((int)y, WeaveUp - 1);
            bool level = (i + j) % 2 == 0;
            float a = level ? y - j : x - i, b = level ? x - i : y - j;
            float fibre = level ? Weave(u, v, WeaveAcross * 3, WeaveUp * 9, 9831) : Weave(u, v, WeaveAcross * 9, WeaveUp * 3, 9832), frond = Mathf.Abs(a - 0.5f - 0.1f * (fibre - 0.5f));
            var c = Times(level ? t[0] : t[1], (0.92f + 0.16f * U(level ? j : i, level ? i / 4 : j / 4, 9833)) * (0.88f + 0.2f * fibre));
            c = Times(c, (0.8f + 0.26f * Mathf.Sin(Mathf.PI * b)) * (1f + 0.1f * Ease(0.09f, 0.02f, frond)));
            return Color.Lerp(c, t[2], 0.7f * Ease(0.1f, 0.03f, Mathf.Min(a, 1f - a)));
        }
        return new KitPainting(name, 1024, 512, At, KitPainting.MetredTo);
    }

    public static KitPainting Laid(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.GreatRope), Of(CityLooks.RopeLay), Of(CityLooks.OldWeed), Of(CityLooks.In("giant", "barnacle")) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = v * Strands + u * Lays;
            int own = Wrapped(Mathf.FloorToInt(x), Strands);
            float f = x - Mathf.Floor(x), off = Mathf.Min(f, 1f - f), round = Mathf.Sin(Mathf.PI * f);
            float yarn = Mathf.Repeat(v * 27f - u * 54f + 1.6f * f, 1f), fine = Weave(u, v, 300, 60, 9841), patch = Weave(u, v, 23, 5, 9842), weed = Weave(u, v, 60, 9, 9843);
            var c = Times(t[0], (0.88f + 0.12f * own / Strands) * (0.52f + 0.56f * round) * (0.76f + 0.3f * Mathf.Sin(Mathf.PI * yarn)) * (0.88f + 0.22f * fine) * (0.9f + 0.2f * patch));
            c = Color.Lerp(c, Times(t[1], 0.55f + 0.4f * fine), Ease(0.16f, 0.05f, off));
            c = Color.Lerp(c, Times(t[2], 0.6f + 0.6f * fine), 0.8f * Ease(0.24f, 0.08f, off) * Ease(0.56f, 0.7f, weed));
            c = Color.Lerp(c, Times(t[3], 0.8f + 0.3f * fine), 0.8f * Ease(0.83f, 0.9f, Weave(u, v, 220, 44, 9844)) * Ease(0.55f, 0.75f, patch));
            return Times(c, 1f - 0.62f * Ease(0.055f, 0.012f, off));
        }
        return new KitPainting(name, 1024, 256, At, KitPainting.MetredTo);
    }
}
