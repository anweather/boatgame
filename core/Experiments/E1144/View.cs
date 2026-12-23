using System;
using System.Threading.Tasks;
using UnityEngine;

// A plain drawn view of the trial storm from the raft's deck, a ray a pixel through its rain, cloud and shelf, lit simply (the tower's skin by the sun, the deck and the shelf dark from below), over a flat grey-blue sea; and how much of it a pass that marches only the shelf would have to touch.
public sealed class View
{
    public const float Eye = 1.8f, Fov = 60f, Haze = 40000f, CloudThick = 0.006f, ShelfThick = 0.006f, RainThick = 0.0006f;
    static readonly Vector3 sun = new Vector3(-0.6f, 0.65f, -0.45f).normalized;

    public readonly int width, height;
    public readonly Vector3[] colour;
    public float touched, samples;

    View(int width, int height)
    {
        this.width = width;
        this.height = height;
        colour = new Vector3[width * height];
    }

    public static Vector3 Clear(float e) => Vector3.Lerp(new Vector3(0.74f, 0.81f, 0.88f), new Vector3(0.22f, 0.40f, 0.76f), 1f - Mathf.Exp(-Mathf.Max(e, 0f) / 0.25f));

    public static View Draw(ShelfTrial.Storm s, bool shelf, int width, int height, float step)
    {
        var v = new View(width, height);
        float tan = Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad);
        var ahead = s.at.normalized;
        var right = new Vector2(ahead.y, -ahead.x);
        var hits = new int[height];
        var steps = new long[height];
        Parallel.For(0, height, y =>
        {
            for (int x = 0; x < width; x++)
            {
                float u = (x + 0.5f - width * 0.5f) / (height * 0.5f) * tan, w = (height * 0.62f - (y + 0.5f)) / (height * 0.5f) * tan;
                var flat = ahead + right * u;
                var d = new Vector3(flat.x, w, flat.y).normalized;
                v.colour[y * width + x] = d.y < 0f ? Sea(d) : Ray(s, d, shelf, step, ref hits[y], ref steps[y]);
            }
        });
        long all = 0, n = 0;
        for (int y = 0; y < height; y++)
        {
            n += hits[y];
            all += steps[y];
        }
        v.touched = n / (float)(width * height);
        v.samples = n > 0 ? all / (float)n : 0f;
        return v;
    }

    static Vector3 Sea(Vector3 d) => Vector3.Lerp(new Vector3(0.10f, 0.19f, 0.26f), new Vector3(0.36f, 0.45f, 0.53f), Mathf.Exp(d.y * 12f));

    static Vector3 Ray(in ShelfTrial.Storm s, Vector3 d, bool shelf, float step, ref int hits, ref long steps)
    {
        var sky = Clear(Mathf.Asin(d.y));
        var flat = new Vector2(d.x, d.z);
        float reach = s.radius + 4200f, a = flat.sqrMagnitude, b = Vector2.Dot(flat, s.at), disc = b * b - a * (s.at.sqrMagnitude - reach * reach);
        if (disc <= 0f) return sky;
        float t0 = Mathf.Max((b - Mathf.Sqrt(disc)) / a, 0f), t1 = Mathf.Min((b + Mathf.Sqrt(disc)) / a, d.y > 1e-4f ? s.summit / d.y : float.MaxValue);
        float through = 1f;
        var light = Vector3.zero;
        bool touched = false;
        for (float t = t0 + 0.5f * step; t < t1 && through > 0.01f; t += step)
        {
            var p = new Vector3(0f, Eye, 0f) + d * t;
            float rain = ShelfTrial.Rain(s, p), cloud = ShelfTrial.Cloud(s, p), low = shelf ? ShelfTrial.Shelf(s, p) : 0f;
            if (shelf && InShell(s, p))
            {
                touched = true;
                steps++;
            }
            float thick = rain * RainThick + cloud * CloudThick + low * ShelfThick;
            if (thick <= 0f) continue;
            float air = Mathf.Exp(-t / Haze), taken = 1f - Mathf.Exp(-thick * step);
            var c = rain * RainThick >= Mathf.Max(cloud * CloudThick, low * ShelfThick) ? new Vector3(0.34f, 0.38f, 0.43f)
                : low * ShelfThick > cloud * CloudThick ? Vector3.Lerp(new Vector3(0.13f, 0.15f, 0.18f), new Vector3(0.42f, 0.45f, 0.49f), Mathf.InverseLerp(700f, 1500f, p.y))
                : Lit(s, p);
            light += Vector3.Lerp(sky, c, air) * (through * taken);
            through *= 1f - taken;
        }
        if (touched) hits++;
        return light + sky * through;
    }

    static bool InShell(in ShelfTrial.Storm s, Vector3 p)
    {
        var off = new Vector2(p.x, p.z) - s.at;
        return p.y < ShelfTrial.InnerTop && p.y > ShelfTrial.Bottom - 100f && off.sqrMagnitude > s.radius * s.radius * 0.9f && off.magnitude < s.radius + ShelfTrial.Lead && Vector2.Dot(off, s.way) > 0f;
    }

    static Vector3 Lit(in ShelfTrial.Storm s, Vector3 p)
    {
        float shade = 0f;
        for (int k = 1; k <= 3; k++) shade += ShelfTrial.Cloud(s, p + sun * (k * 280f));
        var dark = new Vector3(0.15f, 0.17f, 0.20f);
        var skin = Vector3.Lerp(new Vector3(0.93f, 0.92f, 0.90f), new Vector3(0.42f, 0.46f, 0.52f), shade / 3f);
        return Vector3.Lerp(dark, skin, Mathf.SmoothStep(0f, 1f, (p.y - ShelfTrial.Base) / 1300f));
    }

    public float Light(int x, int y)
    {
        var c = colour[y * width + x];
        return 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;
    }

    public int RowOf(float elevation) => Mathf.Clamp(Mathf.RoundToInt(height * 0.62f - Mathf.Tan(elevation) / Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad) * height * 0.5f - 0.5f), 0, height - 1);

    public float ElevationAt(int row) => Mathf.Atan((height * 0.62f - (row + 0.5f)) / (height * 0.5f) * Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad));

    public static float ElevationOf(float up, float far) => Mathf.Atan2(up - Eye, far);

    public void Into(Png png, int x0, int y0)
    {
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var c = colour[y * width + x];
                png.Set(x0 + x, y0 + y, Tone(c.x), Tone(c.y), Tone(c.z));
            }
    }

    static byte Tone(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(255f * Mathf.Pow(Mathf.Clamp01(v), 1f / 2.2f)), 0, 255);
}
