using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A plain drawn view of a storm coming over the sea, for experiment #1142: rays from an eye over the world's curved sea, the core's waves as slopes where a pixel can hold them and as roughness where it cannot, the ripples by the wind at each place (Cox and Munk's slopes), the sky reflected by Fresnel, haze by distance, and the storm as a dark disc of cloud on a grey curtain of rain; drawn with the trial gust front's wind on the water and without it.
public static class SeaView
{
    public const int Width = 1280, Height = 720;
    const int Samples = 24, Zoom = 6, InsetW = 200, InsetH = 18;
    public const float Seen = 0.03f, Haze = 30000f, FreshLevel = 2f;

    sealed class Waves
    {
        public float[] k, a, phase;
        public Vector2[] dir;
    }

    static readonly Lazy<Waves> sea = new(() =>
    {
        var w = SeaWeather.Default;
        w.windStrength = FreshLevel;
        w.windToward = new Vector2(0f, -1f);
        var built = new SeaWaves();
        built.Build(1, w);
        built.Advance(0.0);
        int n = built.drawn;
        var o = new Waves { k = new float[n], a = new float[n], phase = new float[n], dir = new Vector2[n] };
        var span = built.waves;
        for (int i = 0; i < n; i++)
        {
            o.k[i] = span[i].k;
            o.a[i] = span[i].a;
            o.phase[i] = span[i].phase0;
            o.dir[i] = span[i].dir;
        }
        return o;
    });

    static void Slope(Vector2 p, float foot, out Vector2 slope, out float rough)
    {
        var w = sea.Value;
        slope = Vector2.zero;
        rough = 0f;
        for (int i = 0; i < w.k.Length; i++)
        {
            float ak = w.a[i] * w.k[i];
            if (2f * Mathf.PI / w.k[i] < 4f * foot)
            {
                rough += 0.5f * ak * ak;
                continue;
            }
            slope += w.dir[i] * (ak * Mathf.Sin(w.phase[i] - w.k[i] * (w.dir[i].x * p.x + w.dir[i].y * p.y)));
        }
    }

    static Vector3 Clear(float e) => Vector3.Lerp(new Vector3(0.82f, 0.87f, 0.93f), new Vector3(0.22f, 0.40f, 0.78f), 1f - Mathf.Exp(-Mathf.Max(e, 0f) / 0.2f));

    static readonly Vector3 Rain = new(0.23f, 0.26f, 0.30f), Cloud = new(0.12f, 0.135f, 0.16f);

    static Vector3 Behind(Vector2 dh, float e, in GustFrontTrial.Front f, Vector2 at)
    {
        var clear = Clear(e);
        var to = f.at - at;
        float along = Vector2.Dot(to, dh), across2 = to.sqrMagnitude - along * along, r2 = f.radius * f.radius;
        if (along <= 0f || across2 >= r2) return clear;
        float near = along - Mathf.Sqrt(r2 - across2);
        float under = Mathf.Atan2(StormBase, Mathf.Max(near, 1f)), top = Mathf.Atan2(9000f, Mathf.Max(near, 1f));
        var c = e < under ? Vector3.Lerp(Rain, Cloud, Mathf.Pow(Mathf.Max(e, 0f) / under, 2f)) : Vector3.Lerp(Cloud, new Vector3(0.5f, 0.53f, 0.58f), Mathf.Clamp01((e - under) / (top - under)));
        if (e > top) return clear;
        return Vector3.Lerp(c, clear, 1f - Mathf.Exp(-near / Haze));
    }

    const float StormBase = global::Sky.DefaultCloudBase;

    static readonly Vector2[] offsets = MakeOffsets();

    static Vector2[] MakeOffsets()
    {
        var o = new Vector2[Samples];
        for (int k = 0; k < Samples; k++)
        {
            float r = Mathf.Sqrt(-Mathf.Log(1f - (k + 0.5f) / Samples)), a = k * 2.39996323f;
            o[k] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        }
        return o;
    }

    static Vector3 Shade(Vector3 d, Vector2 slope, float variance, in GustFrontTrial.Front f, Vector2 at)
    {
        var sum = Vector3.zero;
        float weights = 0f, sigma = Mathf.Sqrt(variance);
        var water = new Vector3(0.012f, 0.04f, 0.06f);
        for (int k = 0; k < Samples; k++)
        {
            var s = slope + offsets[k] * sigma;
            var n = new Vector3(-s.x, 1f, -s.y).normalized;
            float facing = -Vector3.Dot(d, n);
            if (facing <= 0f) continue;
            var r = d + 2f * facing * n;
            var flat = new Vector2(r.x, r.z);
            var sky = Behind(flat.sqrMagnitude > 1e-6f ? flat.normalized : Vector2.up, Mathf.Asin(Mathf.Clamp(r.y, 0f, 1f)), f, at);
            float fresnel = 0.02f + 0.98f * Mathf.Pow(1f - facing, 5f);
            sum += (sky * fresnel + water * (1f - fresnel)) * facing;
            weights += facing;
        }
        return weights > 0f ? sum / weights : Clear(0f);
    }

    static byte Tone(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(255f * Mathf.Pow(Mathf.Clamp01(v), 1f / 2.2f)), 0, 255);

