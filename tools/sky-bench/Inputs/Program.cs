using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

// The sky bench's inputs from the game's own plain code (#1547): the clouds' noise volumes and footprints (CloudNoise), the air's two tables (Atmosphere), the weather map round the eye baked from the seed's weather (WeatherCells, WeatherMapBake) and the globals that plain sums give (the islands' own clouds, the sun's way, the sky's light on the clouds, the deepening, the cirrus's grid, the drift), written as raw floats and inputs.json for tools/sky-bench/bench.mjs. Usage: skyinputs <folder> [seed] [world seconds] [hour] [x] [z] [eye height] [held weather, humidity=0.5,overcast=0.6 as a view gives it] [looks turned on, cloud-fluff,cloud-gold,cloud-rim,cloud-sea,cirrus-combed,sunset-blue,afterglow, and slow-sun for the mends of a dusk that come with it] [the month held, 0 a full moon to 1 the next: the night's moon and stars, none without it]; skyinputs sea|home <metres out> [seed] prints the golden views' place that far out from the dock's head along the village's way, and that way's bearing; skyinputs many <file> makes one folder a line of it, the arguments of each parted by tabs, all with the same looks, what no moment changes made once and linked to; skyinputs evenings <seeds> <x> <z> prints the sky the seed gives there at the first four dusks and dawns of each.
public static class Program
{
    const float SunIntensity = 1.25f, Exposure = 14f, Drift = 1f, StepScale = 0.35f;
    static readonly Color SunBase = new(1f, 0.95f, 0.86f);

    static string folder;
    static readonly List<string> textures = new();
    static readonly List<string> globals = new();

    static string keptIn;
    static bool duskSteady;
    static PaceSettings moonOf;

    public static int Main(string[] args)
    {
        if (args.Length < 2 || args[0] != "many") return One(args);
        foreach (var line in File.ReadLines(args[1]))
        {
            if (line.Trim().Length == 0) continue;
            textures.RemoveRange(keptIn == null ? 0 : keptTextures, textures.Count - (keptIn == null ? 0 : keptTextures));
            globals.Clear();
            One(line.Split('\t'));
        }
        return 0;
    }

    static int keptTextures;

    static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    static int Strikes(string file, int frames, float rate, string middle, string strikes)
    {
        float[] at = middle.Split(',').Select(Number).ToArray();
        var each = strikes.Split(';').Select(s => s.Split(',').Select(Number).ToArray()).ToArray();
        var lines = new List<string>();
        double last = double.NegativeInfinity;
        float top = StormsAfar.Way(Vector2.right, Sky.DefaultCloudBase, Sky.DefaultCloudTop, 1).z;
        for (int n = 0; n < frames; n++)
        {
            float clock = n / rate, flicker = 0f;
            var hearts = new Vector4[StormAloft.Hearts];
            foreach (var strike in each)
            {
                float since = clock - strike[0], f = since > 0.6f ? 0f : StormAloft.Flicker(since, strike[3]);
                if (f <= flicker) continue;
                flicker = f;
                last = clock;
                StormAloft.Strike(new Vector3(strike[1], 2100f, strike[2]), new Vector2(at[0], at[1]), top, Sky.DefaultCloudBase, strike[3], since, StormAloft.Shared(f), hearts);
            }
            float lit = 2.2f * flicker;
            string told = string.Join(",", hearts.SelectMany(v => new[] { v.x, v.y, v.z, v.w }).Select(v => F(v)));
            lines.Add($"{{\"struck\":{(StormAloft.Lit(clock, last) ? "true" : "false")},\"_FlashColor\":[{F(0.72f * lit)},{F(0.82f * lit)},{F(lit)},1],\"_FlashHearts\":[{told}]}}");
        }
        File.WriteAllText(file, "[" + string.Join(",\n", lines) + "]");
        return 0;
    }

