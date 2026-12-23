using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1461: wisps of fog drifting past, how much of them shows against the fog's one grey as the issue asks and with the wisps' own shade, what wind blows in the fogs that come and how fast the raft and the ship sail in it, what way and how fast the wisps go past each boat, what an eye watching them would take the wind's way to be, and drawn frames. dotnet run -c Release --project core/Experiments/E1461 -- <folder>
public static class Program
{
    const float See = 40f, RaftEye = 1.8f, WheelEye = 6.7f, Fog = 0.5f, Shade = 0.12f, Knot = 0.5144f, Watched = 0.4f;
    const int Truth = 48, Round = 180;
    static readonly StringWriter log = new();
    static readonly WispsTrial wide = new(1, 40f), middling = new(1, 20f), small = new(1, 10f);

    static void Say(FormattableString s) => Say(s.ToString(CultureInfo.InvariantCulture));

    static void Say(string s)
    {
        Console.WriteLine(s);
        log.WriteLine(s);
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1461";
        Directory.CreateDirectory(folder);
        Say("# #1461: wisps of fog drifting past, the numbers");
        Say("");
        Shows();
        Views();
        Steps();
        float wind = Winds();
        var boats = Boats(wind);
        Past(boats, wind);
        Film(Path.Combine(folder, "sheet-wisps.png"), wind);
        File.WriteAllText(Path.Combine(folder, "numbers.md"), log.ToString());
    }

