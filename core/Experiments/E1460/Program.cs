using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1460: a fog lit from the sun's side, how bright a real fog is on each bearing against the game's one grey, what the issue's rule and a rule fitted to the real fog give, how closely a player could point to the sun by each, how high the sun stands in the fogs that come, and drawn turns round the raft. dotnet run -c Release --project core/Experiments/E1460 -- <folder>
public static class Program
{
    const int Ways = 24, Paths = 40000;
    const float LevelUp = 2f, Forward = 0.7f, Back = -0.3f, BackShare = 0.15f, SkyDepthInFog = 3f, LowestRise = 0.02f, RealDepth = 7.5f, Exposure = 14f, SunIntensity = 1.25f, DiscShines = 20f, HazeLook = 0.2f, Told = 1.7308f, See = 40f;
    static readonly float[] Suns = { 10f, 30f, 60f };
    static readonly float[] Depths = { SkyDepthInFog, RealDepth };
    static readonly StringWriter log = new();

    static void Say(FormattableString s) => Say(s.ToString(CultureInfo.InvariantCulture));

    static void Say(string s)
    {
        Console.WriteLine(s);
        log.WriteLine(s);
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1460";
        Directory.CreateDirectory(folder);
        Say("# #1460: a fog lit from the sun's side, the numbers");
        Say("");
        Today();
        IssuesRule();
        var share = Real();
        SunInFogs();
        foreach (float sun in Suns) Sheet(sun, share, Path.Combine(folder, FormattableString.Invariant($"turn-sun-{sun:0}.png")));
        File.WriteAllText(Path.Combine(folder, "numbers.md"), log.ToString());
    }

    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    static Vector3 Clear(Vector3 way, float sun) => Atmosphere.Sky(way, FogLightTrial.Way(0f, sun)) * (Exposure * SunIntensity);

    static Vector3 Grey(float sun)
    {
        var sum = Vector3.zero;
        for (int k = 0; k < Ways; k++) sum += Clear(FogLightTrial.Way(360f * k / Ways, 0.2f), sun) / Ways;
        float l = Luminance(sum);
        return new Vector3(0.98f * l, l, 1.02f * l);
    }

    static float DepthOf(float look) => SkyDepthInFog * look * look * look;

    static float ThroughSky(float depth, float up) => Mathf.Exp(-depth / Mathf.Max(up, LowestRise));

