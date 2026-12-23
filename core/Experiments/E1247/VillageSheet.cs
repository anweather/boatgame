// A bare picture for the village experiments (#1247, #1153, #1154): pixels, lines, dots, filled shapes, panels beside and above one another and a PNG writer, after the graded quarter experiment's.
using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

public sealed class VillageSheet
{
    public readonly int width, height;
    public readonly byte[] rgb;

    public VillageSheet(int width, int height)
    {
        this.width = width;
        this.height = height;
        rgb = new byte[width * height * 3];
    }

    public void Set(int x, int y, Color c)
    {
        if (x < 0 || y < 0 || x >= width || y >= height) return;
        int k = (y * width + x) * 3;
        rgb[k] = Byte(c.r);
        rgb[k + 1] = Byte(c.g);
        rgb[k + 2] = Byte(c.b);
    }

    public Color Get(int x, int y)
    {
        int k = (y * width + x) * 3;
        return new Color(rgb[k] / 255f, rgb[k + 1] / 255f, rgb[k + 2] / 255f);
    }

    static byte Byte(float v) => (byte)(v <= 0f ? 0 : v >= 1f ? 255 : (int)(v * 255f + 0.5f));

    public void Fill(Color c)
    {
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) Set(x, y, c);
    }

    public void Dot(float x, float y, float r, Color c)
    {
        int ri = Mathf.CeilToInt(r);
        for (int dy = -ri; dy <= ri; dy++)
            for (int dx = -ri; dx <= ri; dx++)
                if (dx * dx + dy * dy <= r * r) Set(Mathf.RoundToInt(x) + dx, Mathf.RoundToInt(y) + dy, c);
    }

    public void Line(float x0, float y0, float x1, float y1, float r, Color c)
    {
        float d = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
        int n = Mathf.Max(1, Mathf.CeilToInt(d * 2f));
        for (int i = 0; i <= n; i++)
        {
            float t = i / (float)n;
            if (r <= 0.6f) Set(Mathf.RoundToInt(Mathf.Lerp(x0, x1, t)), Mathf.RoundToInt(Mathf.Lerp(y0, y1, t)), c);
            else Dot(Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t), r, c);
        }
    }

    public void Polygon(Vector2[] p, Color c)
    {
        float minY = float.MaxValue, maxY = float.MinValue;
        foreach (var v in p)
        {
            minY = Mathf.Min(minY, v.y);
            maxY = Mathf.Max(maxY, v.y);
        }
        for (int y = Mathf.Max(0, Mathf.FloorToInt(minY)); y <= Mathf.Min(height - 1, Mathf.CeilToInt(maxY)); y++)
        {
            float sy = y + 0.5f;
            var xs = new System.Collections.Generic.List<float>();
            for (int i = 0; i < p.Length; i++)
            {
                var a = p[i];
                var b = p[(i + 1) % p.Length];
                if ((a.y <= sy && b.y > sy) || (b.y <= sy && a.y > sy)) xs.Add(a.x + (sy - a.y) / (b.y - a.y) * (b.x - a.x));
            }
            xs.Sort();
            for (int k = 0; k + 1 < xs.Count; k += 2)
                for (int x = Mathf.Max(0, Mathf.CeilToInt(xs[k] - 0.5f)); x <= Mathf.Min(width - 1, Mathf.FloorToInt(xs[k + 1] - 0.5f)); x++) Set(x, y, c);
        }
    }

    public static VillageSheet Beside(params VillageSheet[] panels)
    {
        int gap = 8, w = gap, h = 0;
        foreach (var p in panels)
        {
            w += p.width + gap;
            h = Math.Max(h, p.height);
        }
        var sheet = new VillageSheet(w, h + 2 * gap);
        sheet.Fill(new Color(0.12f, 0.12f, 0.12f));
        int x0 = gap;
        foreach (var p in panels)
        {
            for (int y = 0; y < p.height; y++) Array.Copy(p.rgb, y * p.width * 3, sheet.rgb, ((y + gap) * w + x0) * 3, p.width * 3);
            x0 += p.width + gap;
        }
        return sheet;
    }

    public static VillageSheet Above(params VillageSheet[] rows)
    {
        int w = 0, h = 0;
        foreach (var r in rows)
        {
            w = Math.Max(w, r.width);
            h += r.height;
        }
        var sheet = new VillageSheet(w, h);
        sheet.Fill(new Color(0.12f, 0.12f, 0.12f));
        int y0 = 0;
        foreach (var r in rows)
        {
            for (int y = 0; y < r.height; y++) Array.Copy(r.rgb, y * r.width * 3, sheet.rgb, (y0 + y) * w * 3, r.width * 3);
            y0 += r.height;
        }
        return sheet;
    }

    public void Save(string path)
    {
        using var file = File.Create(path);
        file.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var head = new MemoryStream();
        Big(head, width);
        Big(head, height);
        head.Write(new byte[] { 8, 2, 0, 0, 0 });
        Chunk(file, "IHDR", head.ToArray());
        var raw = new MemoryStream();
        using (var z = new ZLibStream(raw, CompressionLevel.Optimal, true))
            for (int y = 0; y < height; y++)
            {
                z.WriteByte(0);
                z.Write(rgb, y * width * 3, width * 3);
            }
        Chunk(file, "IDAT", raw.ToArray());
        Chunk(file, "IEND", new byte[0]);
    }

    static void Big(Stream s, int v)
    {
        s.WriteByte((byte)(v >> 24));
        s.WriteByte((byte)(v >> 16));
        s.WriteByte((byte)(v >> 8));
        s.WriteByte((byte)v);
    }

    static void Chunk(Stream s, string type, byte[] data)
    {
        Big(s, data.Length);
        var t = System.Text.Encoding.ASCII.GetBytes(type);
        s.Write(t);
        s.Write(data);
        uint crc = Crc(Crc(0xFFFFFFFFu, t), data) ^ 0xFFFFFFFFu;
        Big(s, (int)crc);
    }

    static uint[] table;

    static uint Crc(uint c, byte[] data)
    {
        if (table == null)
        {
            table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint v = n;
                for (int k = 0; k < 8; k++) v = (v & 1) != 0 ? 0xEDB88320u ^ (v >> 1) : v >> 1;
                table[n] = v;
            }
        }
        foreach (var b in data) c = table[(c ^ b) & 0xFF] ^ (c >> 8);
        return c;
    }
}