    static (Png png, float[] light) Render(float eye, GustFrontTrial.Front f, bool front)
    {
        float R = Program.WorldRadius, tan = Mathf.Tan(Program.Fov * 0.5f * Mathf.Deg2Rad);
        var light = new float[Width * Height];
        var png = new Png(Width, Height);
        Parallel.For(0, Height, y =>
        {
            for (int x = 0; x < Width; x++)
            {
                var c = Vector3.zero;
                for (int k = 0; k < 4; k++)
                {
                    float u = (x + 0.25f + 0.5f * (k & 1) - Width * 0.5f) / (Height * 0.5f) * tan, v = (Height * 0.5f - (y + 0.25f + 0.5f * (k >> 1))) / (Height * 0.5f) * tan;
                    var h = new Vector2(u, 1f);
                    float len = Mathf.Sqrt(1f + u * u + v * v);
                    c += Ray(eye, h.normalized, v / len, h.magnitude / len, R, f, front);
                }
                c /= 4f;
                light[y * Width + x] = 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;
                png.Set(x, y, Tone(c.x), Tone(c.y), Tone(c.z));
            }
        });
        return (png, light);
    }

    static Vector3 Ray(float eye, Vector2 dh, float up, float flat, float R, in GustFrontTrial.Front f, bool front)
    {
        if (up >= 0f) return Behind(dh, Mathf.Asin(up), f, Vector2.zero);
        float a = flat * flat / (2f * R), disc = up * up - 4f * a * eye;
        if (disc < 0f) return Behind(dh, 0f, f, Vector2.zero);
        float s = (-up - Mathf.Sqrt(disc)) / (2f * a) * flat;
        float graze = Mathf.Max(Mathf.Asin(-up) - s / R, 1e-4f);
        var p = dh * s;
        Slope(p, s * Program.Pixel / Mathf.Max(Mathf.Sin(graze), 0.02f), out var slope, out float rough);
        float rain = Storms.Rain((p - f.at).magnitude, f.size);
        float share = front ? GustFrontTrial.At(f, p).share : Mathf.SmoothStep(0f, 1f, rain / 0.75f);
        float wind = SeaWeather.Table(SeaWeather.Speeds, GustFrontTrial.Strength(FreshLevel, f.size, share));
        var lit = Shade(new Vector3(dh.x * Mathf.Cos(graze), -Mathf.Sin(graze), dh.y * Mathf.Cos(graze)), slope, rough + 0.003f + 0.00512f * wind, f, p);
        if (rain > 0f) lit = Vector3.Lerp(lit, Rain, 0.7f * rain);
        return Vector3.Lerp(lit, Behind(dh, 0f, f, Vector2.zero), 1f - Mathf.Exp(-s / Haze));
    }

    static (int rows, float most) Changed(float[] with, float[] without)
    {
        int rows = 0;
        float most = 0f;
        for (int y = Height / 2; y < Height; y++)
        {
            float a = 0f, b = 0f;
            for (int x = Width / 2 - 100; x < Width / 2 + 100; x++)
            {
                a += with[y * Width + x];
                b += without[y * Width + x];
            }
            float d = (a - b) / Mathf.Max(b, 1e-4f);
            if (Mathf.Abs(d) >= Seen) rows++;
            if (Mathf.Abs(d) > Mathf.Abs(most)) most = d;
        }
        return (rows, most);
    }

    static void Inset(Png png, Png without)
    {
        int x0 = Width / 2 - InsetW / 2, y0 = Height / 2 - 4;
        foreach (var (from, half, name) in new[] { (png, 0, "WITH THE FRONT"), (without, 1, "TODAY") })
        {
            var copy = new Vector3[InsetW * InsetH];
            for (int y = 0; y < InsetH; y++)
                for (int x = 0; x < InsetW; x++) copy[y * InsetW + x] = from.Get(x0 + x, y0 + y);
            int top = 500 + half * (InsetH * Zoom + 4) - 10;
            for (int y = 0; y < InsetH * Zoom; y++)
                for (int x = 0; x < InsetW * Zoom; x++)
                {
                    var c = copy[y / Zoom * InsetW + x / Zoom];
                    png.Set(40 + x, top + y, (byte)c.x, (byte)c.y, (byte)c.z);
                }
            Font.Write(png, 50, top + InsetH * Zoom - 18, name, 2, 255, 220, 60);
        }
        for (int x = x0; x < x0 + InsetW; x++)
        {
            png.Set(x, y0 - 1, 200, 40, 40);
            png.Set(x, y0 + InsetH, 200, 40, 40);
        }
    }

    public static IEnumerable<string> All(string folder)
    {
        yield return "| eye | the line's distance | rows of the sea changed by the line (3% or more) | most change in a row |";
        yield return "|---|---|---|---|";
        const float size = 0.55f, lead = 600f;
        foreach (var eye in Program.Eyes)
            foreach (float off in new[] { 1500f, 1000f, 700f, 400f, 200f })
            {
                float r = Storms.Radius(size);
                var f = new GustFrontTrial.Front { at = new Vector2(0f, r + lead + off), way = new Vector2(0f, -1f), radius = r, lead = lead, size = size, storm = 1f };
                var (png, with) = Render(eye.up, f, true);
                var (before, without) = Render(eye.up, f, false);
                var (rows, most) = Changed(with, without);
                yield return $"| {eye.name} | {off:0} m | {rows} | {100f * most:+0;-0}% |";
                if (off != 700f && off != 200f) continue;
                Inset(png, before);
                Font.Write(png, 10, 8, $"{eye.name.ToUpperInvariant()}  THE LINE {off:0} M OFF  RAIN {off + lead:0} M", 3, 20, 20, 20);
                png.Save(System.IO.Path.Combine(folder, $"{eye.name.Split(' ')[0].TrimEnd('\'', 's')}-{off:0}m.png"));
            }
    }
}