    static void Today()
    {
        Say("## Today: the fog's own colour at the horizon, toward the sun against away from it");
        Say("");
        Say("The sky just over the line mixed to the fog's grey as `SkyOver.hlsl` mixes it, in a clear sky; and the sun's own disc against the grey round it.");
        Say("");
        Say("| fog's look | depth | sun 10 degrees up | 30 | 60 | the disc over the grey, 10 | 30 | 60 |");
        Say("|---|---|---|---|---|---|---|---|");
        foreach (float look in new[] { HazeLook, 0.3f, 0.4f, 0.5f, 1f })
        {
            float depth = DepthOf(look), left = ThroughSky(depth, 0.003f);
            var ring = Suns.Select(sun =>
            {
                float grey = Luminance(Grey(sun)), toward = Luminance(Clear(FogLightTrial.Way(0f, 0.2f), sun)), away = Luminance(Clear(FogLightTrial.Way(180f, 0.2f), sun));
                return FormattableString.Invariant($"{Mathf.Lerp(grey, toward, left) / Mathf.Lerp(grey, away, left):0.00}x");
            });
            var disc = Suns.Select(sun =>
            {
                float up = Mathf.Sin(sun * Mathf.Deg2Rad), shines = Luminance(Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, up)) * SunIntensity * DiscShines;
                return FormattableString.Invariant($"+{100f * shines * ThroughSky(depth, up) / Luminance(Grey(sun)):0}%");
            });
            Say($"| {(look == HazeLook ? "the haze before it, 0.2" : look == 1f ? "the thickest, 1" : look.ToString("0.0", CultureInfo.InvariantCulture))} | {depth.ToString("0.00", CultureInfo.InvariantCulture)} | {string.Join(" | ", ring)} | {string.Join(" | ", disc)} |");
        }
        Say("");
    }

    static float Mix(float cos, float g) => (1f - BackShare) * FogLightTrial.Phase(cos, g) + BackShare * FogLightTrial.Phase(cos, Back);

    static float[] Rule(float sun, float g, float share, int ways)
    {
        var toSun = FogLightTrial.Way(0f, sun);
        var m = Enumerable.Range(0, ways).Select(k => Mix(Vector3.Dot(FogLightTrial.Way(360f * k / ways, 0f), toSun), g)).ToArray();
        float mean = m.Average();
        return m.Select(v => 1f + share * (v / mean - 1f)).ToArray();
    }

    static float Contrast(float[] round) => round[0] / round[round.Length / 2];

    static string Within(float[] round, float notices)
    {
        int n = round.Length, wide = 0;
        float most = round.Max();
        for (int k = 0; k <= n / 2; k++) if (round[k] >= most * (1f - notices)) wide = k;
        return wide == n / 2 ? "anywhere" : FormattableString.Invariant($"{360f * wide / n:0}");
    }

    static void IssuesRule()
    {
        Say("## The issue's rule at the thickest");
        Say("");
        Say("The mixed phase (0.85 of g 0.7, 0.15 of g -0.3) with its strength taken as `SunThroughFog`, `exp(-3 / sin(sun's height))`.");
        Say("");
        Say("| sun | the sun's light left | toward against away |");
        Say("|---|---|---|");
        foreach (float sun in Suns)
        {
            float left = Mathf.Exp(-SkyDepthInFog / Mathf.Sin(sun * Mathf.Deg2Rad));
            Say($"| {sun:0} | {left:0.0000000} | {Contrast(Rule(sun, Forward, left, 360)):0.000}x |");
        }
        Say("");
    }

    static float[] Smooth(float[] half)
    {
        int n = half.Length;
        return half.Select((_, k) => 0.25f * half[(k + n - 1) % n] + 0.5f * half[k] + 0.25f * half[(k + 1) % n]).ToArray();
    }

    static (float g, float share, float off) Fitted(float[] real, float sun, float fixedG = float.NaN)
    {
        (float g, float share, float off) best = (0f, 0f, float.MaxValue);
        for (float g = float.IsNaN(fixedG) ? 0.1f : fixedG; g <= (float.IsNaN(fixedG) ? 0.8f : fixedG); g += 0.05f)
        {
            var one = Rule(sun, g, 1f, real.Length);
            float top = 0f, under = 0f;
            for (int k = 0; k < real.Length; k++)
            {
                top += (one[k] - 1f) * (real[k] - 1f);
                under += (one[k] - 1f) * (one[k] - 1f);
            }
            float share = top / under, off = 0f;
            for (int k = 0; k < real.Length; k++) off += Mathf.Pow(1f + share * (one[k] - 1f) - real[k], 2f) / real.Length;
            if (off < best.off) best = (g, share, off);
        }
        return (best.g, best.share, Mathf.Sqrt(best.off));
    }

    static Dictionary<(float depth, float sun), (float g, float share)> Real()
    {
        Say("## A real fog: droplets that scatter forward (g 0.85), a dark sea under it, light followed through every scattering");
        Say("");
        Say($"Brightness at {LevelUp:0} degrees up on each bearing off the sun, over the mean; {2 * Paths} paths a bearing and side. Depth 3 is the game's own depth of fog over the eye; 7.5 is a fog you see 40 m in, 100 m deep. \"Pointed within\": how far off the sun, in degrees, a player could point and still be looking at fog no more than 5% (10%) dimmer than its brightest.");
        Say("");
        Say("| depth | sun | 0 | 30 | 60 | 90 | 120 | 150 | 180 | toward against away | pointed within, 5% | 10% | best fit g, strength (rms off) | strength with g 0.7 (rms off) |");
        Say("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        var fits = new Dictionary<(float, float), (float, float)>();
        int key = 1460;
        foreach (float depth in Depths)
            foreach (float sun in Suns)
            {
                var round = Smooth(FogLightTrial.Round(LevelUp, sun, depth, Ways, Paths, key));
                key += 100;
                float mean = round.Average();
                var real = round.Select(v => v / mean).ToArray();
                var fit = Fitted(real, sun);
                var asked = Fitted(real, sun, Forward);
                var drawn = Rule(sun, fit.g, fit.share, 360);
                fits[(depth, sun)] = (fit.g, fit.share);
                Say($"| {depth.ToString("0.0", CultureInfo.InvariantCulture)} | {sun:0} | {string.Join(" | ", new[] { 0, 2, 4, 6, 8, 10, 12 }.Select(k => real[k].ToString("0.00", CultureInfo.InvariantCulture)))} | {Contrast(real).ToString("0.00", CultureInfo.InvariantCulture)}x | {Within(drawn, 0.05f)} | {Within(drawn, 0.1f)} | {FormattableString.Invariant($"{fit.g:0.00}, {fit.share:0.00} ({fit.off:0.00})")} | {FormattableString.Invariant($"{asked.share:0.00} ({asked.off:0.00})")} |");
            }
        Say("");
        Say("The same at 25 degrees up, where a player looks up into it:");
        Say("");
        Say("| depth | sun | toward against away |");
        Say("|---|---|---|");
        foreach (float depth in Depths)
            foreach (float sun in Suns)
            {
                var round = Smooth(FogLightTrial.Round(25f, sun, depth, Ways, Paths / 4, key));
                key += 100;
                Say($"| {depth:0.0} | {sun:0} | {Contrast(round):0.00}x |");
            }
        Say("");
        return fits;
    }

    static void SunInFogs()
    {
        var pace = PaceSettings.Default;
        var bands = new (string name, float from, float to)[] { ("under the line", -90f, 0f), ("0 to 5", 0f, 5f), ("5 to 20", 5f, 20f), ("20 to 45", 20f, 45f), ("over 45", 45f, 91f) };
        var counts = new int[bands.Length];
        var fogs = new int[3];
        Parallel.For(1, 4, seed =>
        {
            var at = IslandPlan.Home(seed).DockHead;
            var spells = WeatherKinds.Spells(Fog.Weather, seed, at, 0.0, 40 * pace.DaySeconds, pace).Where(s => !double.IsNaN(s.goes)).ToList();
            fogs[seed - 1] = spells.Count;
            foreach (var s in spells)
                for (double t = s.comes; t < s.goes; t += 5.0)
                {
                    float high = Mathf.Asin(Sky.SunDirection(pace.HourAt(t, 0f, at), Sky.DefaultLatitude).y) * Mathf.Rad2Deg;
                    for (int b = 0; b < bands.Length; b++) if (high >= bands[b].from && high < bands[b].to) System.Threading.Interlocked.Increment(ref counts[b]);
                }
        });
        Say("## Where the sun stands while a fog lies at home");
        Say("");
        Say($"Seeds 1 to 3, 40 days each, {fogs.Sum()} fogs, the share of the time in them:");
        Say("");
        Say("| sun's height, degrees | share of the fogs' time |");
        Say("|---|---|");
        for (int b = 0; b < bands.Length; b++) Say($"| {bands[b].name} | {100f * counts[b] / counts.Sum():0}% |");
        Say("");
    }

    static float Srgb(float v)
    {
        v = Mathf.Clamp01(v);
        return 255f * (v <= 0.0031308f ? 12.92f * v : 1.055f * Mathf.Pow(v, 1f / 2.4f) - 0.055f);
    }

    static void Sheet(float sun, Dictionary<(float depth, float sun), (float g, float share)> fits, string path)
    {
        const int Views = 8, W = 170, H = 150, Gap = 16;
        const float Tall = 56f, Pitch = 9f, GreyAs = 0.45f;
        var toSun = FogLightTrial.Way(0f, sun);
        float grey = Luminance(Grey(sun)), eased = GreyAs / grey;
        var through = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, toSun.y);
        var warm = through / Mathf.Max(Luminance(through), 1e-4f);
        var rows = new (string name, float g, float share)[] { ("today", 0f, 0f), ("lit as a real fog 100 m deep", fits[(RealDepth, sun)].g, fits[(RealDepth, sun)].share), ("lit as a fog of the game's own depth", fits[(SkyDepthInFog, sun)].g, fits[(SkyDepthInFog, sun)].share) };
        var png = new Png(Views * (W + 4), rows.Length * (H + Gap));
        for (int r = 0; r < rows.Length; r++)
        {
            var row = rows[r];
            Font.Write(png, 4, r * (H + Gap) + 3, FormattableString.Invariant($"{row.name}, sun {sun:0} up. each view 45 further round, from the sun's bearing"), 2, 255, 255, 255);
            float mean = Enumerable.Range(0, 360).Select(k => Mix(Vector3.Dot(FogLightTrial.Way(k, 0f), toSun), row.g)).Average();
            int top = r * (H + Gap) + Gap;
            Parallel.For(0, Views, view =>
            {
                var forward = FogLightTrial.Way(45f * view, Pitch);
                var right = Vector3.Cross(Vector3.up, forward).normalized;
                var up = Vector3.Cross(forward, right);
                float tan = Mathf.Tan(Tall * 0.5f * Mathf.Deg2Rad);
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        var d = (forward + right * ((2f * (x + 0.5f) / W - 1f) * tan * W / H) + up * ((1f - 2f * (y + 0.5f) / H) * tan)).normalized;
                        var level = new Vector3(d.x, 0f, d.z).normalized;
                        float more = row.share * (Mix(Vector3.Dot(level, toSun), row.g) / mean - 1f), glow = Mathf.Max(more, 0f);
                        var fog = (new Vector3(0.98f, 1f, 1.02f) * (1f + more - glow) + warm * glow) * GreyAs;
                        Vector3 c;
                        if (d.y > 0f)
                        {
                            var sky = Clear(d, sun);
                            if (Vector3.Dot(d, toSun) > 0.9997f) sky += through * (SunIntensity * DiscShines);
                            c = Vector3.Lerp(fog, sky * eased, ThroughSky(SkyDepthInFog, d.y));
                        }
                        else
                        {
                            float far = 1.8f / -d.y, thick = Told * far / See;
                            float ripple = 1f + 0.25f * Mathf.Sin(d.x * far * 2.1f + 1.7f * Mathf.Sin(d.z * far * 0.9f)) * Mathf.Exp(-far / 12f);
                            c = Vector3.Lerp(fog, new Vector3(0.07f, 0.12f, 0.15f) * ripple, Mathf.Exp(-thick * thick));
                        }
                        png.Set(view * (W + 4) + x, top + y, (byte)Srgb(c.x), (byte)Srgb(c.y), (byte)Srgb(c.z));
                    }
            });
        }
        png.Save(path);
    }
}
