// The second land batch's shared pieces (T162: #1300, #1301, #1316, #1476, #1485): the high islands each experiment looks at, a trial ground's grounds and landings, the outline seen from far off the sea with the earth's curve, a view from an eye, cross-sections drawn as lines, and lines and text marks on pictures.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Land2
{
    public const float EarthRadius = 6371000f, Refraction = 0.13f, EyeHigh = 2f;

    public static List<IslandShape> High(Func<IslandRecipe, bool> wanted, int count, int from = 1)
    {
        var found = new List<IslandShape>();
        var biomes = Biomes.All.ToArray();
        for (int seed = from; found.Count < count && seed < from + 20000; seed++)
        {
            var b = biomes[seed % biomes.Length];
            var r = IslandRecipe.Of(b, 13000 + seed * 7919);
            if (!wanted(r)) continue;
            var shape = IslandMaker.Fitted(r, out int tries);
            if (tries > 1) continue;
            found.Add(shape);
        }
        return found;
    }

    public static float Slope(Func<Vector2, float> height, Vector2 p, float step = 2f)
    {
        float gx = height(p + new Vector2(step, 0f)) - height(p - new Vector2(step, 0f));
        float gz = height(p + new Vector2(0f, step)) - height(p - new Vector2(0f, step));
        return Mathf.Sqrt(gx * gx + gz * gz) / (2f * step);
    }

    public static Func<Vector2, IslandGround> Grounds(IslandShape shape, Func<Vector2, float> height, Func<Vector2, float> beach)
    {
        return p =>
        {
            float h = height(p);
            if (h < 0f)
            {
                float inland = shape.Inland(p, out _);
                if (inland <= 0f && shape.ReefAt(p, inland) > 0.5f) return IslandGround.Reef;
                return h > -4f ? IslandGround.Shallows : IslandGround.Deep;
            }
            return shape.LandAt(p, h, Slope(height, p), beach(p));
        };
    }

    public static float Drop(float d) => d * d / (2f * EarthRadius) * (1f - Refraction);

    public static float[] Outline(Func<Vector2, float> height, float reach, Vector2 eye, int samples, out float left, out float right)
    {
        var toMiddle = -eye.normalized;
        float dist = eye.magnitude;
        float half = Mathf.Atan2(reach * 1.1f, dist);
        left = -half;
        right = half;
        var angles = new float[samples];
        for (int s = 0; s < samples; s++)
        {
            float a = Mathf.Lerp(-half, half, (s + 0.5f) / samples);
            float c = Mathf.Cos(a), sn = Mathf.Sin(a);
            var dir = new Vector2(toMiddle.x * c - toMiddle.y * sn, toMiddle.x * sn + toMiddle.y * c);
            float best = -1f;
            for (float d = Mathf.Max(dist - reach * 1.2f, 10f); d < dist + reach * 1.2f; d += 4f)
            {
                var p = eye + dir * d;
                if (p.sqrMagnitude > reach * reach * 1.21f) continue;
                float h = height(p);
                if (h <= 0f) continue;
                float e = (h - EyeHigh - Drop(d)) / d;
                if (e > best) best = e;
            }
            angles[s] = best <= -1f ? float.NaN : Mathf.Atan(best);
        }
        return angles;
    }

    public static Picture Silhouette(float[] angles, float spanRadians, float scale, int w, int h, Color ink)
    {
        var pic = Blank(w, h, new Color(0.86f, 0.91f, 0.96f));
        int sea = (int)(h * 0.8f);
        for (int x = 0; x < w; x++)
            for (int y = sea; y < h; y++) pic.Set(x, y, 0.35f, 0.5f, 0.65f);
        float pxPerRad = w / spanRadians * scale;
        for (int s = 0; s < angles.Length; s++)
        {
            if (float.IsNaN(angles[s])) continue;
            int x0 = (int)(w * 0.5f + (s - angles.Length * 0.5f) / angles.Length * spanRadians * pxPerRad);
            int x1 = (int)(w * 0.5f + (s + 1 - angles.Length * 0.5f) / angles.Length * spanRadians * pxPerRad);
            int top = (int)(sea - angles[s] * pxPerRad);
            for (int x = Mathf.Max(x0, 0); x <= Mathf.Min(x1, w - 1); x++)
                for (int y = Mathf.Max(top, 0); y < sea; y++) pic.Set(x, y, ink.r, ink.g, ink.b);
        }
        return pic;
    }

    public static Picture Blank(int w, int h, Color c)
    {
        var pic = new Picture(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) pic.Set(x, y, c.r, c.g, c.b);
        return pic;
    }

    public static Picture View(Func<Vector2, float> height, Vector2 eyeAt, float eyeHigh, Vector2 look, float down, int w, int hh, float fov, float far, float peak)
    {
        var pic = new Picture(w, hh);
        look = look.normalized;
        var side = new Vector2(look.y, -look.x);
        float tilt = Mathf.Tan(down * Mathf.Deg2Rad);
        for (int px = 0; px < w; px++)
        {
            var dir = (look + side * ((px - w * 0.5f) / w * fov)).normalized;
            float stretch = 1f / Vector2.Dot(dir, look);
            int top = hh;
            for (float d = 2f; d < far; d *= 1.006f)
            {
                var p = eyeAt + dir * d;
                float g = height(p);
                float v = Mathf.Max(g, 0f) - Drop(d);
                int sy = (int)(hh * 0.5f - ((v - eyeHigh) / (d / stretch) + tilt) * w / fov);
                if (sy >= top) continue;
                Color c = g <= 0f ? new Color(0.2f, 0.35f, 0.5f) : Relief.Tint(g, peak);
                float s = 1f;
                if (g > 0f)
                {
                    float gx = height(p + new Vector2(1.5f, 0f)) - height(p - new Vector2(1.5f, 0f)), gy = height(p + new Vector2(0f, 1.5f)) - height(p - new Vector2(0f, 1.5f));
                    var n = new Vector3(-gx / 3f, 1f, -gy / 3f).normalized;
                    s = Mathf.Clamp01(0.3f + 0.85f * Vector3.Dot(n, new Vector3(-0.5f, 0.75f, 0.45f).normalized));
                    if (n.y < 0.45f) c = Color.Lerp(c, new Color(0.45f, 0.4f, 0.38f), 0.7f);
                }
                float fog = Mathf.Clamp01(d / far);
                for (int y = Mathf.Max(sy, 0); y < top; y++) pic.Set(px, y, Mathf.Lerp(c.r * s, 0.8f, fog), Mathf.Lerp(c.g * s, 0.86f, fog), Mathf.Lerp(c.b * s, 0.92f, fog));
                top = Mathf.Max(sy, 0);
                if (top == 0) break;
            }
            for (int y = 0; y < top; y++) pic.Set(px, y, 0.72f, 0.83f, 0.95f);
        }
        return pic;
    }

    public static void Line(Picture pic, float x0, float y0, float x1, float y1, Color c, int thick = 1)
    {
        int steps = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0))) + 1;
        for (int k = 0; k <= steps; k++)
        {
            float t = k / (float)steps;
            int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t)), y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
            for (int dy = -thick / 2; dy <= thick / 2; dy++)
                for (int dx = -thick / 2; dx <= thick / 2; dx++)
                {
                    int xx = x + dx, yy = y + dy;
                    if (xx >= 0 && yy >= 0 && xx < pic.width && yy < pic.height) pic.Set(xx, yy, c.r, c.g, c.b);
                }
        }
    }

    public static Picture Sections(IList<(float[] across, float[] heights, Color ink)> curves, float half, float low, float high, int w, int h)
    {
        var pic = Blank(w, h, Color.white);
        float X(float a) => (a + half) / (2f * half) * (w - 1);
        float Y(float v) => (h - 1) - (v - low) / (high - low) * (h - 1);
        for (float g = Mathf.Ceil(low / 5f) * 5f; g <= high; g += 5f) Line(pic, 0, Y(g), w - 1, Y(g), g == 0f ? new Color(0.4f, 0.55f, 0.8f) : new Color(0.9f, 0.9f, 0.9f));
        foreach (var (across, heights, ink) in curves)
            for (int k = 1; k < across.Length; k++) Line(pic, X(across[k - 1]), Y(heights[k - 1]), X(across[k]), Y(heights[k]), ink, 2);
        return pic;
    }

    public static (int x, int y) OnPlan(Relief r, Vector2 p, int size) => ((int)((p.x - r.origin.x) / r.metres / Mathf.Max(r.width, r.height) * size), size - 1 - (int)((p.y - r.origin.y) / r.metres / Mathf.Max(r.width, r.height) * size));
    public static Func<Vector2, float> Sampler(Relief r) => p =>
    {
        float fx = (p.x - r.origin.x) / r.metres, fy = (p.y - r.origin.y) / r.metres;
        if (fx < 0f || fy < 0f || fx >= r.width - 1 || fy >= r.height - 1) return -50f;
        int x = (int)fx, y = (int)fy;
        float tx = fx - x, ty = fy - y;
        return Mathf.Lerp(Mathf.Lerp(r[x, y], r[x + 1, y], tx), Mathf.Lerp(r[x, y + 1], r[x + 1, y + 1], tx), ty);
    };

    public static Vector2 LatLon(Relief r, float south, float north, float west, float east, float lat, float lon) => new Vector2((lon - west) / (east - west) * r.width * r.metres, (lat - south) / (north - south) * r.height * r.metres);
}
