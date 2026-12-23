// The sky over a crew at each minute it plays (the brief of 2026-12-23, docs/research/skies-of-an-evening): where the evening's own passages, calls and waits put it at that minute of the world's clock, and there the game's own weather (WeatherHereNow), the sun and the moon (Sky.SunDirection and Sky.NightSky's sums), the nearest storm, the fog, the wind, and the share of the sky the low cloud covers overhead and round about (the shader's footprints, SkyCommon.hlsl, counted); a table a seed. `later` begins each seed's weather, moon and hour some days on, as an evening after the first would; `slowSun=<degrees under the line>,<over it>` slows the sun between them (SlowSun).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public readonly struct Passed
{
    public readonly double played, minutes, world, seconds;
    public readonly Vector2 at;
    public readonly int place;
    public readonly string what;

    public Passed(double played, double minutes, double world, double seconds, Vector2 at, int place, string what)
    {
        this.played = played;
        this.minutes = minutes;
        this.world = world;
        this.seconds = seconds;
        this.at = at;
        this.place = place;
        this.what = what;
    }
}

public static class EveningSkies
{
    const float MonthDays = 8f, NearLand = 2000f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public const string Heads = "seed,crew,players,minute,world,x,z,doing,place,hour,sun,moon,lit,humidity,overcast,tops,storm,size,high,mid,stratus,rainSheet,cirrus,rain,fog,see,wind,sea,calm,stormKm,stormSize,stormBuilt,cover,round,most,times,island";

    public static void Keep(string folder, int from, int to, int every, string[] asked)
    {
        Directory.CreateDirectory(folder);
        for (int seed = from; seed <= to; seed += every)
        {
            var file = Path.Combine(folder, $"{seed}.csv");
            if (File.Exists(file)) continue;
            var pace = Paced(seed, asked);
            var rules = new EveningRules { weather = pace };
            var world = EveningWorld.Of(seed);
            var weather = new EveningWeather(seed, pace);
            var sb = new StringBuilder(Heads).Append('\n');
            foreach (var temper in Temper.All)
                foreach (int players in new[] { 2, 1 })
                {
                    var crew = new EveningCrew(world, weather, temper, players, rules);
                    crew.Play();
                    Minutes(crew, pace, Sun(asked), sb);
                }
            File.WriteAllText(file + ".part", sb.ToString());
            File.Move(file + ".part", file);
        }
    }

    public static PaceSettings Paced(int seed, string[] asked)
    {
        var pace = PaceSettings.Default;
        if (asked.Contains("later"))
        {
            pace.startHour = seed * 7 % 24;
            pace.weatherStart = (10 + seed * 13 % 40) * pace.DaySeconds;
        }
        var set = asked.Where(a => a.Contains('=') && !a.StartsWith(SunAsked)).Select(a => a.Split('=')).ToArray();
        if (set.Length == 0) return pace;
        pace = PaceSettings.FromJson("{" + string.Join(",", set.Select(s => $"\"{s[0]}\": {s[1]}")) + "}", pace, out bool any);
        if (!any) throw new FormatException($"no such setting: {string.Join(" ", asked)}");
        return pace;
    }

    const string SunAsked = "slowSun=";

    static (float under, float over) Sun(string[] asked)
    {
        var said = asked.FirstOrDefault(a => a.StartsWith(SunAsked));
        if (said == null) return (0f, 0f);
        var degrees = said[SunAsked.Length..].Split(',').Select(v => float.Parse(v, Inv)).ToArray();
        return (degrees[0], degrees[1]);
    }

    public static double MoonDays(double world, PaceSettings pace) => pace.Days(world, 0f) + Math.Round(pace.weatherStart / pace.DaySeconds);

    static void Minutes(EveningCrew crew, PaceSettings pace, (float under, float over) slow, StringBuilder sb)
    {
        var systems = new WeatherCells.Systems();
        int k = 0;
        for (int minute = 0; minute < Evening.Length / 60.0; minute++)
        {
            double played = (minute + 0.5) * 60.0;
            while (k + 1 < crew.passed.Count && crew.passed[k + 1].played <= played) k++;
            var p = crew.passed[k];
            float share = Mathf.Clamp01((float)((played - p.played) / Math.Max(p.minutes, 1e-9)));
            var at = p.at;
            if (p.what == "sailing" && k + 1 < crew.passed.Count && crew.passed[k + 1].what == "sailing") at = Vector2.Lerp(p.at, crew.passed[k + 1].at, share);
            Row(crew, pace, slow, systems, minute, p, p.world + p.seconds * share, at, sb);
        }
    }

