using System;
using System.Collections.Generic;
using UnityEngine;

// A drawing surface for #1285's pictures: smooth lines, bands, discs and 5 by 7 letters, laid on one after another and written out as a PNG.
public sealed class Canvas
{
    public const int LetterWide = 6, LetterTall = 7;

    const string Letters =
        "0000000000" + "00005F0000" + "0007000700" + "147F147F14" + "242A7F2A12" + "2313086462" + "3649562050" + "0008070300" + "001C224100" + "0041221C00" + "2A1C7F1C2A" + "08083E0808" + "0080703000" + "0808080808" + "0000606000" + "2010080402" +
        "3E5149453E" + "00427F4000" + "7249494946" + "2141494D33" + "1814127F10" + "2745454539" + "3C4A494931" + "4121110907" + "3649494936" + "464949291E" + "0000140000" + "0040340000" + "0008142241" + "1414141414" + "0041221408" + "0201590906" +
        "3E415D594E" + "7C1211127C" + "7F49494936" + "3E41414122" + "7F4141413E" + "7F49494941" + "7F09090901" + "3E41415173" + "7F0808087F" + "00417F4100" + "2040413F01" + "7F08142241" + "7F40404040" + "7F021C027F" + "7F0408107F" + "3E4141413E" +
        "7F09090906" + "3E4151215E" + "7F09192946" + "2649494932" + "03017F0103" + "3F4040403F" + "1F2040201F" + "3F4038403F" + "6314081463" + "0304780403" + "6159494D43" + "007F414141" + "0204081020" + "004141417F" + "0402010204" + "4040404040" +
        "0003070800" + "2054547840" + "7F28444438" + "3844444428" + "384444287F" + "3854545418" + "00087E0902" + "18A4A49C78" + "7F08040478" + "00447D4000" + "2040403D00" + "7F10284400" + "00417F4000" + "7C04780478" + "7C08040478" + "3844444438" +
        "FC18242418" + "18242418FC" + "7C08040408" + "4854545424" + "04043F4424" + "3C4040207C" + "1C2040201C" + "3C4030403C" + "4428102844" + "4C9090907C" + "4464544C44" + "0008364100" + "0000770000" + "0041360800" + "0201020402";

    readonly float[] rgb;

    public readonly int width, height;

    public Canvas(int width, int height, Color back)
    {
        this.width = width;
        this.height = height;
        rgb = new float[width * height * 3];
        Fill(0f, 0f, width, height, back);
    }

    public static Color Hex(string hex)
    {
        int v = Convert.ToInt32(hex.TrimStart('#'), 16);
        return new Color((v >> 16 & 255) / 255f, (v >> 8 & 255) / 255f, (v & 255) / 255f, 1f);
    }

    void Lay(int x, int y, Color c, float share)
    {
        if (share <= 0f || x < 0 || y < 0 || x >= width || y >= height) return;
        int i = (y * width + x) * 3;
        float s = Mathf.Min(share, 1f);
        rgb[i] = Mathf.Lerp(rgb[i], c.r, s);
        rgb[i + 1] = Mathf.Lerp(rgb[i + 1], c.g, s);
        rgb[i + 2] = Mathf.Lerp(rgb[i + 2], c.b, s);
    }

    void Each(float x0, float y0, float x1, float y1, Func<float, float, float> covered, Color c, float share)
    {
        for (int y = Mathf.FloorToInt(y0) - 1; y <= Mathf.CeilToInt(y1) + 1; y++)
            for (int x = Mathf.FloorToInt(x0) - 1; x <= Mathf.CeilToInt(x1) + 1; x++)
                Lay(x, y, c, share * Mathf.Clamp01(covered(x + 0.5f, y + 0.5f)));
    }

    public void Fill(float x0, float y0, float x1, float y1, Color c, float share = 1f)
    {
        for (int y = Mathf.RoundToInt(y0); y < Mathf.RoundToInt(y1); y++)
            for (int x = Mathf.RoundToInt(x0); x < Mathf.RoundToInt(x1); x++) Lay(x, y, c, share);
    }