    static int Evenings(int seeds, Vector2 at)
    {
        PlanFacesFilled.Fill();
        var pace = PaceSettings.Default;
        var systems = new WeatherCells.Systems();
        for (int seed = 1; seed <= seeds; seed++)
        {
            IslandPlan.FocusSeed = seed;
            for (int half = 0; half < 8; half++)
            {
                double world = 550.0 + 600.0 * half, now = pace.Weather(world);
                WeatherCells.Now(seed, now, pace, at, systems);
                var toward = WeatherCells.Steering(seed) * 8f;
                var here = WeatherCells.At(seed, at, new Vector2((float)(toward.x * Drift * now), (float)(toward.y * Drift * now)), systems);
                var fog = Fog.At(seed, at, now, pace);
                float darkest = 0f, km = 0f;
                for (int ring = 1; ring <= 6; ring++)
                    for (int way = 0; way < 16; way++)
                    {
                        float a = way * Mathf.PI / 8f, off = ring * 4000f;
                        float dark = WeatherCells.At(seed, at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * off, new Vector2((float)(toward.x * Drift * now), (float)(toward.y * Drift * now)), systems).Seen.Dark;
                        if (dark > darkest + 0.05f) (darkest, km) = (dark, ring * 4f);
                    }
                var seen = here.Seen;
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} damp {3:0.00} overcast {4:0.00} mid {5:0.00} high {6:0.00} stratus {7:0.00} rain {8:0.00} dark {9:0.00} fog {10:0.00} storm {11:0.00} at {12} km cirrus {13:0.00} clear {14:0.00}", seed, world, half % 2 == 0 ? "dusk" : "dawn", seen.humidity, seen.overcast, seen.mid, seen.high, seen.stratus, seen.rainSheet, seen.Dark, fog.fog, darkest, km, here.cirrus, ClearEvening.Of(here, fog.fog)));
            }
        }
        return 0;
    }

    static int HighCloudKinds(int seeds, string stills)
    {
        PlanFacesFilled.Fill();
        var pace = PaceSettings.Default;
        var systems = new WeatherCells.Systems();
        var places = new[] { new Vector2(0f, 0f), new Vector2(30455f, 372f), new Vector2(-24000f, 41000f) };
        int kinds = HighClouds.Names.Length, skies = 0, none = 0, hidden = 0, two = 0;
        var most = new int[places.Length, kinds];
        var any = new int[kinds];
        var open = new int[kinds];
        HashSet<(int, int, int)>[] days = new HashSet<(int, int, int)>[kinds], between = new HashSet<(int, int, int)>[kinds];
        for (int k = 0; k < kinds; k++) (days[k], between[k]) = (new(), new());
        for (int seed = 1; seed <= seeds; seed++)
        {
            IslandPlan.FocusSeed = seed;
            var toward = WeatherCells.Steering(seed) * 8f;
            for (int p = 0; p < places.Length; p++)
                for (int hour = 0; hour < 240; hour++)
                {
                    double world = hour * pace.DaySeconds / 24.0, now = pace.Weather(world);
                    WeatherCells.Now(seed, now, pace, places[p], systems);
                    var here = WeatherCells.At(seed, places[p], new Vector2((float)(toward.x * Drift * now), (float)(toward.y * Drift * now)), systems);
                    skies++;
                    if (here.cirrus <= 0.06f)
                    {
                        none++;
                        continue;
                    }
                    var told = HighClouds.At(seed, places[p], here, systems);
                    var seen = here.Seen;
                    bool closed = Mathf.Max(Mathf.Max(seen.overcast, seen.stratus), Mathf.Max(seen.mid, Mathf.Max(seen.rainSheet, seen.storm))) > 0.5f, shut = closed || seen.humidity > 0.55f;
                    if (shut) hidden++;
                    int first = (int)told.Most, stand = 0;
                    if (stills == "all" || stills == HighClouds.Names[first] && !shut)
                        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} place {1} hour {2} world {3} {4} km {5:0.0} cirrus {6:0.00} high {7:0.00} mid {8:0.00} damp {9:0.00} overcast {10:0.00} tops {11:0.00} front {12:0.00} ripples {13:0.00} plume {14:0.00}", seed, p, hour, world, HighClouds.Names[first], told.ahead, here.cirrus, seen.high, seen.mid, seen.humidity, seen.overcast, seen.tops, told.front, told.ripples, told.plume));
                    most[p, first]++;
                    if (!shut) open[first]++;
                    for (int k = 0; k < kinds; k++)
                    {
                        if (told.Of((HighClouds.Kind)k) < 0.15f) continue;
                        any[k]++;
                        stand++;
                        if (!shut) days[k].Add((seed, p, hour / 24));
                        if (!closed) between[k].Add((seed, p, hour / 24));
                    }
                    if (stand > 1) two++;
                }
        }
        Console.WriteLine($"{skies} skies: none {100.0 * none / skies:0.0} per cent, there but behind lower cloud {100.0 * hidden / skies:0.0}, two kinds in one sky {100.0 * two / skies:0.0}");
        for (int k = 0; k < kinds; k++)
            Console.WriteLine($"{HighClouds.Names[k]}: the most of the sky {100.0 * Enumerable.Range(0, places.Length).Sum(p => most[p, k]) / skies:0.0} per cent (by place {string.Join(", ", Enumerable.Range(0, places.Length).Select(p => $"{100.0 * most[p, k] * places.Length / skies:0.0}"))}), with nothing lower before it {100.0 * open[k] / skies:0.0}, there at all {100.0 * any[k] / skies:0.0}; seen between lower clouds or better on {between[k].Count}, under an open sky on {days[k].Count} of {seeds * places.Length * 10} days (by place {string.Join(", ", Enumerable.Range(0, places.Length).Select(p => days[k].Count(d => d.Item2 == p)))})");
        return 0;
    }

    static float veilsClearOver;
    static string mapOf, mapIn;
    static readonly List<string> mapTextures = new(), mapGlobals = new();

    static void MapOnce(string of, Action make)
    {
        int t = textures.Count, g = globals.Count;
        if (mapOf != of)
        {
            make();
            (mapOf, mapIn) = (of, folder);
            mapTextures.Clear();
            mapGlobals.Clear();
            mapTextures.AddRange(textures.GetRange(t, textures.Count - t));
            mapGlobals.AddRange(globals.GetRange(g, globals.Count - g));
            return;
        }
        textures.AddRange(mapTextures);
        globals.AddRange(mapGlobals);
        LinkedFrom(mapIn, mapTextures);
    }

    static void LinkedFrom(string from, List<string> named)
    {
        foreach (var file in Directory.GetFiles(from))
        {
            string name = Path.GetFileName(file), here = Path.Combine(folder, name);
            if (!File.Exists(here) && named.Exists(t => t.Contains($"\"{name}\""))) File.CreateSymbolicLink(here, Path.GetFullPath(file));
        }
    }

    static void TheSameEveryTime()
    {
        if (keptIn != null)
        {
            LinkedFrom(keptIn, textures);
            return;
        }
        Volume("_CloudShape", CloudNoise.ShapeSize, CloudNoise.Shape);
        Volume("_CloudDetail", CloudNoise.DetailSize, CloudNoise.Detail);
        Footprints();
        if (Look("high-clouds") > 0f) Wisps("_CirrusSmoke", CirrusSmoke.Texture(), CirrusSmoke.Side, CirrusSmoke.Side, CirrusSmoke.Channels);
        if (Look("cirrus-combed") > 0f) Wisps("_CirrusWisps", CirrusWisps.Texture(), CirrusWisps.Wide, CirrusWisps.High, CirrusWisps.Channels);
        AirTables();
        keptIn = folder;
        keptTextures = textures.Count;
    }

    static int One(string[] args)
    {
        if (args.Length >= 2 && (args[0] == "sea" || args[0] == "home" || args[0] == "forest"))
        {
            PlanFacesFilled.Fill();
            int s = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 1;
            if (args[0] == "forest")
            {
                var tall = IslandsSeen.Forest(s);
                Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} {1}, its top at {2} {3}, {4} m up", tall.centre.x, tall.centre.y, tall.TallTop.x, tall.TallTop.y, tall.TallHighest));
                return 0;
            }
            var home = IslandPlan.Home(s);
            var way = home.villageWay.normalized;
            var place = (args[0] == "home" ? home.centre : home.DockHead) + way * Number(args[1]);
            float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", place.x, place.y, (yaw + 360f) % 360f));
            return 0;
        }
        if (args.Length == 6 && args[0] == "strikes") return Strikes(args[1], int.Parse(args[2], CultureInfo.InvariantCulture), Number(args[3]), args[4], args[5]);
        if (args.Length == 4 && args[0] == "evenings") return Evenings(int.Parse(args[1], CultureInfo.InvariantCulture), new Vector2(Number(args[2]), Number(args[3])));
        if (args.Length >= 2 && args[0] == "high-clouds") return HighCloudKinds(int.Parse(args[1], CultureInfo.InvariantCulture), args.Length > 2 ? args[2] : "");
        if (args.Length < 1)
        {
            Console.Error.WriteLine("usage: skyinputs <folder> [seed] [world seconds] [hour] [x] [z] [eye height] [weather] [looks] [month]");
            return 2;
        }
        folder = args[0];
        int seed = args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 1;
        double world = args.Length > 2 ? double.Parse(args[2], CultureInfo.InvariantCulture) : 2400.0;
        float hour = args.Length > 3 ? Number(args[3]) : 12f;
        var at = new Vector2(args.Length > 4 ? Number(args[4]) : 0f, args.Length > 5 ? Number(args[5]) : 0f);
        float eye = args.Length > 6 ? Number(args[6]) : 1.7f;
        veilsClearOver = eye;
        var weather = HeldWeather.Read(args.Length > 7 ? args[7] : "");
        looks = new HashSet<string>((args.Length > 8 ? args[8] : "").Split(',', StringSplitOptions.RemoveEmptyEntries));
        float month = args.Length > 9 && args[9] != "" ? Number(args[9]) : float.NaN;
        Directory.CreateDirectory(folder);
        PlanFacesFilled.Fill();
        IslandPlan.FocusSeed = seed;

        TheSameEveryTime();

        var pace = PaceSettings.Default;
        if (Environment.GetEnvironmentVariable("BENCH_AS_PLAYED") != "1") (pace[FairStart.Minutes], pace[Fog.FogDays]) = (0f, 1f);
        if (Environment.GetEnvironmentVariable("SKY_BENCH_FAIR") is { Length: > 0 } fair) pace[FairStart.Minutes] = Number(fair);
        pace[MoonStart.Days] = Environment.GetEnvironmentVariable("BENCH_MOON_START") is { Length: > 0 } moonStart ? Number(moonStart) : 0f;
        moonOf = pace;
        double now = pace.Weather(world);
        var toward = WeatherCells.Steering(seed) * 8f;
        var drift = new Vector2((float)(toward.x * Drift * now), (float)(toward.y * Drift * now));
        var systems = new WeatherCells.Systems();
        weather.Now(seed, now, pace, at, systems);
        var here = weather.Everywhere ?? WeatherCells.At(seed, at, drift, systems);
        MapOnce($"{seed} {world} {at.x} {at.y} {(args.Length > 7 ? args[7] : "")}", () => WeatherMap(seed, at, drift, systems, weather.Everywhere));

        duskSteady = SunsDisc.Steady(Look("slow-sun") > 0f, LooksAsked, Look("sunset-blue"));
        Global("_DuskSteady", duskSteady ? 1f : 0f);
        var trueSun = Sky.SunDirection(hour, Warmth.Latitude(at.y));
        var sun = NightSky(trueSun, hour, Warmth.Latitude(at.y), pace.Days(world, 0f), month, seed, out var sunLight, out var glow);
        untinted = SunsetBlue.Untinted(Look("sunset-blue"), trueSun.y);
        Light(sun, sunLight, glow);

        float mapSize = WeatherCells.MapSize;
        var moved = new Vector2((float)(toward.x * Drift * now % mapSize), (float)(toward.y * Drift * now % mapSize));
        Global("_CloudWind", -moved.x, (float)(now * 1.5 % 1e5), -moved.y, (float)(now % 1e5));
        var dir = toward.normalized;
        Global("_CloudWindDir", dir.x, dir.y);
        Global("_CloudBy", 0f, 0f, 0f, 0f);
        var grid = CirrusGrid.Shown(toward, -2.0 * toward.x * Drift * now, -2.0 * toward.y * Drift * now);
        Global("_CirrusGrid", grid.x, grid.y, grid.z, grid.w);
        Global("_RainFall", 0f, -8f, 0f, (float)(world % 1e5));
        Global("_CloudCoverage", 0.9f);
        Global("_CloudDensity", 0.03f);
        Global("_CloudLight", 1f);
        Global("_CloudBase", Sky.DefaultCloudBase);
        var shape = WorldShapes.Now.ForShaders;
        Global("_WorldShape", shape.x, shape.y, shape.z, shape.w);
        Global("_CloudTop", Sky.DefaultCloudTop);
        Global("_CloudStepScale", StepScale);
        Global("_WorldSpaceCameraPos", at.x, eye, at.y);
        Global("_SkyTableEye", eye);
        Global("_SkyTableSize", 192f, 108f);

        PeakCap(seed, at, here, toward, drift, systems, weather.Everywhere != null);

        var seen = here.Seen;
        Global("_CirrusCover", weather.Everywhere != null && Look("cirrus-combed") <= 0f ? 0.45f : Mathf.Lerp(0.3f, 0.85f, here.cirrus));
        Global("_CloudFluff", Look("cloud-fluff"));
        Global("_CloudSea", Look("cloud-sea"));
        Global("_CirrusCombed", Look("cirrus-combed"));
        if (Look("high-clouds") > 0f)
        {
            string asked = Environment.GetEnvironmentVariable("BENCH_HIGH_CLOUDS") ?? "";
            var kind = HighClouds.Named(asked);
            var told = float.TryParse(asked, NumberStyles.Float, CultureInfo.InvariantCulture, out float km) ? HighClouds.Still(km, seed, at) : kind != HighClouds.Kind.None ? HighClouds.Still(kind, seed, at) : weather.Everywhere != null ? HighClouds.ByLook(seed, at, here) : HighClouds.At(seed, at, here, systems);
            Four("_HighFront", told.ForFront);
            Four("_HighStorm", told.ForStorm(Vector2.zero));
            Four("_HighShares", told.ForShares);
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "skyinputs: high cloud {0}, km {1:0.0}, front {2:0.00} ripples {3:0.00} plume {4:0.00}", told.Most, told.ahead, told.front, told.ripples, told.plume));
        }
        Global("_FogDrifts", Look("fog-drifts"));
        Four("_CloudGold", CloudGold.Shown(Look("cloud-gold"), trueSun.y));
        Four("_CloudRim", CloudRim.Shown(Look("cloud-rim"), trueSun.y));
        float clear = ClearEvening.Shown(here, 0f, Look("clear-evening") > 0f, Environment.GetEnvironmentVariable("BENCH_CLEAR_EVENING") is { Length: > 0 } held ? Number(held) : ClearEvening.ByTheWeather);
        Global("_SunsetBlue", untinted, SunsetBlue.Deepened(Look("sunset-blue"), trueSun.y) * Afterglow.DarksLeft(Look("afterglow"), trueSun.y, clear), SunsetBlue.Pivot, SunsetBlue.Least);
        Four("_Afterglow", Afterglow.Shown(Look("afterglow"), trueSun.y, 1f, clear));
        Four("_SeaDusk", ClearEvening.Sea(clear, Afterglow.Shown(Look("afterglow"), trueSun.y, 1f, clear).x));
        Global("_SunDim", Mathf.Lerp(1f, 0.85f, seen.high) * Mathf.Lerp(1f, 0.35f, seen.mid) * Mathf.Lerp(1f, 0.5f, seen.rainSheet));
        float gloom = Mathf.Max(Mathf.Max(seen.Dark, seen.overcast * 0.6f), Mathf.Max(seen.rainSheet * 0.8f, seen.stratus * 0.7f));
        Vector4[] storms = new Vector4[StormsAfar.Most], stormsLife = new Vector4[StormsAfar.Most];
        int stormsFar = Look("cloud-fluff") > 0f && weather.Everywhere == null ? StormsAfar.Find(systems, at, Vector2.zero, storms, stormsLife, StormsAfar.GoneAt(trueSun.y), Look("storm-on-the-sea") > 0f) : 0;
        Global("_StormAfar", storms.SelectMany(v => new[] { v.x, v.y, v.z, v.w }).ToArray());
        Global("_StormAfarLife", stormsLife.SelectMany(v => new[] { v.x, v.y, v.z, v.w }).ToArray());
        Four("_StormAfarWay", StormsAfar.Way(WeatherCells.Steering(seed), Sky.DefaultCloudBase, Sky.DefaultCloudTop, stormsFar));
        var turrets = new Vector4[StormAloft.Turrets];
        var goes = WeatherCells.Steering(seed).normalized;
        StormAloft.Stand(storms[0], stormsLife[0], goes, StormAloft.Slice(storms[0]), world, Sky.DefaultCloudBase, StormsAfar.Way(goes, Sky.DefaultCloudBase, Sky.DefaultCloudTop, 1).z, turrets);
        Global("_StormTurrets", turrets.SelectMany(v => new[] { v.x, v.y, v.z, v.w }).ToArray());
        Four("_StormAloft", StormAloft.Told(storms[0].w * stormsLife[0].x));
        Global("_SkyHere", gloom, Mathf.Clamp01(Mathf.Max(seen.Dark, seen.rainSheet) / 0.3f), seen.overcast, 0f);
        LandClouds(at, hour, here.storm, pace, weather.Everywhere != null);
        Global("_SunDirection", sun.x, sun.y, sun.z);
        OnTheLand(sun, trueSun.y, sunLight, seen);
        CoveredNight(seen);

        File.WriteAllText(Path.Combine(folder, "inputs.json"), Json(seed, world, now, hour, at, eye, here));
        Console.WriteLine($"skyinputs: seed {seed}, world {world} s, weather {now:0} s, hour {hour}, at {at.x},{at.y}: humidity {seen.humidity:0.00}, overcast {seen.overcast:0.00}, tops {seen.tops:0.00}, storm {seen.storm:0.00}, cirrus {here.cirrus:0.00}");
        return 0;
    }

    static float nightNow, moonNow, keptNow;

    static void CoveredNight(WeatherCells.Local seen)
    {
        float closed = Environment.GetEnvironmentVariable("BENCH_CLOUD_GLOW") == "0" ? 0f : NightClouds.Closed(seen), used = Environment.GetEnvironmentVariable("BENCH_USED_TO_THE_DARK") is { Length: > 0 } u ? Number(u) : 1f, dark = Environment.GetEnvironmentVariable("BENCH_NIGHT_EYE") == "1" ? 1f : closed, eye = used * dark * nightNow * (1f - moonNow);
        var glow = NightClouds.Glow(closed, nightNow, moonNow, eye, 1f);
        Global("_CloudGlow", glow.x, glow.y, glow.z);
        bool nightEye = dark > closed || closed >= 1f && Environment.GetEnvironmentVariable("BENCH_NIGHT_EYE") == "1";
        Global("_BenchNightKept", keptNow * NightEye.Things(eye, closed, nightEye));
        var shown = NightEye.Shown(NightEye.NoColour(used, nightNow, moonNow, nightEye));
        Global("_NightEye", shown.x, shown.y, shown.z, shown.w);
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "skyinputs: the sky {0:0.00} closed, its cloud glows {1:0.0000}", closed, glow.y));
    }

    const float MonthDays = 8f, SmallMoonDays = 2.6f, MoonBright = 0.02f, MoonRadius = 1.1f;
    static readonly Color MoonTint = new(0.62f, 0.74f, 1f), NightGlow = new(0.010f, 0.014f, 0.026f);

    static Vector3 NightSky(Vector3 sun, float hour, float latitude, double days, float monthHeld, int seed, out Vector3 light, out Vector3 glow)
    {
        float month = float.IsNaN(monthHeld) ? MoonStart.Month(days, MonthDays, moonOf) : monthHeld;
        var moon = Sky.SunDirection(hour - 12f - month * 24f, latitude + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        float lit = 0.5f * (1f - Vector3.Dot(moon, sun));
        float night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, sun.y));

        (nightNow, moonNow) = (night, DarkNights.Moon(lit, moon.y));

        float round = (float)(days / SmallMoonDays % 1.0) * 2f * Mathf.PI, r = MoonRadius * Mathf.Deg2Rad;
        var side = Vector3.Cross(moon, Vector3.up).normalized;
        var up = Vector3.Cross(side, moon);
        var small = (moon + (side * Mathf.Cos(round) + up * (0.35f * Mathf.Sin(round))) * (r * 4.2f)).normalized;

        var fromStars = Quaternion.Inverse(Quaternion.AngleAxis(-NightStars.Turned(hour), NightStars.Pole(NightStars.HomeLatitude)) * Quaternion.Inverse(NightStars.Tipped(latitude)));
        Global("_StarTurnX", Three(fromStars * Vector3.right));
        Global("_StarTurnY", Three(fromStars * Vector3.up));
        Global("_StarTurnZ", Three(fromStars * new Vector3(0f, 0f, 1f)));
        var figure = NightStars.Plan(seed);
        Global("_PoleStar", Star(figure.pole));
        for (int i = 0; i < 3; i++) Global($"_StarPointer{i}", i < figure.pointers.Length ? Star(figure.pointers[i]) : new float[4]);
        Global("_Night", night, 1f - 0.5f * lit * Mathf.Clamp01(moon.y * 4f), seed, DarkNights.Moon(lit, moon.y));
        keptNow = DarkNights.Kept(night, lit, moon.y);
        ManyStarsLaid(seed, night, lit, moon.y, sun, EveningStar.Direction(seed, days, hour, latitude), EveningStar.Shown(seed, days, sun.y));
        var over = NightGlow * (1f + 2f * lit * Mathf.Clamp01(moon.y * 3f));
        Global("_NightGlow", over.r, over.g, over.b);
        Global("_TrueSun", sun.x, sun.y, sun.z);
        Global("_MoonDir", moon.x, moon.y, moon.z, r);
        Global("_MoonSmall", small.x, small.y, small.z, r * 0.27f * (Mathf.Sin(round) < 0f ? -1f : 1f));
        var shine = new Color(1f, 0.98f, 0.92f) * Mathf.Lerp(0.3f, 1.1f, night);
        Global("_MoonLight", shine.r, shine.g, shine.b);
        glow = new Vector3(over.r, over.g, over.b) * night;

        float byMoon = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Sky.MoonTakesOver, -0.27f, sun.y)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.03f, 0.1f, moon.y));
        bool moonlit = sun.y < Sky.MoonTakesOver && byMoon > 0f;
        Global("_SunDisc", moonlit ? 0f : 1f);
        Global("_MoonSilver", MoonSilver.Shown(Look("moon-silver"), byMoon, lit));
        var c = moonlit ? MoonTint * (MoonBright * lit * byMoon * SunIntensity) : SunBase.linear * (SunIntensity * Sky.SunKept(sun.y, moon.y, duskSteady));
        light = new Vector3(c.r, c.g, c.b);
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "skyinputs: month {0:0.000}, the moon {1:0.0} degrees up on bearing {2:0.0}, {3:0.00} lit; the light {4}", month, NightStars.Altitude(moon), NightStars.Bearing(moon), lit, moonlit ? "the moon's" : "the sun's"));
        return moonlit ? moon : sun;
    }

    static float[] Three(Vector3 v) => new[] { v.x, v.y, v.z };

    static void ManyStarsLaid(int seed, float night, float moonLit, float moonUp, Vector3 sun, Vector3 evening, float eveningLight)
    {
        string kept = Environment.GetEnvironmentVariable("SKY_BENCH_STARS");
        var table = new StarTable(string.IsNullOrEmpty(kept) ? ManyStars.All(seed) : kept == "no-groups" ? ManyStars.All(seed).Where((s, i) => i < 4 || !s.figure).ToList() : StarsRead(kept));
        Texture("_StarTable", 2, StarTable.Width, table.height, 1, 1, 4, "clamp", "nearest", table.texels);
        Global("_StarLook", ManyStars.PutOut(night, moonLit, moonUp), ManyStars.HighFlicker(2f), 0f, 0f);
        Global("_EveningStar", evening.x, evening.y, evening.z, eveningLight);
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "skyinputs: stars listed {0}, the fullest cell {1}, empty cells {2} of {3}; the evening star {4:0.0} up on bearing {5:0.0}, light {6:0.0}", table.listed, table.fullest, table.empty, StarTable.Cells * StarTable.Cells * 6, NightStars.Altitude(evening), NightStars.Bearing(evening), eveningLight));
    }

    static List<ManyStars.Lit> StarsRead(string file) => File.ReadLines(file).Select(l => l.Split(' ').Select(Number).ToArray())
        .Select(n => new ManyStars.Lit { place = new Vector3(n[0], n[1], n[2]).normalized, magnitude = n[3], tint = new Vector3(n[4], n[5], n[6]), phase = n[7] }).ToList();

    static float[] Star(NightStars.Star s) => new[] { s.place.x, s.place.y, s.place.z, s.peak };

    const float CapSeenWithin = 20000f, HomeNear = 120f, ForestBeaconOver = 50f, ForestWithin = 3000f;
    const int LandTexels = 512;

    static void PeakCap(int seed, Vector2 at, WeatherCells.Local here, Vector2 wind, Vector2 drift, WeatherCells.Systems systems, bool held)
    {
        if (Environment.GetEnvironmentVariable("SKY_BENCH_SADDLE") is { Length: > 0 } saddle)
        {
            Saddle(saddle.Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray());
            return;
        }
        var tall = IslandsSeen.Forest(seed);
        var home = IslandsSeen.Home(seed);
        bool atHome = home.Grown && (!tall.Tall || (tall.centre - at).magnitude > ForestWithin);
        var isle = atHome ? home : tall;
        if (!atHome && !tall.Tall || (isle.centre - at).magnitude > CapSeenWithin) return;
        var top = atHome ? home.GrownHighestAt : tall.TallTop;
        var over = held ? here : WeatherCells.At(seed, top, drift, systems);
        var blows = held ? wind : WeatherCells.Wind(seed, top, systems);
        var c = atHome ? ForestCap.OfHome(home, over, blows) : ForestCap.Of(tall, over, blows);
        float foot = atHome ? ForestCap.HomeBase(home) : tall.TallHighest + ForestBeaconOver;
        var laid = new ForestCap.Soft(c, c.over, foot, 0f, atHome ? HomeNear : 0f, atHome ? 2f : 1f);
        Four("_PeakCap", laid.cap);
        Four("_PeakCapAt", laid.at);
        Four("_PeakCapWay", laid.way);
        Four("_PeakCapReach", laid.reach);
        GroundUnder(atHome ? IslandPlan.Home(seed) : IslandPlan.Forest(seed));
        Console.WriteLine($"skyinputs: the {(atHome ? "home" : "forest")} peak's cap over {c.over.x:0},{foot:0},{c.over.y:0}, the peak {(atHome ? home.GrownHighest : tall.TallHighest):0} m, amount {c.amount:0.00}, {laid.at.w:0} m downwind {c.downwind.x:0.00},{c.downwind.y:0.00}");
    }

    static void Saddle(float[] n)
    {
        var s = new CloudPour.Saddle(new Vector3(n[0], n[1], n[2]), new Vector2(n[3], n[4]), n[5], n[6], n[7]);
        var laid = CloudPour.Laid(s, 1f, n.Length > 8 ? n[8] : 0f);
        Four("_PeakCap", laid.cap);
        Four("_PeakCapAt", laid.at);
        Four("_PeakCapWay", laid.way);
        Four("_PeakCapReach", laid.reach);
        Global("_BenchPour", 1f);
        float half = 6000f, step = 2f * half / (LandTexels - 1);
        var up = new float[LandTexels * LandTexels * 4];
        System.Threading.Tasks.Parallel.For(0, LandTexels, z =>
        {
            for (int x = 0; x < LandTexels; x++) up[(z * LandTexels + x) * 4] = Ridge(s, new Vector2(x * step - half, z * step - half));
        });
        Texture("_PeakCapGround", 2, LandTexels, LandTexels, 1, 1, 4, "clamp", "linear", up);
        Global("_PeakCapGroundAt", s.at.x, s.at.z, half, 0f);
    }

    static float Ridge(CloudPour.Saddle s, Vector2 off)
    {
        float along = Vector2.Dot(off, s.lee), across = Mathf.Abs(off.x * s.lee.y - off.y * s.lee.x), slope = s.falls / s.runs, crags = 0f;
        for (int k = 0; k < 5; k++)
        {
            float wide = 900f / (1 << k);
            crags += (1f - 2f * Mathf.Abs(Perlin.Noise(off.x / wide + 31.7f * k, off.y / wide + 11.3f) - 0.5f) * 2f) * wide * 0.13f;
        }
        float shoulder = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(s.half * 0.75f, s.half * 5f, across));
        return s.at.y + 560f * shoulder - Mathf.Max(across - s.half * 7f, 0f) * 0.75f - (Mathf.Sqrt(along * along + 8100f) - 90f) * Mathf.Lerp(slope, 1.1f, shoulder) + crags * Mathf.Lerp(0.12f, 1f, shoulder) - 40f * shoulder;
    }

    static void GroundUnder(IslandPlan plan)
    {
        float half = plan.half, step = 2f * half / (LandTexels - 1);
        var up = new float[LandTexels * LandTexels * 4];
        System.Threading.Tasks.Parallel.For(0, LandTexels, z =>
        {
            for (int x = 0; x < LandTexels; x++) up[(z * LandTexels + x) * 4] = plan.Height(plan.centre + new Vector2(x * step - half, z * step - half));
        });
        Texture("_PeakCapGround", 2, LandTexels, LandTexels, 1, 1, 4, "clamp", "linear", up);
        Global("_PeakCapGroundAt", plan.centre.x, plan.centre.y, half, 0f);
    }

    const float LandCloudTops = 0.75f, LandCloudReach = 1400f, LandCloudsMargin = 1000f;

    static void LandClouds(Vector2 at, float hour, float storm, PaceSettings pace, bool none)
    {
        float day = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pace[LandAndSeaBreeze.SeaBreezeFrom] - 1.5f, pace[LandAndSeaBreeze.SeaBreezeFrom] + 2f, hour))
            * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(pace[LandAndSeaBreeze.SeaBreezeTo] - 2.5f, pace[LandAndSeaBreeze.SeaBreezeTo] - 0.5f, hour))) * LandAndSeaBreeze.Stilled(storm);
        if (Environment.GetEnvironmentVariable("BENCH_FIND_THE_WAY") == "1")
        {
            day = LandUnder.ByNight(day, LandAndSeaBreeze.Stilled(storm));
            Global("_LandLitHigh", LandUnder.FootHigh);
        }
        var lands = new List<IslandSeen>();
        int islands = IslandsSeen.FocusSeed;
        if (!none && islands != IslandsSeen.AnySeed && day > 0f) IslandsSeen.Near(islands, at, Sky.LandCloudsGather + LandCloudsMargin, lands);
        if (Environment.GetEnvironmentVariable("BENCH_FIND_THE_WAY") == "1" && !none && islands != IslandsSeen.AnySeed)
            foreach (var p in IslandLayout.All(islands, IslandWorld.Current.HandMade(islands)))
                if (World.Distance(p.centre, at) < Sky.LandCloudsGather) lands.Add(new IslandSeen(MadeIslands.Outline(p)));
        var over = new List<LandCloud>();
        LandCloud.Over(lands, over, LandCloudTops, LandCloudReach);
        var apart = new float[Math.Max(lands.Count, 1)];
        for (int i = 0; i < lands.Count; i++) apart[i] = (lands[i].centre - at).magnitude;
        var nearest = new int[Sky.LandCloudsDrawn + 1];
        var share = new float[Sky.LandCloudsDrawn];
        int drawn = Sky.LandCloudsNearest(apart, lands.Count, nearest, share);
        var v = new float[Sky.LandCloudsDrawn * 4];
        var u = new float[Sky.LandCloudsDrawn * 4];
        for (int k = 0; k < drawn; k++)
        {
            var laid = over[nearest[k]].Laid(lands[nearest[k]].centre, day * share[k]);
            (v[k * 4], v[k * 4 + 1], v[k * 4 + 2], v[k * 4 + 3]) = (laid.x, laid.y, laid.z, laid.w);
            var under = LandUnder.Of(lands[nearest[k]], over[nearest[k]]);
            (u[k * 4], u[k * 4 + 1], u[k * 4 + 2], u[k * 4 + 3]) = (under.x, under.y, under.z, under.w * share[k] * LandUnder.Lit(Sky.SunDirection(hour, Sky.DefaultLatitude).y));
        }
        Global("_CloudLandUnder", u);
        Global("_CloudLand4", v);
    }

    static float untinted;

    static HashSet<string> looks = new();

    static string LooksAsked => SkyLooks.Drawn(Look("cloud-fluff"), Look("cloud-gold"), Look("cloud-rim"), Look("cloud-sea"), Look("cirrus-combed") > 0f, Look("afterglow"), Look("moon-silver"), Look("fog-drifts"));

    static float Look(string name) => looks.Contains(name) ? 1f : 0f;

    static void Four(string name, Vector4 v) => Global(name, v.x, v.y, v.z, v.w);

    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static void Light(Vector3 sun, Vector3 sunLight, Vector3 glow)
    {
        Vector3 horizonSum = Vector3.zero, topSum = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            horizonSum += Atmosphere.Sky(new Vector3(Mathf.Cos(a), 0.035f, Mathf.Sin(a)).normalized, sun);
        }
        var horizonMean = horizonSum / 8f;
        var deep = SkyDeep.Powers(SkyDeep.Strength(Array.Empty<string>()), sun.y);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            foreach (float up in new[] { 0.35f, 0.7f, 1.8f })
                topSum += SkyDeep.Deepened(Atmosphere.Sky(new Vector3(Mathf.Cos(a), up, Mathf.Sin(a)).normalized, sun), horizonMean, deep);
        }
        float noonHorizon = Luminance(Atmosphere.Sky(new Vector3(1f, 0.035f, 0f).normalized, Sky.SunDirection(12f, Sky.DefaultLatitude)));
        float adapt = Mathf.Clamp(Mathf.Sqrt(noonHorizon / Mathf.Max(Luminance(horizonMean), 1e-6f)), 1f, 8f);
        var s = sunLight * adapt;
        var horizonLight = Scale(horizonMean * Exposure, s) + glow;
        var top = Scale(topSum / 24f * (Exposure * adapt) * 1.6f, SunsetBlue.Tint(s, untinted)) + glow * 0.8f;
        var sea = Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, sun.y) * Mathf.Max(sun.y, 0f) * 0.06f;
        var bottom = top * 0.4f + Scale(sea, s);
        Global("_SunColor", s.x, s.y, s.z);
        Global("_SkyExposure", Exposure * adapt);
        Global("_HorizonColor", horizonLight.x, horizonLight.y, horizonLight.z);
        Global("_AmbientTop", top.x, top.y, top.z);
        Global("_AmbientBottom", bottom.x, bottom.y, bottom.z);
        Global("_SkyDeep", deep.x, deep.y, Luminance(Scale(horizonMean, SunsetBlue.Tint(sunLight, untinted))) * Exposure * adapt, 0f);
        Global("unity_FogColor", horizonLight.x, horizonLight.y, horizonLight.z, 1f);
        var ring = new float[256 * 4];
        for (int i = 0; i < 256; i++)
        {
            ring[i * 4] = horizonLight.x;
            ring[i * 4 + 1] = horizonLight.y;
            ring[i * 4 + 2] = horizonLight.z;
            ring[i * 4 + 3] = 1f;
        }
        Global("_FarHaze", ring);
        Global("_Adapt", adapt);
        adapted = adapt;
    }

    static float adapted = 1f;

    static void OnTheLand(Vector3 way, float sunUp, Vector3 above, WeatherCells.Local seen)
    {
        EveningLight.Strength = Look("evening-light");
        float veiled = Mathf.Lerp(1f, 0.85f, seen.high) * Mathf.Lerp(1f, 0.35f, seen.mid) * Mathf.Lerp(1f, 0.5f, seen.rainSheet) * Mathf.Lerp(1f, 0.3f, seen.Dark) * Mathf.Lerp(1f, 0.7f, seen.overcast) * Mathf.Lerp(1f, 0.4f, seen.stratus);
        var on = EveningLight.Colour(Scale(Scale(above, Atmosphere.Transmittance(Atmosphere.Ground + 0.001f, way.y)), Sky.SunWarmth(way.y)), sunUp) * (adapted * veiled * EveningLight.Sun(sunUp));
        Global("_LandSun", on.x, on.y, on.z);
        Global("_LowSun", EveningLight.SunThrough(sunUp), EveningLight.ThroughFrom, EveningLight.ThroughWhole, EveningLight.BladesCatch(sunUp));
        var tint = EveningLight.ShadeTint(sunUp);
        Global("_LandShade", tint.x, tint.y, tint.z, EveningLight.ShadeMore * EveningLight.Share(sunUp));
        Global("_LandShadeKept", 1f - Look("shade-kept"));
        EveningLight.Strength = 0f;
    }

    static float Luminance(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    static Vector3 Scale(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);

    static void Volume(string name, int size, Func<Vector3, float> f)
    {
        var bytes = CloudNoise.Volume(size, f);
        var level = new float[bytes.Length];
        for (int i = 0; i < bytes.Length; i++) level[i] = bytes[i] / 255f;
        var all = new List<float>(level);
        int n = size, mips = 1;
        while (n > 1)
        {
            int m = n / 2;
            var next = new float[m * m * m];
            for (int z = 0; z < m; z++)
                for (int y = 0; y < m; y++)
                    for (int x = 0; x < m; x++)
                    {
                        float sum = 0f;
                        for (int k = 0; k < 8; k++) sum += level[((2 * z + (k >> 2)) * n + 2 * y + ((k >> 1) & 1)) * n + 2 * x + (k & 1)];
                        next[(z * m + y) * m + x] = sum / 8f;
                    }
            all.AddRange(next);
            level = next;
            n = m;
            mips++;
        }
        Texture(name, 3, size, size, size, mips, 1, "repeat", "linear", all.ToArray());
    }

    static void Footprints()
    {
        int n = CloudNoise.FootprintSize;
        CloudNoise.Footprints(n, out var r, out var g);
        var px = new float[n * n * 2];
        for (int i = 0; i < n * n; i++)
        {
            px[i * 2] = r[i] / 255f;
            px[i * 2 + 1] = g[i] / 255f;
        }
        Texture("_CloudFoot", 2, n, n, 1, 1, 2, "repeat", "linear", px);
    }

    static void Wisps(string name, byte[] bytes, int wide, int high, int channels)
    {
        var level = new float[bytes.Length];
        for (int i = 0; i < bytes.Length; i++) level[i] = bytes[i] / 255f;
        var all = new List<float>(level);
        int w = wide, h = high, mips = 1;
        while (w > 1 || h > 1)
        {
            int nw = Math.Max(1, w / 2), nh = Math.Max(1, h / 2);
            var next = new float[nw * nh * channels];
            for (int c = 0; c < channels; c++)
                for (int y = 0; y < nh; y++)
                    for (int x = 0; x < nw; x++)
                    {
                        int x0 = Math.Min(2 * x, w - 1), x1 = Math.Min(2 * x + 1, w - 1), y0 = Math.Min(2 * y, h - 1), y1 = Math.Min(2 * y + 1, h - 1);
                        next[(y * nw + x) * channels + c] = (level[(y0 * w + x0) * channels + c] + level[(y0 * w + x1) * channels + c] + level[(y1 * w + x0) * channels + c] + level[(y1 * w + x1) * channels + c]) / 4f;
                    }
            all.AddRange(next);
            (level, w, h) = (next, nw, nh);
            mips++;
        }
        Texture(name, 2, wide, high, 1, mips, channels, "repeat", "aniso", all.ToArray());
    }

    static void AirTables()
    {
        var type = typeof(Atmosphere);
        type.GetMethod("Make", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
        Table(type, "transmittance", "_AtmoTransmittance", Atmosphere.TransmittanceW, Atmosphere.TransmittanceH);
        Table(type, "multi", "_AtmoMulti", Atmosphere.MultiW, Atmosphere.MultiH);
    }

    static void Table(Type type, string field, string name, int w, int h)
    {
        var data = (Vector3[])type.GetField(field, BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        var px = new float[w * h * 4];
        for (int i = 0; i < w * h; i++)
        {
            px[i * 4] = Half(data[i].x);
            px[i * 4 + 1] = Half(data[i].y);
            px[i * 4 + 2] = Half(data[i].z);
            px[i * 4 + 3] = 1f;
        }
        Texture(name, 2, w, h, 1, 1, 4, "clamp", "linear", px);
    }

    static float Half(float v) => (float)(System.Half)v;

    static void WeatherMap(int seed, Vector2 at, Vector2 drift, WeatherCells.Systems systems, WeatherCells.Local? everywhere)
    {
        const int n = WeatherMapBake.Texels;
        float texel = WeatherCells.MapSize / n;
        float x0 = Mathf.Floor((at.x - WeatherCells.MapSize * 0.5f) / texel) * texel;
        float z0 = Mathf.Floor((at.y - WeatherCells.MapSize * 0.5f) / texel) * texel;
        var bake = new WeatherMapBake();
        bake.Begin(seed, x0, z0, texel, drift, systems, forced: everywhere, forcedAt: HeldWeather.InPatches);
        bake.Rows(0, n);
        bake.Gathered();
        Packed("_CloudRegion", bake.drawn, n);
        if (veilsClearOver > Sky.DefaultCloudBase && Look("cloud-sea") > 0f && Look("cloud-fluff") > 0f && everywhere == null)
        {
            Vector4[] storms = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
            int stand = StormsAfar.Find(systems, at, Vector2.zero, storms, life);
            for (int k = 0; k < stand; k++) StormAloft.ClearVeils(bake.sheets, n, x0, z0, texel, storms[k]);
        }
        Packed("_CloudRegion2", bake.sheets, n);
        const int cells = WeatherMapBake.CeilingCells * WeatherMapBake.CeilingCells;
        float[] share = new float[cells], across = new float[cells], into = new float[cells];
        bool fluff = Look("cloud-fluff") > 0f, sea = Look("cloud-sea") > 0f;
        var needs = fluff || !sea ? CloudNeeds.Of(fluff) : null;
        WeatherMapBake.Ceilings(bake.tops, bake.storm, bake.rain, Sky.DefaultCloudBase, Sky.DefaultCloudTop, share, across, into, fluff ? needs.Ceiling : sea ? 0.5f : 0.16f);
        var plain = new float[cells];
        if (fluff)
        {
            var overcast = new byte[cells];
            WeatherMapBake.GatherOvercast(bake.drawn, overcast);
            WeatherMapBake.Plain(bake.tops, bake.storm, bake.rain, overcast, share, across, plain);
            Texture("_CloudWilds", 2, CloudWilds.Cells, CloudWilds.Cells, 1, 1, 4, "clamp", "nearest", bake.wilds);
        }
        float[] damp = new float[cells], shown = new float[cells * 4];
        WeatherMapBake.Damp(bake.drawn, bake.sheets, !fluff, damp);
        Global("_CloudRoof", WeatherMapBake.Shown(into, plain, damp, Sky.DefaultCloudBase, Sky.DefaultCloudTop, 5350f, shown));
        Texture("_CloudCeilings", 2, WeatherMapBake.CeilingCells, WeatherMapBake.CeilingCells, 1, 1, 4, "clamp", "nearest", shown);
        if (needs != null) Texture("_CloudNeeds", 2, needs.cells, needs.cells, 1, 1, 4, "repeat", "nearest", needs.needs);
        Four("_CloudNeedsLook", needs != null ? needs.Look : Vector4.zero);
        Global("_CloudRegionRect", x0, z0, 1f / WeatherCells.MapSize, 1f);
    }

    static void Packed(string name, uint[] data, int n)
    {
        var level = new float[n * n * 4];
        for (int i = 0; i < n * n; i++)
            for (int c = 0; c < 4; c++) level[i * 4 + c] = ((data[i] >> (8 * c)) & 255u) / 255f;
        var all = new List<float>(level);
        int size = n, mips = 1;
        while (size > 1)
        {
            int m = size / 2;
            var next = new float[m * m * 4];
            for (int y = 0; y < m; y++)
                for (int x = 0; x < m; x++)
                    for (int c = 0; c < 4; c++)
                        next[(y * m + x) * 4 + c] = (level[(2 * y * size + 2 * x) * 4 + c] + level[(2 * y * size + 2 * x + 1) * 4 + c]
                            + level[((2 * y + 1) * size + 2 * x) * 4 + c] + level[((2 * y + 1) * size + 2 * x + 1) * 4 + c]) / 4f;
            all.AddRange(next);
            level = next;
            size = m;
            mips++;
        }
        Texture(name, 2, n, n, 1, mips, 4, "clamp", "linear", all.ToArray());
    }

    static void Texture(string name, int dims, int w, int h, int d, int mips, int channels, string wrap, string filter, float[] data)
    {
        string file = name.TrimStart('_') + ".f32";
        var bytes = new byte[data.Length * 4];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, file), bytes);
        textures.Add($"    \"{name}\": {{ \"dims\": {dims}, \"width\": {w}, \"height\": {h}, \"depth\": {d}, \"mips\": {mips}, \"channels\": {channels}, \"wrap\": \"{wrap}\", \"filter\": \"{filter}\", \"file\": \"{file}\" }}");
    }

    static void Global(string name, params float[] v)
    {
        var parts = new string[v.Length];
        for (int i = 0; i < v.Length; i++) parts[i] = v[i].ToString("R", CultureInfo.InvariantCulture);
        globals.Add($"    \"{name}\": [{string.Join(", ", parts)}]");
    }

    static string Json(int seed, double world, double now, float hour, Vector2 at, float eye, WeatherCells.Local here)
    {
        string F(double v) => v.ToString("R", CultureInfo.InvariantCulture);
        var seen = here.Seen;
        var sb = new StringBuilder();
        sb.Append("{\n");
        sb.Append($"  \"made\": {{ \"seed\": {seed}, \"world\": {F(world)}, \"weather\": {F(now)}, \"hour\": {F(hour)}, \"x\": {F(at.x)}, \"z\": {F(at.y)}, \"eye\": {F(eye)} }},\n");
        sb.Append($"  \"here\": {{ \"humidity\": {F(seen.humidity)}, \"overcast\": {F(seen.overcast)}, \"tops\": {F(seen.tops)}, \"storm\": {F(seen.storm)}, \"high\": {F(seen.high)}, \"mid\": {F(seen.mid)}, \"stratus\": {F(seen.stratus)}, \"rainSheet\": {F(seen.rainSheet)}, \"cirrus\": {F(here.cirrus)} }},\n");
        sb.Append($"  \"keyword\": \"{SkyLooks.For(LooksAsked, duskSteady)}\",\n");
        sb.Append($"  \"asked\": [{string.Join(", ", new[] { Look("high-clouds") > 0f ? HighClouds.Keyword : null, Look("clear-evening") > 0f ? ClearEvening.Keyword : null, Look("no-stripes") > 0f ? NoStripes.Keyword : null, Look("clouds-at-once") > 0f ? CloudsAtOnce.Keyword : null }.Where(k => k != null).Select(k => $"\"{k}\""))}],\n");
        sb.Append("  \"textures\": {\n").Append(string.Join(",\n", textures)).Append("\n  },\n");
        sb.Append("  \"globals\": {\n").Append(string.Join(",\n", globals)).Append("\n  }\n}\n");
        return sb.ToString();
    }
}