    static Vector3 Way(float bearing, float up)
    {
        float b = bearing * Mathf.Deg2Rad, u = up * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(b) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Cos(b) * Mathf.Cos(u));
    }

    static float Sea(Vector3 p) => 0.10f * (1f + 0.15f * Mathf.Sin(p.x * 1.1f + 1.7f * Mathf.Sin(p.z * 0.5f)));

    static float Seen(Vector3 eye, Vector3 way, Vector3 carried, WispsTrial.Look look) => Seen(wide, eye, way, carried, look);

    static float Seen(WispsTrial wisps, Vector3 eye, Vector3 way, Vector3 carried, WispsTrial.Look look)
    {
        if (way.y < 0f)
        {
            float far = eye.y / -way.y;
            return wisps.Along(eye, way, far, Sea(eye + way * far), carried, See, look, Fog);
        }
        float over = 0f;
        if (look.wisps)
            for (int k = 0; k < 6; k++) over += wisps.At(eye + way * ((k + 0.5f) / 6f * WispsTrial.FogTall / Mathf.Max(way.y, 0.3f)) - carried) / 6f;
        float sky = Mathf.Exp(-WispsTrial.SkyDepthInFog * (1f + WispsTrial.Most * over) / Mathf.Max(way.y, WispsTrial.LowestRise));
        float fogged = wisps.Along(eye, way, 1e6f, Fog, carried, See, look, Fog);
        return Mathf.Lerp(fogged, Fog * 0.6f, sky);
    }

    static float Rms(float eyeHigh, float from, float to, WispsTrial.Look look)
    {
        double sum = 0.0, level = 0.0;
        int n = 0;
        var plain = new WispsTrial.Look(false, 0f, look.steps);
        for (int b = 0; b < 360; b += 5)
            for (float up = from; up <= to; up += (to - from) / 6f)
                for (int k = 0; k < 4; k++)
                {
                    var eye = new Vector3(0f, eyeHigh, 0f);
                    var way = Way(b, up);
                    float was = Seen(eye, way, default, plain), now = Seen(eye, way, new Vector3(311f * k, 0f, 177f * k), look);
                    sum += (now - was) * (now - was);
                    level += was;
                    n++;
                }
        return (float)(Math.Sqrt(sum / n) / (level / n));
    }

    static readonly (string name, float eye, float from, float to)[] Bands =
    {
        ("the near sea, 5 to 15 m off, from the raft", RaftEye, -20f, -7f),
        ("the far sea, 15 to 40 m off, from the raft", RaftEye, -7f, -2.6f),
        ("level to 15 degrees up", RaftEye, 0.5f, 15f),
        ("40 to 80 degrees up", RaftEye, 40f, 80f),
    };

    static void Shows()
    {
        Say("## How much of the wisps shows");
        Say("");
        Say("The spread (rms) the wisps put on the picture's brightness, as a share of it, at a fog's thickest: patches about 40 m across, the thickness up and down by a third at most. An eye needs about 1 to 2% to see a soft, wide change.");
        Say("");
        Say("| where | thickness alone, as the issue asks | with the wisps' own shade, 12% at most | 25% at most |");
        Say("|---|---|---|---|");
        foreach (var (name, eye, from, to) in Bands)
            Say($"| {name} | {100f * Rms(eye, from, to, new(true, 0f, Truth)):0.0}% | {100f * Rms(eye, from, to, new(true, Shade, Truth)):0.0}% | {100f * Rms(eye, from, to, new(true, 0.25f, Truth)):0.0}% |");
        Say("");
    }

    static float InAView(WispsTrial wisps, float shade)
    {
        var each = new float[72];
        Parallel.For(0, each.Length, v =>
        {
            double sum = 0.0, square = 0.0;
            int n = 0;
            for (float b = -50f; b <= 50f; b += 5f)
                for (float up = 2f; up <= 30f; up += 4f)
                {
                    float s = Seen(wisps, new Vector3(0f, RaftEye, 0f), Way(b + 45f * v, up), new Vector3(311f * v, 0f, 177f * v), new(true, shade, 24)) - Seen(wisps, new Vector3(0f, RaftEye, 0f), Way(b + 45f * v, up), default, new(false, 0f, 24));
                    sum += s;
                    square += s * s;
                    n++;
                }
            each[v] = (float)Math.Sqrt(Math.Max(0.0, square / n - sum / n * (sum / n))) / Fog;
        });
        return each.Average();
    }

    static void Views()
    {
        Say("## What one view of the grey shows, by the size of the patches");
        Say("");
        Say("The spread inside one screen's view (100 degrees wide, 2 to 30 up), the view's own mean taken out, since a patch wider than the view only makes the whole of it a little lighter or darker:");
        Say("");
        Say("| patches | thickness alone | 12% shade | 25% shade | 40% shade |");
        Say("|---|---|---|---|---|");
        foreach (var (name, w) in new[] { ("40 m", wide), ("20 m", middling), ("10 m", small) })
            Say($"| {name} | {100f * InAView(w, 0f):0.0}% | {100f * InAView(w, Shade):0.0}% | {100f * InAView(w, 0.25f):0.0}% | {100f * InAView(w, 0.4f):0.0}% |");
        Say("");
    }

    static void Steps()
    {
        Say("## How many steps a ray needs");
        Say("");
        Say($"Off the {Truth} step answer, the 25% shade, rms and at most, as a share of the fog's brightness, over the sea and level views from the raft:");
        Say("");
        Say("| patches | steps | rms | at most |");
        Say("|---|---|---|---|");
        foreach (var (name, w) in new[] { ("40 m", wide), ("10 m", small) })
        foreach (int steps in new[] { 3, 4, 6, 8, 12 })
        {
            double sum = 0.0;
            float most = 0f;
            int n = 0;
            for (int b = 0; b < 360; b += 5)
                for (float up = -20f; up <= 15f; up += 1.7f)
                {
                    var eye = new Vector3(0f, RaftEye, 0f);
                    var way = Way(b, up);
                    float off = (Seen(w, eye, way, default, new(true, 0.25f, steps)) - Seen(w, eye, way, default, new(true, 0.25f, Truth)) - Seen(w, eye, way, default, new(false, 0f, steps)) + Seen(w, eye, way, default, new(false, 0f, Truth))) / Fog;
                    sum += off * off;
                    most = Mathf.Max(most, Mathf.Abs(off));
                    n++;
                }
            Say($"| {name} | {steps} | {100.0 * Math.Sqrt(sum / n):0.00}% | {100f * most:0.0}% |");
        }
        Say("");
    }

    static float Winds()
    {
        var pace = PaceSettings.Default;
        var found = new List<float>[3];
        Parallel.For(1, 4, seed =>
        {
            var at = IslandPlan.Home(seed).DockHead + new Vector2(1500f, 0f);
            var s = new WeatherCells.Systems();
            var speeds = found[seed - 1] = new List<float>();
            foreach (var spell in WeatherKinds.Spells(global::Fog.Weather, seed, at, 0.0, 30 * pace.DaySeconds, pace))
                for (double t = spell.comes; t < spell.goes; t += 30.0)
                {
                    WeatherCells.Now(seed, pace.Weather(t), pace, at, s, WeatherAhead.Near);
                    speeds.Add(WeatherCells.Wind(seed, at, s).magnitude);
                }
        });
        var all = found.SelectMany(f => f).OrderBy(v => v).ToList();
        float median = all[all.Count / 2];
        Say("## The wind in the fogs that come");
        Say("");
        Say($"1.5 km off the home dock, seeds 1 to 3, 30 days, every 30 s of a fog ({all.Count} looks): median {median:0.0} m/s, the lightest tenth under {all[all.Count / 10]:0.0}, the strongest tenth over {all[all.Count * 9 / 10]:0.0}, the most {all[^1]:0.0}. Under 0.3 m/s (dead still) {100f * all.Count(v => v < 0.3f) / all.Count:0}% of the time.");
        Say("");
        return median;
    }

    readonly struct Going
    {
        public readonly string name;
        public readonly float off, speed;

        public Going(string name, float off, float speed)
        {
            this.name = name;
            this.off = off;
            this.speed = speed;
        }
    }

    static List<Going> Boats(float wind)
    {
        float level = Mathf.Max(0f, (wind - 1f) / 3f);
        var ship = new float[3];
        float raft = 0f;
        var jobs = new Action[] { () => raft = QuickRun.Sailed(0, 60f, level).down, () => ship[0] = QuickRun.ShipSailed(BoatDesign.Ship, 0, level, 330f).knots * Knot, () => ship[2] = QuickRun.ShipSailed(BoatDesign.Ship, 2, level, 330f).knots * Knot };
        Parallel.ForEach(jobs, j => j());
        return new List<Going>
        {
            new("either boat lying still", 180f, 0f),
            new("raft running before it", 180f, raft),
            new("raft across it", 90f, raft * 8.2f / 8f),
            new("raft close to it, 60 degrees off", 60f, raft * 6f / 8f),
            new("raft rowed straight into it", 0f, 4.79f * Knot),
            new("ship running before it", 180f, ship[2]),
            new("ship across it", 90f, ship[0]),
        };
    }

    static void Past(List<Going> boats, float wind)
    {
        Say($"## What goes past each boat, in the fogs' median wind of {wind:0.0} m/s");
        Say("");
        Say("The boats' speeds: the raft running, the ship running and across from the core's own sailing in that wind; the raft on other courses by her fresh-wind ratios (#1143's table); rowed, her speed in a calm. The wisps go past at the wind less the boat's way. \"Read as\": the wisps' way and speed as found from two drawn turns of the level fog 0.4 s apart (the 12% shade), by fitting one steady drift to how the brightness changes. \"Off the true wind\": how wrong a crew would be who took the wisps' way over the boat for the wind's.");
        Say("");
        Say("| boat | her speed m/s | wisps go past at m/s | abeam, 20 m off, degrees a second | off the true wind, degrees | read as, m/s | read off the wisps' true way, degrees |");
        Say("|---|---|---|---|---|---|---|");
        foreach (var b in boats)
        {
            var toward = new Vector2(0f, 1f) * wind;
            float head = (180f - b.off) * Mathf.Deg2Rad;
            var way = new Vector2(Mathf.Sin(head), Mathf.Cos(head)) * b.speed;
            var past = toward - way;
            var read = Read(past);
            string off = past.magnitude < 0.05f ? "-" : Vector2.Angle(past, toward).ToString("0", CultureInfo.InvariantCulture);
            Say($"| {b.name} | {b.speed:0.0} | {past.magnitude:0.0} | {past.magnitude / 20f * Mathf.Rad2Deg:0.0} | {off} | {read.magnitude:0.0} | {(past.magnitude < 0.05f ? 0f : Vector2.Angle(read, past)):0} |");
        }
        Say("");
    }

    static Vector2 Read(Vector2 past)
    {
        double xx = 0, xy = 0, yy = 0, xt = 0, yt = 0;
        var gate = new object();
        var look = new WispsTrial.Look(true, Shade, 16);
        const float near = 0.5f;
        Parallel.For(0, 12, k =>
        {
            double axx = 0, axy = 0, ayy = 0, axt = 0, ayt = 0;
            var place = new Vector3(211f * k, 0f, 97f * k);
            for (int b = 0; b < Round; b++)
                foreach (float up in new[] { 2f, 6f, 10f })
                {
                    var way = Way(360f * b / Round, up);
                    float At(float x, float z, float t) => Seen(new Vector3(x, RaftEye, z), way, place + new Vector3(past.x, 0f, past.y) * t, look);
                    float dx = (At(near, 0f, 0f) - At(-near, 0f, 0f)) / (2f * near), dz = (At(0f, near, 0f) - At(0f, -near, 0f)) / (2f * near), dt = (At(0f, 0f, Watched) - At(0f, 0f, 0f)) / Watched;
                    axx += dx * dx;
                    axy += dx * dz;
                    ayy += dz * dz;
                    axt -= dx * dt;
                    ayt -= dz * dt;
                }
            lock (gate)
            {
                xx += axx;
                xy += axy;
                yy += ayy;
                xt += axt;
                yt += ayt;
            }
        });
        double det = xx * yy - xy * xy;
        return new Vector2((float)((xt * yy - yt * xy) / det), (float)((yt * xx - xt * xy) / det));
    }

    static byte Srgb(float v)
    {
        v = Mathf.Clamp01(v);
        return (byte)(255f * (v <= 0.0031308f ? 12.92f * v : 1.055f * Mathf.Pow(v, 1f / 2.4f) - 0.055f));
    }

    static void Film(string path, float wind)
    {
        const int W = 300, H = 170, Gap = 16, Frames = 4;
        const float Apart = 3f, Tall = 60f;
        var rows = new (string name, WispsTrial of, WispsTrial.Look look)[] { ("today", wide, new(false, 0f, 16)), ("40 m patches, thickness alone, as asked", wide, new(true, 0f, 16)), ("40 m patches, 25% shade", wide, new(true, 0.25f, 16)), ("10 m patches, 25% shade", small, new(true, 0.25f, 32)), ("10 m patches, 40% shade", small, new(true, 0.4f, 32)) };
        var png = new Png(Frames * (W + 4), rows.Length * (H + Gap));
        float tan = Mathf.Tan(Tall * 0.5f * Mathf.Deg2Rad);
        for (int r = 0; r < rows.Length; r++)
        {
            Font.Write(png, 4, r * (H + Gap) + 3, FormattableString.Invariant($"{rows[r].name}: raft lying still, a {wind:0.0} m/s wind from the left, {Apart:0} s apart"), 2, 255, 255, 255);
            int top = r * (H + Gap) + Gap;
            var look = rows[r].look;
            Parallel.For(0, H, y =>
            {
                for (int f = 0; f < Frames; f++)
                    for (int x = 0; x < W; x++)
                    {
                        var d = new Vector3((2f * (x + 0.5f) / W - 1f) * tan * W / H, (1f - 2f * (y + 0.5f) / H) * tan + 0.06f, 1f).normalized;
                        float v = Seen(rows[r].of, new Vector3(0f, RaftEye, 0f), d, new Vector3(wind * Apart * f, 0f, 0f), look);
                        png.Set(f * (W + 4) + x, top + y, Srgb(v * 0.97f), Srgb(v), Srgb(v * 1.03f));
                    }
            });
        }
        png.Save(path);
    }
}