    public void Bar(float x0, float y0, float x1, float y1, float round, Color c)
    {
        Each(x0, y0, x1, y1, (x, y) =>
        {
            float dx = Mathf.Max(Mathf.Max(x0 + round - x, x - x1 + round), 0f), dy = Mathf.Max(Mathf.Max(y0 + round - y, y - y1 + round), 0f);
            return round - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f;
        }, c, 1f);
    }

    public void Disc(Vector2 at, float radius, Color c, float share = 1f) =>
        Each(at.x - radius, at.y - radius, at.x + radius, at.y + radius, (x, y) => radius + 0.5f - (new Vector2(x, y) - at).magnitude, c, share);

    public void Ring(Vector2 at, float radius, float wide, Color c) =>
        Each(at.x - radius - wide, at.y - radius - wide, at.x + radius + wide, at.y + radius + wide, (x, y) => 0.5f * wide + 0.5f - Mathf.Abs((new Vector2(x, y) - at).magnitude - radius), c, 1f);

    public void Path(IReadOnlyList<Vector2> points, float wide, Color c)
    {
        float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
        foreach (var p in points)
        {
            x0 = Mathf.Min(x0, p.x);
            y0 = Mathf.Min(y0, p.y);
            x1 = Mathf.Max(x1, p.x);
            y1 = Mathf.Max(y1, p.y);
        }
        Each(x0 - wide, y0 - wide, x1 + wide, y1 + wide, (x, y) =>
        {
            var at = new Vector2(x, y);
            float near = float.MaxValue;
            for (int i = 0; i + 1 < points.Count; i++)
            {
                var line = points[i + 1] - points[i];
                float t = line.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(at - points[i], line) / line.sqrMagnitude) : 0f;
                near = Mathf.Min(near, (at - points[i] - line * t).magnitude);
            }
            return 0.5f * wide + 0.5f - near;
        }, c, 1f);
    }

    public void Band(IReadOnlyList<Vector2> top, IReadOnlyList<Vector2> bottom, Color c, float share)
    {
        for (int x = Mathf.CeilToInt(top[0].x); x < Mathf.FloorToInt(top[top.Count - 1].x); x++)
        {
            float up = Along(top, x + 0.5f), down = Along(bottom, x + 0.5f);
            for (int y = Mathf.FloorToInt(up); y <= Mathf.CeilToInt(down); y++) Lay(x, y, c, share * Mathf.Clamp01(Mathf.Min(y + 1f - up, down - y)));
        }
    }

    static float Along(IReadOnlyList<Vector2> points, float x)
    {
        for (int i = 0; i + 1 < points.Count; i++)
            if (x <= points[i + 1].x) return Mathf.Lerp(points[i].y, points[i + 1].y, (x - points[i].x) / Mathf.Max(points[i + 1].x - points[i].x, 1e-3f));
        return points[points.Count - 1].y;
    }

    public static float Wide(string text, int scale) => (text.Length * LetterWide - 1) * scale;

    public void Write(float x, float y, string text, int scale, Color c, float anchor = 0f)
    {
        int left = Mathf.RoundToInt(x - anchor * Wide(text, scale)), top = Mathf.RoundToInt(y);
        foreach (char ch in text)
        {
            int k = ch < ' ' || ch > '~' ? 0 : ch - ' ';
            for (int col = 0; col < 5; col++)
            {
                int bits = Convert.ToInt32(Letters.Substring(k * 10 + col * 2, 2), 16);
                for (int row = 0; row < 8; row++)
                    if ((bits >> row & 1) != 0) Fill(left + col * scale, top + row * scale, left + (col + 1) * scale, top + (row + 1) * scale, c);
            }
            left += LetterWide * scale;
        }
    }

    public void Save(string path)
    {
        var png = new Png(width, height);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int i = (y * width + x) * 3;
                png.Set(x, y, Byte(rgb[i]), Byte(rgb[i + 1]), Byte(rgb[i + 2]));
            }
        png.Save(path);
    }

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);
}
