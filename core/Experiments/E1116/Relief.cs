// The experiments' shared pictures of land (T162): a height grid from any height function or from a real island's heights, drawn as shaded relief from above or a slant view from off the shore, its roughness by slope and its sheets of pictures side by side.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

public sealed class Relief
{
    public readonly int width, height;
    public readonly float metres;
    public readonly float[] h;
    public float peak;
    public Color[] paint;
    public Vector2 origin;

    public Relief(int width, int height, float metres)
    {
        this.width = width;
        this.height = height;
        this.metres = metres;
        h = new float[width * height];
    }

    public float this[int x, int y]
    {
        get => h[Mathf.Clamp(y, 0, height - 1) * width + Mathf.Clamp(x, 0, width - 1)];
        set => h[y * width + x] = value;
    }

    public Vector2 At(int x, int y) => origin + new Vector2(x * metres, y * metres);

    public static Relief Of(Func<Vector2, float> height, float reach, float metres)
    {
        int n = Mathf.CeilToInt(2f * reach / metres) + 1;
        var r = new Relief(n, n, metres) { origin = new Vector2(-reach, -reach) };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++) r[x, y] = height(r.At(x, y));
        r.Peaked();
        return r;
    }

    public void Peaked()
    {
        peak = 0f;
        foreach (var v in h) peak = Mathf.Max(peak, v);
    }

    public static Relief Real(string folder, string name)
    {
        var meta = File.ReadAllText(Path.Combine(folder, name + ".txt")).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int w = int.Parse(meta[0]), hh = int.Parse(meta[1]);
        var r = new Relief(w, hh, float.Parse(meta[2], System.Globalization.CultureInfo.InvariantCulture));
        var bytes = File.ReadAllBytes(Path.Combine(folder, name + ".f32"));
        for (int k = 0; k < w * hh; k++) r.h[hh * w - w * (k / w + 1) + k % w] = BitConverter.ToSingle(bytes, k * 4);
        r.Peaked();
        return r;
    }

    public Relief Crop(int x0, int y0, int w, int hh)
    {
        var r = new Relief(w, hh, metres) { origin = origin + new Vector2(x0 * metres, y0 * metres) };
        for (int y = 0; y < hh; y++)
            for (int x = 0; x < w; x++) r[x, y] = this[x0 + x, y0 + y];
        r.Peaked();
        return r;
    }

    public Vector2 Gradient(int x, int y) => new Vector2(this[x + 1, y] - this[x - 1, y], this[x, y + 1] - this[x, y - 1]) / (2f * metres);

    public float Shade(int x, int y, float exaggerate = 1f)
    {
        var g = Gradient(x, y) * exaggerate;
        var n = new Vector3(-g.x, 1f, -g.y).normalized;
        var sun = new Vector3(-0.5f, 0.75f, 0.45f).normalized;
        return Mathf.Clamp01(Vector3.Dot(n, sun));
    }

    Color? Painted(int x, int y) => paint != null && paint[y * width + x].a > 0f ? paint[y * width + x] : null;

    public static Color Tint(float v, float peak)
    {
        if (v <= 0f) return Color.Lerp(new Color(0.55f, 0.75f, 0.85f), new Color(0.1f, 0.25f, 0.45f), Mathf.Clamp01(-v / 30f));
        float f = Mathf.Clamp01(v / Mathf.Max(peak, 1f));
        return f < 0.5f ? Color.Lerp(new Color(0.55f, 0.7f, 0.4f), new Color(0.75f, 0.68f, 0.45f), f * 2f) : Color.Lerp(new Color(0.75f, 0.68f, 0.45f), new Color(0.85f, 0.83f, 0.8f), f * 2f - 1f);
    }

    public Picture Hillshade(int size, float exaggerate = 1f)
    {
        var pic = new Picture(size, size);
        float span = Mathf.Max(width, height);
        for (int py = 0; py < size; py++)
            for (int px = 0; px < size; px++)
            {
                int x = (int)((px + 0.5f) / size * span), y = (int)((size - 1 - py + 0.5f) / size * span);
                if (x >= width || y >= height)
                {
                    pic.Set(px, py, 1f, 1f, 1f);
                    continue;
                }
                float v = this[x, y];
                var c = Painted(x, y) ?? Tint(v, peak);
                float s = v > 0f ? 0.25f + 0.85f * Shade(x, y, exaggerate) : 1f;
                pic.Set(px, py, c.r * s, c.g * s, c.b * s);
            }
        return pic;
    }

    public Picture Slant(int w, int hh, float fromBearing, float down)
    {
        var pic = new Picture(w, hh);
        for (int k = 0; k < pic.rgb.Length; k += 3)
        {
            pic.rgb[k] = 200;
            pic.rgb[k + 1] = 220;
            pic.rgb[k + 2] = 235;
        }
        float span = Mathf.Max(width, height) * metres;
        var middle = origin + new Vector2(width, height) * metres * 0.5f;
        var toEye = IslandShape.Compass(fromBearing);
        var side = new Vector2(toEye.y, -toEye.x);
        float scale = w / span, tilt = Mathf.Sin(down * Mathf.Deg2Rad), lift = Mathf.Cos(down * Mathf.Deg2Rad);
        var top = new int[w];
        for (int k = 0; k < w; k++) top[k] = hh;
        int along = Mathf.CeilToInt(span * 1.42f / metres);
        for (int a = 0; a < along; a++)
        {
            float d = span * 0.71f - a * metres;
            for (int px = 0; px < w; px++)
            {
                var p = middle + toEye * d + side * ((px - w * 0.5f) / scale);
                float fx = (p.x - origin.x) / metres, fy = (p.y - origin.y) / metres;
                if (fx < 1 || fy < 1 || fx >= width - 2 || fy >= height - 2) continue;
                int x = (int)fx, y = (int)fy;
                float v = Mathf.Max(this[x, y], 0f);
                int sy = (int)(hh * 0.62f + d * tilt * scale - v * lift * scale);
                if (sy >= top[px]) continue;
                var c = Painted(x, y) ?? Tint(this[x, y], peak);
                float s = this[x, y] > 0f ? 0.25f + 0.85f * Shade(x, y) : 0.9f;
                for (int yy = Mathf.Max(sy, 0); yy < top[px]; yy++) pic.Set(px, yy, c.r * s, c.g * s, c.b * s);
                top[px] = Mathf.Max(sy, 0);
            }
        }
        return pic;
    }

    public Relief Blurred(float radiusMetres)
    {
        int r = Mathf.Max(1, Mathf.RoundToInt(radiusMetres / metres));
        var a = new Relief(width, height, metres) { origin = origin };
        var b = new Relief(width, height, metres) { origin = origin };
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float s = 0f;
                for (int k = -r; k <= r; k++) s += this[x + k, y];
                a[x, y] = s / (2 * r + 1);
            }
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float s = 0f;
                for (int k = -r; k <= r; k++) s += a[x, y + k];
                b[x, y] = s / (2 * r + 1);
            }
        return b;
    }

    public static readonly float[] SlopeBins = { 0f, 0.15f, 0.35f, 0.7f, 99f };

    public float[] RoughnessBySlope(float radiusMetres, out int[] counts)
    {
        var smooth = Blurred(radiusMetres).Blurred(radiusMetres);
        int bins = SlopeBins.Length - 1;
        var sum = new double[bins];
        counts = new int[bins];
        for (int y = 2; y < height - 2; y++)
            for (int x = 2; x < width - 2; x++)
            {
                if (this[x, y] <= 2f) continue;
                float slope = smooth.Gradient(x, y).magnitude, d = this[x, y] - smooth[x, y];
                int b = 0;
                while (b < bins - 1 && slope >= SlopeBins[b + 1]) b++;
                sum[b] += d * d;
                counts[b]++;
            }
        var rms = new float[bins];
        for (int b = 0; b < bins; b++) rms[b] = counts[b] > 0 ? (float)Math.Sqrt(sum[b] / counts[b]) : 0f;
        return rms;
    }

    public static Picture Row(IList<Picture> pictures, int gap = 6)
    {
        int w = gap, hh = 0;
        foreach (var p in pictures)
        {
            w += p.width + gap;
            hh = Mathf.Max(hh, p.height);
        }
        var sheet = new Picture(w, hh + 2 * gap);
        for (int k = 0; k < sheet.rgb.Length; k++) sheet.rgb[k] = 255;
        int at = gap;
        foreach (var p in pictures)
        {
            for (int y = 0; y < p.height; y++) Array.Copy(p.rgb, y * p.width * 3, sheet.rgb, ((y + gap) * w + at) * 3, p.width * 3);
            at += p.width + gap;
        }
        return sheet;
    }

    public static Picture Column(IList<Picture> pictures, int gap = 6)
    {
        int w = 0, hh = gap;
        foreach (var p in pictures)
        {
            w = Mathf.Max(w, p.width);
            hh += p.height + gap;
        }
        var sheet = new Picture(w, hh);
        for (int k = 0; k < sheet.rgb.Length; k++) sheet.rgb[k] = 255;
        int at = gap;
        foreach (var p in pictures)
        {
            for (int y = 0; y < p.height; y++) Array.Copy(p.rgb, y * p.width * 3, sheet.rgb, ((y + at) * w) * 3, p.width * 3);
            at += p.height + gap;
        }
        return sheet;
    }

    public static double Millis(Action a, int times = 3)
    {
        a();
        double best = double.MaxValue;
        for (int k = 0; k < times; k++)
        {
            var from = Process.GetCurrentProcess().TotalProcessorTime;
            int runs = 0;
            double spent;
            do
            {
                a();
                runs++;
                spent = (Process.GetCurrentProcess().TotalProcessorTime - from).TotalMilliseconds;
            }
            while (spent < 300.0);
            best = Math.Min(best, spent / runs);
        }
        return best;
    }
}
