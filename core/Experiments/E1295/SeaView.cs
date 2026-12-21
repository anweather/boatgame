using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

// A plain drawn view of the sea for experiment #1295: rays from an eye over the world's curved sea, the core's waves (SeaWaves) as slopes where the pixel can hold them and as roughness where it cannot, small ripples by the wind there (Cox and Munk's slopes), the sky reflected by Fresnel and haze toward the horizon; the calm's water glassy where its wind is dead.
public static class SeaView
{
    const int Width = 1280, Height = 720, Samples = 24, Zoom = 6, InsetW = 200, InsetH = 18;
    const float Seen = 0.03f, WindMetres = 5f, HazeMetres = 30000f, SeaStrength = 1.25f, Disc = 2500f;

    sealed class Waves
    {
        public float[] k, a, omega, phase;
        public Vector2[] dir;
    }

    static Waves From(int seed, float strength)
    {
        var w = SeaWeather.Default;
        w.windStrength = strength;
        w.windToward = new Vector2(0f, -1f);
        w.swellToward = new Vector2(0.6f, -0.8f);
        var sea = new SeaWaves();
        sea.Build(seed, w);
        sea.Advance(0.0);
        int n = sea.drawn;
        var o = new Waves { k = new float[n], a = new float[n], omega = new float[n], phase = new float[n], dir = new Vector2[n] };
        var span = sea.waves;
        for (int i = 0; i < n; i++)
        {
            o.k[i] = span[i].k;
            o.a[i] = span[i].a;
            o.omega[i] = span[i].omega;
            o.phase[i] = span[i].phase0;
            o.dir[i] = span[i].dir;
        }
        return o;
    }

