// The experiment's pictures (#1661): an eye, a sun, a sky, rays to all three, the light that comes off the ground and the sea, haze, and a PNG. In grey, or with the stone's own colours as a painter of each hit gives them. Same light and same eyes for every state.
using System;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using UnityEngine;

public delegate Glow Painter(int mark, Vector3 at, Vector3 n, float far);

public sealed class Picture
{
    public Vector3 eye, look;
    public float lens = 60f, sunHigh = 55f, sunFrom = 200f, haze = 9000f, sea = float.NaN;
    public int wide = 1600, high = 900, each = 2, skies = 4;
    public Painter paint;

    static float Unit(uint a, uint b, uint c)
    {
        unchecked
        {
            uint h = a * 374761393u + b * 668265263u + c * 2246822519u;
            h = (h ^ h >> 13) * 1274126177u;
            h = (h ^ h >> 16) * 2246822519u;
            h ^= h >> 13;
            return (h & 0xffffff) / 16777216f;
        }
    }

    public Vector3 Sun
    {
        get
        {
            float h = sunHigh * Mathf.Deg2Rad, a = sunFrom * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * Mathf.Cos(h), Mathf.Sin(h), Mathf.Cos(a) * Mathf.Cos(h));
        }
    }

    float Low => Mathf.Clamp01((38f - sunHigh) / 30f);
    Glow SunColour => Glow.Lerp(new Glow(2.75f, 2.6f, 2.35f), new Glow(2.75f, 1.95f, 1.15f), Low);

    Glow Sky(Vector3 d)
    {
        float up = Mathf.Clamp01(d.y);
        var high = Glow.Lerp(new Glow(0.2f, 0.38f, 0.68f), new Glow(0.24f, 0.36f, 0.58f), Low);
        var low = Glow.Lerp(new Glow(0.66f, 0.77f, 0.88f), new Glow(0.85f, 0.74f, 0.6f), Low);
        var c = Glow.Lerp(low, high, Mathf.Pow(up, 0.5f));
        float near = Mathf.Clamp01(Vector3.Dot(d, Sun));
        return c + SunColour * (0.1f * Mathf.Pow(near, 12f));
    }

    Glow Shade(Rays land, Vector3 o, Vector3 d, uint seed, int deep, out float far)
    {
        far = 1e6f;
        int hit = land.Hit(o, d, ref far);
        float water = float.MaxValue;
        if (!float.IsNaN(sea) && d.y < -1e-5f) water = (sea - o.y) / d.y;
        if (water < far && water > 0f)
        {
            far = water;
            var p = o + d * water;
            float calm = 1f / (1f + water * 0.004f);
            var n = new Vector3(Wave(p, 11), 1f, Wave(p, 12));
            n = new Vector3(n.x * 0.09f * calm, 1f, n.z * 0.09f * calm).normalized;
            float face = Mathf.Max(0.02f, -Vector3.Dot(d, n)), mirror = 0.02f + 0.98f * Mathf.Pow(1f - face, 5f);
            var r = d + n * (2f * face);
            r.y = Mathf.Abs(r.y) + 0.002f;
            var seen = deep > 0 ? Shade(land, p + Vector3.up * 0.02f, r.normalized, seed ^ 77u, 0, out _) : Sky(r);
            return Glow.Lerp(new Glow(0.035f, 0.12f, 0.14f), seen, mirror);
        }
        if (hit < 0) return Sky(d);
        var at = o + d * far;
        var g = Vector3.Cross(land.e1[hit], land.e2[hit]).normalized;
        if (Vector3.Dot(g, d) > 0f) g = -g;
        var colour = paint(land.mark[hit], at, g, far);
        at += g * (0.004f + far * 1e-5f);
        var light = new Glow(0f, 0f, 0f);
        var sun = Sun;
        float facing = Vector3.Dot(g, sun);
        if (facing > 0f)
        {
            float reach = 2000f;
            var s = (sun + new Vector3(Unit(seed, 1, 5) - 0.5f, Unit(seed, 2, 5) - 0.5f, Unit(seed, 3, 5) - 0.5f) * 0.012f).normalized;
            if (land.Hit(at, s, ref reach, true) < 0) light += SunColour * facing;
        }
        int rays = deep > 0 ? skies : 1;
        Vector3 u = Vector3.Cross(Mathf.Abs(g.y) < 0.9f ? Vector3.up : Vector3.right, g).normalized, v = Vector3.Cross(g, u);
        var sum = new Glow(0f, 0f, 0f);
        for (int k = 0; k < rays; k++)
        {
            float a = 6.2831853f * (k + Unit(seed, (uint)k, 7)) / rays, q = Unit(seed, (uint)k, 8), r = Mathf.Sqrt(q);
            var w = u * (r * Mathf.Cos(a)) + v * (r * Mathf.Sin(a)) + g * Mathf.Sqrt(1f - q);
            float reach = 400f;
            int other = land.Hit(at, w, ref reach);
            if (other >= 0)
            {
                var gn = Vector3.Cross(land.e1[other], land.e2[other]).normalized;
                if (Vector3.Dot(gn, w) > 0f) gn = -gn;
                float lit = Mathf.Max(0f, Vector3.Dot(gn, sun));
                if (lit > 0f)
                {
                    float past = 2000f;
                    if (land.Hit(at + w * reach + gn * 0.01f, sun, ref past, true) >= 0) lit = 0f;
                }
                sum += colour * (SunColour * (lit * 0.8f) + new Glow(0.1f, 0.12f, 0.14f));
            }
            else if (w.y < 0f) sum += new Glow(0.12f, 0.17f, 0.19f);
            else sum += Sky(w);
        }
        light += sum * (0.95f / rays);
        return colour * light;
    }

    static float Wave(Vector3 p, int salt) => Shaping.Noise(p.x / 1.7f, p.z / 1.7f, salt) + 0.8f * Shaping.Noise(p.x / 5.3f, p.z / 5.3f, salt + 3) + 0.5f * Shaping.Noise(p.x / 0.5f, p.z / 0.5f, salt + 6);

    public void Draw(Rays land, string path)
    {
        var ahead = (look - eye).normalized;
        var up = Mathf.Abs(ahead.y) > 0.98f ? new Vector3(ahead.x, 0f, ahead.z).normalized * -Mathf.Sign(ahead.y) : Vector3.up;
        Vector3 right = Vector3.Cross(up, ahead).normalized, top = Vector3.Cross(ahead, right);
        float half = Mathf.Tan(lens * 0.5f * Mathf.Deg2Rad);
        var rows = new byte[high][];
        Parallel.For(0, high, y =>
        {
            var row = rows[y] = new byte[wide * 3 + 1];
            for (int x = 0; x < wide; x++)
            {
                var sum = new Glow(0f, 0f, 0f);
                for (int s = 0; s < each * each; s++)
                {
                    uint seed = unchecked((uint)(y * wide + x) * 4u + (uint)s);
                    float px = (x + (s % each + 0.5f) / each) / wide * 2f - 1f, py = 1f - (y + (s / each + 0.5f) / each) / high * 2f;
                    var d = (ahead + right * (px * half) + top * (py * half * high / wide)).normalized;
                    var c = Shade(land, eye, d, seed, 1, out float far);
                    c = Glow.Lerp(c, Sky(new Vector3(d.x, 0.02f, d.z).normalized), far > 9e5f ? 0f : 1f - Mathf.Exp(-far / haze));
                    sum += new Glow(Toned(c.r), Toned(c.g), Toned(c.b));
                }
                sum *= 1f / (each * each);
                row[1 + 3 * x] = (byte)(sum.r * 255f + 0.5f);
                row[2 + 3 * x] = (byte)(sum.g * 255f + 0.5f);
                row[3 + 3 * x] = (byte)(sum.b * 255f + 0.5f);
            }
        });
        Png(path, rows);
    }

    static float Toned(float v)
    {
        v *= 0.62f;
        v = v * (2.51f * v + 0.03f) / (v * (2.43f * v + 0.59f) + 0.14f);
        return Mathf.Pow(Mathf.Clamp01(v), 1f / 2.2f);
    }

    void Png(string path, byte[][] rows)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        using var file = File.Create(path);
        file.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        static byte[] Big(int v) => new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v };
        void Part(string name, byte[] body)
        {
            var all = new byte[body.Length + 4];
            for (int i = 0; i < 4; i++) all[i] = (byte)name[i];
            body.CopyTo(all, 4);
            uint crc = 0xffffffff;
            foreach (byte b in all)
            {
                crc ^= b;
                for (int k = 0; k < 8; k++) crc = (crc & 1) != 0 ? crc >> 1 ^ 0xEDB88320u : crc >> 1;
            }
            file.Write(Big(body.Length));
            file.Write(all);
            file.Write(Big(unchecked((int)~crc)));
        }
        var head = new byte[13];
        Big(wide).CopyTo(head, 0);
        Big(high).CopyTo(head, 4);
        head[8] = 8;
        head[9] = 2;
        Part("IHDR", head);
        using var packed = new MemoryStream();
        using (var z = new ZLibStream(packed, CompressionLevel.Fastest, true))
            foreach (var r in rows) z.Write(r);
        Part("IDAT", packed.ToArray());
        Part("IEND", Array.Empty<byte>());
    }
}
