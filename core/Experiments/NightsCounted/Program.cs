// The first eight hours of a world, half a minute at a time, by the light one has (docs/design/studies/nights-one-can-play): day, dusk or dawn, a night with the moon out, one with the moon behind cloud, one with no moon and stars, one with no moon under cloud. Where the crew is and what it does comes from the voyage's program (crew/world-<n>.tsv: the minute played, the world's second, the place, the doing); the hour, the moon and the weather are the game's own. `nights-counted <crew folder> <out.json> <worlds> <name:moon days:how much faster the night> ...` writes every way asked, `nights-counted moons <crew folder> <worlds> <from> <to> <step>` prints when the first truly dark night comes for each place the moon may begin at, `nights-counted hours <moon days> <how much faster the night> <picture:world second> ...` the hour of each.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class Program
{
    public const string Kinds = "DTMCSB";
    const float DarkFrom = 0.5f, MoonGives = 0.15f, Covered = 0.75f, Fogged = 0.3f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public readonly record struct Stood(double minute, double world, Vector2 at, string doing);

    public readonly record struct Lit(char kind, float hour, float sun, float moon, float lit, float cover, float fog);

    static float F(string s) => float.Parse(s, Inv);

    static List<Stood> Crew(string folder, int world) => File.ReadLines(Path.Combine(folder, $"world-{world}.tsv")).Skip(1).Select(l => l.Split('\t')).Select(c => new Stood(double.Parse(c[0], Inv), double.Parse(c[1], Inv), new Vector2(F(c[2]), F(c[3])), c[4])).ToList();

    public static PaceSettings Paced(float moon, float nights)
    {
        var pace = PaceSettings.Default;
        (pace[SunPace.Slow], pace[StormsAtHome.On], pace[MoonStart.Days], pace[SunPace.NightPace]) = (SlowSun.Asked, 1f, moon, nights);
        return pace;
    }

    static float Up(Vector3 way) => Mathf.Asin(Mathf.Clamp(way.y, -1f, 1f)) * Mathf.Rad2Deg;

    static Lit At(int seed, Stood s, PaceSettings pace, (float cover, float fog) sky)
    {
        float latitude = Warmth.Latitude(s.at.y), hour = pace.HourAt(s.world, 0f, s.at), month = MoonStart.Month(pace.Days(s.world, 0f), MoonStart.MonthDays, pace);
        var sun = Sky.SunDirection(hour, latitude);
        var moon = Sky.SunDirection(hour - 12f - month * 24f, latitude + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        float lit = 0.5f * (1f - Vector3.Dot(moon, sun)), night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, sun.y)), gives = lit * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.03f, 0.1f, moon.y));
        bool cloudy = sky.cover > Covered || sky.fog > Fogged;
        char kind = sun.y > 0f ? 'D' : night < DarkFrom ? 'T' : gives > MoonGives ? cloudy ? 'C' : 'M' : cloudy ? 'B' : 'S';
        return new Lit(kind, hour, Up(sun), Up(moon), lit, sky.cover, sky.fog);
    }

    static (float cover, float fog)[] Skies(int seed, List<Stood> crew, PaceSettings pace)
    {
        var skies = new (float, float)[crew.Count];
        var systems = new WeatherCells.Systems();
        for (int i = 0; i < crew.Count; i++)
        {
            var s = crew[i];
            var n = WeatherHereNow.Of(new WeatherHereNow.Asked { seed = seed, at = s.at, world = s.world, weather = pace.Weather(s.world), hour = pace.HourAt(s.world, 0f, s.at), latitude = Warmth.Latitude(s.at.y), drift = 1f, pace = pace, systems = systems });
            skies[i] = (EveningSkies.Cover(n.sky.Seen), n.fog.look);
        }
        return skies;
    }

    static double FirstDark(List<Stood> crew, List<Lit> lit, out double world)
    {
        world = double.NaN;
        for (int i = 0; i < lit.Count; i++)
        {
            if (lit[i].kind is not ('S' or 'B')) continue;
            int from = i, to = i;
            while (from > 0 && lit[from - 1].kind is not ('D' or 'T')) from--;
            while (to + 1 < lit.Count && lit[to + 1].kind is not ('D' or 'T')) to++;
            int dark = 0;
            for (int k = from; k <= to; k++) if (lit[k].kind is 'S' or 'B') dark++;
            if (dark * 5 >= (to - from + 1) * 4)
            {
                world = crew[from].world;
                return crew[from].minute;
            }
            i = to;
        }
        return double.NaN;
    }

    static string Row(IEnumerable<Lit> of)
    {
        var all = of.ToList();
        return string.Join("  ", Kinds.Select(k => string.Format(Inv, "{0} {1,4:0.0}", k, 100.0 * all.Count(l => l.kind == k) / all.Count)));
    }

    public static int Main(string[] args)
    {
        PlanFacesFilled.Fill();
        if (args[0] == "moons")
        {
            foreach (int seed in args[2].Split(',').Select(int.Parse))
            {
                var crew = Crew(args[1], seed);
                var plain = Paced(0f, 1f);
                Pace.Use(plain);
                var skies = Skies(seed, crew, plain);
                for (float moon = F(args[3]); moon <= F(args[4]) + 1e-4f; moon += F(args[5]))
                {
                    var pace = Paced(moon, 1f);
                    var lit = crew.Select((s, i) => At(seed, s, pace, skies[i])).ToList();
                    double first = FirstDark(crew, lit, out double world);
                    Console.WriteLine(string.Format(Inv, "world {0} moon {1:0.00}: first dark night at {2:0} min of play, {3:0} min of the world's clock; first 100 min {4} | 2.5 h {5} | 8 h {6}", seed, moon, first, world / 60.0, Row(lit.Take(200)), Row(lit.Take(300)), Row(lit)));
                }
            }
            return 0;
        }
        if (args[0] == "hours")
        {
            var asked = Paced(F(args[1]), F(args[2]));
            Console.WriteLine("{" + string.Join(", ", args.Skip(3).Select(a => a.Split(':')).Select(a => string.Format(Inv, "\"{0}\": {1:0.00}", a[0], asked.HourAt(double.Parse(a[1], Inv), 0f)))) + "}");
            return 0;
        }
        var worlds = args[2].Split(',').Select(int.Parse).ToArray();
        var ways = args.Skip(3).Select(a => a.Split(':')).Select(a => (name: a[0], moon: F(a[1]), nights: F(a[2]))).ToArray();
        var kept = new List<object>();
        foreach (var way in ways)
        {
            var pace = Paced(way.moon, way.nights);
            Pace.Use(pace);
            foreach (int seed in worlds)
            {
                var crew = Crew(args[0], seed);
                var skies = Skies(seed, crew, pace);
                var lit = crew.Select((s, i) => At(seed, s, pace, skies[i])).ToList();
                double first = FirstDark(crew, lit, out double world);
                Console.WriteLine(string.Format(Inv, "{0,-14} world {1}  100 min: {2} | 2.5 h: {3} | 8 h: {4} | first dark night {5:0} min of play", way.name, seed, Row(lit.Take(200)), Row(lit.Take(300)), Row(lit), first));
                kept.Add(new { way = way.name, way.moon, way.nights, world = seed, firstDark = double.IsNaN(first) ? -1.0 : first, minutes = crew.Select((s, i) => new object[] { s.minute, Math.Round(s.world), lit[i].kind.ToString(), Math.Round(lit[i].hour, 2), Math.Round(lit[i].moon), Math.Round(lit[i].lit, 2), Math.Round(lit[i].cover, 2), s.doing }).ToArray() });
            }
        }
        File.WriteAllText(args[1], JsonSerializer.Serialize(kept));
        return 0;
    }
}
