using System.Collections.Generic;
using UnityEngine;

// The chart's bare bark cloth and the sea washed over it (H10): the cloth's fibres, shade and edge, kept for the sheet's size and look until another is asked for, the wobble that roughens a wash's edge, and the sea known as a pale wash with wave marks fading into a soft fog at its edge.
internal static class ChartCloth
{
    sealed class Kept
    {
        public int wide, high;
        public float r, g, b, fibre;
        public float[] pixels;

        public bool Suits(ChartCanvas cv) => wide == cv.w && high == cv.h && r == cv.look.clothR && g == cv.look.clothG && b == cv.look.clothB && fibre == cv.look.fibre;
    }

    static readonly object keeping = new();
    static Kept cloth, wobbled;

    public static void Cloth(ChartCanvas cv)
    {
        Kept now;
        lock (keeping)
        {
            if (cloth == null || !cloth.Suits(cv)) cloth = new Kept { wide = cv.w, high = cv.h, r = cv.look.clothR, g = cv.look.clothG, b = cv.look.clothB, fibre = cv.look.fibre, pixels = ClothOf(cv.w, cv.h, cv.look) };
            now = cloth;
        }
        System.Array.Copy(now.pixels, cv.c, now.pixels.Length);
    }

    static float[] ClothOf(int w, int h, ChartLook look)
    {
        var c = new float[w * h * 3];
        LowWork.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                float n = ChartDrawing.Noise(x * 0.012f, y * 0.012f) + 0.5f * ChartDrawing.Noise(x * 0.05f + 31f, y * 0.05f);
                float fibre = ChartDrawing.Noise(x * 0.004f + 7f, y * 0.3f) + 0.5f * ChartDrawing.Noise(x * 0.01f, y * 0.9f + 3f);
                float shade = 1f + 0.07f * n + look.fibre * fibre + 0.035f * (ChartDrawing.Grain(x, y) - 0.5f);
                if ((x + Mathf.RoundToInt(6f * ChartDrawing.Noise(y * 0.01f, x * 0.001f))) % 13 == 0) shade -= 0.025f;
                float edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                shade *= 0.86f + 0.14f * Mathf.Clamp01(edge / 70f);
                int k = (y * w + x) * 3;
                c[k] = look.clothR * shade;
                c[k + 1] = look.clothG * shade;
                c[k + 2] = look.clothB * shade;
            }
        });
        return c;
    }

    static float[] Wobble(int w, int h)
    {
        lock (keeping)
        {
            if (wobbled != null && wobbled.wide == w && wobbled.high == h) return wobbled.pixels;
            var o = new float[w * h];
            LowWork.For(0, h, y =>
            {
                for (int x = 0; x < w; x++) o[y * w + x] = ChartDrawing.Noise(x * 0.02f + 11f, y * 0.02f) + 0.5f * ChartDrawing.Noise(x * 0.06f, y * 0.06f + 5f);
            });
            wobbled = new Kept { wide = w, high = h, pixels = o };
            return o;
        }
    }

    static bool SeaAt(Chart chart, int i, int j)
    {
        if (chart.whole) return j * chart.settings.seaCell >= World.South && (j + 1) * chart.settings.seaCell <= World.North;
        if (chart.sea.Contains(Chart.CellKey(i, j))) return true;
        if (!chart.span.joined) return false;
        int around = Mathf.RoundToInt(World.Around / chart.settings.seaCell);
        return chart.sea.Contains(Chart.CellKey(i + around, j)) || chart.sea.Contains(Chart.CellKey(i - around, j));
    }

    public static float[] SeaKnown(Chart chart, ChartCanvas cv, float mpp, System.Func<float, float> WX, System.Func<float, float> WY)
    {
        float cell = chart.settings.seaCell;
        int sub = Mathf.Clamp(Mathf.CeilToInt(mpp / cell), 1, 4);
        var known = ChartRoom.Sized(ref cv.room.known, cv.w * cv.h);
        LowWork.For(0, cv.h, y =>
        {
            for (int x = 0; x < cv.w; x++)
            {
                float sum = 0f;
                for (int sy = 0; sy < sub; sy++)
                    for (int sx = 0; sx < sub; sx++)
                    {
                        float wx = WX(x - 0.5f + (sx + 0.5f) / sub), wy = WY(y - 0.5f + (sy + 0.5f) / sub);
                        if (chart.span.joined) wx = World.Wrap(wx);
                        float fx = wx / cell - 0.5f, fy = wy / cell - 0.5f;
                        int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fy);
                        float tx = fx - i, ty = fy - j;
                        float a = SeaAt(chart, i, j) ? 1f : 0f, b = SeaAt(chart, i + 1, j) ? 1f : 0f, c = SeaAt(chart, i, j + 1) ? 1f : 0f, d = SeaAt(chart, i + 1, j + 1) ? 1f : 0f;
                        sum += Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
                    }
                known[y * cv.w + x] = sum / (sub * sub);
            }
        });
        int radius = Mathf.Max(4, cv.w / 90);
        var between = ChartRoom.Sized(ref cv.room.between, known.Length);
        Blur(known, between, cv.w, cv.h, radius);
        Blur(known, between, cv.w, cv.h, radius);
        var wobble = Wobble(cv.w, cv.h);
        for (int y = 0; y < cv.h; y++)
            for (int x = 0; x < cv.w; x++)
            {
                int k = y * cv.w + x;
                float v = known[k] + cv.look.wobble * wobble[k];
                v = Mathf.Clamp01((v - 0.2f) / 0.6f);
                known[k] = v * v * (3f - 2f * v);
            }
        return known;
    }

    static void Blur(float[] v, float[] tmp, int w, int h, int r)
    {
        for (int y = 0; y < h; y++)
        {
            float sum = 0f;
            int count = 0;
            for (int x = -r; x < w + r; x++)
            {
                int add = x + r, drop = x - r - 1;
                if (add < w)
                {
                    sum += v[y * w + add];
                    count++;
                }
                if (drop >= 0)
                {
                    sum -= v[y * w + drop];
                    count--;
                }
                if (x >= 0 && x < w) tmp[y * w + x] = sum / Mathf.Max(count, 1);
            }
        }
        for (int x = 0; x < w; x++)
        {
            float sum = 0f;
            int count = 0;
            for (int y = -r; y < h + r; y++)
            {
                int add = y + r, drop = y - r - 1;
                if (add < h)
                {
                    sum += tmp[add * w + x];
                    count++;
                }
                if (drop >= 0)
                {
                    sum -= tmp[drop * w + x];
                    count--;
                }
                if (y >= 0 && y < h) v[y * w + x] = sum / Mathf.Max(count, 1);
            }
        }
    }

    public static void Sea(ChartCanvas cv, float[] known)
    {
        var look = cv.look;
        for (int y = 0; y < cv.h; y++)
            for (int x = 0; x < cv.w; x++)
            {
                float s = known[y * cv.w + x];
                if (s <= 0f) continue;
                cv.Blend(x, y, look.seaR, look.seaG, look.seaB, look.seaWash * s);
                float fog = 4f * s * (1f - s) * (0.55f + 0.9f * (ChartDrawing.Noise(x * 0.015f + 40f, y * 0.015f) + 0.5f));
                cv.Blend(x, y, look.fogR, look.fogG, look.fogB, look.fogWash * Mathf.Clamp01(fog));
                if (s > 0.55f)
                {
                    float wave = (y + 2.5f * Mathf.Sin(x * 0.09f + 3f * ChartDrawing.Noise(x * 0.01f, y * 0.01f))) / 9f;
                    float f = wave - Mathf.Floor(wave);
                    if (f < 0.11f && ChartDrawing.Noise(x * 0.05f, y * 0.5f) > -0.05f) cv.Ink(x, y, 0.16f * (s - 0.55f) / 0.45f);
                }
            }
    }
}