    static void Row(EveningCrew crew, PaceSettings pace, (float under, float over) slow, WeatherCells.Systems systems, int minute, Passed p, double world, Vector2 at, StringBuilder sb)
    {
        int seed = crew.world.seed;
        float latitude = Warmth.Latitude(at.y), hour = pace.HourAt(world, 0f, at);
        if (slow.under + slow.over > 0f) hour = SlowSun.Hour(hour, latitude, slow.under, slow.over);
        var n = WeatherHereNow.Of(new WeatherHereNow.Asked { seed = seed, at = at, world = world, weather = pace.Weather(world), hour = hour, latitude = latitude, drift = 1f, pace = pace, systems = systems });
        var (moon, lit) = Moon(n.light.sunWay, hour, latitude, MoonDays(world, pace));
        var seen = n.sky.Seen;
        var land = crew.world.isles.OrderBy(i => (i.centre - at).magnitude - i.land).First();
        string place = p.what == "sailing" ? (land.centre - at).magnitude - land.land > NearLand ? "at sea" : "near an island" : crew.sea.Of(p.place).people != null ? "in port" : "ashore";
        float round = 0f, most = 0f;
        for (int w = 0; w < 12; w++)
        {
            float a = w * Mathf.PI / 6f;
            float there = Cover(n.WeatherAt(at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (w % 2 == 0 ? 6000f : 14000f)).Seen);
            round += there / 12f;
            most = Mathf.Max(most, there);
        }
        var numbers = new object[]
        {
            seed, crew.temper.name, crew.players, minute, world, at.x, at.y, p.what, place, hour, Altitude(n.light.sunWay), Altitude(moon), lit,
            seen.humidity, seen.overcast, seen.tops, seen.storm, seen.size, seen.high, seen.mid, seen.stratus, seen.rainSheet, n.sky.cirrus, n.rain, n.fog.look, Mathf.Min(n.fog.see, 1e5f),
            WeatherHere.FeltStrength(n.wind, n.sky, n.still), WeatherHere.SeaStrength(n.wind, n.sky, n.still), n.calm,
            n.nearestStorm.any ? n.nearestStorm.km : 99f, n.nearestStorm.size, n.nearestStorm.built, Cover(seen), round, most, p.minutes > 0.0 ? p.seconds / p.minutes : 1.0, p.place,
        };
        sb.AppendJoin(',', numbers.Select(v => v is string s ? s : v is int i ? i.ToString(Inv) : Convert.ToDouble(v, Inv).ToString("0.####", Inv))).Append('\n');
    }