    static void Slope(Waves w, Vector2 p, float foot, out Vector2 slope, out float rough)
    {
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
            float ph = w.phase[i] - w.k[i] * (w.dir[i].x * p.x + w.dir[i].y * p.y);
            slope += w.dir[i] * (ak * Mathf.Sin(ph));
        }
    }

    public interface IStill
    {
        float At(Vector2 p);
    }

    sealed class DiscStill : IStill
    {
        public List<CalmDiscTrial.Disc> discs;

        public float At(Vector2 p) => CalmDiscTrial.Glass(discs, p, 0.0);
    }

    sealed class TodayStill : IStill
    {
        public int seed;
        public PaceSettings pace;
        public double t;

        public float At(Vector2 p) => 1f - Mathf.Clamp01(Calm.Regional(seed, p, pace.Weather(t), pace));
    }

    sealed class NoneStill : IStill
    {
        public float At(Vector2 p) => 0f;
    }

    static Vector3 Sky(float e, bool overcast)
    {
        if (overcast)
        {
            float l = 0.85f * (1f + 2f * Mathf.Sin(Mathf.Max(e, 0f))) / 3f;
            return new Vector3(l * 0.96f, l * 0.98f, l);
        }
        var horizon = new Vector3(0.82f, 0.87f, 0.93f);
        var zenith = new Vector3(0.22f, 0.40f, 0.78f);
        return Vector3.Lerp(horizon, zenith, 1f - Mathf.Exp(-Mathf.Max(e, 0f) / 0.2f));
    }

    static Vector3 Water(bool overcast) => overcast ? new Vector3(0.025f, 0.035f, 0.04f) : new Vector3(0.012f, 0.04f, 0.06f);

    static readonly Vector2[] Offsets = MakeOffsets();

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

    static Vector3 Shade(Vector3 d, Vector2 slope, float variance, bool overcast)
    {
        var sum = Vector3.zero;
        float weights = 0f;
        float sigma = Mathf.Sqrt(variance);
        var water = Water(overcast);
        for (int k = 0; k < Samples; k++)
        {
            var s = slope + Offsets[k] * sigma;
            var n = new Vector3(-s.x, 1f, -s.y).normalized;
            float facing = -Vector3.Dot(d, n);
            if (facing <= 0f) continue;
            var r = d + 2f * facing * n;
            float e = Mathf.Asin(Mathf.Clamp(r.y, -1f, 1f));
            var sky = e > 0f ? Sky(e, overcast) : Sky(0f, overcast) * 0.85f;
            float f = 0.02f + 0.98f * Mathf.Pow(1f - facing, 5f);
            sum += (sky * f + water * (1f - f)) * facing;
            weights += facing;
        }
        return weights > 0f ? sum / weights : Sky(0f, overcast) * 0.85f;
    }

    static byte Tone(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(255f * Mathf.Pow(Mathf.Clamp01(v), 1f / 2.2f)), 0, 255);

    public sealed class Shot
    {
        public Png png;
        public float[] luminance;
    }

    static Shot Render(float eye, Vector2 at, Vector2 forward, IStill still, Waves windy, Waves calm, bool overcast)
    {
        float R = Program.WorldRadius, tan = Mathf.Tan(Program.Fov * 0.5f * Mathf.Deg2Rad);
        var right = new Vector2(forward.y, -forward.x);
        var luminance = new float[Width * Height];
        var png = new Png(Width, Height);
        Parallel.For(0, Height, y =>
        {
            for (int x = 0; x < Width; x++)
            {
                var c = Vector3.zero;
                for (int sy = 0; sy < 2; sy++)
                    for (int sx = 0; sx < 2; sx++)
                    {
                        float u = (x + 0.25f + 0.5f * sx - Width * 0.5f) / (Height * 0.5f) * tan;
                        float v = (Height * 0.5f - (y + 0.25f + 0.5f * sy)) / (Height * 0.5f) * tan;
                        var h2 = forward + right * u;
                        float len = Mathf.Sqrt(1f + u * u + v * v);
                        float b = v / len, cos = h2.magnitude / len;
                        var dh = h2.normalized;
                        c += Ray(eye, at, dh, b, cos, R, still, windy, calm, overcast);
                    }
                c /= 4f;
                luminance[y * Width + x] = 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;
                png.Set(x, y, Tone(c.x), Tone(c.y), Tone(c.z));
            }
        });
        return new Shot { png = png, luminance = luminance };
    }

    static Vector3 Ray(float eye, Vector2 at, Vector2 dh, float b, float cos, float R, IStill still, Waves windy, Waves calm, bool overcast)
    {
        if (b >= 0f) return Sky(Mathf.Asin(b), overcast);
        float a = cos * cos / (2f * R), disc = b * b - 4f * a * eye;
        if (disc < 0f) return Sky(0f, overcast);
        float t = (-b - Mathf.Sqrt(disc)) / (2f * a);
        float s = t * cos;
        float graze = Mathf.Max(Mathf.Asin(-b) - s / R, 1e-4f);
        var p = at + dh * s;
        float g = still.At(p);
        float foot = s * Program.Pixel / Mathf.Max(Mathf.Sin(graze), 0.02f);
        Slope(windy, p, foot, out var s1, out float r1);
        Slope(calm, p, foot, out var s2, out float r2);
        var slope = Vector2.Lerp(s1, s2, g);
        float u = WindMetres * (1f - g);
        float variance = Mathf.Lerp(r1, r2, g) + 0.003f + 0.00512f * u;
        var d = new Vector3(dh.x * Mathf.Cos(graze), -Mathf.Sin(graze), dh.y * Mathf.Cos(graze));
        var lit = Shade(d, slope, variance, overcast);
        float haze = 1f - Mathf.Exp(-s / HazeMetres);
        return Vector3.Lerp(lit, Sky(0f, overcast), haze);
    }

    static void Inset(Png png, Png without)
    {
        int x0 = Width / 2 - InsetW / 2, y0 = Height / 2 - 4;
        int ox = 10, oy = 40;
        for (int half = 0; half < 2; half++)
        {
            var from = half == 0 ? png : without;
            var copy = new Vector3[InsetW * InsetH];
            for (int y = 0; y < InsetH; y++)
                for (int x = 0; x < InsetW; x++) copy[y * InsetW + x] = from.Get(x0 + x, y0 + y);
            int top = oy + half * (InsetH * Zoom + 4);
            for (int y = -2; y < InsetH * Zoom + 2; y++)
                for (int x = -2; x < InsetW * Zoom + 2; x++)
                {
                    if (y < 0 || x < 0 || y >= InsetH * Zoom || x >= InsetW * Zoom)
                    {
                        png.Set(ox + x, top + y, 20, 20, 20);
                        continue;
                    }
                    var c = copy[(y / Zoom) * InsetW + x / Zoom];
                    png.Set(ox + x, top + y, (byte)c.x, (byte)c.y, (byte)c.z);
                }
            Font.Write(png, ox + InsetW * Zoom - 150, top + 6, half == 0 ? "THIS VIEW" : "NO CALM", 2, 200, 40, 40);
        }
        for (int x = x0 - 1; x <= x0 + InsetW; x++)
        {
            png.Set(x, y0 - 1, 200, 40, 40);
            png.Set(x, y0 + InsetH, 200, 40, 40);
        }
        for (int y = y0 - 1; y <= y0 + InsetH; y++)
        {
            png.Set(x0 - 1, y, 200, 40, 40);
            png.Set(x0 + InsetW, y, 200, 40, 40);
        }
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

    static void Label(Png png, string text)
    {
        for (int y = 0; y < 30; y++)
            for (int x = 0; x < Width; x++)
            {
                var c = png.Get(x, y) * 0.4f;
                png.Set(x, y, (byte)c.x, (byte)c.y, (byte)c.z);
            }
        Font.Write(png, 10, 8, text, 3, 255, 255, 255);
    }

    public static IEnumerable<string> All(PaceSettings pace, string folder)
    {
        var lines = new List<string>();
        var windy = From(1, SeaStrength);
        var calm = From(1, 0f);
        var centre = World.HomeCentre + new Vector2(30000f, 0f);
        var disc = new List<CalmDiscTrial.Disc> { new() { born = centre, velocity = Vector2.zero, start = -10000.0, life = 100000f, radius = Disc } };
        var after = new DiscStill { discs = disc };
        var forward = new Vector2(0f, 1f);
        lines.Add($"Drawn at 1280x720, 60 degrees up and down as the game's camera, the eye level; the insets at the top left are the red box round the horizon in the middle, {Zoom} times, this view over the same view with no calm. The sea: the core's waves for a wind level {SeaStrength} (about {WindMetres} m/s) with the default swell, its ripples by that wind; inside the calm the waves of no wind (the swell alone) and the ripples of none. The calm disc is 5 km across. The rows changed are the rows of the middle 200 columns whose brightness the calm moves by 3% or more against the same view with no calm.");
        lines.Add("");
        lines.Add("| view | sky | eye | to the near edge | rows changed by the calm (3% or more) | most change in a row |");
        lines.Add("|---|---|---|---|---|---|");
        var views = new List<(string file, string what, float eye, float off, bool before)>
        {
            ("raft-5km", "RAFT DECK  5 KM FROM THE EDGE", Program.RaftEye, 5000f, false),
            ("raft-2km", "RAFT DECK  2 KM FROM THE EDGE", Program.RaftEye, 2000f, false),
            ("raft-0.5km", "RAFT DECK  0.5 KM FROM THE EDGE", Program.RaftEye, 500f, false),
            ("raft-edge", "RAFT DECK  AT THE EDGE  50 M OUT", Program.RaftEye, 50f, false),
            ("nest-5km", "SHIP CROWS NEST  5 KM FROM THE EDGE", Program.NestEye, 5000f, false),
            ("nest-2km", "SHIP CROWS NEST  2 KM FROM THE EDGE", Program.NestEye, 2000f, false),
            ("today-raft-2km", "TODAY  RAFT DECK  2 KM FROM THE HALF WIND LINE", Program.RaftEye, 2000f, true),
            ("today-raft-0.5km", "TODAY  RAFT DECK  0.5 KM FROM THE HALF WIND LINE", Program.RaftEye, 500f, true),
        };
        var (todaySeed, todayAt, todayTime, todayHalf, todayWay) = FindToday(pace);
        var strips = new List<(string label, Png with, Png without)>();
        foreach (bool overcast in new[] { false, true })
            foreach (var v in views)
            {
                Vector2 at;
                IStill still;
                Vector2 look;
                if (v.before)
                {
                    look = todayWay;
                    at = todayAt - todayWay * (todayHalf + v.off);
                    still = new TodayStill { seed = todaySeed, pace = pace, t = todayTime };
                }
                else
                {
                    look = forward;
                    at = centre - forward * (Disc + v.off);
                    still = after;
                }
                var shot = Render(v.eye, at, look, still, windy, calm, overcast);
                var bare = Render(v.eye, at, look, new NoneStill(), windy, calm, overcast);
                var (rows, most) = Changed(shot.luminance, bare.luminance);
                strips.Add((v.what + "  " + (overcast ? "OVERCAST" : "CLEAR"), Crop(shot.png), Crop(bare.png)));
                Inset(shot.png, bare.png);
                string sky = overcast ? "overcast" : "clear";
                Label(shot.png, v.what + "  " + sky.ToUpperInvariant());
                string file = $"view-{v.file}-{sky}.png";
                shot.png.Save(Path.Combine(folder, file));
                lines.Add($"| {file} | {sky} | {v.eye:0.0} m | {v.off:0} m | {rows} | {most:+0%;-0%;0%} |");
            }
        Sheet(strips, Path.Combine(folder, "sheet-horizon.png"));
        return lines;
    }

    const int SheetZoom = 4, SheetW = 260, SheetH = 14;

    static Png Crop(Png from)
    {
        var o = new Png(SheetW, SheetH);
        int x0 = Width / 2 - SheetW / 2, y0 = Height / 2 - 3;
        for (int y = 0; y < SheetH; y++)
            for (int x = 0; x < SheetW; x++)
            {
                var c = from.Get(x0 + x, y0 + y);
                o.Set(x, y, (byte)c.x, (byte)c.y, (byte)c.z);
            }
        return o;
    }

    static void Sheet(List<(string label, Png with, Png without)> strips, string path)
    {
        int w = SheetW * SheetZoom * 2 + 30, rowH = SheetH * SheetZoom + 26;
        var png = new Png(w, 40 + strips.Count * rowH);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < w; x++) png.Set(x, y, 245, 245, 242);
        Font.Write(png, 10, 10, "THE HORIZON IN THE MIDDLE OF EACH VIEW  " + SheetZoom + " TIMES: LEFT WITH THE CALM  RIGHT THE SAME VIEW WITH NO CALM", 2, 30, 30, 30);
        for (int k = 0; k < strips.Count; k++)
        {
            int top = 40 + k * rowH;
            Font.Write(png, 10, top, strips[k].label, 2, 30, 30, 30);
            for (int half = 0; half < 2; half++)
            {
                var src = half == 0 ? strips[k].with : strips[k].without;
                int left = 10 + half * (SheetW * SheetZoom + 10);
                for (int y = 0; y < SheetH * SheetZoom; y++)
                    for (int x = 0; x < SheetW * SheetZoom; x++)
                    {
                        var c = src.Get(x / SheetZoom, y / SheetZoom);
                        png.Set(left + x, top + 14 + y, (byte)c.x, (byte)c.y, (byte)c.z);
                    }
            }
        }
        png.Save(path);
    }

    static (int seed, Vector2 site, double t, float half, Vector2 way) FindToday(PaceSettings pace)
    {
        int seed = 1;
        var site = Calm.SiteOf(seed, World.HomeCentre + new Vector2(30000f, 0f), pace);
        double t = 2.0 * pace.DaySeconds;
        for (int k = 0; k < 20000; k++, t += 20.0)
            if (Calm.Regional(seed, site, pace.Weather(t), pace) <= 0.001f && Calm.Regional(seed, site, pace.Weather(t + 60.0), pace) <= 0.001f) break;
        var way = new Vector2(0f, 1f);
        float half = 0f;
        for (float r = 0f; r < 20000f; r += 25f)
            if (Calm.Regional(seed, site - way * r, pace.Weather(t), pace) >= 0.5f)
            {
                half = r;
                break;
            }
        return (seed, site, t, half, way);
    }
}
