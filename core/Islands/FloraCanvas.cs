// A painting canvas in linear light for the flora's pictures (F60): soft-edged ellipses, tapered strokes and filled spans blended over it, written out as an sRGB PNG.
using UnityEngine;

public sealed class FloraCanvas
{
    public readonly int width, height;
    readonly float[] r, g, b;
    public int clipTop;

    public FloraCanvas(int width, int height)
    {
        this.width = width;
        this.height = height;
        r = new float[width * height];
        g = new float[width * height];
        b = new float[width * height];
    }

    public void Fill(Color c)
    {
        for (int i = 0; i < r.Length; i++)
        {
            r[i] = c.r;
            g[i] = c.g;
            b[i] = c.b;
        }
    }

    public Color Get(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height) return Color.black;
        int i = y * width + x;
        return new Color(r[i], g[i], b[i], 1f);
    }

    public void Blend(int x, int y, Color c, float a)
    {
        if (x < 0 || y < clipTop || x >= width || y >= height || a <= 0f) return;
        int i = y * width + x;
        a = Mathf.Min(a, 1f);
        r[i] += (c.r - r[i]) * a;
        g[i] += (c.g - g[i]) * a;
        b[i] += (c.b - b[i]) * a;
    }

    public void Rect(float x0, float y0, float x1, float y1, Color c, float a = 1f)
    {
        for (int y = Mathf.Max(0, (int)y0); y < Mathf.Min(height, (int)Mathf.Ceil(y1)); y++)
            for (int x = Mathf.Max(0, (int)x0); x < Mathf.Min(width, (int)Mathf.Ceil(x1)); x++) Blend(x, y, c, a);
    }

    public void Span(int x, float top, float bottom, Color c, float a = 1f)
    {
        if (x < 0 || x >= width) return;
        int y0 = Mathf.Max(0, Mathf.FloorToInt(top)), y1 = Mathf.Min(height - 1, Mathf.CeilToInt(bottom));
        for (int y = y0; y <= y1; y++)
        {
            float cover = Mathf.Clamp01(y + 1f - top) * Mathf.Clamp01(bottom - y);
            Blend(x, y, c, cover * a);
        }
    }

    public void Ellipse(float cx, float cy, float rx, float ry, float angle, Color c, float a = 1f)
    {
        float faint = 1f;
        if (rx < 0.6f || ry < 0.6f)
        {
            faint = Mathf.Clamp01(rx * ry / 0.36f);
            rx = Mathf.Max(rx, 0.6f);
            ry = Mathf.Max(ry, 0.6f);
        }
        float ca = Mathf.Cos(angle), sa = Mathf.Sin(angle), reach = Mathf.Max(rx, ry) + 1f;
        int x0 = Mathf.FloorToInt(cx - reach), x1 = Mathf.CeilToInt(cx + reach), y0 = Mathf.FloorToInt(cy - reach), y1 = Mathf.CeilToInt(cy + reach);
        float least = Mathf.Min(rx, ry);
        for (int y = Mathf.Max(0, y0); y <= Mathf.Min(height - 1, y1); y++)
            for (int x = Mathf.Max(0, x0); x <= Mathf.Min(width - 1, x1); x++)
            {
                float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                float u = (dx * ca + dy * sa) / rx, v = (-dx * sa + dy * ca) / ry;
                float d = Mathf.Sqrt(u * u + v * v);
                float cover = Mathf.Clamp01((1f - d) * least + 0.5f);
                if (cover > 0f) Blend(x, y, c, cover * a * faint);
            }
    }

    public void Stroke(float x0, float y0, float x1, float y1, float w0, float w1, Color c, float a = 1f)
    {
        float faint = 1f;
        float most = Mathf.Max(w0, w1);
        if (most < 1f)
        {
            faint = most;
            w0 = Mathf.Max(w0, 1f);
            w1 = Mathf.Max(w1, 1f);
        }
        float reach = Mathf.Max(w0, w1) * 0.5f + 1f;
        int bx0 = Mathf.FloorToInt(Mathf.Min(x0, x1) - reach), bx1 = Mathf.CeilToInt(Mathf.Max(x0, x1) + reach);
        int by0 = Mathf.FloorToInt(Mathf.Min(y0, y1) - reach), by1 = Mathf.CeilToInt(Mathf.Max(y0, y1) + reach);
        float dx = x1 - x0, dy = y1 - y0, len2 = Mathf.Max(1e-6f, dx * dx + dy * dy);
        for (int y = Mathf.Max(0, by0); y <= Mathf.Min(height - 1, by1); y++)
            for (int x = Mathf.Max(0, bx0); x <= Mathf.Min(width - 1, bx1); x++)
            {
                float px = x + 0.5f - x0, py = y + 0.5f - y0;
                float t = Mathf.Clamp01((px * dx + py * dy) / len2);
                float ex = px - dx * t, ey = py - dy * t;
                float half = Mathf.Lerp(w0, w1, t) * 0.5f;
                float cover = Mathf.Clamp01(half - Mathf.Sqrt(ex * ex + ey * ey) + 0.5f);
                if (cover > 0f) Blend(x, y, c, cover * a * faint);
            }
    }

    public Picture ToPicture()
    {
        var p = new Picture(width, height);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int i = y * width + x;
                p.Set(x, y, FloraPalette.Srgb(r[i]), FloraPalette.Srgb(g[i]), FloraPalette.Srgb(b[i]));
            }
        return p;
    }
}