    public static (Vector3 way, float lit) Moon(Vector3 sun, float hour, float latitude, double days)
    {
        float month = (float)(days / MonthDays % 1.0);
        var moon = Sky.SunDirection(hour - 12f - month * 24f, latitude + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        return (moon, 0.5f * (1f - Vector3.Dot(moon, sun)));
    }

    static float Altitude(Vector3 way) => Mathf.Asin(Mathf.Clamp(way.y, -1f, 1f)) * Mathf.Rad2Deg;

    const int AirSteps = 40, Counted = 4096;
    static readonly Lazy<float[,]> covers = new(Covers);

    public static float Cover(WeatherCells.Local seen)
    {
        float air = Mathf.Clamp01(Mathf.Max(seen.humidity * 0.9f, seen.overcast * 1.4f)) * AirSteps;
        int a = Mathf.Min((int)air, AirSteps - 1);
        float dry = Mathf.Lerp(covers.Value[a, 0], covers.Value[a + 1, 0], air - a);
        return Mathf.Max(dry, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.1f, 0.5f, Mathf.Max(seen.rainSheet, seen.storm))));
    }

    static float[,] Covers()
    {
        int n = CloudNoise.FootprintSize;
        CloudNoise.Footprints(n, out var r, out var g);
        float R(int x, int y) => r[(y & (n - 1)) * n + (x & (n - 1))] / 255f;
        float G(int x, int y) => g[(y & (n - 1)) * n + (x & (n - 1))] / 255f;
        var into = new float[AirSteps + 1, 1];
        for (int s = 0; s <= AirSteps; s++)
        {
            float air = s / (float)AirSteps, type = Mathf.Clamp01(0.75f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.8f, air)) * 0.9f);
            int covered = 0;
            for (int i = 0; i < Counted; i++)
            {
                int x = i * 167 % n, y = i / 16;
                float cell = R(x, y), much = G(x, y), small = R(x * 4, y * 4);
                float foot = Mathf.Clamp01((cell - (1f - air * (0.8f + 0.4f * much))) / 0.5f);
                float sheet = Mathf.Clamp01((small * 0.85f + cell * 0.15f - (1f - air * (1.2f + 0.3f * much))) / 0.35f);
                if (Mathf.Lerp(sheet, foot, type) > 0.12f) covered++;
            }
            into[s, 0] = covered / (float)Counted;
        }
        return into;
    }

    public static void Looks(string picked, string into)
    {
        var said = File.ReadLines(picked).Where(l => l.Trim().Length > 0).Select(Look);
        File.WriteAllText(into, "[\n" + string.Join(",\n", said) + "\n]\n");
    }

    static string Look(string line)
    {
        var f = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int seed = int.Parse(f[1], Inv);
        double world = double.Parse(f[2], Inv);
        var at = new Vector2(float.Parse(f[3], Inv), float.Parse(f[4], Inv));
        var pace = PaceSettings.Default;
        float latitude = Warmth.Latitude(at.y), hour = pace.HourAt(world, 0f, at);
        var n = WeatherHereNow.Of(new WeatherHereNow.Asked { seed = seed, at = at, world = world, weather = pace.Weather(world), hour = hour, latitude = latitude, drift = 1f, pace = pace, drivesSea = true });
        var sun = n.light.sunWay;
        var (moon, lit) = Moon(sun, hour, latitude, MoonDays(world, pace));
        float byMoon = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.17f, -0.27f, sun.y)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.03f, 0.1f, moon.y));
        float up = sun.y < -0.17f && byMoon > 0f ? moon.y : sun.y, untinted = SunsetBlue.Untinted(1f, up);
        string V(Vector4 v) => string.Format(Inv, "[{0},{1},{2},{3}]", v.x, v.y, v.z, v.w);
        string N(float v) => $"[{v.ToString(Inv)}]";
        var shape = WorldShapes.Of(pace[WorldRadius.Km]).ForShaders;
        var both = new (string, string)[]
        {
            ("_Air", V(n.air.Shaders)), ("_FogLook", V(n.air.FogLook)), ("_StormMurk", N(n.air.murk)), ("_RaysFaded", N(1f - n.air.RaysCaught)), ("_WorldShape", V(shape)),
        };
        var looks = new (string, string)[]
        {
            ("_CloudFluff", N(1f)), ("_CirrusCombed", N(1f)), ("_CloudSea", N(1f)), ("_CloudGold", V(CloudGold.Shown(1f, up))), ("_CloudRim", V(CloudRim.Shown(1f, up))),
            ("_SunsetBlue", V(new Vector4(untinted, SunsetBlue.Deepened(1f, up), SunsetBlue.Pivot, SunsetBlue.Least))), ("_MoonSilver", N(MoonSilver.Shown(1f, byMoon, lit))),
        };
        string Set((string name, string value)[] all) => "{" + string.Join(", ", all.Select(a => $"\"{a.name}\": {a.value}")) + "}";
        return string.Format(Inv, "{{\"name\": \"{0}\", \"seed\": {1}, \"world\": {2}, \"x\": {3}, \"z\": {4}, \"hour\": {5}, \"gloom\": {6}, \"murk\": {7}, \"look\": {8}, \"untinted\": {9}, \"weather\": \"{10}\",\n \"both\": {11},\n \"looks\": {12}}}",
            f[0], seed, world, at.x, at.y, hour, n.cloudLook.gloom, n.cloudLook.murk, n.fog.look, untinted, n.Line(), Set(both), Set(looks));
    }
}
