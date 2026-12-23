// A settlement seen from above and at eye height without the Editor (#1616, #1595): its ground's hillshade in its look's colours with 1 m and 5 m contours, on which a tool draws lines, areas, dots and rings in the ground's own metres; and an eye's view of the worked ground, its water and its built pieces through the kit's rasteriser.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class SettlementSheet
{
    public readonly Picture pic;
    readonly Vector2 min;
    readonly float step;

    public SettlementSheet(Vector2 min, Vector2 max, float step, Func<float, float, float> height, Func<float, float, float> water, Func<float, float, Color> tint)
    {
        this.min = min;
        this.step = step;
        int w = Mathf.RoundToInt((max.x - min.x) / step), h = Mathf.RoundToInt((max.y - min.y) / step);
        pic = new Picture(w, h);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                float x = min.x + (i + 0.5f) * step, z = min.y + (j + 0.5f) * step;
                float y = height(x, z);
                float dx = height(x + 0.5f, z) - height(x - 0.5f, z), dz = height(x, z + 0.5f) - height(x, z - 0.5f);
                float lit = Mathf.Max(0f, Vector3.Dot(new Vector3(-dx, 1f, -dz).normalized, light)) * 0.7f + 0.3f;
                float deep = water(x, z) - y;
                var c = deep > 0f ? Color.Lerp(new Color(0.35f, 0.5f, 0.55f), new Color(0.1f, 0.2f, 0.3f), Mathf.Clamp01(deep / 5f)) : tint(x, z);
                float right = height(x + step, z), over = height(x, z + step);
                bool five = Mathf.Floor(y / 5f) != Mathf.Floor(right / 5f) || Mathf.Floor(y / 5f) != Mathf.Floor(over / 5f);
                bool one = Mathf.Floor(y) != Mathf.Floor(right) || Mathf.Floor(y) != Mathf.Floor(over);
                float k = lit * (five ? 0.6f : one ? 0.86f : 1f);
                pic.Set(i, h - 1 - j, c.r * k, c.g * k, c.b * k);
            }
        });
    }

    public static Color Tint(TestLook l)
    {
        float grass = Mathf.Max(0f, 1f - l.bed - l.mud - l.shingle - l.earth - l.rock - l.snow - l.sand);
        var c = Color.Lerp(new Color(0.6f, 0.58f, 0.36f), new Color(0.44f, 0.56f, 0.28f), l.lush);
        float r = c.r * grass, g = c.g * grass, b = c.b * grass;
        foreach (var (share, k) in new[] { (l.bed, new Color(0.2f, 0.32f, 0.42f)), (l.mud, new Color(0.36f, 0.32f, 0.26f)), (l.shingle, new Color(0.58f, 0.56f, 0.52f)), (l.earth, new Color(0.5f, 0.4f, 0.28f)), (l.rock, new Color(0.47f, 0.47f, 0.48f)), (l.snow, new Color(0.93f, 0.95f, 0.98f)), (l.sand, new Color(0.72f, 0.66f, 0.5f)) })
        {
            r += k.r * share;
            g += k.g * share;
            b += k.b * share;
        }
        return new Color(r, g, b);
    }

    void Blend(int i, int j, Color c, float a)
    {
        if (i < 0 || j < 0 || i >= pic.width || j >= pic.height) return;
        int k = (j * pic.width + i) * 3;
        pic.Set(i, j, Mathf.Lerp(pic.rgb[k] / 255f, c.r, a), Mathf.Lerp(pic.rgb[k + 1] / 255f, c.g, a), Mathf.Lerp(pic.rgb[k + 2] / 255f, c.b, a));
    }

    void Cover(Vector2 lo, Vector2 hi, Func<Vector2, bool> on, Color c, float a)
    {
        int i0 = Mathf.FloorToInt((lo.x - min.x) / step), i1 = Mathf.CeilToInt((hi.x - min.x) / step), j0 = Mathf.FloorToInt((lo.y - min.y) / step), j1 = Mathf.CeilToInt((hi.y - min.y) / step);
        for (int j = Mathf.Max(0, j0); j <= Mathf.Min(pic.height - 1, j1); j++)
            for (int i = Mathf.Max(0, i0); i <= Mathf.Min(pic.width - 1, i1); i++)
                if (on(min + new Vector2(i + 0.5f, j + 0.5f) * step)) Blend(i, pic.height - 1 - j, c, a);
    }

    public void Fill(Vector2[] poly, Color c, float a) => Cover(poly.Aggregate(Vector2.Min), poly.Aggregate(Vector2.Max), p => FjordVillage.Inside(poly, p), c, a);

    public void Line(Vector2[] line, float width, Color c, float a = 1f)
    {
        float half = Mathf.Max(width * 0.5f, step * 0.5f);
        Cover(line.Aggregate(Vector2.Min) - Vector2.one * half, line.Aggregate(Vector2.Max) + Vector2.one * half, p => FjordVillage.ToLine(line, p) <= half, c, a);
    }

    public void Dot(Vector2 p, float r, Color c, float a = 1f) => Cover(p - Vector2.one * r, p + Vector2.one * r, q => (q - p).sqrMagnitude <= r * r, c, a);

    public void Ring(Vector2 at, float r, float wide, Color c) => Cover(at - Vector2.one * (r + wide), at + Vector2.one * (r + wide), q => Mathf.Abs(Vector2.Distance(q, at) - r) <= wide * 0.5f, c, 1f);

    public static Picture Eye(Vector3 from, Vector3 at, int width, int high, Func<float, float, float> height, Func<float, float, float> water, Func<float, float, Color> tint, KitMesh built, IEnumerable<TestStone> stones, float reach = 110f)
    {
        var r = new KitRaster(width, high);
        r.Look(from, at, 42f);
        var forward = new Vector2(at.x - from.x, at.z - from.z).normalized;
        var eye = new Vector2(from.x, from.z);
        foreach (var (near, far, cell) in new[] { (0f, 30f, 0.25f), (30f, reach, 1f) })
        {
            int n = Mathf.CeilToInt(far * 2f / cell);
            var corner = new Vector2(Mathf.Floor((eye.x - far) / cell), Mathf.Floor((eye.y - far) / cell)) * cell;
            Vector3 Up(float x, float z, float y) => new(x, y, z);
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    float x = corner.x + i * cell, z = corner.y + j * cell;
                    var to = new Vector2(x + cell * 0.5f, z + cell * 0.5f) - eye;
                    float d = to.magnitude;
                    if (d < near || d >= far || (d > 3f && Vector2.Dot(to / d, forward) < 0.6f)) continue;
                    float a = height(x, z), b = height(x, z + cell), c = height(x + cell, z + cell), e = height(x + cell, z);
                    r.Quad(Up(x, z, a), Up(x, z + cell, b), Up(x + cell, z + cell, c), Up(x + cell, z, e), tint(x + cell * 0.5f, z + cell * 0.5f), 2);
                    float w = water(x + cell * 0.5f, z + cell * 0.5f);
                    if (w > Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, e))) r.Quad(Up(x, z, w), Up(x, z + cell, w), Up(x + cell, z + cell, w), Up(x + cell, z, w), new Color(0.24f, 0.37f, 0.45f), 2);
                }
        }
        r.Draw(built, KitMesh.ColourOf, 1);
        foreach (var s in stones) Slab(r, s);
        return r.Picture();
    }

    static void Slab(KitRaster r, TestStone s)
    {
        float half = s.size * 0.5f, deep = (s.deep > 0f ? s.deep : s.size) * 0.5f, high = s.size * s.flat;
        var across = new Vector3(Mathf.Cos(s.turn * Mathf.Deg2Rad), 0f, -Mathf.Sin(s.turn * Mathf.Deg2Rad)) * half;
        var along = new Vector3(Mathf.Sin(s.turn * Mathf.Deg2Rad), 0f, Mathf.Cos(s.turn * Mathf.Deg2Rad)) * deep;
        var up = Vector3.up * (high * 0.5f);
        var stone = new Color(0.6f, 0.58f, 0.54f);
        Vector3 P(int x, int y, int z) => s.at + across * x + along * z + up * y;
        r.Quad(P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), stone, 3);
        r.Quad(P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1), stone, 3);
        r.Quad(P(-1, -1, 1), P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), stone, 3);
        r.Quad(P(-1, -1, -1), P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), stone, 3);
        r.Quad(P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1), stone, 3);
    }

    public static Picture Rows(params Picture[][] rows)
    {
        const int gap = 8;
        var all = new Picture(rows.Max(r => r.Sum(p => p.width) + gap * (r.Length - 1)), rows.Sum(r => r.Max(p => p.height)) + gap * (rows.Length - 1));
        Array.Fill(all.rgb, (byte)255);
        int y = 0;
        foreach (var row in rows)
        {
            int x = 0;
            foreach (var p in row)
            {
                for (int j = 0; j < p.height; j++) Array.Copy(p.rgb, j * p.width * 3, all.rgb, ((y + j) * all.width + x) * 3, p.width * 3);
                x += p.width + gap;
            }
            y += row.Max(p => p.height) + gap;
        }
        return all;
    }
}
